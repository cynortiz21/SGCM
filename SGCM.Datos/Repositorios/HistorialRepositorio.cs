using SGCM.Datos.Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SGCM.Datos.Repositorios
{
    public class HistorialRepositorio
    {
        public List<HistorialMedico> ObtenerPorPaciente(int idPaciente)
        {
            var lista = new List<HistorialMedico>();

            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"SELECT h.IdHistorial, h.IdCita, h.Diagnostico, 
                             h.Tratamiento, h.Observaciones, h.FechaRegistro,
                             p.Nombre AS NombrePaciente, p.Apellido AS ApellidoPaciente,
                             m.Nombre AS NombreMedico,   m.Apellido AS ApellidoMedico,
                             c.FechaHora
                      FROM HistorialMedico h
                      INNER JOIN Citas    c ON h.IdCita     = c.IdCita
                      INNER JOIN Pacientes p ON c.IdPaciente = p.IdPaciente
                      INNER JOIN Medicos   m ON c.IdMedico   = m.IdMedico
                      WHERE c.IdPaciente = @IdPaciente
                      ORDER BY h.FechaRegistro DESC",
                    conexion);

                comando.Parameters.AddWithValue("@IdPaciente", idPaciente);
                var lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    lista.Add(new HistorialMedico
                    {
                        IdHistorial = (int)lector["IdHistorial"],
                        IdCita = (int)lector["IdCita"],
                        Diagnostico = lector["Diagnostico"].ToString(),
                        Tratamiento = lector["Tratamiento"].ToString(),
                        Observaciones = lector["Observaciones"].ToString(),
                        FechaRegistro = (System.DateTime)lector["FechaRegistro"],
                        Cita = new Cita
                        {
                            IdCita = (int)lector["IdCita"],
                            FechaHora = (System.DateTime)lector["FechaHora"],
                            Paciente = new Paciente
                            {
                                Nombre = lector["NombrePaciente"].ToString(),
                                Apellido = lector["ApellidoPaciente"].ToString()
                            },
                            Medico = new Medico
                            {
                                Nombre = lector["NombreMedico"].ToString(),
                                Apellido = lector["ApellidoMedico"].ToString()
                            }
                        }
                    });
                }
            }
            return lista;
        }

        public void Agregar(HistorialMedico historial)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"INSERT INTO HistorialMedico (IdCita, Diagnostico, Tratamiento, Observaciones, FechaRegistro)
                      VALUES (@IdCita, @Diagnostico, @Tratamiento, @Observaciones, GETDATE())",
                    conexion);

                comando.Parameters.AddWithValue("@IdCita", historial.IdCita);
                comando.Parameters.AddWithValue("@Diagnostico", historial.Diagnostico);
                comando.Parameters.AddWithValue("@Tratamiento", historial.Tratamiento ?? "");
                comando.Parameters.AddWithValue("@Observaciones", historial.Observaciones ?? "");
                comando.ExecuteNonQuery();
            }
        }

        public bool ExistePorCita(int idCita)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    "SELECT COUNT(*) FROM HistorialMedico WHERE IdCita = @IdCita",
                    conexion);
                comando.Parameters.AddWithValue("@IdCita", idCita);
                return (int)comando.ExecuteScalar() > 0;
            }
        }
        public HistorialMedico ObtenerPorCita(int idCita)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"SELECT IdHistorial, IdCita, Diagnostico, 
                     Tratamiento, Observaciones, FechaRegistro
              FROM HistorialMedico
              WHERE IdCita = @IdCita",
                    conexion);

                comando.Parameters.AddWithValue("@IdCita", idCita);
                var lector = comando.ExecuteReader();

                if (lector.Read())
                {
                    return new HistorialMedico
                    {
                        IdHistorial = (int)lector["IdHistorial"],
                        IdCita = (int)lector["IdCita"],
                        Diagnostico = lector["Diagnostico"].ToString(),
                        Tratamiento = lector["Tratamiento"].ToString(),
                        Observaciones = lector["Observaciones"].ToString(),
                        FechaRegistro = (DateTime)lector["FechaRegistro"]
                    };
                }
                return null;
            }
        }
        public void Actualizar(HistorialMedico historial)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"UPDATE HistorialMedico
              SET Diagnostico   = @Diagnostico,
                  Tratamiento   = @Tratamiento,
                  Observaciones = @Observaciones
              WHERE IdCita = @IdCita",
                    conexion);

                comando.Parameters.AddWithValue("@Diagnostico", historial.Diagnostico);
                comando.Parameters.AddWithValue("@Tratamiento", historial.Tratamiento ?? "");
                comando.Parameters.AddWithValue("@Observaciones", historial.Observaciones ?? "");
                comando.Parameters.AddWithValue("@IdCita", historial.IdCita);
                comando.ExecuteNonQuery();
            }
        }
    }
}

