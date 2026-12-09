using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using Datos;
using Entities;
using System.Windows.Forms;

namespace Interfaz
{
    public partial class FrmDevoluciones : Form
    {
        DatosGestion datos = new DatosGestion();
        public FrmDevoluciones()
        {
            InitializeComponent();
            cmbContratacion.DataSource = datos.ListarContratacionesPendientesDevolucion();
            cmbContratacion.DisplayMember = "Descripcion";
            cmbContratacion.ValueMember = "IdContratacion";

        }

        private void cmbContratacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbContratacion.SelectedValue is int)
            {
                int idContratacion = Convert.ToInt32(cmbContratacion.SelectedValue);

                dgvEquipos.Columns.Clear();
                dgvEquipos.DataSource = datos.ListarEquiposContratados(idContratacion);

                dgvEquipos.Columns["IdEquipo"].ReadOnly = true;
                dgvEquipos.Columns["Nombre"].ReadOnly = true;
                dgvEquipos.Columns["Cantidad"].ReadOnly = true;

                dgvEquipos.Columns.Add("CantidadDevuelta", "Cantidad devuelta");
                dgvEquipos.Columns.Add("CantidadDanada", "Cantidad dañada");
            }
        }

        private void dgvEquipos_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dgvEquipos.Columns[e.ColumnIndex].Name == "CantidadDevuelta")
            {
                int cantidadContratada = Convert.ToInt32(dgvEquipos.Rows[e.RowIndex].Cells["Cantidad"].Value);

                int cantidadDevuelta;

                if (!int.TryParse(e.FormattedValue.ToString(), out cantidadDevuelta))
                {
                    MessageBox.Show("Ingresá una cantidad válida.");
                    e.Cancel = true;
                }
                else if (cantidadDevuelta < 0 || cantidadDevuelta > cantidadContratada)
                {
                    MessageBox.Show("La cantidad devuelta no puede superar la cantidad contratada.");
                    e.Cancel = true;
                }
            }
            if (dgvEquipos.Columns[e.ColumnIndex].Name == "CantidadDanada")
            {
                int cantidadDevuelta = Convert.ToInt32(
                    dgvEquipos.Rows[e.RowIndex].Cells["CantidadDevuelta"].Value);

                int cantidadDanada;

                if (!int.TryParse(e.FormattedValue.ToString(), out cantidadDanada))
                {
                    MessageBox.Show("Ingresá una cantidad dañada válida.");
                    e.Cancel = true;
                }
                else if (cantidadDanada < 0 || cantidadDanada > cantidadDevuelta)
                {
                    MessageBox.Show("La cantidad dañada no puede superar la cantidad devuelta.");
                    e.Cancel = true;
                }
            }
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            int idContratacion = Convert.ToInt32(cmbContratacion.SelectedValue);

            Devolucion devolucion = new Devolucion()
            {
                IdContratacion = idContratacion,
                FechaDevolucion = DateTime.Now,
                Observaciones = txtObservaciones.Text
            };

            int idDevolucion = datos.GuardarDevolucion(devolucion);

            for (int i = 0; i < dgvEquipos.Rows.Count; i++)
            {
                int cantidadDevuelta = Convert.ToInt32(
                    dgvEquipos.Rows[i].Cells["CantidadDevuelta"].Value);

                if (cantidadDevuelta > 0)
                {
                    DetalleDevolucion detalle = new DetalleDevolucion()
                    {
                        IdDevolucion = idDevolucion,
                        IdEquipo = Convert.ToInt32(dgvEquipos.Rows[i].Cells["IdEquipo"].Value),
                        CantidadDevuelta = cantidadDevuelta,
                        CantidadDanada = Convert.ToInt32(dgvEquipos.Rows[i].Cells["CantidadDanada"].Value),
                        Observaciones = ""
                    };

                    datos.GuardarDetalleDevolucion(detalle);
                }
            }
            MessageBox.Show("La devolución se registró correctamente.");
            cmbContratacion.DataSource = datos.ListarContratacionesPendientesDevolucion();
            cmbContratacion.SelectedIndex = -1;

            dgvEquipos.DataSource = null;
            dgvEquipos.Columns.Clear();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtObservaciones.Clear();
            txtObservaciones.Clear();
            dgvEquipos.DataSource = null;
            dgvEquipos.Columns.Clear();
            cmbContratacion.SelectedIndex = -1;
        }
    }
}

