using Broker.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Broker.BusinessLogic.Utilities
{
    public static class Helpers
    {
        public static Respuesta ValidaXML(string xml)
        {

            var xmlRespuesta = XDocument.Parse(@xml);
            var r = xmlRespuesta.Root;
            var xmlPersona = (from e in r.Elements("Personas").Elements("Persona")
                              select e).Single();
            var xmlNombre = xmlPersona.Descendants("Nombre").Single();
            var xmlDomicilios = xmlPersona.Element("Domicilios").Elements("Domicilio");
            var xmlEmpleos = xmlPersona.Element("Empleos").Elements("Empleo");
            var xmlCuentas = xmlPersona.Element("Cuentas").Elements("Cuenta");
            var xmlScores = xmlPersona.Element("Scores").Elements("Score");

            Respuesta respuesta = new Respuesta();
            var personas = new Models.Personas();
            var persona = new Models.Persona();
            var rDomicilios = new Models.Domicilios();
            var rEmpleos = new Models.Empleos();
            var rCuentas = new Models.Cuentas();
            var rScores = new Models.Scores();

            var nombre = new Models.Nombre()
            {
                ApellidoPaterno = xmlNombre.Element("ApellidoPaterno").Value,
                ApellidoMaterno = xmlNombre.Element("ApellidoMaterno").Value,
                Nombres = xmlNombre.Element("Nombres").Value,
                FechaNacimiento = xmlNombre.Element("FechaNacimiento").Value,
                RFC = xmlNombre.Element("RFC").Value,
                Nacionalidad = xmlNombre.Element("Nacionalidad").Value
            };
            persona.Nombre = nombre;

            var listDomicilios = new List<Models.Domicilio>();
            foreach (XElement xmlDomicilio in xmlDomicilios)
            {
                var domicilio = new Models.Domicilio()
                {
                    Direccion = xmlDomicilio.Element("Direccion").Value,
                    ColoniaPoblacion = xmlDomicilio.Element("ColoniaPoblacion").Value,
                    DelegacionMunicipio = xmlDomicilio.Element("DelegacionMunicipio").Value,
                    Estado = xmlDomicilio.Element("Estado").Value,
                    CP = xmlDomicilio.Element("CP").Value,
                    NumeroTelefono = xmlDomicilio.Element("NumeroTelefono").Value
                };
                listDomicilios.Add(domicilio);
            }
            rDomicilios.Domicilio = listDomicilios;

            var listEmpleos = new List<Models.Empleo>();
            foreach (XElement xmlEmpleo in xmlEmpleos)
            {
                var empleo = new Models.Empleo()
                {
                    NombreEmpresa = xmlEmpleo.Element("NombreEmpresa").Value,
                    Direccion = xmlEmpleo.Element("Direccion").Value,
                    ColoniaPoblacion = xmlEmpleo.Element("ColoniaPoblacion").Value,
                    DelegacionMunicipio = xmlEmpleo.Element("DelegacionMunicipio").Value,
                    Estado = xmlEmpleo.Element("Estado").Value,
                    CP = xmlEmpleo.Element("CP").Value,
                    NumeroTelefono = xmlEmpleo.Element("NumeroTelefono").Value
                };
                listEmpleos.Add(empleo);
            }
            rEmpleos.Empleo = listEmpleos;

            var listCuentas = new List<Models.Cuenta>();
            if (xmlCuentas.Count() > 0)
            {
                foreach (XElement xmlCuenta in xmlCuentas)
                {
                    var cuenta = new Models.Cuenta()
                    {
                        MontoPagar = Convert.ToDecimal(xmlCuenta.Element("MontoPagar").Value),
                        SaldoVencido = Convert.ToDecimal(xmlCuenta.Element("SaldoVencido").Value),
                        PagoActual = xmlCuenta.Element("PagoActual").Value,
                        HistoricoPagos = xmlCuenta.Element("HistoricoPagos").Value,
                        SaldoVencidoPeorAtraso = Convert.ToDecimal(xmlCuenta.Element("SaldoVencidoPeorAtraso").Value),
                        BanderaPagoActual = ValidaPagoActual(xmlCuenta.Element("PagoActual").Value)
                    };
                    listCuentas.Add(cuenta);
                }
                rCuentas.Cuenta = listCuentas.Count() > 0 ? listCuentas : null;
            }

            var listScores = new List<Models.Score>();
            if (xmlScores.Count() > 0)
            {
                foreach (XElement xmlScore in xmlScores)
                {
                    var score = new Score()
                    {
                        NombreScore = xmlScore.Elements("NombreScore").Any() ? xmlScore.Element("NombreScore").Value : null,
                        Codigo = Convert.ToInt32(xmlScore.Element("Codigo").Value),
                        Valor = xmlScore.Elements("Valor").Any() ? xmlScore.Element("Valor").Value : null,
                        Razon1 = xmlScore.Elements("Razon1").Any() ? xmlScore.Element("Razon1").Value : null,
                        Razon2 = xmlScore.Elements("Razon2").Any() ? xmlScore.Element("Razon2").Value : null,
                        Razon3 = xmlScore.Elements("Razon3").Any() ? xmlScore.Element("Razon3").Value : null,
                        Razon4 = xmlScore.Elements("Razon4").Any() ? xmlScore.Element("Razon4").Value : null,
                        Error = xmlScore.Elements("Error").Any() ? Convert.ToInt32(xmlScore.Element("Error").Value) : 0,
                    };
                    listScores.Add(score);
                }
                rScores.Score = listScores;
            }

            persona.Domicilios = rDomicilios;
            persona.Empleos = rEmpleos;
            persona.Cuentas = rCuentas;
            persona.Scores = rScores;

            personas.Persona = persona;
            respuesta.Personas = personas;


            return respuesta;
        }
        public static string ValidaPagoActual(string PagoActual)
        {
            var chars = PagoActual.ToCharArray();
            string result = string.Empty;

            if (!chars.Contains(Convert.ToChar("V")) || !chars.Contains(Convert.ToChar("-")) || !chars.Contains(Convert.ToChar(" ")))
            {
                result = "Cuenta Vigente, Pago Puntual";
            }
            else
            {
                result = "Cuenta con Atraso, Pago Atrasado";
            }
            return result;
        }

        public static T DeserializeXml<T>(string input) where T : class
        {
            XmlSerializer ser = new XmlSerializer(typeof(T));

            using (StringReader sr = new StringReader(input))
            {
                return (T)ser.Deserialize(sr);
            }
        }

        public static string FechaNacimiento(string rfc)
        {
            CultureInfo culture = new CultureInfo("es-MX");
            culture.Calendar.TwoDigitYearMax = 2099;

            string date = rfc.Substring(4, 6);
            int ano = Convert.ToInt32(date.Substring(0, 2));
            int mes = Convert.ToInt32(date.Substring(2, 2));
            int dia = Convert.ToInt32(date.Substring(4, 2));
            DateTime dateTime = new DateTime(CultureInfo.CurrentCulture.Calendar.ToFourDigitYear(ano), mes, dia);

            string fechanacimiento = dateTime.Date.ToString("yyyy-MM-dd");
            return fechanacimiento;
        }

        public static bool CalcularEdad(DateTime fechaNacimiento, int BDEdad)
        {
            // Obtiene la fecha actual:
            DateTime fechaActual = DateTime.Today;

            // Comprueba que la se haya introducido una fecha válida; si 
            // la fecha de nacimiento es mayor a la fecha actual se muestra mensaje 
            // de advertencia:
            if (fechaNacimiento > fechaActual)
            {
                Console.WriteLine("La fecha de nacimiento es mayor que la actual.");
                return false;
            }
            else
            {
                int edad = fechaActual.Year - fechaNacimiento.Year;

                // Comprueba que el mes de la fecha de nacimiento es mayor 
                // que el mes de la fecha actual:
                if (fechaNacimiento.Month > fechaActual.Month)
                {
                    --edad;
                }

                return edad == BDEdad;
            }
        }

        public static int GenerarSerieNip() {
            var NumeroGenerado = new Random().Next(1, 999999);
            var SerieGenerada = NumeroGenerado.ToString();

            while (SerieGenerada.Length < 6)
            {
                SerieGenerada = string.Concat(SerieGenerada, "0");
            }

            return Convert.ToInt32(SerieGenerada);
        }
    }
}
