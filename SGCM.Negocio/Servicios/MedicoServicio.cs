using SGCM.Datos;
using SGCM.Datos.Modelos;
using SGCM.Datos.Repositorios;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SGCM.Negocio.Servicios
{
    public class MedicoServicio
    {
        private readonly MedicoRepositorio _repositorio;

        public MedicoServicio()
        {
            _repositorio = new MedicoRepositorio();
        }

        public List<Medico> ObtenerTodos()
        {
            return _repositorio.ObtenerTodos();
        }

        public Medico ObtenerPorId(int id)
        {
            return _repositorio.ObtenerPorId(id);
        }

        public void Agregar(Medico medico)
        {
            if (string.IsNullOrWhiteSpace(medico.Nombre))
                throw new Exception("El nombre del medico es obligatorio.");

            if (string.IsNullOrWhiteSpace(medico.Matricula))
                throw new Exception("La matricula del medico es obligatoria.");

            // Regla de negocio: matricula unica
            var todos = _repositorio.ObtenerTodos();
            foreach (var m in todos)
            {
                if (m.Matricula == medico.Matricula)
                    throw new Exception("Ya existe un medico registrado con esa matricula.");
            }

            _repositorio.Agregar(medico);
        }

        public void Actualizar(Medico medico)
        {
            if (string.IsNullOrWhiteSpace(medico.Nombre))
                throw new Exception("El nombre del medico es obligatorio.");

            _repositorio.Actualizar(medico);
        }

        public void Eliminar(int id)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    "UPDATE Medicos SET Activo=0 WHERE IdMedico=@Id",
                    conexion);
                comando.Parameters.AddWithValue("@Id", id);
                comando.ExecuteNonQuery();
            }
        }
    }
}
