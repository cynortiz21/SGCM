using SGCM.Datos.Modelos;
using SGCM.Negocio.Servicios;
using System;
using System.Runtime.ConstrainedExecution;
using System.Windows;
using System.Windows.Controls;

namespace SGCM.Presentacion.Vistas.Pacientes
{
    public partial class PacienteFormVista : Window
    {
        private readonly PacienteServicio _servicio;
        private readonly ObraSocialServicio _osServicio;
        private Paciente? _pacienteEditando;

        public PacienteFormVista()
        {
            InitializeComponent();
            _servicio = new PacienteServicio();
            _osServicio = new ObraSocialServicio();
            CargarObrasSociales();
        }

        public PacienteFormVista(Paciente paciente) : this()
        {
            _pacienteEditando = paciente;
            TxtTitulo.Text = "Editar Paciente";
            TxtNombre.Text = paciente.Nombre;
            TxtApellido.Text = paciente.Apellido;
            TxtDNI.Text = paciente.DNI;
            DtpFechaNac.SelectedDate = paciente.FechaNacimiento;
            TxtTelefono.Text = paciente.Telefono;
            TxtEmail.Text = paciente.Email;
            TxtDireccion.Text = paciente.Direccion;
            TxtNumAfiliado.Text = paciente.NumAfiliado;

            if (paciente.IdObraSocial.HasValue)
                CmbObraSocial.SelectedValue = paciente.IdObraSocial.Value;
        }

        private void CargarObrasSociales()
        {
            var lista = _osServicio.ObtenerTodas();
            lista.Insert(0, new ObraSocial { IdObraSocial = 0, Nombre = "-- Particular (sin obra social) --" });
            CmbObraSocial.ItemsSource = lista;
            CmbObraSocial.SelectedIndex = 0;

            // Ocultar panel afiliado por defecto
            PanelAfiliado.Visibility = Visibility.Collapsed;
        }

        // Mostrar u ocultar el campo de afiliado segun si tiene OS
        private void CmbObraSocial_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbObraSocial.SelectedValue is int id && id != 0)
                PanelAfiliado.Visibility = Visibility.Visible;
            else
                PanelAfiliado.Visibility = Visibility.Collapsed;
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validaciones en la Vista ANTES de armar el objeto
                if (string.IsNullOrWhiteSpace(TxtNombre.Text))
                    throw new Exception("El nombre es obligatorio.");

                if (string.IsNullOrWhiteSpace(TxtApellido.Text))
                    throw new Exception("El apellido es obligatorio.");

                if (string.IsNullOrWhiteSpace(TxtDNI.Text))
                    throw new Exception("El DNI es obligatorio.");

                if (DtpFechaNac.SelectedDate == null)
                    throw new Exception("La fecha de nacimiento es obligatoria.");

                // Validacion DNI — solo numeros, 7 u 8 digitos
                if (TxtDNI.Text.Trim().Length < 7 || TxtDNI.Text.Trim().Length > 8)
                    throw new Exception("El DNI debe tener 7 u 8 digitos.");

                foreach (char c in TxtDNI.Text.Trim())
                    if (!char.IsDigit(c))
                        throw new Exception("El DNI solo puede contener numeros.");

                // Validacion email
                if (!string.IsNullOrWhiteSpace(TxtEmail.Text) &&
                    !TxtEmail.Text.Contains("@"))
                    throw new Exception("El email ingresado no es valido. Debe contener '@'.");

                // Validacion telefono
                if (!string.IsNullOrWhiteSpace(TxtTelefono.Text))
                {
                    foreach (char c in TxtTelefono.Text.Trim())
                        if (!char.IsDigit(c) && c != '-' && c != ' ')
                            throw new Exception(
                                "El telefono solo puede contener numeros, espacios y guiones.");
                }

                // Validacion numero de afiliado si tiene obra social
                var osId = CmbObraSocial.SelectedValue as int?;
                if (osId != null && osId != 0 &&
                    string.IsNullOrWhiteSpace(TxtNumAfiliado.Text))
                    throw new Exception("El numero de afiliado es obligatorio para pacientes con obra social.");

                // Armar el objeto recien despues de validar todo
                var paciente = _pacienteEditando ?? new Paciente();
                paciente.Nombre = TxtNombre.Text.Trim();
                paciente.Apellido = TxtApellido.Text.Trim();
                paciente.DNI = TxtDNI.Text.Trim();
                paciente.FechaNacimiento = DtpFechaNac.SelectedDate.Value;
                paciente.Telefono = TxtTelefono.Text.Trim();
                paciente.Email = TxtEmail.Text.Trim();
                paciente.Direccion = TxtDireccion.Text.Trim();
                paciente.NumAfiliado = TxtNumAfiliado.Text.Trim();
                paciente.IdObraSocial = (osId == 0) ? (int?)null : osId;

                if (_pacienteEditando == null)
                    _servicio.Agregar(paciente);
                else
                    _servicio.Actualizar(paciente);

                MessageBox.Show("Paciente guardado correctamente.",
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
