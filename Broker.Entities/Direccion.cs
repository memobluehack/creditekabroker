using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models
{
    public class Direccion
    {
        public int EstadoId { get; set; }
        public IEnumerable<Estado> Estados { get; set; }
        public string Municipio { get; set; }
        public string Ciudad { get; set; }
        public string Zona { get; set; }
        public IEnumerable<Colonia> Colonias { get; set; }
        public string Cp { get; set; }
    }

    public class Colonia { 
        public string Nombre { get; set; }
    }

    public class Estado { 
        public int Id { get; set; }
        public string Clave { get; set; }
        public string Descripcion { get; set; }

    }
}
