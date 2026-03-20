using System;

namespace SGCM.Datos.Modelos
{
    public class Paciente
    {
        public int IdPaciente { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string DNI { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }
        public int? IdObraSocial { get; set; }  // el ? = puede ser null = paciente particular
        public string NumAfiliado { get; set; }
        public bool Activo { get; set; }

        // Propiedad de navegacion no se guarda en la BD, el repositorio la construye con un join.
        public ObraSocial ObraSocial { get; set; }

        // Propiedades calculadas
        public string NombreCompleto => $"{Nombre} {Apellido}";
        public bool EsParticular => IdObraSocial == null;
    }
}

