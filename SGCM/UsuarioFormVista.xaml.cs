using System;
using System.Windows;
using System.Windows.Controls;
using SGCM.Negocio.Servicios;
using SGCM.Datos.Modelos;

namespace SGCM.Presentacion
{
    public partial class UsuarioFormVista : Window
    {
        private readonly UsuarioServicio _servicio;
        private readonly MedicoServicio _medicoServicio;

        public UsuarioFormVista()
        {
            InitializeComponent();
            _servicio = new UsuarioServicio();
            _medicoServicio = new MedicoServicio();

            CmbRol.ItemsSource = new[]
                { "Administrador", "Recepcionista", "Medico" };
            CmbRol.SelectedIndex = 1; // Recepcionista por defecto

            CmbMedico.ItemsSource = _medicoServicio.ObtenerTodos();
        }

        private void CmbRol_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Mostrar combo de médico solo si el rol es Medico
            PanelMedico.Visibility =
                CmbRol.SelectedItem?.ToString() == "Medico"
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtUsuario.Text))
                    throw new Exception("El nombre de usuario es obligatorio.");

                if (string.IsNullOrWhiteSpace(TxtPassword.Password))
                    throw new Exception("El password es obligatorio.");

                if (TxtPassword.Password.Length < 4)
                    throw new Exception("El password debe tener al menos 4 caracteres.");

                if (CmbRol.SelectedItem == null)
                    throw new Exception("Debe seleccionar un rol.");

                string? rol = CmbRol.SelectedItem.ToString();
                int? idMedico = null;

                if (rol == "Medico")
                {
                    if (CmbMedico.SelectedValue == null)
                        throw new Exception("Debe seleccionar el medico asociado.");

                    idMedico = (int)CmbMedico.SelectedValue;
                }

                var usuario = new Usuario
                {
                    NombreUsuario = TxtUsuario.Text.Trim(),
                    Password = TxtPassword.Password,
                    Rol = rol,
                    IdMedico = idMedico
                };

                _servicio.Agregar(usuario);

                MessageBox.Show("Usuario creado correctamente.",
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
