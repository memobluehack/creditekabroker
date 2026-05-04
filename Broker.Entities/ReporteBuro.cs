using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models
{
    public class ReporteBuro
    {
        public int idCliente { get; set; }
        public int idBuro { get; set; }
        public Consulta consulta { get; set; }
        public decimal montoDeclarado { get; set; }
        public decimal ahorro { get; set; }
        public decimal brutoMensual { get; set; }
        public decimal brutoCoacreditado { get; set; }
        public int score { get; set; }
        public decimal deuda { get; set; }
        public decimal constCapacidadPago { get; set; }
    }
}
