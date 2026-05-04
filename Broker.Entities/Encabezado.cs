using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models
{
    public class Encabezado
    {
        public string ClaveOtorgante { get; set; }
        public string NombreUsuario { get; set; }
        public string Password { get; set; }
        public int VersionXML { get; set; }
    }
}
