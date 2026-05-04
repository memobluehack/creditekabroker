using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models.DTOs
{
    public class BancosDto
    {
        public List<InstrumentoDto> creciente { get; set; }
        public List<InstrumentoDto> fijo { get; set; }
    }
}
