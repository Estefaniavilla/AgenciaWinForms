using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;
using System.Data;
using System.Windows.Forms;

namespace AgenciaWinForms
{
    public partial class Form1 : Form
    {
        string cadenaSQL = "Server=localhost,1433;Database=AgenciaDB;User Id=sa;Password=Password_Fuerte123!;TrustServerCertificate=True;";
        string cadenaMaria = "Server=localhost;Port=3306;Database=AgenciaDB;Uid=root;Pwd=root_password;";
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLeer_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();

            if (cmbServidores.SelectedItem.ToString() == "SQL Server")
            {
                using (SqlConnection cn = new SqlConnection(cadenaSQL))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Vehiculos", cn);
                    da.Fill(dt);
                }
            }
            else // Es MariaDB
            {
                using (MySqlConnection cn = new MySqlConnection(cadenaMaria))
                {
                    MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM Vehiculos", cn);
                    da.Fill(dt);
                }
            }

            dgvDatos.DataSource = dt;
            MessageBox.Show("Datos cargados desde " + cmbServidores.SelectedItem.ToString());
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgvDatos.CurrentRow.Cells["VehiculoID"].Value.ToString());

            if (cmbServidores.SelectedItem.ToString() == "SQL Server")
            {
                using (SqlConnection cn = new SqlConnection(cadenaSQL))
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Vehiculos WHERE VehiculoID = @id", cn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            else
            {
                using (MySqlConnection cn = new MySqlConnection(cadenaMaria))
                {
                    cn.Open();
                    MySqlCommand cmd = new MySqlCommand("DELETE FROM Vehiculos WHERE VehiculoID = @id", cn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Eliminado de " + cmbServidores.SelectedItem.ToString());
        }
        

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            string cadena = "Server=localhost,1433;Database=AgenciaDB;User Id=sa;Password=Password_Fuerte123!;TrustServerCertificate=True;";

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                // El ID no se pone porque es IDENTITY (automático)
                string query = "INSERT INTO Vehiculos (Modelo, Precio, CategoriaID) VALUES (@modelo, @precio, @catId)";

                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@vehiId", int.Parse(txtVehiculoID.Text));
                cmd.Parameters.AddWithValue("@modelo", txtModelo.Text);
                cmd.Parameters.AddWithValue("@precio", decimal.Parse(txtPrecio.Text));
                cmd.Parameters.AddWithValue("@catId", int.Parse(txtCategoriaID.Text));

                cmd.ExecuteNonQuery();
                MessageBox.Show("¡Vehículo agregado con éxito!");

                // Limpiar campos
                txtVehiculoID.Clear();
                txtModelo.Clear();
                txtPrecio.Clear();
                txtCategoriaID.Clear();
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.CurrentRow == null) return;

            int id = int.Parse(dgvDatos.CurrentRow.Cells["VehiculoID"].Value.ToString());
            string cadena = "Server=localhost,1433;Database=AgenciaDB;User Id=sa;Password=Password_Fuerte123!;TrustServerCertificate=True;";

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();
                string query = "UPDATE Vehiculos SET Modelo = @modelo, Precio = @precio WHERE VehiculoID = @id";

                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@modelo", txtModelo.Text);
                cmd.Parameters.AddWithValue("@precio", decimal.Parse(txtPrecio.Text));
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Registro actualizado correctamente");
            }
        }

        private void btnCargarMaria_Click(object sender, EventArgs e)
        {
            // Cambia "Tu_Password_MariaDB" por la que recuperaste con el comando inspect
            string cadenaMaria = "Server=localhost;Port=3306;Database=AgenciaDB;Uid=root;Pwd=root_password;";

            try
            {
                using (MySqlConnection cn = new MySqlConnection(cadenaMaria))
                {
                    cn.Open();
                    string query = "SELECT * FROM Vehiculos";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvDatos.DataSource = dt;
                    MessageBox.Show("Datos cargados desde el contenedor de MariaDB (Marcas Asiáticas)");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar a MariaDB: " + ex.Message);
            }
        }
    }
}
