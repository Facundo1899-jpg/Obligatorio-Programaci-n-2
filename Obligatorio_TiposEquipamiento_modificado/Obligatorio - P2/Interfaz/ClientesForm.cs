using Entities;
using Datos;
namespace Interfaz;
using System.Data;
using Microsoft.Data.SqlClient;

public partial class ClientesForm : Form
{
    private int idSeleccionado = 0;

    public ClientesForm()
    {
        InitializeComponent();
        cmbTipo.Items.AddRange(new object[] { "Particular", "Empresa", "Organizacion" });
        cmbTipo.SelectedIndex = 0;
        btnLimpiar.Click += btnLimpiar_Click;
    }
    private void btnGuardar_Click(object sender, EventArgs e)
    {
        if (txtDocumento.Text == "" ||
            txtNombre.Text == "" ||
            txtTelefono.Text == "" ||
            txtEmail.Text == "" ||
            txtDireccion.Text == "")
        {
            MessageBox.Show("Debe completar todos los campos");
            return;
        }




        Cliente cliente = new Cliente();
        cliente.Tipo = cmbTipo.Text;
        cliente.Documento = txtDocumento.Text;
        cliente.Nombre = txtNombre.Text;
        cliente.Telefono = txtTelefono.Text;
        cliente.Email = txtEmail.Text;
        cliente.Direccion = txtDireccion.Text;

        DatosGestion datos = new DatosGestion();
        int resultado = datos.GuardarCliente(cliente);
        if (resultado == -1)
        {
            MessageBox.Show("El cliente ya fue ingresasdo.",
                "Cliente Duplicado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }
        dgvClientes.DataSource = datos.ListarClientes();
        MessageBox.Show("El cliente fue guardado con exito");
    }

    private void ClientesForm_Load(object sender, EventArgs e)
    {
        DatosGestion datos = new DatosGestion();
        dgvClientes.DataSource = datos.ListarClientes();
    }

    private void btnEliminar_Click(object sender, EventArgs e)
    {
        if (dgvClientes.CurrentRow == null)
        {
            MessageBox.Show("Seleccione un cliente");
            return;
        }

        int idCliente = Convert.ToInt32(dgvClientes.CurrentRow.Cells["IdCliente"].Value);

        DialogResult respuesta = MessageBox.Show("¿Esta seguro que desea eliminar este cliente?",
            "Confirmar eliminacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (respuesta == DialogResult.Yes)
        {
            DatosGestion datos = new DatosGestion();
            int resultado = datos.EliminarCliente(idCliente);

            if (resultado > 0)
            {
                MessageBox.Show("Cliente eliminado correctamente.");
                dgvClientes.DataSource = datos.ListarClientes();
            }
            else
            {
                MessageBox.Show("No se contro el cliente para eliminar." + resultado);
            }
        }
    }

    private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
    {

        if (e.RowIndex >= 0)
        {
            DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];

            idSeleccionado = Convert.ToInt32(fila.Cells["IdCliente"].Value);

            txtDocumento.Text = fila.Cells["Documento"].Value.ToString();
            txtDireccion.Text = fila.Cells["Direccion"].Value.ToString();
            txtEmail.Text = fila.Cells["Email"].Value.ToString();
            txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
            txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();
            cmbTipo.Text = fila.Cells["Tipo"].Value.ToString();
        }
    }

    private void btnModificar_Click(object sender, EventArgs e)
    {
        if (idSeleccionado == 0)
        {
            MessageBox.Show("Debe seleccionar un cliente de la lista.");
            return;
        }

        Cliente cliente = new Cliente();

        cliente.Id = idSeleccionado;
        cliente.Tipo = cmbTipo.Text;
        cliente.Documento = txtDocumento.Text;
        cliente.Nombre = txtNombre.Text;
        cliente.Email = txtEmail.Text;
        cliente.Telefono = txtTelefono.Text;
        cliente.Direccion = txtDireccion.Text;

        try
        {
            DatosGestion datos = new DatosGestion();

            int resultado = datos.ModificarCliente(cliente);

            if (resultado > 0)
            {
                MessageBox.Show("Cliente modificado correctamente.");

                dgvClientes.DataSource = datos.ListarClientes();
            }
            else
            {
                MessageBox.Show("No se pudo modificar el cliente.");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al modificar el cliente: " + ex.Message);
        }
    }

    private void btnActualizar_Click(object sender, EventArgs e)
    {
        DatosGestion datos = new DatosGestion();
        dgvClientes.DataSource = datos.ListarClientes();
    }

    private void btnLimpiar_Click(Object sender, EventArgs e)
    {
        txtDocumento.Clear();
        txtNombre.Clear();
        txtTelefono.Clear();
        txtEmail.Clear();
        txtDireccion.Clear();
        cmbTipo.SelectedIndex = 0;
        dgvClientes.ClearSelection();

    }

    private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }
}
