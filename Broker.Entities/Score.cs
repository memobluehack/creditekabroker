using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models
{
    public class Score
    {
        public string NombreScore { get; set; }
        public int Codigo { get; set; }
        public string Valor { get; set; }
        public string Razon1 { get; set; }
        public string Razon2 { get; set; }
        public string Razon3 { get; set; }
        public string Razon4 { get; set; }
        public int Error { get; set; }
        //public decimal constCapacidadPago { get; set; }        
    }
}
