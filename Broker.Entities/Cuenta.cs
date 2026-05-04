using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models
{
    public class Cuenta
    {
        public decimal MontoPagar { get; set; }
        public decimal SaldoVencido { get; set; }
        public string PagoActual { get; set; }
        public string HistoricoPagos { get; set; }
        public decimal SaldoVencidoPeorAtraso { get; set; }
        public string BanderaPagoActual { get; set; }
    }
}
