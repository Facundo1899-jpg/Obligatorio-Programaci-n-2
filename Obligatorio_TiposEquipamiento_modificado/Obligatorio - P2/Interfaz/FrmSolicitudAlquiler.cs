using Entities;
using Datos;
using System;
using System.Windows.Forms;

namespace Interfaz
{
    public partial class FrmSolicitudAlquiler : Form
    {
        public FrmSolicitudAlquiler()
        {
            InitializeComponent();
            cmbEstado.Items.Clear();

            cmbEstado.Items.Add("Pendiente");
            cmbEstado.Items.Add("Aprobada");
            cmbEstado.Items.Add("Rechazada");

            cmbEstado.SelectedIndex = 0;

            DatosGestion datos = new DatosGestion();

            cmbCliente.DataSource = datos.ListarClientes();
            cmbCliente.DisplayMember = "Nombre";
            cmbCliente.ValueMember = "IdCliente";
            dgvSolicitudes.DataSource = datos.ListarSolicitudes();
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            SolicitudAlquiler solicitud = new SolicitudAlquiler()
            {
                NombreCliente = cmbCliente.Text,
                NombreEvento = txtEvento.Text,
                FechaSolicitud = DateTime.Now,
                FechaInicio = dateTimePicker1.Value,
                FechaFin = dateTimePicker2.Value,
                Descripcion = txtDesc.Text,
                Estado = cmbEstado.Text,
            };


            DatosGestion datos = new DatosGestion();
            datos.GuardarSolicitud(solicitud);
            dgvSolicitudes.DataSource = datos.ListarSolicitudes();

            MessageBox.Show("Solicitud guardada correctamente");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtDesc.Clear();
            txtEvento.Clear();

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSolicitudSeleccionada == 0)
            {
                MessageBox.Show("Seleccioná una solicitud.");
                return;
            }

            SolicitudAlquiler solicitud = new SolicitudAlquiler()
            {
                IdSolicitud = idSolicitudSeleccionada,
                NombreCliente = cmbCliente.Text,
                NombreEvento = txtEvento.Text,
                FechaInicio = dateTimePicker1.Value,
                FechaFin = dateTimePicker2.Value,
                Descripcion = txtDesc.Text,
                Estado = cmbEstado.Text
            };

            DatosGestion datos = new DatosGestion();
            datos.ModificarSolicitud(solicitud);

            dgvSolicitudes.DataSource = datos.ListarSolicitudes();

            MessageBox.Show("Solicitud modificada correctamente.");

            idSolicitudSeleccionada = 0;

        }
        private int idSolicitudSeleccionada = 0;
        private void dgvSolicitudes_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {

                DataGridViewRow fila = dgvSolicitudes.Rows[e.RowIndex];
                idSolicitudSeleccionada = Convert.ToInt32(dgvSolicitudes.Rows[e.RowIndex].Cells["IdSolicitud"].Value);

                cmbCliente.Text = dgvSolicitudes.Rows[e.RowIndex].Cells["NombreCliente"].Value.ToString();
                txtEvento.Text = dgvSolicitudes.Rows[e.RowIndex].Cells["NombreEvento"].Value.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(dgvSolicitudes.Rows[e.RowIndex].Cells["FechaInicio"].Value);
                dateTimePicker2.Value = Convert.ToDateTime(dgvSolicitudes.Rows[e.RowIndex].Cells["FechaFin"].Value);
                txtDesc.Text = dgvSolicitudes.Rows[e.RowIndex].Cells["Descripcion"].Value.ToString();
                cmbEstado.Text = dgvSolicitudes.Rows[e.RowIndex].Cells["Estado"].Value.ToString();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSolicitudSeleccionada == 0)
            {
                MessageBox.Show("Seleccioná una solicitud.");
                return;
            }

            DatosGestion datos = new DatosGestion();

            bool eliminado = datos.EliminarSolicitud(idSolicitudSeleccionada);

            if (!eliminado)
            {
                MessageBox.Show("No se puede eliminar solicitudes que ya estan en contratacion");
                return;
            }

            dgvSolicitudes.DataSource = datos.ListarSolicitudes();

            MessageBox.Show("Solicitud eliminada correctamente.");

            idSolicitudSeleccionada = 0;
        }
    }
}


