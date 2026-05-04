using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models.DTOs
{
    public class BuroDto
    {
        public int Puntos { get; set; }
        public decimal PagoMensual { get; set; }
        public decimal CapacidadPago { get; set; }
        public decimal Deuda { get; set; }
        public int Endeudamiento { get; set; }
        public int Comportamiento { get; set; }
        public float Mensualidadsindeuda { get; set; }
        public float Montosindeuda { get; set; }
        public float Mensualidadcondeuda { get; set; }
        public float Montocondeuda { get; set; }
    }
}
