using SGCM.Datos.Modelos;
using SGCM.Negocio.Servicios;
using System;
using System.Windows;
using ModeloHistorial = SGCM.Datos.Modelos.HistorialMedico;

namespace SGCM.Presentacion.Vistas.HistorialMedico
{
    public partial class HistorialFormVista : Window
    {
        private readonly HistorialServicio _servicio;
        private readonly Paciente _paciente;
        private bool _esEdicion = false; // para saber si el titulo dice Nuevo o Editar

        public HistorialFormVista(Paciente paciente)
        {
            InitializeComponent();
            _servicio = new HistorialServicio();
            _paciente = paciente;

            // Cargar citas del paciente via Servicio (no Repositorio)
            var citaServicio = new CitaServicio();
            var citasPaciente = citaServicio.ObtenerPorPaciente(paciente.IdPaciente);

            CmbCita.ItemsSource = citasPaciente;
            CmbCita.DisplayMemberPath = "ResumenCita";
            CmbCita.SelectedValuePath = "IdCita";

            // Seleccionar la cita mas reciente por defecto
            if (citasPaciente.Count > 0)
            {
                CmbCita.SelectedIndex = 0;
                CargarHistorialExistente((int)CmbCita.SelectedValue);
            }
        }

        // Cuando el medico cambia la cita en el combo → pre-cargar ese historial
        private void CmbCita_SelectionChanged(object sender,
            System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (CmbCita.SelectedValue == null) return;
            CargarHistorialExistente((int)CmbCita.SelectedValue);
        }

        private void CargarHistorialExistente(int idCita)
        {
            var historial = _servicio.ObtenerPorCita(idCita);

            if (historial != null)
            {
                // Ya existe — pre-cargar los campos y cambiar titulo
                TxtTitulo.Text = $"Editar historial — {_paciente.NombreCompleto}";
                TxtDiagnostico.Text = historial.Diagnostico;
                TxtTratamiento.Text = historial.Tratamiento;
                TxtObservaciones.Text = historial.Observaciones;
                _esEdicion = true;
            }
            else
            {
                // No existe — formulario limpio
                TxtTitulo.Text = $"Nuevo historial — {_paciente.NombreCompleto}";
                TxtDiagnostico.Text = "";
                TxtTratamiento.Text = "";
                TxtObservaciones.Text = "";
                _esEdicion = false;
            }
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CmbCita.SelectedValue == null)
                    throw new Exception("Debe seleccionar la cita asociada.");

                if (string.IsNullOrWhiteSpace(TxtDiagnostico.Text))
                    throw new Exception("El diagnostico es obligatorio.");

                var historial = new ModeloHistorial
                {
                    IdCita = (int)CmbCita.SelectedValue,
                    Diagnostico = TxtDiagnostico.Text.Trim(),
                    Tratamiento = TxtTratamiento.Text.Trim(),
                    Observaciones = TxtObservaciones.Text.Trim()
                };

                // El servicio ya hace UPSERT — INSERT o UPDATE automaticamente
                _servicio.Agregar(historial);

                string accion = _esEdicion ? "actualizado" : "guardado";
                MessageBox.Show($"Historial {accion} correctamente.",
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
