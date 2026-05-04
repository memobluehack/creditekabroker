using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models
{
    public class Instrumento
    {
        public int CuestionarioId { get; set; }
        public string  ProductoNombre { get; set; }
        public string Producto { get; set; }
        public decimal Enganche { get; set; }
        public decimal GastosInvestigacion { get; set; }
        public decimal ComisionApertura { get; set; }
        public decimal CostoAvaluo { get; set; }
        public decimal GastosNotariales { get; set; }
        public decimal PagoInicial { get; set; }
        public decimal ComisionAdmin { get; set; }
        public decimal PagoMensual { get; set; }
        public decimal PrestamoMax { get; set; }
        public string Tasa { get; set; }
        public string Pago { get; set; }
        public string Esquema { get; set; }
        
    }
}
