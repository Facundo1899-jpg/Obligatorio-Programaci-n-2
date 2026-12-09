namespace Interfaz
{
    partial class FrmPagos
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
            lblTitulo = new Label();
            dgvContrataciones = new DataGridView();
            lblContrataciones = new Label();
            lblRegistrarPago = new Label();
            txtImporte = new TextBox();
            label1 = new Label();
            lblFecha = new Label();
            dtpFechaPago = new DateTimePicker();
            lblMetodo = new Label();
            cmbMetodo = new ComboBox();
            btnRegistrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvContrataciones).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(400, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(212, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestion de pagos";
            // 
            // dgvContrataciones
            // 
            dgvContrataciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContrataciones.Location = new Point(162, 103);
            dgvContrataciones.Name = "dgvContrataciones";
            dgvContrataciones.ReadOnly = true;
            dgvContrataciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContrataciones.Size = new Size(739, 156);
            dgvContrataciones.TabIndex = 1;
            dgvContrataciones.CellClick += dgvContrataciones_CellClick;
            // 
            // lblContrataciones
            // 
            lblContrataciones.AutoSize = true;
            lblContrataciones.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContrataciones.Location = new Point(162, 79);
            lblContrataciones.Name = "lblContrataciones";
            lblContrataciones.Size = new Size(254, 21);
            lblContrataciones.TabIndex = 2;
            lblContrataciones.Text = "Contrataciones pendientes de pago";
            // 
            // lblRegistrarPago
            // 
            lblRegistrarPago.AutoSize = true;
            lblRegistrarPago.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRegistrarPago.Location = new Point(162, 278);
            lblRegistrarPago.Name = "lblRegistrarPago";
            lblRegistrarPago.Size = new Size(112, 21);
            lblRegistrarPago.TabIndex = 3;
            lblRegistrarPago.Text = "Registrar pago";
            // 
            // txtImporte
            // 
            txtImporte.Location = new Point(162, 328);
            txtImporte.Name = "txtImporte";
            txtImporte.ReadOnly = true;
            txtImporte.Size = new Size(91, 23);
            txtImporte.TabIndex = 4;
            txtImporte.Text = "0,00";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(162, 310);
            label1.Name = "label1";
            label1.Size = new Size(91, 15);
            label1.TabIndex = 5;
            label1.Text = "Importe a pagar";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(162, 370);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(84, 15);
            lblFecha.TabIndex = 6;
            lblFecha.Text = "Fecha de pago";
            // 
            // dtpFechaPago
            // 
            dtpFechaPago.Location = new Point(162, 388);
            dtpFechaPago.Name = "dtpFechaPago";
            dtpFechaPago.Size = new Size(209, 23);
            dtpFechaPago.TabIndex = 7;
            // 
            // lblMetodo
            // 
            lblMetodo.AutoSize = true;
            lblMetodo.Location = new Point(162, 428);
            lblMetodo.Name = "lblMetodo";
            lblMetodo.Size = new Size(95, 15);
            lblMetodo.TabIndex = 8;
            lblMetodo.Text = "Metodo de pago";
            // 
            // cmbMetodo
            // 
            cmbMetodo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMetodo.FormattingEnabled = true;
            cmbMetodo.Items.AddRange(new object[] { "Efectivo", "Transferencia", "Tarjeta", "Otro" });
            cmbMetodo.Location = new Point(162, 446);
            cmbMetodo.Name = "cmbMetodo";
            cmbMetodo.Size = new Size(209, 23);
            cmbMetodo.TabIndex = 9;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = SystemColors.Info;
            btnRegistrar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.ForeColor = Color.SeaGreen;
            btnRegistrar.Location = new Point(438, 513);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(237, 43);
            btnRegistrar.TabIndex = 10;
            btnRegistrar.Text = "REGISTRAR PAGO";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // FrmPagos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1145, 625);
            Controls.Add(btnRegistrar);
            Controls.Add(cmbMetodo);
            Controls.Add(lblMetodo);
            Controls.Add(dtpFechaPago);
            Controls.Add(lblFecha);
            Controls.Add(label1);
            Controls.Add(txtImporte);
            Controls.Add(lblRegistrarPago);
            Controls.Add(lblContrataciones);
            Controls.Add(dgvContrataciones);
            Controls.Add(lblTitulo);
            Name = "FrmPagos";
            Text = "FrmPagos";
            ((System.ComponentModel.ISupportInitialize)dgvContrataciones).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private DataGridView dgvContrataciones;
        private Label lblContrataciones;
        private Label lblRegistrarPago;
        private TextBox txtImporte;
        private Label label1;
        private Label lblFecha;
        private DateTimePicker dtpFechaPago;
        private Label lblMetodo;
        private ComboBox cmbMetodo;
        private Button btnRegistrar;
    }
}