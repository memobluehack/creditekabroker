using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models.DTOs
{
    public class RespuestaValidaBuroDto
    {
        public BuroDto Buro { get; set; }
        public BancosDto Bancos { get; set; }
    }
}
