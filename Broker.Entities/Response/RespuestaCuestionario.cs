using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models.Response
{
    public class RespuestaCuestionario
    {
        public int IdCuestionario { get; set; }
        public Bancos Bancos { get; set; }
    }
}
