using System;
using System.Collections.Generic;
using SGCM.Datos.Modelos;
using SGCM.Datos.Repositorios;

namespace SGCM.Negocio.Servicios
{
    public class ObraSocialServicio
    {
        private readonly ObraSocialRepositorio _repositorio;

        public ObraSocialServicio()
        {
            _repositorio = new ObraSocialRepositorio();
        }

        public List<ObraSocial> ObtenerTodas()
        {
            return _repositorio.ObtenerTodas();
        }

        public ObraSocial ObtenerPorId(int id)
        {
            return _repositorio.ObtenerPorId(id);
        }

        public void Agregar(ObraSocial obraSocial)
        {
            if (string.IsNullOrWhiteSpace(obraSocial.Nombre))
                throw new Exception("El nombre de la obra social es obligatorio.");

            if (obraSocial.TarifaConsulta < 0)
                throw new Exception("La tarifa no puede ser negativa.");

            _repositorio.Agregar(obraSocial);
        }

        public void Actualizar(ObraSocial obraSocial)
        {
            if (string.IsNullOrWhiteSpace(obraSocial.Nombre))
                throw new Exception("El nombre de la obra social es obligatorio.");

            if (obraSocial.TarifaConsulta < 0)
                throw new Exception("La tarifa no puede ser negativa.");

            _repositorio.Actualizar(obraSocial);
        }

        public void Eliminar(int id, string rol)
        {
            if (rol != "Administrador")
                throw new Exception(
                    "No tiene permisos para eliminar una obra social. " +
                    "Solo el Administrador puede realizar esta acción.");

            _repositorio.Eliminar(id);
        }
    }
}

