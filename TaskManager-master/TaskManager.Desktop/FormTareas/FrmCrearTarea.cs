using Task.Entities;
using Task.LogicaNegocio;

namespace TaskManager.Desktop.FormTareas
{
    public partial class FrmCrearTarea : Form
    {
        public Tarea NuevaTarea { get; private set; }
        private Guid _idCuenta;
        private Tarea _tareaModificar;
        public FrmCrearTarea(Guid idCuenta)
        {
            InitializeComponent();
            _idCuenta = idCuenta;
            cboPrioridades.DataSource = Enum.GetValues(typeof(Task.Entities.Enumerators.Prioridad));
        }
        public FrmCrearTarea(Guid idCuenta, Tarea tarea)
        {
            InitializeComponent();

            _idCuenta = idCuenta;
            _tareaModificar = tarea;

            cboPrioridades.DataSource = Enum.GetValues(
                typeof(Task.Entities.Enumerators.Prioridad));

            txtNombre.Text = tarea.Nombre;
            txtDescripcion.Text = tarea.Descripcion;
            nudDuracion.Value = tarea.Duracion;
            dtpExpiracion.Value = tarea.FechaExpiracion;
            cboPrioridades.SelectedItem = tarea.Prioridad;

            Text = "Modificar tarea";
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            NuevaTarea = new Tarea()
            {
                Id = _tareaModificar != null ? _tareaModificar.Id : 0,
                IdCuenta = _idCuenta,
                Nombre = txtNombre.Text,
                Descripcion = txtDescripcion.Text,
                FechaExpiracion = dtpExpiracion.Value,
                Duracion = (int)nudDuracion.Value,

                Prioridad = cboPrioridades.SelectedItem != null
                    ? (Task.Entities.Enumerators.Prioridad)cboPrioridades.SelectedItem
                    : Task.Entities.Enumerators.Prioridad.Indefinida,

                FechaCreacion = _tareaModificar != null
                    ? _tareaModificar.FechaCreacion
                    : DateTime.Now,

                State = _tareaModificar != null
                    ? _tareaModificar.State
                    : Task.Entities.Enumerators.EstadoTarea.Pendiente,

                IdResponsable = _tareaModificar != null
                    ? _tareaModificar.IdResponsable
                    : 0,

                IdEquipo = _tareaModificar != null
                    ? _tareaModificar.IdEquipo
                    : 0
            };

            ManagerTareas manager = new ManagerTareas();

            try
            {
                if (_tareaModificar != null)
                {
                    if (!manager.ModificarTarea(NuevaTarea))
                    {
                        MessageBox.Show("No se pudo modificar la tarea.");
                        return;
                    }

                    MessageBox.Show("Tarea modificada correctamente.");
                }
                else
                {
                    manager.CrearTarea(NuevaTarea);

                    MessageBox.Show("Tarea creada correctamente.");
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
    }

