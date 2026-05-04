using Broker.Models.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models.DTOs
{
    public class UsuarioListaDto
    {
        public int Id { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
    }
}
