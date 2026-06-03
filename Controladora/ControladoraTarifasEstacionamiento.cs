using Microsoft.EntityFrameworkCore;
using MODELO;
using MODELO.contexto;
using Modelo_Ids;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Controladora
{
    public class ControladoraTarifas
    {
        private static ControladoraTarifas instancia;
        public static ControladoraTarifas Instancia
        {
            get
            {
                if (instancia == null)
                    instancia = new ControladoraTarifas();
                return instancia;
            }
        }

        private ControladoraTarifas() { }

        // ─────────────────────────────────────────
        // VIGENTES POR TIPO DE VEHICULO
        // ─────────────────────────────────────────

        public ReadOnlyCollection<TarifaFraccion> GetTarifasFraccionVigentesByVehiculo(int tipoVehiculoId)
        {
            return Estacionamiento.Contexto.TarifasIndividuales
                .Include(t => t.TipoFraccion)
                .Include(t => t.TipoVehiculo)
                .Where(t => t.TipoVehiculoId == tipoVehiculoId
                         && t.FechaHoraActualizacion <= DateTime.Now)
                .AsEnumerable()
                .GroupBy(t => t.TipoFraccionId)
                .Select(g => g.OrderByDescending(t => t.FechaHoraActualizacion).First())
                .ToList()
                .AsReadOnly();
        }

        public TopeDiario GetTopeVigenteByVehiculo(int tipoVehiculoId)
        {
            return Estacionamiento.Contexto.TopesDiarios
                .Include(t => t.TipoVehiculo)
                .Where(t => t.TipoVehiculoId == tipoVehiculoId
                         && t.FechaHoraActualizacion <= DateTime.Now)
                .OrderByDescending(t => t.FechaHoraActualizacion)
                .FirstOrDefault();
        }

        public TarifaMensual GgtTarifaMensualVigenteByVehiculo(int tipoVehiculoId)
        {
            return Estacionamiento.Contexto.TarifasMensuales
                .Include(t => t.TipoVehiculo)
                .Where(t => t.TipoVehiculoId == tipoVehiculoId
                         && t.FechaHoraActualizacion <= DateTime.Now)
                .OrderByDescending(t => t.FechaHoraActualizacion)
                .FirstOrDefault();
        }

        // ─────────────────────────────────────────
        // HISTORICOS POR ENTIDAD
        // ─────────────────────────────────────────

        public ReadOnlyCollection<TarifaFraccion> GgtHistoricoTarifasFracciones(int tipoVehiculoId)
        {
            return Estacionamiento.Contexto.TarifasIndividuales
                .Include(t => t.TipoFraccion)
                .Include(t => t.TipoVehiculo)
                .Where(t => t.TipoVehiculoId == tipoVehiculoId)
                .OrderByDescending(t => t.FechaHoraActualizacion)
                .ToList()
                .AsReadOnly();
        }

        public ReadOnlyCollection<TopeDiario> getHistoricoTopes(int tipoVehiculoId)
        {
            return Estacionamiento.Contexto.TopesDiarios
                .Include(t => t.TipoVehiculo)
                .Where(t => t.TipoVehiculoId == tipoVehiculoId)
                .OrderByDescending(t => t.FechaHoraActualizacion)
                .ToList()
                .AsReadOnly();
        }

        public ReadOnlyCollection<TarifaMensual> getHistoricoTarifasMensuales(int tipoVehiculoId)
        {
            return Estacionamiento.Contexto.TarifasMensuales
                .Include(t => t.TipoVehiculo)
                .Where(t => t.TipoVehiculoId == tipoVehiculoId)
                .OrderByDescending(t => t.FechaHoraActualizacion)
                .ToList()
                .AsReadOnly();
        }

        // ─────────────────────────────────────────
        // ACTUALIZACIONES
        // ─────────────────────────────────────────

        public string ActualizarTarifaFraccionByVehiculo(int tipoVehiculoId, int tipoFraccionId, decimal precio)
        {
            var nueva = new TarifaFraccion
            {
                TipoVehiculoId = tipoVehiculoId,
                TipoFraccionId = tipoFraccionId,
                Precio = precio,
                FechaHoraActualizacion = DateTime.Now
            };

            Estacionamiento.Contexto.TarifasIndividuales.Add(nueva);
            Estacionamiento.Contexto.SaveChanges();
            return "Tarifa individual actualizada exitosamente";
        }

        public string ActualizarTopeByVehiculo(int tipoVehiculoId, decimal precio, int minutosParaAplicar)
        {
            var nuevo = new TopeDiario
            {
                TipoVehiculoId = tipoVehiculoId,
                Precio = precio,
                MinutosParaAplicar = minutosParaAplicar,
                FechaHoraActualizacion = DateTime.Now
            };

            Estacionamiento.Contexto.TopesDiarios.Add(nuevo);
            Estacionamiento.Contexto.SaveChanges();
            return "Tope diario actualizado exitosamente";
        }

        public string ActualizarTarifaMensualByVehiculo(int tipoVehiculoId, decimal precio)
        {
            var nueva = new TarifaMensual
            {
                TipoVehiculoId = tipoVehiculoId,
                Precio = precio,
                FechaHoraActualizacion = DateTime.Now
            };

            Estacionamiento.Contexto.TarifasMensuales.Add(nueva);
            Estacionamiento.Contexto.SaveChanges();
            return "Tarifa mensual actualizada exitosamente";
        }

        //Para pagar ticket
        // ControladoraTarifas
        public IEnumerable<TarifaFraccion> GetTarifasParaTicket(DateTime fechaEntrada, int tipoVehiculoId)
        {
            return Estacionamiento.Contexto.TarifasFraccion
                .Where(t => t.TipoVehiculoId == tipoVehiculoId
                         && t.FechaHoraActualizacion <= fechaEntrada)
                .AsEnumerable()
                .GroupBy(t => t.TipoFraccionId)
                .Select(g => g.OrderByDescending(t => t.FechaHoraActualizacion).First());
        }

        public TopeDiario GetTopeParaTicket(DateTime fechaEntrada, int tipoVehiculoId)
        {
            return Estacionamiento.Contexto.TopesDiarios
                .Where(t => t.TipoVehiculoId == tipoVehiculoId
                         && t.FechaHoraActualizacion <= fechaEntrada)
                .OrderByDescending(t => t.FechaHoraActualizacion)
                .FirstOrDefault();
        }
    }
}