using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models.Common
{
    public class EmailSettings
    {
        public string EmailSaliente { get; set; }
        public string ServidorSalienteSmtp { get; set; }
        public int PuertoDeServidorSaliente { get; set; }
        public string ContrasenaEmailSaliente { get; set; }
        public bool Ssl { get; set; }

    }
}
