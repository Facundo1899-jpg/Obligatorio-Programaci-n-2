using Datos;
using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Interfaz
{
    public partial class FrmPagos : Form
    {
        public FrmPagos()
        {
            InitializeComponent();
            DatosGestion datos = new DatosGestion();

            dgvContrataciones.DataSource = datos.ListarContratacionesPendientesPago();

            dgvContrataciones.ReadOnly = true;
            dgvContrataciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContrataciones.MultiSelect = false;
            dgvContrataciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private int idContratacionSeleccionada = 0;
        private void dgvContrataciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            idContratacionSeleccionada = Convert.ToInt32(
                dgvContrataciones.Rows[e.RowIndex].Cells["IdContratacion"].Value);

            txtImporte.Text = dgvContrataciones.Rows[e.RowIndex].Cells["ImporteTotal"].Value.ToString();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (idContratacionSeleccionada == 0)
            {
                MessageBox.Show("Seleccione una contratación.");
                return;
            }

            if (cmbMetodo.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un método de pago.");
                return;
            }

            Pago pago = new Pago();

            pago.IdContratacion = idContratacionSeleccionada;
            pago.Importe = Convert.ToDecimal(txtImporte.Text);
            pago.FechaPago = dtpFechaPago.Value;
            pago.MetodoPago = cmbMetodo.Text;

            DatosGestion datos = new DatosGestion();

            datos.GuardarPago(pago);
            datos.ActualizarEstadoPago(idContratacionSeleccionada);

            MessageBox.Show("El pago fue registrado correctamente.");

            dgvContrataciones.DataSource = datos.ListarContratacionesPendientesPago();

            txtImporte.Clear();
            cmbMetodo.SelectedIndex = -1;
            idContratacionSeleccionada = 0;
        }
    }
}
