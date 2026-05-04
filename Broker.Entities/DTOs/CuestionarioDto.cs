using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models.DTOs
{
    public class CuestionarioDto
    {
        public int Edad { get; set; }
        public decimal BrutoMensual { get; set; }
        public string Proyecto { get; set; }
        public string Etapa { get; set; }
        public string ValorCredito { get; set; }
    }
}
