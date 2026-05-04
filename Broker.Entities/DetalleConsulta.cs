using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models
{
    public class DetalleConsulta
    {
        public string FolioConsultaOtorgante { get; set; }
        public int ProductoRequerido { get; set; }
        public string TipoCuenta { get; set; }
        public string ClaveUnidadMonetaria { get; set; }
        public int ImporteContrato { get; set; }
        public string NumeroFirma { get; set; }
    }
}
