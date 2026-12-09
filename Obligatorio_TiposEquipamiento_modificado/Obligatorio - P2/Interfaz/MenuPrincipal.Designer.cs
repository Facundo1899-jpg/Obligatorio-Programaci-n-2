namespace Interfaz;

partial class MenuPrincipal
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitulo = null!;
    private Label lblSubtitulo = null!;
    private FlowLayoutPanel panelMenu = null!;
    private Button btnClientes = null!;
    private Button btnDepositos = null!;
    private Button btnEquipamiento = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitulo = new Label();
        lblSubtitulo = new Label();
        panelMenu = new FlowLayoutPanel();
        btnClientes = new Button();
        btnDepositos = new Button();
        btnEquipamiento = new Button();
        button1 = new Button();
        btnSolicitud = new Button();
        btnDevoluciones = new Button();
        btnPagos = new Button();
        panelMenu.SuspendLayout();
        SuspendLayout();
        // 
        // lblTitulo
        // 
        lblTitulo.Anchor = AnchorStyles.None;
        lblTitulo.AutoSize = true;
        lblTitulo.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTitulo.ForeColor = Color.FromArgb(35, 65, 95);
        lblTitulo.Location = new Point(463, 7);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(344, 41);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "GESTIÓN DEL SISTEMA";
        // 
        // lblSubtitulo
        // 
        lblSubtitulo.AutoSize = true;
        lblSubtitulo.ForeColor = Color.DimGray;
        lblSubtitulo.Location = new Point(40, 90);
        lblSubtitulo.Name = "lblSubtitulo";
        lblSubtitulo.Size = new Size(0, 15);
        lblSubtitulo.TabIndex = 1;
        // 
        // panelMenu
        // 
        panelMenu.Anchor = AnchorStyles.None;
        panelMenu.Controls.Add(btnClientes);
        panelMenu.Controls.Add(btnDepositos);
        panelMenu.Controls.Add(btnEquipamiento);
        panelMenu.Controls.Add(button1);
        panelMenu.Controls.Add(btnSolicitud);
        panelMenu.Controls.Add(btnDevoluciones);
        panelMenu.Controls.Add(btnPagos);
        panelMenu.Location = new Point(12, 194);
        panelMenu.Name = "panelMenu";
        panelMenu.Size = new Size(1318, 265);
        panelMenu.TabIndex = 2;
        // 
        // btnClientes
        // 
        btnClientes.BackColor = Color.FromArgb(35, 95, 145);
        btnClientes.FlatStyle = FlatStyle.Flat;
        btnClientes.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnClientes.ForeColor = Color.White;
        btnClientes.Location = new Point(0, 0);
        btnClientes.Margin = new Padding(0, 0, 20, 0);
        btnClientes.Name = "btnClientes";
        btnClientes.Size = new Size(210, 75);
        btnClientes.TabIndex = 0;
        btnClientes.Text = "Clientes";
        btnClientes.UseVisualStyleBackColor = false;
        btnClientes.Click += btnClientes_Click;
        // 
        // btnDepositos
        // 
        btnDepositos.BackColor = Color.FromArgb(35, 95, 145);
        btnDepositos.FlatStyle = FlatStyle.Flat;
        btnDepositos.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnDepositos.ForeColor = Color.White;
        btnDepositos.Location = new Point(230, 0);
        btnDepositos.Margin = new Padding(0, 0, 20, 0);
        btnDepositos.Name = "btnDepositos";
        btnDepositos.Size = new Size(210, 75);
        btnDepositos.TabIndex = 1;
        btnDepositos.Text = "Depósitos";
        btnDepositos.UseVisualStyleBackColor = false;
        btnDepositos.Click += btnDepositos_Click;
        // 
        // btnEquipamiento
        // 
        btnEquipamiento.BackColor = Color.FromArgb(35, 95, 145);
        btnEquipamiento.FlatStyle = FlatStyle.Flat;
        btnEquipamiento.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnEquipamiento.ForeColor = Color.White;
        btnEquipamiento.Location = new Point(460, 0);
        btnEquipamiento.Margin = new Padding(0);
        btnEquipamiento.Name = "btnEquipamiento";
        btnEquipamiento.Size = new Size(210, 75);
        btnEquipamiento.TabIndex = 2;
        btnEquipamiento.Text = "Equipamiento";
        btnEquipamiento.UseVisualStyleBackColor = false;
        btnEquipamiento.Click += btnEquipamiento_Click;
        // 
        // button1
        // 
        button1.BackColor = Color.FromArgb(35, 95, 145);
        button1.FlatStyle = FlatStyle.Flat;
        button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        button1.ForeColor = Color.White;
        button1.Location = new Point(673, 2);
        button1.Margin = new Padding(3, 2, 3, 2);
        button1.Name = "button1";
        button1.Size = new Size(207, 75);
        button1.TabIndex = 5;
        button1.Text = "Contrataciones";
        button1.UseVisualStyleBackColor = false;
        button1.Click += button1_Click;
        // 
        // btnSolicitud
        // 
        btnSolicitud.BackColor = Color.FromArgb(35, 95, 145);
        btnSolicitud.FlatStyle = FlatStyle.Flat;
        btnSolicitud.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnSolicitud.ForeColor = Color.White;
        btnSolicitud.Location = new Point(886, 2);
        btnSolicitud.Margin = new Padding(3, 2, 3, 2);
        btnSolicitud.Name = "btnSolicitud";
        btnSolicitud.Size = new Size(207, 75);
        btnSolicitud.TabIndex = 4;
        btnSolicitud.Text = "Solicitud de alquileres";
        btnSolicitud.UseVisualStyleBackColor = false;
        btnSolicitud.Click += btnSolicitud_Click;
        // 
        // btnDevoluciones
        // 
        btnDevoluciones.BackColor = Color.FromArgb(35, 95, 145);
        btnDevoluciones.FlatStyle = FlatStyle.Flat;
        btnDevoluciones.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnDevoluciones.ForeColor = Color.White;
        btnDevoluciones.Location = new Point(1099, 2);
        btnDevoluciones.Margin = new Padding(3, 2, 3, 2);
        btnDevoluciones.Name = "btnDevoluciones";
        btnDevoluciones.Size = new Size(207, 75);
        btnDevoluciones.TabIndex = 6;
        btnDevoluciones.Text = "Devoluciones";
        btnDevoluciones.UseVisualStyleBackColor = false;
        btnDevoluciones.Click += btnDevoluciones_Click;
        // 
        // btnPagos
        // 
        btnPagos.BackColor = Color.FromArgb(35, 95, 145);
        btnPagos.FlatStyle = FlatStyle.Flat;
        btnPagos.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnPagos.ForeColor = Color.White;
        btnPagos.Location = new Point(0, 79);
        btnPagos.Margin = new Padding(0, 0, 20, 0);
        btnPagos.Name = "btnPagos";
        btnPagos.Size = new Size(210, 75);
        btnPagos.TabIndex = 7;
        btnPagos.Text = "Pagos";
        btnPagos.UseVisualStyleBackColor = false;
        btnPagos.Click += btnPagos_Click;
        // 
        // MenuPrincipal
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1302, 557);
        Controls.Add(lblTitulo);
        Controls.Add(lblSubtitulo);
        Controls.Add(panelMenu);
        Name = "MenuPrincipal";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sistema de gestión - Menú principal";
        panelMenu.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }
    private Button btnSolicitud;
    private Button button1;
    private Button btnDevoluciones;
    private Button btnPagos;
}
