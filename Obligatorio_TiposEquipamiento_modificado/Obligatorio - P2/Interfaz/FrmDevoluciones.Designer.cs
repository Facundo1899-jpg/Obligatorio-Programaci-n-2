namespace Interfaz
{
    partial class FrmDevoluciones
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
            lblDevoluciones = new Label();
            lblContratacion = new Label();
            cmbContratacion = new ComboBox();
            lblFechaD = new Label();
            dtpFecha = new DateTimePicker();
            lblEquipamiento = new Label();
            dgvEquipos = new DataGridView();
            btnConfirmar = new Button();
            btnLimpiar = new Button();
            txtObservaciones = new TextBox();
            lblObservaciones = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).BeginInit();
            SuspendLayout();
            // 
            // lblDevoluciones
            // 
            lblDevoluciones.AutoSize = true;
            lblDevoluciones.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDevoluciones.ImageAlign = ContentAlignment.TopCenter;
            lblDevoluciones.Location = new Point(530, 9);
            lblDevoluciones.Name = "lblDevoluciones";
            lblDevoluciones.Size = new Size(168, 32);
            lblDevoluciones.TabIndex = 0;
            lblDevoluciones.Text = "Devoluciones";
            // 
            // lblContratacion
            // 
            lblContratacion.AutoSize = true;
            lblContratacion.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContratacion.ImageAlign = ContentAlignment.MiddleRight;
            lblContratacion.Location = new Point(276, 67);
            lblContratacion.Name = "lblContratacion";
            lblContratacion.Size = new Size(102, 21);
            lblContratacion.TabIndex = 1;
            lblContratacion.Text = "Contratacion:";
            // 
            // cmbContratacion
            // 
            cmbContratacion.FormattingEnabled = true;
            cmbContratacion.Location = new Point(352, 91);
            cmbContratacion.Name = "cmbContratacion";
            cmbContratacion.Size = new Size(271, 23);
            cmbContratacion.TabIndex = 2;
            cmbContratacion.SelectedIndexChanged += cmbContratacion_SelectedIndexChanged;
            // 
            // lblFechaD
            // 
            lblFechaD.AutoSize = true;
            lblFechaD.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFechaD.ImageAlign = ContentAlignment.MiddleRight;
            lblFechaD.Location = new Point(644, 67);
            lblFechaD.Name = "lblFechaD";
            lblFechaD.Size = new Size(133, 21);
            lblFechaD.TabIndex = 3;
            lblFechaD.Text = "Fecha devolucion:";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(760, 91);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(211, 23);
            dtpFecha.TabIndex = 4;
            // 
            // lblEquipamiento
            // 
            lblEquipamiento.AutoSize = true;
            lblEquipamiento.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEquipamiento.ImageAlign = ContentAlignment.MiddleRight;
            lblEquipamiento.Location = new Point(530, 157);
            lblEquipamiento.Name = "lblEquipamiento";
            lblEquipamiento.Size = new Size(188, 21);
            lblEquipamiento.TabIndex = 5;
            lblEquipamiento.Text = "Equipamiento contratado:";
            // 
            // dgvEquipos
            // 
            dgvEquipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipos.Location = new Point(230, 197);
            dgvEquipos.Name = "dgvEquipos";
            dgvEquipos.Size = new Size(814, 114);
            dgvEquipos.TabIndex = 6;
            dgvEquipos.CellValidating += dgvEquipos_CellValidating;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(618, 453);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(139, 21);
            btnConfirmar.TabIndex = 7;
            btnConfirmar.Text = "Confirmar devolucion";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(530, 453);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(67, 21);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(447, 338);
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(379, 109);
            txtObservaciones.TabIndex = 9;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblObservaciones.ImageAlign = ContentAlignment.MiddleRight;
            lblObservaciones.Location = new Point(574, 314);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(115, 21);
            lblObservaciones.TabIndex = 10;
            lblObservaciones.Text = "Observaciones:";
            // 
            // FrmDevoluciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1304, 540);
            Controls.Add(lblObservaciones);
            Controls.Add(txtObservaciones);
            Controls.Add(btnLimpiar);
            Controls.Add(btnConfirmar);
            Controls.Add(dgvEquipos);
            Controls.Add(lblEquipamiento);
            Controls.Add(dtpFecha);
            Controls.Add(lblFechaD);
            Controls.Add(cmbContratacion);
            Controls.Add(lblContratacion);
            Controls.Add(lblDevoluciones);
            Name = "FrmDevoluciones";
            Text = "FrmDevoluciones";
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDevoluciones;
        private Label lblContratacion;
        private ComboBox cmbContratacion;
        private Label lblFechaD;
        private DateTimePicker dtpFecha;
        private Label lblEquipamiento;
        private DataGridView dgvEquipos;
        private Button btnConfirmar;
        private Button btnLimpiar;
        private TextBox txtObservaciones;
        private Label lblObservaciones;
    }
}