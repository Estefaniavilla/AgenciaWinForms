namespace AgenciaWinForms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvDatos = new DataGridView();
            txtVehiculoID = new TextBox();
            txtModelo = new TextBox();
            txtPrecio = new TextBox();
            txtCategoriaID = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnLeer = new Button();
            btnInsertar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnCargarMaria = new Button();
            cmbServidores = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(490, 25);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.Size = new Size(572, 478);
            dgvDatos.TabIndex = 0;
            // 
            // txtVehiculoID
            // 
            txtVehiculoID.Location = new Point(30, 43);
            txtVehiculoID.Name = "txtVehiculoID";
            txtVehiculoID.Size = new Size(210, 27);
            txtVehiculoID.TabIndex = 1;
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(30, 122);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(210, 27);
            txtModelo.TabIndex = 2;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(30, 206);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(210, 27);
            txtPrecio.TabIndex = 3;
            // 
            // txtCategoriaID
            // 
            txtCategoriaID.Location = new Point(30, 292);
            txtCategoriaID.Name = "txtCategoriaID";
            txtCategoriaID.Size = new Size(210, 27);
            txtCategoriaID.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 9);
            label1.Name = "label1";
            label1.Size = new Size(84, 20);
            label1.TabIndex = 5;
            label1.Text = "Vehiculo ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 87);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 6;
            label2.Text = "Modelo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 173);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 7;
            label3.Text = "Precio";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 259);
            label4.Name = "label4";
            label4.Size = new Size(93, 20);
            label4.TabIndex = 8;
            label4.Text = "Categoria ID";
            // 
            // btnLeer
            // 
            btnLeer.Location = new Point(30, 358);
            btnLeer.Name = "btnLeer";
            btnLeer.Size = new Size(210, 29);
            btnLeer.TabIndex = 9;
            btnLeer.Text = "Cargar Datos";
            btnLeer.UseVisualStyleBackColor = true;
            btnLeer.Click += btnLeer_Click;
            // 
            // btnInsertar
            // 
            btnInsertar.Location = new Point(30, 426);
            btnInsertar.Name = "btnInsertar";
            btnInsertar.Size = new Size(210, 29);
            btnInsertar.TabIndex = 10;
            btnInsertar.Text = "Agregar";
            btnInsertar.UseVisualStyleBackColor = true;
            btnInsertar.Click += btnInsertar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(260, 358);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(210, 29);
            btnActualizar.TabIndex = 11;
            btnActualizar.Text = "Modificar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(260, 426);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(210, 29);
            btnEliminar.TabIndex = 12;
            btnEliminar.Text = "Borrar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnCargarMaria
            // 
            btnCargarMaria.Location = new Point(139, 506);
            btnCargarMaria.Name = "btnCargarMaria";
            btnCargarMaria.Size = new Size(211, 29);
            btnCargarMaria.TabIndex = 13;
            btnCargarMaria.Text = "Cargar desde MariaDB";
            btnCargarMaria.UseVisualStyleBackColor = true;
            btnCargarMaria.Click += btnCargarMaria_Click;
            // 
            // cmbServidores
            // 
            cmbServidores.FormattingEnabled = true;
            cmbServidores.Items.AddRange(new object[] { "SQL Server", "MariaDB" });
            cmbServidores.Location = new Point(270, 42);
            cmbServidores.Name = "cmbServidores";
            cmbServidores.Size = new Size(200, 28);
            cmbServidores.TabIndex = 14;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 595);
            Controls.Add(cmbServidores);
            Controls.Add(btnCargarMaria);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnInsertar);
            Controls.Add(btnLeer);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtCategoriaID);
            Controls.Add(txtPrecio);
            Controls.Add(txtModelo);
            Controls.Add(txtVehiculoID);
            Controls.Add(dgvDatos);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvDatos;
        private TextBox txtVehiculoID;
        private TextBox txtModelo;
        private TextBox txtPrecio;
        private TextBox txtCategoriaID;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnLeer;
        private Button btnInsertar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnCargarMaria;
        private ComboBox cmbServidores;
    }
}
