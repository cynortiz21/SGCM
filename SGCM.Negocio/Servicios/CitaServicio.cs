using SGCM.Datos.Modelos;
using SGCM.Datos.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SGCM.Negocio.Servicios
{
    public class CitaServicio
    {
        private readonly CitaRepositorio _repositorio;

        public CitaServicio()
        {
            _repositorio = new CitaRepositorio(); //encapsulamiento
        }

        public List<Cita> ObtenerTodas()
        {
            return _repositorio.ObtenerTodas();
        }

        public List<Cita> ObtenerPorPaciente(int idPaciente)
        {
            return _repositorio.ObtenerTodas()
                .Where(c => c.IdPaciente == idPaciente &&
                            c.Estado != "Cancelada")
                .OrderByDescending(c => c.FechaHora)
                .ToList();
        }

        public int Agregar(Cita cita)
        {
            // Validacion 1: campos obligatorios
            if (cita.IdPaciente == 0)
                throw new Exception("Debe seleccionar un paciente.");

            if (cita.IdMedico == 0)
                throw new Exception("Debe seleccionar un medico.");

            if (cita.FechaHora == DateTime.MinValue)
                throw new Exception("Debe seleccionar una fecha y hora.");

            // Validacion 2: la fecha no puede ser en el pasado
            if (cita.FechaHora < DateTime.Today)
                throw new Exception("No se puede registrar una cita en una fecha pasada.");

            // Validacion 3: el medico no puede tener dos citas en el mismo horario
            if (_repositorio.ExisteCitaEnHorario(cita.IdMedico, cita.FechaHora))
                throw new Exception(
                    $"El medico ya tiene una cita asignada para el " +
                    $"{cita.FechaHora:dd/MM/yyyy} a las {cita.FechaHora:HH:mm}. " +
                    $"Por favor seleccione otro horario.");

            cita.Estado = "Pendiente";

            // Validacion 4: el mismo paciente no puede tener dos citas
            // con el mismo medico el mismo dia. expresion lamba:c representa cada cita de la lista, y la flecha => significa "para cada c, verificá que...
            var citasDelDia = _repositorio.ObtenerTodas()
                .Where(c => c.IdPaciente == cita.IdPaciente &&
                            c.IdMedico == cita.IdMedico &&
                            c.FechaHora.Date == cita.FechaHora.Date &&
                            c.Estado != "Cancelada")
                .ToList();

            if (citasDelDia.Any())
                throw new Exception(
                    "Este paciente ya tiene una cita con este medico " +
                    $"el {cita.FechaHora:dd/MM/yyyy}. " +
                    "No se pueden registrar dos citas el mismo dia.");

            int idCita = _repositorio.Agregar(cita);

            // Simulacion de recordatorio 
            SimularRecordatorio(cita);

            return idCita;
        }

        private void SimularRecordatorio(Cita cita)
        {
            // Simulacion simple — en version real enviaria email o WhatsApp
            // solo usa Debug para registrar, sin tocar la BD
            System.Diagnostics.Debug.WriteLine(
                $"[RECORDATORIO] Cita registrada - " +
                $"Paciente ID: {cita.IdPaciente} | " +
                $"Medico ID: {cita.IdMedico} | " +
                $"Fecha: {cita.FechaHora:dd/MM/yyyy HH:mm}");
        }

        public void ActualizarEstado(int idCita, string nuevoEstado)
        {
            var estadosValidos = new List<string>
                { "Pendiente", "Cancelada", "Realizada" };

            if (!estadosValidos.Contains(nuevoEstado))
                throw new Exception("Estado de cita no valido.");

            _repositorio.ActualizarEstado(idCita, nuevoEstado);
        }
        public List<Cita> ObtenerFiltradas(int? idMedico, DateTime? fechaDesde,
                                    DateTime? fechaHasta, string estado)
        {
            return _repositorio.ObtenerFiltradas(idMedico, fechaDesde, fechaHasta, estado);
        }
    }
}
