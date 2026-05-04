using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models.Common
{
    public class ConstantesSettings
    {
        public decimal ProyectoAdquisicion { get; set; }
        public decimal ProyectoAdquisicionTerreno { get; set; }
        public decimal ProyectoMejorarHipotecaActual { get; set; }
        public decimal ProyectoObtenerLiquidez { get; set; }
        public int EdadMinima { get; set; }
        public int EdadMaxima { get; set; }
        public decimal PrestamoMaximoCincoAños { get; set; }
        public decimal PrestamoMaximoDiezAños { get; set; }
        public decimal PrestamoMaximoQuinceAños { get; set; }
        public decimal PrestamoMaximoVeinteAños { get; set; }
        public decimal ValorBienMinimo { get; set; }
        public int PlazoEdadAdquisicion { get; set; }
        public int PlazoEdadAdquisicionTerreno { get; set; }
        public int PlazoEdadMejorarHipotecaActual { get; set; }
        public int PlazoEdadObtenerLiquidez { get; set; }
        public decimal ConstanteLiquidez { get; set; }
        public string Liquidez { get; set; }
        public string Tiie { get; set; }
        public float ConstanteCapacidadPago { get; set; }
        public float RelacionPagoIngreso { get; set; }        
        public float FPM { get; set; }
    }
}
