using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models
{
    public class Precalificate
    {
        public Usuario Usuario { get; set; }
        public DomicilioCliente Domicilio { get; set; }
        public CuestionarioCompleto Cuestionario { get; set; }
    }
}
