using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models.DTOs
{
    public class NumeroNipDto
    {
        public int Nip { get; set; }
        //public DateTime FechaRegistro { get; set; }
        //public int Activo { get; set; }
        public int IdBuro { get; set; }
        public int IdCuestionario { get; set; }
    }
}
