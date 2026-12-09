using Datos;
using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Interfaz
{
    public partial class FrmContratacion : Form
    {
        DataTable tablaDetalles = new DataTable();
        public FrmContratacion()
        {
            InitializeComponent();
            tablaDetalles.Columns.Add("IdEquipo", typeof(int));
            tablaDetalles.Columns.Add("Equipo", typeof(string));
            tablaDetalles.Columns.Add("Cantidad", typeof(int));
            tablaDetalles.Columns.Add("PrecioUnitario", typeof(decimal));
            tablaDetalles.Columns.Add("Subtotal", typeof(decimal));
            dgvEquiposContratados.DataSource = tablaDetalles;
            dgvEquiposContratados.Columns["IdEquipo"].Visible = false;

            DatosGestion datos = new DatosGestion();
            cmbSolicitud.DataSource = datos.ListarSolicitudesAprobadas();
            cmbSolicitud.DisplayMember = "NombreCliente";
            cmbSolicitud.ValueMember = "IdSolicitud";
            cmbEqui.DataSource = datos.ListarEquiposDisponibles();
            cmbEqui.DisplayMember = "Nombre";
            cmbEqui.ValueMember = "IdEquipo";
        }

        private void cmbSolicitud_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSolicitud.SelectedItem is DataRowView fila)
            {
                txtNomCli.Text = fila["NombreCliente"].ToString();
                txtNomEve.Text = fila["NombreEvento"].ToString();
                dtpFechaInicio.Value = Convert.ToDateTime(fila["FechaInicio"]);
                dtpFechaFin.Value = Convert.ToDateTime(fila["FechaFin"]);
            }
        }

        private void btnAgregarEquipo_Click(object sender, EventArgs e)
        {
            if (cmbEqui.SelectedValue == null)
            {
                MessageBox.Show("Debes seleccionar un equipo.");
                return;
            }

            int cantidad = Convert.ToInt32(numCantidad.Value);
            if (cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad valida");
                return;
            }

            decimal precio;
            if (!decimal.TryParse(txtPrecioU.Text, out precio) || precio <= 0)
            {
                MessageBox.Show("Ingrese un precio valido.");
                return;
            }

            decimal subtotal = cantidad * precio;
            int idEquipo = Convert.ToInt32(cmbEqui.SelectedValue);
            tablaDetalles.Rows.Add(idEquipo, cmbEqui.Text, cantidad, precio, subtotal);

            decimal total = 0;
            if (txtTotal.Text != "")
            {
                decimal.TryParse(txtTotal.Text, out total);
            }
            total = total + subtotal;
            txtTotal.Text = total.ToString();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (cmbSolicitud.SelectedValue == null)
            {
                MessageBox.Show("Debes seleccionar una solicitud.");
                return;
            }

            if (tablaDetalles.Rows.Count == 0)
            {
                MessageBox.Show("Debes agregar al menos un equipo.");
                return;
            }

            Contratacion contratacion = new Contratacion();

            contratacion.IdSolicitud = Convert.ToInt32(cmbSolicitud.SelectedValue);
            contratacion.FechaContratacion = DateTime.Now;
            contratacion.FechaInicio = dtpFechaInicio.Value;
            contratacion.FechaFin = dtpFechaFin.Value;
            contratacion.NombreCliente = txtNomCli.Text;
            contratacion.NombreEvento = txtNomEve.Text;

            DatosGestion Datos = new DatosGestion();

            int idContratacion = Datos.GuardarContratacion(contratacion);

            for (int i = 0; i < tablaDetalles.Rows.Count; i++)
            {
                DetalleContratacion detalle = new DetalleContratacion();

                detalle.IdContratacion = idContratacion;
                detalle.IdEquipo = Convert.ToInt32(tablaDetalles.Rows[i]["IdEquipo"]);
                detalle.Cantidad = Convert.ToInt32(tablaDetalles.Rows[i]["Cantidad"]);
                detalle.PrecioUnitario = Convert.ToDecimal(tablaDetalles.Rows[i]["PrecioUnitario"]);

                Datos.GuardarDetalleContratacion(detalle);
            }

            MessageBox.Show("Contratación guardada correctamente.");
        }
        

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNomCli.Clear();
            txtNomEve.Clear();
            txtPrecioU.Clear();
            txtTotal.Clear();
            cmbEqui.SelectedIndex = -1;
            numCantidad.Value = 1;
            tablaDetalles.Rows.Clear();
        }
    }
}

