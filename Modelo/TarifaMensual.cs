using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MODELO;

namespace Modelo_Ids
{
    public class TarifaMensual
    {
        public int TarifaMensualId { get; set; }
        public int VehiculoTarifasId { get; set; }
        public TipoVehiculo TipoVehiculo { get; set; }
        public decimal Precio { get; set; }
        public DateTime FechaVigencia { get; set; }
    }
}
