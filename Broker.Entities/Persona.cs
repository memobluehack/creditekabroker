namespace Broker.Models
{
    public class Persona
    {
        public DetalleConsulta DetalleConsulta { get; set; }
        public Nombre Nombre { get; set; }
        public Domicilios Domicilios { get; set; }
        public Empleos Empleos { get; set; }
        public CuentasReferencia CuentasReferencia { get; set; }
        public Cuentas Cuentas { get; set; }
        public Scores Scores { get; set; }
        
    }
}
