using System;
using SGCM.Datos.Modelos;
using SGCM.Datos.Repositorios;

namespace SGCM.Negocio.Servicios
{
    public class FacturacionServicio
    {
        private readonly FacturaRepositorio _facturaRepo;
        private readonly PacienteRepositorio _pacienteRepo;
        private readonly CitaRepositorio _citaRepo;

        public FacturacionServicio()
        {
            _facturaRepo = new FacturaRepositorio();
            _pacienteRepo = new PacienteRepositorio();
            _citaRepo = new CitaRepositorio();
        }

        public Factura GenerarFactura(int idCita)  // regla central
        {
            //  ObtenerPorId en lugar de ObtenerTodas()
          
            //  filtra directamente en SQL con WHERE IdCita = @IdCita
            var cita = _citaRepo.ObtenerPorId(idCita);

            if (cita == null)
                throw new Exception("No se encontro la cita indicada.");

            var facturaExistente = _facturaRepo.ObtenerPorCita(idCita);
            if (facturaExistente != null)
                throw new Exception(
                    "Esta cita ya fue facturada el " +
                    $"{facturaExistente.FechaEmision:dd/MM/yyyy}.");

            var paciente = _pacienteRepo.ObtenerPorId(cita.IdPaciente);

            decimal monto;
            string tipoTarifa;

            if (paciente.EsParticular)
            {
                var medicoRepo = new MedicoRepositorio();
                var medico = medicoRepo.ObtenerPorId(cita.IdMedico);
                monto = medico.TarifaParticular;
                tipoTarifa = "Particular";
            }
            else
            {
                monto = paciente.ObraSocial.TarifaConsulta;
                tipoTarifa = "ObraSocial";
            }

            var factura = new Factura
            {
                IdCita = idCita,
                TipoTarifa = tipoTarifa,
                MontoTotal = monto,
                Pagado = true
            };

            _facturaRepo.Agregar(factura); //guardo la facura

            
            _citaRepo.ActualizarEstado(idCita, "Realizada");

            return _facturaRepo.ObtenerPorCita(idCita); //devuelvo la factura completa ticket
        }
    }
}
