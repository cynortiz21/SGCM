using SGCM.Datos.Modelos;
using SGCM.Negocio.Servicios;
using System;
using System.Windows;
using System.Windows.Media;

namespace SGCM.Presentacion.Vistas.ObrasSociales
{
    public partial class ObraSocialFormVista : Window
    {
        private readonly ObraSocialServicio _servicio;
        private ObraSocial? _osEditando;

        public ObraSocialFormVista()
        {
            InitializeComponent();
            _servicio = new ObraSocialServicio();
        }

        public ObraSocialFormVista(ObraSocial os) : this()
        {
            _osEditando = os;
            TxtTitulo.Text = "Editar Obra Social";
            TxtNombre.Text = os.Nombre;
            TxtTelefono.Text = os.Telefono;
            TxtTarifa.Text = os.TarifaConsulta.ToString();
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtNombre.Text))
                    throw new Exception("El nombre de la obra social es obligatorio.");

                if (string.IsNullOrWhiteSpace(TxtTarifa.Text))
                    throw new Exception("La tarifa de consulta es obligatoria.");

                if (!decimal.TryParse(TxtTarifa.Text.Trim(), out decimal tarifa))
                    throw new Exception("La tarifa debe ser un numero valido. Ejemplo: 3500 o 3500.50");

                if (tarifa < 0)
                    throw new Exception("La tarifa no puede ser negativa.");

                if (!string.IsNullOrWhiteSpace(TxtTelefono.Text) &&
                    !System.Text.RegularExpressions.Regex.IsMatch(
                        TxtTelefono.Text.Trim(), @"^[\d\s\-\+]+$"))
                    throw new Exception("El telefono solo puede contener numeros, espacios o guiones.");

                var os = _osEditando ?? new ObraSocial();
                os.Nombre = TxtNombre.Text.Trim();
                os.Telefono = TxtTelefono.Text.Trim();
                os.TarifaConsulta = tarifa;

                if (_osEditando == null)
                    _servicio.Agregar(os);
                else
                    _servicio.Actualizar(os);

                MessageBox.Show("Obra social guardada correctamente.",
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

