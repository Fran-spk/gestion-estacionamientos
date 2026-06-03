using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MODELO.contexto;
using MODELO;

namespace Modelo_Ids
{
    public class VehiculoTarifas
    {
            public int VehiculoTarifasId { get; set; }
            public int EstacionamientoId { get; set; }
            public Estacionamiento Estacionamiento { get; set; }
            public int TipoVehiculoId { get; set; }
        


            public ICollection<TarifaFraccion> Tarifas { get; set; }
                = new List<TarifaFraccion>();
         
            public ICollection<TopeDiario> TopesDiarios { get; set; } = new List<TopeDiario>();

           public ICollection<TarifaMensual> TarifasMensuales { get; set; }
            = new List<TarifaMensual>();
        public IEnumerable<TarifaFraccion> GetTarifasVigentes()
            {
                return Tarifas
                    .Where(t => t.FechaHoraActualizacion <= DateTime.Now)
                    .GroupBy(t => t.TipoFraccionId)
                    .Select(g => g.OrderByDescending(t => t.FechaHoraActualizacion).First());
            }
          

        public TopeDiario GetTopeVigente() { return TopesDiarios.Where(t => t.FechaHoraActualizacion <= DateTime.Now)
                .OrderByDescending(t => t.FechaHoraActualizacion).FirstOrDefault(); }
        
        public TarifaMensual GetTarifaMensualVigente()
        {
            return TarifasMensuales
                .Where(t => t.FechaVigencia <= DateTime.Now)
                .OrderByDescending(t => t.FechaVigencia)
                .FirstOrDefault();
        }

    }
}
