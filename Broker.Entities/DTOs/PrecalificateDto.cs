using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models.DTOs
{
    public class PrecalificateDto
    {
        public UsuarioRegistroPrecalificaDto Usuario { get; set; }
        public DomicilioClienteDto Domicilio { get; set; }
        public CuestionarioDto Cuestionario { get; set; }
    }
}
