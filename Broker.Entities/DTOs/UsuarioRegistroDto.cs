using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Broker.Models.DTOs
{
    public class UsuarioRegistroDto
    {
        [Required]
        [Display(Name = "Nombre del Usuario")]
        public string Nombres { get; set; }
        [Display(Name = "Apellidos Paterno")]
        public string ApellidoPaterno { get; set; }
        [Display(Name = "Apellido Materno")]
        public string ApellidoMaterno { get; set; }
        [Required]
        [Display(Name = "Correo Electrónico")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        //[Required]
        //[Display(Name = "Cuenta")]
        //public string Username { get; set; }
        [Required]
        [Display(Name = "Password")]
        public string Password { get; set; }
        [Required]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; }
    }
}
