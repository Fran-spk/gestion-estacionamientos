using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Modelo_Ids;



namespace MODELO
{
    public class TarifaFraccion: TarifaBase
    {
        private int tipovehiculoId;
        private TipoVehiculo tipovehiculo;
        private decimal precio;
        private int tarifaEstacionamientoId;

        public override string ToString()
        {
            return TipoVehiculo.NombreVehiculo;
        }
        public int TarifaEstacionamientoId
        {
            get { return tarifaEstacionamientoId; }
            set { tarifaEstacionamientoId = value; }
        }

        public TipoFraccion TipoFraccion { get; set; }
        public int TipoFraccionId { get; set; }
        public TipoVehiculo TipoVehiculo
        {
            get { return tipovehiculo; }
            set { tipovehiculo = value; }
        }
        public int TipoVehiculoId
        {
            get { return tipovehiculoId; }
            set { tipovehiculoId = value; }
        }
        public decimal Precio
        {
            get { return precio; }
            set { precio = value; }
        }
    }
}
