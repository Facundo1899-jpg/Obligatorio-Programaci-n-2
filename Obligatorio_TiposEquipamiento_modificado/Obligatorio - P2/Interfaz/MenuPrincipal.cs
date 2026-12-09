namespace Interfaz;

public partial class MenuPrincipal : Form
{
    public MenuPrincipal()
    {
        InitializeComponent();
        btnClientes.Click += (s, e) => new ClientesForm().ShowDialog(this);
        btnDepositos.Click += (s, e) => new DepositosForm().ShowDialog(this);
        btnEquipamiento.Click += (s, e) => new EquiposForm().ShowDialog(this);
    }

    private void btnClientes_Click(object sender, EventArgs e)
    {
        ClientesForm formulario = new ClientesForm();
        formulario.ShowDialog(this);
    }

    private void btnDepositos_Click(object sender, EventArgs e)
    {
        DepositosForm formulario = new DepositosForm();
        formulario.ShowDialog(this);
    }

    private void btnEquipamiento_Click(object sender, EventArgs e)
    {
        EquiposForm formulario = new EquiposForm();
        formulario.ShowDialog(this);
    }

    private void btnSolicitud_Click(object sender, EventArgs e)
    {
        FrmSolicitudAlquiler solicitud = new FrmSolicitudAlquiler();
        solicitud.ShowDialog(this);
    }

    private void button1_Click(object sender, EventArgs e)
    {
        FrmContratacion contratacion = new FrmContratacion();
        contratacion.ShowDialog(this);
    }

    private void btnDevoluciones_Click(object sender, EventArgs e)
    {
        FrmDevoluciones devolucion = new FrmDevoluciones();
        devolucion.ShowDialog(this);
    }

    private void btnPagos_Click(object sender, EventArgs e)
    {
        FrmPagos pagos = new FrmPagos();
        pagos.ShowDialog(this);
    }
}
