using Broker.BusinessLogic.Interfaces;
using Broker.BusinessLogic.Services;
using Broker.BusinessLogic.Utilities;
using Broker.DataAccess.Interfaces;
using Broker.Models;
using Broker.Models.Common;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Broker.BusinessLogic.Business
{
    public class PrecalificaBusiness : IPrecalificaBusiness
    {
        private readonly IUsuariosData _usuarioData;
        private readonly IPrecalificaData _precalificaData;
        private readonly INumeroNipData _numeroNipData;
        private readonly ICirculoCreditoData _circuloCreditoData;
        private readonly IDireccionClienteData _direccionClienteData;
        private readonly ICuestionarioData _cuestionarioData;
        private readonly IOptions<TwilioSettings> _twilioSettings;
        private readonly IOptions<EmailSettings> _emailSettings;
        private readonly ConstantesSettings _constantesSettings;
        private readonly TwilioService _twilioService;
        private readonly EmailServices _emailServices;
        private readonly BroadCasterMobileServices _broadCasterServices;
        private readonly RelacionClienteSettings _relacionClienteSettings;
        public PrecalificaBusiness(IUsuariosData usuarioData,
                                    IPrecalificaData precalificaData,
                                    INumeroNipData numeroNipData,
                                    ICirculoCreditoData circuloCreditoData,
                                    IDireccionClienteData direccionClienteData,
                                    ICuestionarioData cuestionarioData,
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
            _twilioSettings = twilioSettings;
            _emailSettings = emailSettings;
            _constantesSettings = constantesSettings.Value;
            _twilioService = new TwilioService(_twilioSettings);
            _emailServices = new EmailServices(_emailSettings);
            _broadCasterServices = new BroadCasterMobileServices();
            _relacionClienteSettings = relacionClienteSettings.Value;
        }

        public async Task<Precalifica> SavePrequalify(Precalificate precalificate)
        {
            var response = new Precalifica();
            Usuario usuario = precalificate.Usuario;
            DomicilioCliente domicilio = precalificate.Domicilio;
            CuestionarioCompleto cuestionario = new CuestionarioCompleto()
            {
                edad = precalificate.Cuestionario.edad,
                uso_credito = precalificate.Cuestionario.uso_credito == "Comprar mi casa, departamento o terreno" ? "adquisicion" : precalificate.Cuestionario.uso_credito == "Mejorar mi hipoteca actual" ? "Pago de Hipotecas" : "Liquidez",
                tipo_persona = "Persona asalariada",
                afiliacion = "INFONAVIT",
                beneficio_afiliacion = "SI",
                con_coacreditado = "NO",
                quien = "No aplica",
                valor_credito = 0, //Excel
                ahorro_credito = 0,
                monto_mens_cred = 0, //Excel
                ingreso_bruto = precalificate.Cuestionario.ingreso_bruto,
                ingreso_coacreditado = 0,
                demuestro_ingresos = "Recibos de Nomina",
                demuestro_ingresos_coa = null,
                plazo_credito = 20,
                banco = "HSBC",
                diagnosticado = 0,
                gn1 = "6.5%",
                gn2 = "5.0%",
                tile = "8.25%",
                Ejecutivo = _relacionClienteSettings.Ejecutivo,
                Proyecto = precalificate.Cuestionario.Proyecto,
                Etapa = precalificate.Cuestionario.Etapa,
                ValorCredito = precalificate.Cuestionario.ValorCredito
            };
            int existeId = await _usuarioData.GetUsuarioByRFC(usuario.rfc);
            if (existeId == 0)
            {
                usuario.Ejecutivo = _relacionClienteSettings.Ejecutivo;
                int nuevoId = await _precalificaData.AddNewClientPrequialify(usuario, domicilio);
                if (nuevoId == 0)
                {
                    throw new Exception("Algo salió mal al agregar la información del cliente.");
                }

                usuario.id_cliente = nuevoId;
                usuario.Asociado = _relacionClienteSettings.Asociado;
                usuario.Ejecutivo = _relacionClienteSettings.Ejecutivo;
                usuario.Desarrollador = _relacionClienteSettings.Desarrollador;
                usuario.Desarrollo = _relacionClienteSettings.Desarrollo;
                usuario.Asesor = _relacionClienteSettings.Asesor;

                bool relacionCliente = await _precalificaData.AddRelacionCliente(usuario);
                if (!relacionCliente)
                {
                    throw new Exception("Algo salió mal al generar la relación del cliente.");
                }
            }
            else
            {
                usuario.id_cliente = existeId;
                bool modify = await _precalificaData.UpdateClientPrequalify(usuario, domicilio);
                if (!modify)
                {
                    throw new Exception("Algo salió mal al modificar los datos del cliente");
                }

            }

            int cuestionarioId = await _precalificaData.AddCuestionarioPrequalify(cuestionario, usuario.id_cliente);
            if (cuestionarioId == 0)
            {
                throw new Exception("Algo salió mal al cargar los datos del cuestionario.");
            }

            int nip = Helpers.GenerarSerieNip();
            var buroId = await _precalificaData.AddNipBuroByClienteId(usuario.id_cliente, nip);
            if (buroId == 0)
                throw new Exception("Algo salió mal al generar el Nip.");

            bool twilioSMS = await _broadCasterServices.SendSmsNip(usuario.telefono, nip, 2);

            if (twilioSMS)
            {
                response.ClienteId = usuario.id_cliente;
                response.BuroId = buroId;
                response.CuestionarioId = cuestionarioId;
            }

            return response;
        }

        public async Task<Buro> SaveBuro(Precalifica precalifica)
        {
            Buro buro;
            int comportamiento = 0;
            decimal nivelEndeudamiento;
            bool validate = await _numeroNipData.GetValidaNipByBuroId(precalifica.BuroId, precalifica.Nip);
            if (!validate)
            {
                throw new Exception("Algo salió mal al consultar el Buro.");
            }

            Usuario usuario = await _usuarioData.GetClienteById(precalifica.ClienteId);
            CuestionarioCompleto cuestionario = await _precalificaData.GetCuestionarioByClienteId(precalifica.ClienteId, precalifica.CuestionarioId);
            var existsBuro = await _circuloCreditoData.GetValidaBuro(precalifica.BuroId);
            
            if (!existsBuro)
            {
                //Usuario usuario = await _usuarioData.GetClienteById(precalifica.ClienteId);
                DomicilioCliente domicilio = await _direccionClienteData.GetDomicilioCliente(precalifica.ClienteId);
                //CuestionarioCompleto cuestionario = await _precalificaData.GetCuestionarioByClienteId(precalifica.ClienteId, precalifica.CuestionarioId);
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
                                FechaNacimiento = Helpers.FechaNacimiento(usuario.rfc),
                                RFC = usuario.rfc,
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

                string xml = await _circuloCreditoData.GetReporteBuro(consulta, precalifica.BuroId);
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
                    ClienteId = precalifica.ClienteId,
                    BuroId = precalifica.BuroId,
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
                buro = await _circuloCreditoData.GetBuroCompletoByBuroId(precalifica.BuroId);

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
                cuestionario.idCuestionario = precalifica.CuestionarioId;
                bool update = await _precalificaData.UpdateCuestionario(cuestionario);
                if (!update)
                {
                    throw new Exception("Algo salió al actualizar el cuestionario.");
                }
                /// Envío Email
                CultureInfo culture = new CultureInfo("es-MX");
                string FilePath = Directory.GetCurrentDirectory() + @"\\Templates\\Precalifica\\TemplatePrecalificaConBuro.html";
                StreamReader str = new StreamReader(FilePath);
                string MailText = str.ReadToEnd();
                str.Close();
                MailText = MailText
                                .Replace("[Nombre]", usuario.nombre)
                                .Replace("[ApellidoPaterno]", usuario.a_paterno)
                                .Replace("[ApellidoMaterno]", usuario.a_materno)
                                .Replace("[MontoDeuda]", buro.Montocondeuda.ToString("C", CultureInfo.CurrentCulture))
                                .Replace("[MensualidadDeuda]", buro.Mensualidadcondeuda.ToString("C", CultureInfo.CurrentCulture))
                                .Replace("[MontoSinDeuda]", buro.Montosindeuda.ToString("C", CultureInfo.CurrentCulture))
                                .Replace("[MensualidadSinDeuda]", buro.Mensualidadsindeuda.ToString("C", culture));


                bool sendMail = await _emailServices.EnviarEmail(usuario.mail, "Precalifica tu crédito.", MailText);
                if (!sendMail)
                    throw new Exception("No se pudo enviar el correo electronico, favor de comunicarse al area de sistemas.");
                /// Termina Envío Email
            }
            else
            {

                /// Envío Email
                CultureInfo culture = new CultureInfo("es-MX");
                string FilePath = Directory.GetCurrentDirectory() + @"\\Templates\\Precalifica\\TemplatePrecalificaSinBuro.html";
                StreamReader str = new StreamReader(FilePath);
                string MailText = str.ReadToEnd();
                str.Close();
                MailText = MailText
                                .Replace("[Nombre]", usuario.nombre)
                                .Replace("[ApellidoPaterno]", usuario.a_paterno)
                                .Replace("[ApellidoMaterno]", usuario.a_materno);

                bool sendMail = await _emailServices.EnviarEmail(usuario.mail, "Precalifica tu crédito.", MailText);
                if (!sendMail)
                    throw new Exception("No se pudo enviar el correo electronico, favor de comunicarse al area de sistemas.");
                /// Termina Envío Email
                /// 
                else
                    throw new Exception("Si tu nivel de endeudamiento es alto o tu comportamiento crediticio no es óptimo, NO IMPLICA UN RECHAZO DEFINITIVO, es necesario analizar tu caso particular por uno de nuestros ejecutivos para determinar si es sujeto de aclaración.");

            }

            return buro;
        }
    }
}
