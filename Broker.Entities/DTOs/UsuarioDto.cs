using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models.DTOs
{
    public class UsuarioDto
    {
        public int ClienteId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string Telefono { get; set; }
        public string Rfc { get; set; }
    }
}
