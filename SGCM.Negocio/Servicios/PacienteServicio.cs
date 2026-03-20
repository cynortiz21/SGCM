using System;
using System.Collections.Generic;
using SGCM.Datos.Modelos;
using SGCM.Datos.Repositorios;

namespace SGCM.Negocio.Servicios
{
    public class PacienteServicio
    {
        private readonly PacienteRepositorio _repositorio;

        public PacienteServicio()
        {
            _repositorio = new PacienteRepositorio();
        }

        public List<Paciente> ObtenerTodos()
        {
            return _repositorio.ObtenerTodos();
        }

        public Paciente ObtenerPorId(int id)
        {
            return _repositorio.ObtenerPorId(id);
        }

        public void Agregar(Paciente paciente)
        {
            // Regla de negocio 1: campos obligatorios
            if (string.IsNullOrWhiteSpace(paciente.Nombre))
                throw new Exception("El nombre del paciente es obligatorio.");

            if (string.IsNullOrWhiteSpace(paciente.Apellido))
                throw new Exception("El apellido del paciente es obligatorio.");

            if (string.IsNullOrWhiteSpace(paciente.DNI))
                throw new Exception("El DNI del paciente es obligatorio.");

            // Regla de negocio 2: no puede haber dos pacientes con el mismo DNI
            var todos = _repositorio.ObtenerTodos();
            foreach (var p in todos)
            {
                if (p.DNI == paciente.DNI)
                    throw new Exception("Ya existe un paciente registrado con ese DNI.");
            }

            _repositorio.Agregar(paciente);
        }

        public void Actualizar(Paciente paciente)
        {
            if (string.IsNullOrWhiteSpace(paciente.Nombre))
                throw new Exception("El nombre del paciente es obligatorio.");

            if (string.IsNullOrWhiteSpace(paciente.Apellido))
                throw new Exception("El apellido del paciente es obligatorio.");

            _repositorio.Actualizar(paciente);
        }

        public void Eliminar(int id, string rol)
        {
            if (rol != "Administrador")
                throw new Exception(
                    "No tiene permisos para eliminar un paciente. " +
                    "Solo el Administrador puede realizar esta acción.");

            _repositorio.Eliminar(id);
        }
    }
}

