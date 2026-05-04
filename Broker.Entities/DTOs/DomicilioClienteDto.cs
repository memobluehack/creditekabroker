using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models.DTOs
{
    public class DomicilioClienteDto
    {
        //public int ClienteId { get; set; }
        public string Direccion { get; set; }
        public string ColoniaPoblacion { get; set; }
        public string DelegacionMunicipio { get; set; }
        //public string Ciudad { get; set; }
        public string Estado { get; set; }
        public string CP { get; set; }
    }
}
