using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models
{
    public class Buro
    {
        public string NombreScore { get; set; }
        public int Codigo { get; set; }
        public string Valor { get; set; }
        public string Razon1 { get; set; }
        public string Razon2 { get; set; }
        public string Razon3 { get; set; }
        public string Razon4 { get; set; }
        public int Error { get; set; }
        public int Puntos { get; set; }
        public decimal PagoMensual { get; set; }
        public decimal CapacidadPago { get; set; }
        public decimal Deuda { get; set; }
        public int Endeudamiento { get; set; }
        public int Comportamiento { get; set; }
        public int ClienteId { get; set; }
        public int BuroId { get; set; }
        public float Mensualidadsindeuda { get; set; }
        public float Montosindeuda { get; set; }
        public float Mensualidadcondeuda { get; set; }
        public float Montocondeuda { get; set; }
    }
}
