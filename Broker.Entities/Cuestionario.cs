using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models
{
    class Cuestionario
    {
        public int edad { get; set; }
        public string uso_credito { get; set; }
        public string tipo_persona { get; set; }
        public string nameAgent { get; set; }
        public string emailAgent { get; set; }
        public string realStateDevelopment { get; set; }
        public string mobileAgent { get; set; }
        public string afiliacion { get; set; }
        public string beneficio_afiliacion { get; set; }
        public string con_coacreditado { get; set; }
        public string quien { get; set; }
        public decimal valor_credito { get; set; }
        public decimal ahorro_credito { get; set; }
        public decimal monto_mens_cred { get; set; }
        public decimal ingreso_bruto { get; set; }
        public decimal ingreso_coacreditado { get; set; }
        public string demuestro_ingresos { get; set; }
        public string demuestro_ingresos_coa { get; set; }
        public string plazo_credito { get; set; }
        public string banco { get; set; }
        public string gn1 { get; set; }
        public string gn2 { get; set; }
        public string tile { get; set; }
        public int diagnosticado { get; set; }
        public int idCuestionario { get; set; }
        public int idCliente { get; set; }
        public int Ejecutivo { get; set; }

        //public string EmailEntrante { get; set; }
        //public string TituloDeCorreo { get; set; }
        //public string CuerpoDeCorreo { get; set; }
        //public string EmailSaliente { get; set; }
        //public string ServidorSalienteSmtp { get; set; }
        //public string PuertoDeServidorSaliente { get; set; }
        //public string ContrasenaEmailSaliente { get; set; }
        //public string ssl { get; set; }

        public int buro { get; set; }
        public string NombreCompleto { get; set; }
        public int idBuro { get; set; }

        public string Proyecto { get; set; }
        public string Etapa { get; set; }
        public string ValorCredito { get; set; }
        public bool BodyFlag { get; set; }

    }
}
