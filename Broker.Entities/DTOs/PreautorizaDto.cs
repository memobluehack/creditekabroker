using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Broker.Models.DTOs
{
    public class PreautorizaDto
    {
        //public int ClienteId { get; set; }
        [Required]
        public int BuroId { get; set; }
        [Required]
        public int CuestionarioId { get; set; }
        [Required]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaNacimiento { get; set; }
        [Required]
        public int Nip { get; set; }
    }
}
