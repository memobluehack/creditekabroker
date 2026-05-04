using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models.DTOs
{
    public class RespuestaCuestionarioDto
    {
        public int IdCuestionario { get; set; }
        public BancosDto Bancos { get; set; }
    }
}
