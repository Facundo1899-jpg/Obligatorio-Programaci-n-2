namespace TaskManager.Desktop
{
    partial class FrmDetalle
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
            lblDetalle = new Label();
            lblNombre = new Label();
            lblDuracion = new Label();
            lblFecha = new Label();
            lblResponsable = new Label();
            lblDescripcion = new Label();
            SuspendLayout();
            // 
            // lblDetalle
            // 
            lblDetalle.AutoSize = true;
            lblDetalle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetalle.Location = new Point(264, 18);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Size = new Size(189, 30);
            lblDetalle.TabIndex = 0;
            lblDetalle.Text = "Detalle de la tarea";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(69, 73);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre";
            lblNombre.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDuracion
            // 
            lblDuracion.AutoSize = true;
            lblDuracion.Location = new Point(69, 125);
            lblDuracion.Name = "lblDuracion";
            lblDuracion.Size = new Size(55, 15);
            lblDuracion.TabIndex = 2;
            lblDuracion.Text = "Duracion";
            lblDuracion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(69, 188);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(55, 15);
            lblFecha.TabIndex = 3;
            lblFecha.Text = "Fecha fin";
            lblFecha.TextAlign = ContentAlignment.MiddleCenter;
            lblFecha.Click += lblFecha_Click;
            // 
            // lblResponsable
            // 
            lblResponsable.AutoSize = true;
            lblResponsable.Location = new Point(69, 246);
            lblResponsable.Name = "lblResponsable";
            lblResponsable.Size = new Size(73, 15);
            lblResponsable.TabIndex = 4;
            lblResponsable.Text = "Responsable";
            lblResponsable.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(69, 305);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(69, 15);
            lblDescripcion.TabIndex = 5;
            lblDescripcion.Text = "Descripcion";
            // 
            // FrmDetalle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblDescripcion);
            Controls.Add(lblResponsable);
            Controls.Add(lblFecha);
            Controls.Add(lblDuracion);
            Controls.Add(lblNombre);
            Controls.Add(lblDetalle);
            Name = "FrmDetalle";
            Text = "FrmDetalle";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDetalle;
        private Label lblNombre;
        private Label lblDuracion;
        private Label lblFecha;
        private Label lblResponsable;
        private Label lblDescripcion;
    }
}