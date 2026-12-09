
using System;
using System.Windows.Forms;
using Task.Entities;

namespace TaskManager.Desktop
{
    public partial class FrmDetalle : Form
    {
        public FrmDetalle(Tarea tarea)
        {
            InitializeComponent();

            lblNombre.Text = " Nombre: " + tarea.Nombre;
            lblDuracion.Text = " Duración: " + tarea.Duracion;
            lblFecha.Text = " Fecha de vencimiento: " + tarea.FechaExpiracion.ToShortDateString();
            lblResponsable.Text = " Responsable: " + tarea.IdResponsable;
            lblDescripcion.Text = " Descripcion: " + tarea.Descripcion;
        }

        private void lblFecha_Click(object sender, EventArgs e)
        {

        }
    }
}



