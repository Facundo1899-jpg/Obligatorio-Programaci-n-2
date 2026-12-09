namespace Interfaz
{
    partial class FrmSolicitudAlquiler
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblNombreCli = new Label();
            lblDesc = new Label();
            lblEstado = new Label();
            cmbEstado = new ComboBox();
            lblFechaInicio = new Label();
            lblFechaFin = new Label();
            txtDesc = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            lblSolicitud = new Label();
            btnGuardar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            lblSoli = new Label();
            dateTimePicker3 = new DateTimePicker();
            cmbCliente = new ComboBox();
            lblEvento = new Label();
            dgvSolicitudes = new DataGridView();
            txtEvento = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvSolicitudes).BeginInit();
            SuspendLayout();
            // 
            // lblNombreCli
            // 
            lblNombreCli.AutoSize = true;
            lblNombreCli.Location = new Point(43, 39);
            lblNombreCli.Name = "lblNombreCli";
            lblNombreCli.Size = new Size(111, 15);
            lblNombreCli.TabIndex = 1;
            lblNombreCli.Text = "Nombre del cliente:";
            // 
            // lblDesc
            // 
            lblDesc.AutoSize = true;
            lblDesc.Location = new Point(43, 92);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(72, 15);
            lblDesc.TabIndex = 2;
            lblDesc.Text = "Descripcion:";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(43, 150);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(45, 15);
            lblEstado.TabIndex = 4;
            lblEstado.Text = "Estado:";
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(75, 168);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(161, 23);
            cmbEstado.TabIndex = 5;
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Location = new Point(445, 39);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(73, 15);
            lblFechaInicio.TabIndex = 6;
            lblFechaInicio.Text = "Fecha inicio:";
            // 
            // lblFechaFin
            // 
            lblFechaFin.AutoSize = true;
            lblFechaFin.Location = new Point(445, 92);
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Size = new Size(58, 15);
            lblFechaFin.TabIndex = 7;
            lblFechaFin.Text = "Fecha fin:";
            // 
            // txtDesc
            // 
            txtDesc.Location = new Point(75, 110);
            txtDesc.Name = "txtDesc";
            txtDesc.Size = new Size(161, 23);
            txtDesc.TabIndex = 8;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(498, 57);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 9;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(498, 110);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(200, 23);
            dateTimePicker2.TabIndex = 10;
            // 
            // lblSolicitud
            // 
            lblSolicitud.AutoSize = true;
            lblSolicitud.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSolicitud.Location = new Point(251, -3);
            lblSolicitud.Name = "lblSolicitud";
            lblSolicitud.Size = new Size(267, 32);
            lblSolicitud.TabIndex = 11;
            lblSolicitud.Text = "Solicitud de alquileres";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(188, 248);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 12;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(269, 248);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(75, 23);
            btnModificar.TabIndex = 13;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(350, 248);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(431, 248);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 15;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // lblSoli
            // 
            lblSoli.AutoSize = true;
            lblSoli.Location = new Point(445, 150);
            lblSoli.Name = "lblSoli";
            lblSoli.Size = new Size(89, 15);
            lblSoli.TabIndex = 16;
            lblSoli.Text = "Fecha solicitud:";
            // 
            // dateTimePicker3
            // 
            dateTimePicker3.Location = new Point(498, 168);
            dateTimePicker3.Name = "dateTimePicker3";
            dateTimePicker3.Size = new Size(200, 23);
            dateTimePicker3.TabIndex = 17;
            // 
            // cmbCliente
            // 
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(75, 57);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(161, 23);
            cmbCliente.TabIndex = 18;
            // 
            // lblEvento
            // 
            lblEvento.AutoSize = true;
            lblEvento.Location = new Point(43, 201);
            lblEvento.Name = "lblEvento";
            lblEvento.Size = new Size(46, 15);
            lblEvento.TabIndex = 20;
            lblEvento.Text = "Evento:";
            // 
            // dgvSolicitudes
            // 
            dgvSolicitudes.AllowUserToAddRows = false;
            dgvSolicitudes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSolicitudes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSolicitudes.Location = new Point(-2, 277);
            dgvSolicitudes.MultiSelect = false;
            dgvSolicitudes.Name = "dgvSolicitudes";
            dgvSolicitudes.ReadOnly = true;
            dgvSolicitudes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSolicitudes.Size = new Size(1324, 429);
            dgvSolicitudes.TabIndex = 21;
            dgvSolicitudes.CellClick += dgvSolicitudes_CellClick;
            // 
            // txtEvento
            // 
            txtEvento.Location = new Point(75, 219);
            txtEvento.Name = "txtEvento";
            txtEvento.Size = new Size(161, 23);
            txtEvento.TabIndex = 22;
            // 
            // FrmSolicitudAlquiler
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1323, 664);
            Controls.Add(txtEvento);
            Controls.Add(dgvSolicitudes);
            Controls.Add(lblEvento);
            Controls.Add(cmbCliente);
            Controls.Add(dateTimePicker3);
            Controls.Add(lblSoli);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnGuardar);
            Controls.Add(lblSolicitud);
            Controls.Add(dateTimePicker2);
            Controls.Add(dateTimePicker1);
            Controls.Add(txtDesc);
            Controls.Add(lblFechaFin);
            Controls.Add(lblFechaInicio);
            Controls.Add(cmbEstado);
            Controls.Add(lblEstado);
            Controls.Add(lblDesc);
            Controls.Add(lblNombreCli);
            Name = "FrmSolicitudAlquiler";
            Text = "SolicitudAlquiler";
            ((System.ComponentModel.ISupportInitialize)dgvSolicitudes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblNombreCli;
        private Label lblDesc;
        private Label lblEstado;
        private ComboBox cmbEstado;
        private Label lblFechaInicio;
        private Label lblFechaFin;
        private TextBox txtDesc;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
        private Label lblSolicitud;
        private Button btnGuardar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private Label lblSoli;
        private DateTimePicker dateTimePicker3;
        private ComboBox cmbCliente;
        private Label lblEvento;
        private DataGridView dgvSolicitudes;
        private TextBox txtEvento;
    }
}