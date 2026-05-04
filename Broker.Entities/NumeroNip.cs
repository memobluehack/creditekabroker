using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models
{
    public class NumeroNip{
        public int IdCliente { get; set; }
        public int IdNumeroNip { get; set; }
        public int Nip { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int Activo { get; set; }
        public int IdBuro { get; set; }
    }
}