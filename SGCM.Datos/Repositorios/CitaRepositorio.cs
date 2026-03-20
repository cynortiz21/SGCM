using SGCM.Datos.Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SGCM.Datos.Repositorios
{
    public class CitaRepositorio
    {
        public List<Cita> ObtenerTodas()
        {
            var lista = new List<Cita>();

            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"SELECT c.IdCita, c.IdPaciente, c.IdMedico, c.FechaHora, 
                     c.Motivo, c.Estado,
                     p.Nombre  AS NombrePaciente, 
                     p.Apellido AS ApellidoPaciente,
                     m.Nombre  AS NombreMedico,   
                     m.Apellido AS ApellidoMedico,
                     e.Nombre  AS NombreEspecialidad,
                     p.IdObraSocial,
                     os.Nombre AS NombreObraSocial
              FROM Citas c
              INNER JOIN Pacientes    p ON c.IdPaciente    = p.IdPaciente
              INNER JOIN Medicos      m ON c.IdMedico      = m.IdMedico
              INNER JOIN Especialidades e ON m.IdEspecialidad = e.IdEspecialidad
              LEFT JOIN ObrasSociales os ON p.IdObraSocial = os.IdObraSocial
              ORDER BY c.FechaHora DESC",
                    conexion);

                var lector = comando.ExecuteReader(); //ejecuta la consulta
                while (lector.Read()) //El while(lector.Read()) avanza fila por fila. Cada llamada a Read() mueve el cursor a la siguiente fila y devuelve true si había datos
                {
                    lista.Add(new Cita
                    {
                        IdCita = (int)lector["IdCita"],
                        IdPaciente = (int)lector["IdPaciente"],
                        IdMedico = (int)lector["IdMedico"],
                        FechaHora = (System.DateTime)lector["FechaHora"],
                        Motivo = lector["Motivo"].ToString(),
                        Estado = lector["Estado"].ToString(),
                        Paciente = new Paciente
                        {
                            IdPaciente = (int)lector["IdPaciente"],
                            Nombre = lector["NombrePaciente"].ToString(),
                            Apellido = lector["ApellidoPaciente"].ToString(),
                            // carga la obra social
                            IdObraSocial = lector["IdObraSocial"] == DBNull.Value
                            ? (int?)null
                            : (int)lector["IdObraSocial"],
                            ObraSocial = lector["NombreObraSocial"] == DBNull.Value
                            ? null
                            : new ObraSocial
                        {
                             Nombre = lector["NombreObraSocial"].ToString()
                        }
                        },
                        Medico = new Medico
                        {
                            IdMedico = (int)lector["IdMedico"],
                            Nombre = lector["NombreMedico"].ToString(),
                            Apellido = lector["ApellidoMedico"].ToString(),
                            // Propiedad de navegacion — ya trae la especialidad
                            Especialidad = new Especialidad
                            {
                                Nombre = lector["NombreEspecialidad"].ToString()
                            }
                        }
                    });
                }
            }
            return lista;
        }


        public int Agregar(Cita cita)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                // El SELECT SCOPE_IDENTITY() devuelve el ID generado
                var comando = new SqlCommand(
                    @"INSERT INTO Citas (IdPaciente, IdMedico, FechaHora, Motivo, Estado)
                      VALUES (@IdPaciente, @IdMedico, @FechaHora, @Motivo, @Estado);
                      SELECT SCOPE_IDENTITY();",
                    conexion);

                comando.Parameters.AddWithValue("@IdPaciente", cita.IdPaciente);
                comando.Parameters.AddWithValue("@IdMedico", cita.IdMedico);
                comando.Parameters.AddWithValue("@FechaHora", cita.FechaHora);
                comando.Parameters.AddWithValue("@Motivo", cita.Motivo ?? "");
                comando.Parameters.AddWithValue("@Estado", cita.Estado ?? "Pendiente");

                // Devuelve el ID de la cita creada -lo necesita Facturacion
                return System.Convert.ToInt32(comando.ExecuteScalar());
            }
        }

        public void ActualizarEstado(int idCita, string nuevoEstado)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    "UPDATE Citas SET Estado=@Estado WHERE IdCita=@Id",
                    conexion);

                comando.Parameters.AddWithValue("@Estado", nuevoEstado);
                comando.Parameters.AddWithValue("@Id", idCita);
                comando.ExecuteNonQuery();
            }
        }
        public bool ExisteCitaEnHorario(int idMedico, DateTime fechaHora)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"SELECT COUNT(*) FROM Citas 
              WHERE IdMedico  = @IdMedico 
              AND   FechaHora = @FechaHora
              AND   Estado   != 'Cancelada'",
                    conexion);

                comando.Parameters.AddWithValue("@IdMedico", idMedico);
                comando.Parameters.AddWithValue("@FechaHora", fechaHora);

                return (int)comando.ExecuteScalar() > 0;
            }
        }
        public List<Cita> ObtenerFiltradas(int? idMedico, DateTime? fechaDesde,
                                    DateTime? fechaHasta, string estado)
        {
            var lista = new List<Cita>();

            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();

                // construi el WHERE dinamicamente segun los filtros
                var sql = @"SELECT c.IdCita, c.IdPaciente, c.IdMedico, c.FechaHora,
                           c.Motivo, c.Estado,
                           p.Nombre  AS NombrePaciente,
                           p.Apellido AS ApellidoPaciente,
                           m.Nombre  AS NombreMedico,
                           m.Apellido AS ApellidoMedico,
                           e.Nombre  AS NombreEspecialidad,
                           p.IdObraSocial,
                           os.Nombre AS NombreObraSocial
                    FROM Citas c
                    INNER JOIN Pacientes     p ON c.IdPaciente     = p.IdPaciente
                    INNER JOIN Medicos       m ON c.IdMedico       = m.IdMedico
                    INNER JOIN Especialidades e ON m.IdEspecialidad = e.IdEspecialidad
                    LEFT JOIN ObrasSociales os ON p.IdObraSocial = os.IdObraSocial
                    WHERE 1=1";

                // 1=1  permite agregar AND dinamicamente sin saber
                // cuantos filtros van a estar activos
                if (idMedico.HasValue)
                    sql += " AND c.IdMedico = @IdMedico";

                if (fechaDesde.HasValue)
                    sql += " AND c.FechaHora >= @FechaDesde";

                if (fechaHasta.HasValue)
                    sql += " AND c.FechaHora <= @FechaHasta";

                if (!string.IsNullOrEmpty(estado) && estado != "Todos")
                    sql += " AND c.Estado = @Estado";

                sql += " ORDER BY c.FechaHora ASC";

                var comando = new SqlCommand(sql, conexion);

                if (idMedico.HasValue)
                    comando.Parameters.AddWithValue("@IdMedico", idMedico.Value);
                if (fechaDesde.HasValue)
                    comando.Parameters.AddWithValue("@FechaDesde", fechaDesde.Value);
                if (fechaHasta.HasValue)
                    comando.Parameters.AddWithValue("@FechaHasta", fechaHasta.Value.AddHours(23).AddMinutes(59));
                if (!string.IsNullOrEmpty(estado) && estado != "Todos")
                    comando.Parameters.AddWithValue("@Estado", estado);

                var lector = comando.ExecuteReader();
                while (lector.Read())
                {
                    lista.Add(new Cita
                    {
                        IdCita = (int)lector["IdCita"],
                        IdPaciente = (int)lector["IdPaciente"],
                        IdMedico = (int)lector["IdMedico"],
                        FechaHora = (System.DateTime)lector["FechaHora"],
                        Motivo = lector["Motivo"].ToString(),
                        Estado = lector["Estado"].ToString(),
                        Paciente = new Paciente
                        {
                            IdPaciente = (int)lector["IdPaciente"],
                            Nombre = lector["NombrePaciente"].ToString(),
                            Apellido = lector["ApellidoPaciente"].ToString()
                        },
                        Medico = new Medico
                        {
                            IdMedico = (int)lector["IdMedico"],
                            Nombre = lector["NombreMedico"].ToString(),
                            Apellido = lector["ApellidoMedico"].ToString(),
                            Especialidad = new Especialidad
                            {
                                Nombre = lector["NombreEspecialidad"].ToString()
                            }
                        }
                    });
                }
            }
            return lista;
        }

        public Cita ObtenerPorId(int idCita)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"SELECT c.IdCita, c.IdPaciente, c.IdMedico, c.FechaHora,
                     c.Motivo, c.Estado,
                     p.Nombre  AS NombrePaciente,
                     p.Apellido AS ApellidoPaciente,
                     p.IdObraSocial,
                     os.Nombre AS NombreObraSocial,
                     m.Nombre  AS NombreMedico,
                     m.Apellido AS ApellidoMedico,
                     m.TarifaParticular,
                     e.Nombre  AS NombreEspecialidad
              FROM Citas c
              INNER JOIN Pacientes     p ON c.IdPaciente     = p.IdPaciente
              INNER JOIN Medicos       m ON c.IdMedico       = m.IdMedico
              INNER JOIN Especialidades e ON m.IdEspecialidad = e.IdEspecialidad
              LEFT  JOIN ObrasSociales os ON p.IdObraSocial  = os.IdObraSocial
              WHERE c.IdCita = @IdCita",
                    conexion);

                comando.Parameters.AddWithValue("@IdCita", idCita);
                var lector = comando.ExecuteReader();

                if (lector.Read())
                {
                    return new Cita
                    {
                        IdCita = (int)lector["IdCita"],
                        IdPaciente = (int)lector["IdPaciente"],
                        IdMedico = (int)lector["IdMedico"],
                        FechaHora = (DateTime)lector["FechaHora"],
                        Motivo = lector["Motivo"].ToString(),
                        Estado = lector["Estado"].ToString(),
                        Paciente = new Paciente
                        {
                            IdPaciente = (int)lector["IdPaciente"],
                            Nombre = lector["NombrePaciente"].ToString(),
                            Apellido = lector["ApellidoPaciente"].ToString(),
                            IdObraSocial = lector["IdObraSocial"] == DBNull.Value
                                           ? (int?)null
                                           : (int)lector["IdObraSocial"],
                            ObraSocial = lector["NombreObraSocial"] == DBNull.Value
                                           ? null
                                           : new ObraSocial
                                           {
                                               Nombre = lector["NombreObraSocial"].ToString()
                                           }
                        },
                        Medico = new Medico
                        {
                            IdMedico = (int)lector["IdMedico"],
                            Nombre = lector["NombreMedico"].ToString(),
                            Apellido = lector["ApellidoMedico"].ToString(),
                            TarifaParticular = (decimal)lector["TarifaParticular"],
                            Especialidad = new Especialidad
                            {
                                Nombre = lector["NombreEspecialidad"].ToString()
                            }
                        }
                    };
                }
                return null;
            }
        }
    }
}
