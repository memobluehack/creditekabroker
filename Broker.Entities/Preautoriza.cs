using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models
{
    public class Preautoriza
    {
        public int ClienteId { get; set; }
        public int BuroId { get; set; }
        public int CuestionarioId { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public int Nip { get; set; }
        
    }
}
