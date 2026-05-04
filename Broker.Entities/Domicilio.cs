using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models
{
    public class Domicilio
    {
        public string Direccion { get; set; }
        public string ColoniaPoblacion { get; set; }
        public string DelegacionMunicipio { get; set; }
        public string Ciudad { get; set; }
        public string Estado { get; set; }
        public string CP { get; set; }
        public string FechaResidencia { get; set; }
        public string NumeroTelefono { get; set; }
        public string TipoDomicilio { get; set; }
        public string TipoAsentamiento { get; set; }
    }
}
