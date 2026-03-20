using SGCM.Datos.Modelos;
using SGCM.Datos.Repositorios;
using SGCM.Negocio.Servicios;
using System;
using System.Windows;
using System.Windows.Media;

namespace SGCM.Presentacion.Vistas.Medicos
{
    public partial class MedicoFormVista : Window
    {
        private readonly MedicoServicio _servicio;
        private Medico? _medicoEditando;

        public MedicoFormVista()
        {
            InitializeComponent();
            _servicio = new MedicoServicio();
            CargarEspecialidades();
        }

        public MedicoFormVista(Medico medico) : this()
        {
            _medicoEditando = medico;
            TxtTitulo.Text = "Editar Medico";
            TxtNombre.Text = medico.Nombre;
            TxtApellido.Text = medico.Apellido;
            TxtMatricula.Text = medico.Matricula;
            TxtTelefono.Text = medico.Telefono;
            TxtTarifa.Text = medico.TarifaParticular.ToString();
            CmbEspecialidad.SelectedValue = medico.IdEspecialidad;
        }

        private void CargarEspecialidades()
        {
            var repo = new EspecialidadRepositorio();
            CmbEspecialidad.ItemsSource = repo.ObtenerTodas();
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(TxtNombre.Text))
                    throw new Exception("El nombre del medico es obligatorio.");

                if (string.IsNullOrWhiteSpace(TxtApellido.Text))
                    throw new Exception("El apellido del medico es obligatorio.");

                if (string.IsNullOrWhiteSpace(TxtMatricula.Text))
                    throw new Exception("La matricula es obligatoria.");

                if (CmbEspecialidad.SelectedValue == null ||
                    (int)CmbEspecialidad.SelectedValue == 0)
                    throw new Exception("Debe seleccionar una especialidad.");

                if (string.IsNullOrWhiteSpace(TxtTarifa.Text))
                    throw new Exception("La tarifa particular es obligatoria.");

                if (!decimal.TryParse(TxtTarifa.Text.Trim(), out decimal tarifa))
                    throw new Exception("La tarifa debe ser un numero valido. Ejemplo: 8000 o 8000.50");

                if (tarifa <= 0)
                    throw new Exception("La tarifa debe ser mayor a cero.");

                if (!string.IsNullOrWhiteSpace(TxtTelefono.Text) &&
                    !System.Text.RegularExpressions.Regex.IsMatch(
                        TxtTelefono.Text.Trim(), @"^[\d\s\-\+]+$"))
                    throw new Exception("El telefono solo puede contener numeros, espacios o guiones.");

                // Construir objeto
                var medico = _medicoEditando ?? new Medico();
                medico.Nombre = TxtNombre.Text.Trim();
                medico.Apellido = TxtApellido.Text.Trim();
                medico.Matricula = TxtMatricula.Text.Trim();
                medico.Telefono = TxtTelefono.Text.Trim();
                medico.IdEspecialidad = (int)CmbEspecialidad.SelectedValue;
                medico.TarifaParticular = tarifa;

                if (_medicoEditando == null)
                    _servicio.Agregar(medico);
                else
                    _servicio.Actualizar(medico);

                MessageBox.Show("Medico guardado correctamente.",
                    "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}

