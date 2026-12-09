namespace Interfaz
{
    partial class FrmContratacion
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
            label1 = new Label();
            lblSoliApro = new Label();
            cmbSolicitud = new ComboBox();
            lblDatos = new Label();
            txtNomCli = new TextBox();
            txtNomEve = new TextBox();
            lblNombreCli = new Label();
            lblNomEve = new Label();
            lblFechaIni = new Label();
            lblFechaFin = new Label();
            dtpFechaInicio = new DateTimePicker();
            dtpFechaFin = new DateTimePicker();
            label2 = new Label();
            lblEquipamiento = new Label();
            cmbEqui = new ComboBox();
            lblCantidad = new Label();
            numCantidad = new NumericUpDown();
            label3 = new Label();
            txtPrecioU = new TextBox();
            btnAgregarEquipo = new Button();
            dgvEquiposContratados = new DataGridView();
            lblTotal = new Label();
            txtTotal = new TextBox();
            btnConfirmar = new Button();
            btnLimpiar = new Button();
            ((System.ComponentModel.ISupportInitialize)numCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEquiposContratados).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(488, 9);
            label1.Name = "label1";
            label1.Size = new Size(186, 32);
            label1.TabIndex = 0;
            label1.Text = "Contrataciones";
            // 
            // lblSoliApro
            // 
            lblSoliApro.AutoSize = true;
            lblSoliApro.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSoliApro.Location = new Point(104, 69);
            lblSoliApro.Name = "lblSoliApro";
            lblSoliApro.Size = new Size(192, 20);
            lblSoliApro.TabIndex = 1;
            lblSoliApro.Text = "Solicitudes aprobadas:";
            // 
            // cmbSolicitud
            // 
            cmbSolicitud.FormattingEnabled = true;
            cmbSolicitud.Location = new Point(283, 93);
            cmbSolicitud.Name = "cmbSolicitud";
            cmbSolicitud.Size = new Size(121, 23);
            cmbSolicitud.TabIndex = 2;
            cmbSolicitud.SelectedIndexChanged += cmbSolicitud_SelectedIndexChanged;
            // 
            // lblDatos
            // 
            lblDatos.AutoSize = true;
            lblDatos.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDatos.Location = new Point(521, 137);
            lblDatos.Name = "lblDatos";
            lblDatos.Size = new Size(144, 20);
            lblDatos.TabIndex = 3;
            lblDatos.Text = "Datos del cliente";
            // 
            // txtNomCli
            // 
            txtNomCli.Location = new Point(174, 209);
            txtNomCli.Name = "txtNomCli";
            txtNomCli.Size = new Size(100, 23);
            txtNomCli.TabIndex = 4;
            // 
            // txtNomEve
            // 
            txtNomEve.Location = new Point(380, 209);
            txtNomEve.Name = "txtNomEve";
            txtNomEve.Size = new Size(100, 23);
            txtNomEve.TabIndex = 5;
            // 
            // lblNombreCli
            // 
            lblNombreCli.AutoSize = true;
            lblNombreCli.Location = new Point(129, 181);
            lblNombreCli.Name = "lblNombreCli";
            lblNombreCli.Size = new Size(92, 15);
            lblNombreCli.TabIndex = 6;
            lblNombreCli.Text = "Nombre cliente:";
            // 
            // lblNomEve
            // 
            lblNomEve.AutoSize = true;
            lblNomEve.Location = new Point(335, 181);
            lblNomEve.Name = "lblNomEve";
            lblNomEve.Size = new Size(93, 15);
            lblNomEve.TabIndex = 7;
            lblNomEve.Text = "Nombre evento:";
            // 
            // lblFechaIni
            // 
            lblFechaIni.AutoSize = true;
            lblFechaIni.Location = new Point(559, 181);
            lblFechaIni.Name = "lblFechaIni";
            lblFechaIni.Size = new Size(73, 15);
            lblFechaIni.TabIndex = 8;
            lblFechaIni.Text = "Fecha inicio:";
            // 
            // lblFechaFin
            // 
            lblFechaFin.AutoSize = true;
            lblFechaFin.Location = new Point(847, 181);
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Size = new Size(58, 15);
            lblFechaFin.TabIndex = 9;
            lblFechaFin.Text = "Fecha fin:";
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Location = new Point(606, 209);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(215, 23);
            dtpFechaInicio.TabIndex = 10;
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Location = new Point(885, 209);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(215, 23);
            dtpFechaFin.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(499, 249);
            label2.Name = "label2";
            label2.Size = new Size(202, 20);
            label2.TabIndex = 12;
            label2.Text = "Equipamiento necesario";
            // 
            // lblEquipamiento
            // 
            lblEquipamiento.AutoSize = true;
            lblEquipamiento.Location = new Point(320, 296);
            lblEquipamiento.Name = "lblEquipamiento";
            lblEquipamiento.Size = new Size(84, 15);
            lblEquipamiento.TabIndex = 13;
            lblEquipamiento.Text = "Equipamiento:";
            // 
            // cmbEqui
            // 
            cmbEqui.FormattingEnabled = true;
            cmbEqui.Location = new Point(359, 314);
            cmbEqui.Name = "cmbEqui";
            cmbEqui.Size = new Size(121, 23);
            cmbEqui.TabIndex = 14;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(521, 296);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(58, 15);
            lblCantidad.TabIndex = 15;
            lblCantidad.Text = "Cantidad:";
            // 
            // numCantidad
            // 
            numCantidad.Location = new Point(559, 314);
            numCantidad.Name = "numCantidad";
            numCantidad.Size = new Size(58, 23);
            numCantidad.TabIndex = 16;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(693, 296);
            label3.Name = "label3";
            label3.Size = new Size(88, 15);
            label3.TabIndex = 17;
            label3.Text = "Precio Unitario:";
            // 
            // txtPrecioU
            // 
            txtPrecioU.Location = new Point(749, 314);
            txtPrecioU.Name = "txtPrecioU";
            txtPrecioU.Size = new Size(100, 23);
            txtPrecioU.TabIndex = 18;
            // 
            // btnAgregarEquipo
            // 
            btnAgregarEquipo.Location = new Point(521, 343);
            btnAgregarEquipo.Name = "btnAgregarEquipo";
            btnAgregarEquipo.Size = new Size(123, 23);
            btnAgregarEquipo.TabIndex = 19;
            btnAgregarEquipo.Text = "Agregar equipo";
            btnAgregarEquipo.UseVisualStyleBackColor = true;
            btnAgregarEquipo.Click += btnAgregarEquipo_Click;
            // 
            // dgvEquiposContratados
            // 
            dgvEquiposContratados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquiposContratados.Location = new Point(358, 385);
            dgvEquiposContratados.Name = "dgvEquiposContratados";
            dgvEquiposContratados.Size = new Size(491, 130);
            dgvEquiposContratados.TabIndex = 20;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(644, 518);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(92, 32);
            lblTotal.TabIndex = 21;
            lblTotal.Text = "TOTAL:";
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(749, 527);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(100, 23);
            txtTotal.TabIndex = 22;
            txtTotal.Text = "0,00";
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(475, 576);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(142, 23);
            btnConfirmar.TabIndex = 23;
            btnConfirmar.Text = "Confirmar contratacion";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(644, 576);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 24;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // FrmContratacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1225, 700);
            Controls.Add(btnLimpiar);
            Controls.Add(btnConfirmar);
            Controls.Add(txtTotal);
            Controls.Add(lblTotal);
            Controls.Add(dgvEquiposContratados);
            Controls.Add(btnAgregarEquipo);
            Controls.Add(txtPrecioU);
            Controls.Add(label3);
            Controls.Add(numCantidad);
            Controls.Add(lblCantidad);
            Controls.Add(cmbEqui);
            Controls.Add(lblEquipamiento);
            Controls.Add(label2);
            Controls.Add(dtpFechaFin);
            Controls.Add(dtpFechaInicio);
            Controls.Add(lblFechaFin);
            Controls.Add(lblFechaIni);
            Controls.Add(lblNomEve);
            Controls.Add(lblNombreCli);
            Controls.Add(txtNomEve);
            Controls.Add(txtNomCli);
            Controls.Add(lblDatos);
            Controls.Add(cmbSolicitud);
            Controls.Add(lblSoliApro);
            Controls.Add(label1);
            Name = "FrmContratacion";
            Text = "FrmContratacion";
            ((System.ComponentModel.ISupportInitialize)numCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvEquiposContratados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblSoliApro;
        private ComboBox cmbSolicitud;
        private Label lblDatos;
        private TextBox txtNomCli;
        private TextBox txtNomEve;
        private Label lblNombreCli;
        private Label lblNomEve;
        private Label lblFechaIni;
        private Label lblFechaFin;
        private DateTimePicker dtpFechaInicio;
        private DateTimePicker dtpFechaFin;
        private Label label2;
        private Label lblEquipamiento;
        private ComboBox cmbEqui;
        private Label lblCantidad;
        private NumericUpDown numCantidad;
        private Label label3;
        private TextBox txtPrecioU;
        private Button btnAgregarEquipo;
        private DataGridView dgvEquiposContratados;
        private Label lblTotal;
        private TextBox txtTotal;
        private Button btnConfirmar;
        private Button btnLimpiar;
    }
}