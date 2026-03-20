using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SGCM.Negocio.Servicios;
using SGCM.Datos.Modelos;

namespace SGCM.Presentacion.Vistas.Citas
{
    public partial class CitaFormVista : Window
    {
        private readonly CitaServicio _servicio;
        private readonly PacienteServicio _pacienteServicio;
        private readonly MedicoServicio _medicoServicio;
        private List<Paciente> _todosPacientes = new List<Paciente>();
        public CitaFormVista()
        {
            InitializeComponent();
            _servicio = new CitaServicio();
            _pacienteServicio = new PacienteServicio();
            _medicoServicio = new MedicoServicio();
            CargarCombos();
        }

        private void CargarCombos()
        {
            _todosPacientes = _pacienteServicio.ObtenerTodos();
            CmbPaciente.ItemsSource = _todosPacientes;
            CmbMedico.ItemsSource = _medicoServicio.ObtenerTodos();
            CargarTurnos();
        }

        private void TxtBuscarPaciente_TextChanged(object sender, TextChangedEventArgs e)
        {
            var texto = TxtBuscarPaciente.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(texto))
            {
                CmbPaciente.ItemsSource = _todosPacientes;
                return;
            }

            var filtrados = _todosPacientes
                .Where(p => p.Apellido.ToLower().Contains(texto) ||
                            p.DNI.Contains(texto))
                .ToList();

            CmbPaciente.ItemsSource = filtrados;

            if (filtrados.Count == 1)
                CmbPaciente.SelectedIndex = 0;
        }

        private void CargarTurnos()
        {
            var turnos = new List<string>();

            for (int hora = 9; hora < 12; hora++)
            {
                turnos.Add($"{hora:D2}:00");
                turnos.Add($"{hora:D2}:30");
            }
            turnos.Add("12:00");

            for (int hora = 17; hora < 21; hora++)
            {
                turnos.Add($"{hora:D2}:00");
                turnos.Add($"{hora:D2}:30");
            }
            turnos.Add("21:00");

            CmbHorario.ItemsSource = turnos;
            CmbHorario.SelectedIndex = 0;
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CmbPaciente.SelectedValue == null)
                    throw new Exception("Debe seleccionar un paciente.");

                if (CmbMedico.SelectedValue == null)
                    throw new Exception("Debe seleccionar un medico.");

                if (DtpFecha.SelectedDate == null)
                    throw new Exception("Debe seleccionar una fecha.");

                var fechaSeleccionada = DtpFecha.SelectedDate.Value;
                if (fechaSeleccionada.DayOfWeek == System.DayOfWeek.Saturday ||
                    fechaSeleccionada.DayOfWeek == System.DayOfWeek.Sunday)
                    throw new Exception("No se pueden agendar citas los fines de semana.");

                if (CmbHorario.SelectedItem == null)
                    throw new Exception("Debe seleccionar un horario.");

                var hora = TimeSpan.Parse(CmbHorario.SelectedItem?.ToString() ?? "09:00");
                var fechaHora = fechaSeleccionada.Add(hora);

                var cita = new Cita
                {
                    IdPaciente = (int)CmbPaciente.SelectedValue,
                    IdMedico = (int)CmbMedico.SelectedValue,
                    FechaHora = fechaHora,
                };

                _servicio.Agregar(cita);

                var paciente = CmbPaciente.SelectedItem as Paciente;
                var medico = CmbMedico.SelectedItem as Medico;

                MessageBox.Show(
                    $"✅ Cita registrada correctamente.\n\n" +
                    $"📅 Fecha: {fechaHora:dd/MM/yyyy} a las {fechaHora:HH:mm}\n" +
                    $"👤 Paciente: {paciente?.NombreCompleto}\n" +
                    $"🩺 Medico: Dr. {medico?.NombreCompleto}",
                    "Cita Registrada",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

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