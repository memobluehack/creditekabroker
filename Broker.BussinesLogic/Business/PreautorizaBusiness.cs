using Broker.BusinessLogic.Interfaces;
using Broker.BusinessLogic.Services;
using Broker.BusinessLogic.Utilities;
using Broker.DataAccess.Interfaces;
using Broker.Models;
using Broker.Models.Common;
using Broker.Models.Response;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Broker.BusinessLogic.Business
{
    public class PreautorizaBusiness : IPreautorizaBusiness
    {
        private readonly IUsuariosData _usuarioData;
        private readonly IPrecalificaData _precalificaData;
        private readonly INumeroNipData _numeroNipData;
        private readonly ICirculoCreditoData _circuloCreditoData;
        private readonly IDireccionClienteData _direccionClienteData;
        private readonly ICuestionarioData _cuestionarioData;
        private readonly IBancosData _bancosData;
        private readonly IDiagnosticadorData _diagnosticadorData;
        private readonly IOptions<TwilioSettings> _twilioSettings;
        private readonly IOptions<EmailSettings> _emailSettings;
        private readonly ConstantesSettings _constantesSettings;
        private readonly TwilioService _twilioService;
        private readonly EmailServices _emailServices;
        private readonly RelacionClienteSettings _relacionClienteSettings;
        public PreautorizaBusiness(IUsuariosData usuarioData,
                                    IPrecalificaData precalificaData,
                                    INumeroNipData numeroNipData,
                                    ICirculoCreditoData circuloCreditoData,
                                    IDireccionClienteData direccionClienteData,
                                    ICuestionarioData cuestionarioData,
                                    IBancosData bancosData,
                                    IDiagnosticadorData diagnosticadorData,
                                    IOptions<TwilioSettings> twilioSettings,
                                    IOptions<EmailSettings> emailSettings,
                                    IOptions<ConstantesSettings> constantesSettings,
                                    IOptions<RelacionClienteSettings> relacionClienteSettings)
        {
            _usuarioData = usuarioData;
            _precalificaData = precalificaData;
            _numeroNipData = numeroNipData;
            _circuloCreditoData = circuloCreditoData;
            _direccionClienteData = direccionClienteData;
            _cuestionarioData = cuestionarioData;
            _bancosData = bancosData;
            _diagnosticadorData = diagnosticadorData;
            _twilioSettings = twilioSettings;
            _emailSettings = emailSettings;
            _constantesSettings = constantesSettings.Value;
            _twilioService = new TwilioService(_twilioSettings);
            _emailServices = new EmailServices(_emailSettings);
            _relacionClienteSettings = relacionClienteSettings.Value;
        }

        public async Task<RespuestaValidaBuro> SaveBuro(Preautoriza preautoriza)
        {
            Buro buro;
            int comportamiento = 0;
            decimal nivelEndeudamiento;
            bool validate = await _numeroNipData.GetValidaNipByBuroId(preautoriza.BuroId, preautoriza.Nip);
            if (!validate)
            {
                throw new Exception("Algo salió mal al consultar el Buro.");
            }

            Usuario usuario = await _usuarioData.GetClienteById(preautoriza.ClienteId);
            var existsBuro = await _circuloCreditoData.GetValidaBuro(preautoriza.BuroId);
            CuestionarioCompleto cuestionario = await _precalificaData.GetCuestionarioByClienteId(preautoriza.ClienteId, preautoriza.CuestionarioId);
            if (!existsBuro)
            {
                DomicilioCliente domicilio = await _direccionClienteData.GetDomicilioCliente(preautoriza.ClienteId);
                if (!Helpers.CalcularEdad(preautoriza.FechaNacimiento, cuestionario.edad))
                    throw new Exception("Su edad no concuerda con su fecha de nacimiento.");

                Consulta consulta = new Consulta()
                {
                    Encabezado = new Encabezado()
                    {
                        ClaveOtorgante = "0025871028",
                        NombreUsuario = "RVR1617CRE",
                        Password = "1617RCINRV",
                        VersionXML = 2
                    },
                    Personas = new Personas
                    {
                        Persona = new Persona
                        {
                            DetalleConsulta = new DetalleConsulta
                            {
                                FolioConsultaOtorgante = "CreditekaMexico01",
                                ProductoRequerido = 26,
                                TipoCuenta = "E",
                                ClaveUnidadMonetaria = "MX",
                                ImporteContrato = 1,
                                NumeroFirma = "CreditekaMexico01"
                            },
                            Nombre = new Nombre
                            {
                                ApellidoPaterno = usuario.a_paterno,
                                ApellidoMaterno = usuario.a_materno,
                                ApellidoAdicional = null,
                                Nombres = usuario.nombre,
                                FechaNacimiento = preautoriza.FechaNacimiento.ToString("yyyy-MM-dd"),
                                RFC = null,
                                CURP = null,
                                Nacionalidad = null,
                                Residencia = null,
                                EstadoCivil = null,
                                Sexo = null,
                                ClaveElectorIFE = null,
                                NumeroDependientes = null
                            },
                            Domicilios = new Domicilios
                            {
                                Domicilio = new List<Domicilio>
                                {
                                    new Domicilio{
                                        Direccion= domicilio.Direccion,
                                        ColoniaPoblacion= domicilio.ColoniaPoblacion,
                                        DelegacionMunicipio= domicilio.DelegacionMunicipio,
                                        Ciudad= domicilio.DelegacionMunicipio,
                                        Estado= domicilio.Estado,
                                        CP= domicilio.CP.Length == 4 ? string.Concat("0",domicilio.CP):domicilio.CP,
                                        FechaResidencia= null,
                                        NumeroTelefono= null,
                                        TipoDomicilio= null,
                                        TipoAsentamiento= null
                                    }
                                }
                            },
                            Empleos = new Empleos
                            {
                                Empleo = new List<Empleo>
                                {
                                    new Empleo {
                                        NombreEmpresa= null,
                                        Direccion= null,
                                        ColoniaPoblacion= null,
                                        DelegacionMunicipio= null,
                                        Ciudad= null,
                                        Estado= null,
                                        CP= null,
                                        NumeroTelefono= null,
                                        Extension= null,
                                        Fax= null,
                                        Puesto= null,
                                        FechaContratacion= null,
                                        ClaveMoneda= null,
                                        SalarioMensual= null,
                                        FechaUltimoDiaEmpleo= null
                                    }
                                }
                            },
                            CuentasReferencia = new CuentasReferencia
                            {
                                NumeroCuenta = null
                            }
                        }
                    }
                };

                string xml = await _circuloCreditoData.GetReporteBuro(consulta, preautoriza.BuroId);
                if (string.IsNullOrEmpty(xml))
                    throw new Exception("Algo salió mal al consultar el Buro.");

                var xdocument = XDocument.Parse(xml);
                XmlSerializer oXmlSerializer = new XmlSerializer(typeof(Models.Error));

                if (oXmlSerializer.CanDeserialize(xdocument.CreateReader()))
                {
                    var error = (Models.Error)oXmlSerializer.Deserialize(xdocument.CreateReader());
                    if (error.Errores.DescripcionError != null)
                    {
                        throw new Exception(error.Errores.DescripcionError);
                    }
                }

                Respuesta respuesta = Helpers.ValidaXML(xml);

                var puntos = Convert.ToInt32(respuesta.Personas.Persona.Scores.Score[0].Valor);
                if (puntos.Equals(0))
                    throw new Exception("Por algún dato incorrecto nos fue imposible consultar tu Buró de Crédito lo que nos impide procesar tu Preautorización, un ejecutivo se comunicará contigo para apoyarte con la misma. Mientras tanto te invitamos a obtener un comparativo de alternativas existentes en el mercado para ti llenando el cuestionario y respondiendo NO en la pregunta si 'deseas se consulte tu Buro de Crédito ahora'");

                var cuenta = respuesta.Personas.Persona.Cuentas.Cuenta;
                if (cuenta is null)
                    throw new Exception("Por algún dato incorrecto nos fue imposible consultar tu Buró de Crédito lo que nos impide procesar tu Preautorización, un ejecutivo se comunicará contigo para apoyarte con la misma. Mientras tanto te invitamos a obtener un comparativo de alternativas existentes en el mercado para ti llenando el cuestionario y respondiendo NO en la pregunta si 'deseas se consulte tu Buro de Crédito ahora'");

                decimal deuda = 0;
                foreach (var c in cuenta)
                {
                    deuda += Convert.ToDecimal(c.MontoPagar);
                    if (c.PagoActual != " V")
                    {
                        if (c.PagoActual != "--")
                            comportamiento++;
                    }

                }

                var capacidadPago = (Convert.ToDecimal(cuestionario.ingreso_bruto) * Convert.ToDecimal(_constantesSettings.ConstanteCapacidadPago)) - Math.Abs(Convert.ToDecimal(deuda));
                nivelEndeudamiento = Math.Round((deuda * 100) / cuestionario.ingreso_bruto, 0);
                var scores = respuesta.Personas.Persona.Scores.Score;

                buro = new Buro()
                {
                    ClienteId = preautoriza.ClienteId,
                    BuroId = preautoriza.BuroId,
                    Puntos = puntos,
                    PagoMensual = deuda,
                    CapacidadPago = capacidadPago,
                    Endeudamiento = Convert.ToInt32(nivelEndeudamiento),
                    Comportamiento = comportamiento,
                    NombreScore = scores[0].NombreScore,
                    Codigo = scores[0].Codigo,
                    Valor = scores[0].Valor,
                    Razon1 = scores[0].Razon1,
                    Razon2 = scores[0].Razon2,
                    Razon3 = scores[0].Razon3,
                    Razon4 = scores[0].Razon4,
                    Error = scores[0].Error
                };

                var nuevaDeudaBuro = await _circuloCreditoData.AddBuro(buro);
                if (!nuevaDeudaBuro)
                    throw new Exception("Algo salió al guardar el Buro.");                
            }
            else
            {
                buro = await _circuloCreditoData.GetBuroCompletoByBuroId(preautoriza.BuroId);

                var capacidadPago = (Convert.ToDecimal(cuestionario.ingreso_bruto) * Convert.ToDecimal(_constantesSettings.ConstanteCapacidadPago)) - Math.Abs(Convert.ToDecimal(buro.PagoMensual));
                nivelEndeudamiento = Math.Round((buro.PagoMensual * 100) / cuestionario.ingreso_bruto, 0);

                buro.CapacidadPago = capacidadPago;
                buro.Endeudamiento = Convert.ToInt32(nivelEndeudamiento);
            }


            if (Convert.ToInt32(nivelEndeudamiento) < 40 && comportamiento == 0)
            {
                float rlingresopago = _constantesSettings.RelacionPagoIngreso;
                float fmp = _constantesSettings.FPM;
                buro.Mensualidadsindeuda = (float)cuestionario.ingreso_bruto * rlingresopago;
                buro.Montosindeuda = ((buro.Mensualidadsindeuda * 1000) / fmp);
                buro.Mensualidadcondeuda = (((float)cuestionario.ingreso_bruto * rlingresopago) - (float)buro.PagoMensual);
                buro.Montocondeuda = ((buro.Mensualidadcondeuda * 1000) / fmp);
                cuestionario.monto_mens_cred = buro.PagoMensual;
                cuestionario.valor_credito = (decimal)buro.Montocondeuda;
                cuestionario.idCuestionario = preautoriza.CuestionarioId;
                bool update = await _precalificaData.UpdateCuestionario(cuestionario);
                if (!update)
                    throw new Exception("Algo salió al actualizar el cuestionario.");
            }
            else
            {
                throw new Exception("Si tu nivel de endeudamiento es alto o tu comportamiento crediticio no es óptimo, NO IMPLICA UN RECHAZO DEFINITIVO, es necesario analizar tu caso particular por uno de nuestros ejecutivos para determinar si es sujeto de aclaración.");

            }

            /// Envío Email
            CultureInfo culture = new CultureInfo("es-MX");
            string FilePath = Directory.GetCurrentDirectory() + @"\\Templates\\Preautoriza\\TemplateDiagnostica.html";
            StreamReader str = new StreamReader(FilePath);
            string MailText = str.ReadToEnd();
            str.Close();
            MailText = MailText
                            .Replace("[Nombre]", usuario.nombre)
                            .Replace("[ApellidoPaterno]", usuario.a_paterno)
                            .Replace("[ApellidoMaterno]", usuario.a_materno);


            bool sendMail = await _emailServices.EnviarEmail(usuario.mail, "PREAUTORIZACIÓN DE CREDITO HIPOTECARIO.", MailText);
            if (!sendMail)
                throw new Exception("No se pudo enviar el correo electronico, favor de comunicarse al area de sistemas.");
            /// Termina Envío Email

            //cuestionario.monto_mens_cred = buro.PagoMensual;
            var listaBancos = await RegresaBancos(cuestionario);

            RespuestaValidaBuro respuestaValidaBuro = new RespuestaValidaBuro()
            {
                Buro = buro,
                Bancos = listaBancos
            };

            return respuestaValidaBuro;
        }


        public async Task<Bancos> RegresaBancos(CuestionarioCompleto model)
        {
            if (model.conBuro)
                return null;

            var listBancos = await _bancosData.GetListBancos();
            if (listBancos.Count() == 0)
            {
                throw new Exception($"No se puede obtener una lista de bancos.");
            }

            var bancos = await _diagnosticadorData.GetDiagnostico(model, listBancos);
            if (bancos.creciente.Count() == 0 && bancos.fijo.Count() == 0)
            {
                throw new Exception("Si tu nivel de endeudamiento es alto y/o tu comportamiento crediticio no es óptimo, NO IMPLICA UN RECHAZO DEFINITIVO y es necesario analizar tu caso en particular por uno de nuestros ejecutivos para determinar si es sujeto a aclaración. TE INVITAMOS A HACER UN COMPARATIVO SIN CONSULTAR TU BURO PARA QUE VEAS LAS MEJORES ALTERNATIVAS DE CREDITO DISPLONIBLES");
            }
            return bancos;
        }
    }
}
