using System;
using System.Collections.Generic;
using SGCM.Datos.Modelos;
using SGCM.Datos.Repositorios;

namespace SGCM.Negocio.Servicios
{
    public class HistorialServicio
    {
        private readonly HistorialRepositorio _repositorio;

        public HistorialServicio()
        {
            _repositorio = new HistorialRepositorio();
        }

        public List<HistorialMedico> ObtenerPorPaciente(int idPaciente)
        {
            if (idPaciente == 0)
                throw new Exception("Debe seleccionar un paciente valido.");

            return _repositorio.ObtenerPorPaciente(idPaciente);
        }
        public HistorialMedico ObtenerPorCita(int idCita)
        {
            if (idCita == 0)
                throw new Exception("Debe seleccionar una cita válida.");

            return _repositorio.ObtenerPorCita(idCita);
        }
        public void Agregar(HistorialMedico historial)
        {
            if (string.IsNullOrWhiteSpace(historial.Diagnostico))
                throw new Exception("El diagnostico es obligatorio.");

            if (historial.IdCita == 0)
                throw new Exception("Debe seleccionar una cita.");

         

            if (_repositorio.ExistePorCita(historial.IdCita))
                _repositorio.Actualizar(historial);
            else
                _repositorio.Agregar(historial);
        }
    }
}