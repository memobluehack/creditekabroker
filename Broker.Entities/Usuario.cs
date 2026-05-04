using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models
{
    public class Usuario
    {
        public int  id_cliente { get; set; }
        public string username { get; set; }
        public string mail { get; set; }
        public string pass { get; set; }
        public string nombre { get; set; }
        public string a_paterno { get; set; }
        public string a_materno { get; set; }
        public string telefono { get; set; }
        public string clave { get; set; }
        public string rfc { get; set; }
        public int Asociado { get; set; }
        public int Ejecutivo { get; set; }
        public int Desarrollador { get; set; }
        public int Desarrollo { get; set; }
        public int Asesor { get; set; }

    }
}
