using Broker.BusinessLogic.Interfaces;
using Broker.BusinessLogic.Services;
using Broker.DataAccess.Interfaces;
using Broker.Models;
using Broker.Models.Common;
using Broker.Models.Response;
using Microsoft.Extensions.Options;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Broker.BusinessLogic.Business
{
    public class CuestionarioBusiness : ICuestionarioBusiness
    {
        private readonly IUsuariosData _usuarioData;
        private readonly ICuestionarioData _cuestionarioData;
        private readonly IBancosData _bancosData;
        private readonly IDiagnosticadorData _diagnosticadorData;
        private readonly ICirculoCreditoData _circuloCreditoData;
        private readonly ConstantesSettings _constantesSettings;
        private readonly RelacionClienteSettings _relacionClienteSettings;
        private readonly IOptions<EmailSettings> _emailSettings;
        private readonly EmailServices _emailServices;
        public CuestionarioBusiness(IUsuariosData usuarioData,
                                    ICuestionarioData cuestionarioData,
                                    IBancosData bancosData,
                                    IDiagnosticadorData diagnosticadorData,
                                    ICirculoCreditoData circuloCreditoData,
                                    IOptions<ConstantesSettings> constantesSettings,
                                    IOptions<RelacionClienteSettings> relacionClienteSettings,
                                    IOptions<EmailSettings> emailSettings)
        {
            _usuarioData = usuarioData;
            _cuestionarioData = cuestionarioData;
            _bancosData = bancosData;
            _diagnosticadorData = diagnosticadorData;
            _circuloCreditoData = circuloCreditoData;
            _constantesSettings = constantesSettings.Value;
            _relacionClienteSettings = relacionClienteSettings.Value;
            _emailSettings = emailSettings;
            _emailServices = new EmailServices(_emailSettings);
        }

        /// <summary>
        /// Obtener un plazo de acuerdo al tipo de proyecto seleccionado
        /// </summary>
        /// <param name="proyecto"></param>
        /// <returns></returns>
        int EdadMaxima(string proyecto) {
             return proyecto switch
            {
                "Compra de casa o departamento" => _constantesSettings.PlazoEdadAdquisicion,
                "Adquisición de terreno" => _constantesSettings.PlazoEdadAdquisicionTerreno,
                "Mejorar la hipoteca actual" => _constantesSettings.PlazoEdadMejorarHipotecaActual,
                "Obtener liquidez" => _constantesSettings.PlazoEdadObtenerLiquidez,
                _ => 0,
            };
        }

        /// <summary>
        /// Validad la edad del cliente/usuario
        /// </summary>
        /// <param name="edad"></param>
        /// <param name="plazo"></param>
        /// <param name="proyecto"></param>
        /// <returns></returns>
        string ValidadEdad(int edad, int plazo, string proyecto) {
            string message = string.Empty;
            int edadMinima = _constantesSettings.EdadMinima;
            int edadMaxima = EdadMaxima(proyecto);
            int plazoedad = edad + plazo;

            if (edad == 0)
                message = "La edad no puede ser igual a 0";

            if (edadMaxima == 0)
                message = "El tipo de proyecto no es válido para obtener la edad máxima";
            else
            {
                if (edad < edadMinima || edad > edadMaxima)
                    message = $"La edad debe ser entre {edadMinima} y {edadMaxima}.";
                else if (plazoedad >= edadMaxima)
                    message = $"Selecciona un plazo menor, ya que su edad más plazo no debe rebasar los {edadMaxima} años.";
            }

            return message;
        }

        /// <summary>
        /// Valida y ontiene el valor correcto para el porcentaje de adquisicion
        /// </summary>
        /// <param name="gn1"></param>
        /// <returns></returns>
        bool ValidaGastosNotariales(string gn1)
        {
            return gn1 switch
            {
                "3.5%" => false,
                "4%" => false,
                "5%" => false,
                "6%" => false,
                "7%" => false,
                "8%" => false,
                _ => true,
            };
        }

        ///Valida y obtiene el valor correcto para el uso del credito
        string UsoCredito(string proyecto)
        {
            return proyecto switch
            {
                "Compra de casa o departamento" => "Adquisicion",
                "Adquisición de terreno" => "Compra de Terreno",
                "Mejorar la hipoteca actual" => "Pago de Hipotecas",
                "Obtener liquidez" => "Liquidez",
                _ => "",
            };
        }

        bool ValidaPlazo(int plazo)
        {
            return plazo < 5;
        }


        /// <summary>
        /// Tipo de peersona
        /// </summary>
        /// <param name="actividadeconomica"></param>
        /// <returns></returns>
        string EsUsted(string actividadeconomica)
        {
            return actividadeconomica switch
            {
                "Persona asalariada" => "Persona asalariada",
                "Persona fisica con act. Empres. e independiente" => "Persona Fisica con actividad empresarial",
                "Empresario" => "Propietario de la empresa",
                "Mixto" => "Persona asalariada",
                _ => "",
            };
        }

        bool EntidadAfiliada(string actividadeconomica, string afiliacion) {
            return actividadeconomica switch
            {
                "Persona asalariada" => afiliacion switch
                {
                    "NINGUNA" => false,
                    "INFONAVIT" => false,
                    "FOVISSSTE" => false,
                    _ => true
                },
                "Persona Fisica con actividad empresarial" => afiliacion switch
                {
                    "NINGUNA" => false,
                    _ => true
                },
                "Propietario de la empresa" => afiliacion switch
                {
                    "NINGUNA" => false,
                    _ => true
                },
                _ => true,
            };
        }

        bool UsarBeneficio(string organismo, string beneficio)
        {
            return organismo switch
            {
                "NINGUNA" => beneficio switch
                {
                    "NO APLICA" => false,
                    _ => true
                },
                "INFONAVIT" => beneficio switch
                {
                    "SI" => false,
                    "NO" => false,
                    _ => true
                },
                "FOVISSSTE" => beneficio switch
                {
                    "SI" => false,
                    "NO" => false,
                    _ => true
                },
                _ => true
            };
        }

        bool ConCoacreditado(string coacreditado)
        {
            return coacreditado switch
            {
                "SI" => false,
                "NO" => false,
                _ => true
            };
        }


        bool Coacreditado(string quien)
        {
            return quien switch
            {
                "Cónyuge" => false,
                "Padre" => false,
                "Madre" => false,
                "Hijo" => false,
                "Hermano" => false,
                "Concubinato" => false,
                "Otro" => false,
                _ => true
            };
        }

        (bool, string) ValidaValorCredito(decimal valorCredito)
        {
            if (valorCredito < _constantesSettings.ValorBienMinimo)
                return (false, $"El valor del bien debe ser mayor o igual a: {_constantesSettings.ValorBienMinimo.ToString("C", CultureInfo.CurrentCulture)}");
            else
                return (true, null);
        }

        (bool, string) ValidaAhorroCredito(decimal porcentajeProyecto, decimal valorCredito, decimal ahorroCredito)
        {
            if (ahorroCredito == 0)
                return (false, "El valor del ahorro debe ser mayor a: $0.00");
            else if (ahorroCredito >= valorCredito)
                return (false, "El valor del ahorro no puede ser mayor o igual al valor del bien.");
            else if (ahorroCredito < (porcentajeProyecto * valorCredito))
                return (false, $"El enganche debe ser mayor al {porcentajeProyecto.ToString("P", CultureInfo.InvariantCulture)} del valor de la propiedad a comprar, que representa en este caso {(porcentajeProyecto * valorCredito).ToString("C", CultureInfo.CurrentCulture)}");
            else
                return (true, null);
        }

        (bool, string) ValidaIngresoBrutoCoacreditado(decimal ingresoCoacreditado) {
            if (ingresoCoacreditado > 0)
                return (true, null);
            else
                return (false, $"El ingreso mensual del coacreditado debe ser mayor a: {ingresoCoacreditado.ToString("C", CultureInfo.CurrentCulture)}");
        }

        (bool, string) ValidaIngresoBruto(string proyecto, decimal valorCredito, decimal ahorroCredito, decimal ingresoBruto, decimal ingresoCoacreditado, int plazo)
        {
            decimal ingresoPrestamoMaximo = plazo switch { 
                10=>_constantesSettings.PrestamoMaximoDiezAños,
                15=>_constantesSettings.PrestamoMaximoQuinceAños,
                20=>_constantesSettings.PrestamoMaximoVeinteAños,
                _=>_constantesSettings.PrestamoMaximoCincoAños
            };

            var creditoSolicitado = valorCredito - ahorroCredito;
            var sueldoDeclaradoCliente = ingresoBruto + ingresoCoacreditado;
            var prestamoMaximo = ((creditoSolicitado * (ingresoPrestamoMaximo)) / 1000000);
            if(proyecto == "Obtener liquidez")
                prestamoMaximo *= _constantesSettings.ConstanteLiquidez;

            if (sueldoDeclaradoCliente == 0)
                return (false, "El valor del ingreso mensual demostrable debe ser mayor a: $0.00");
            else if (Math.Round(sueldoDeclaradoCliente) < Math.Round(prestamoMaximo))
                return (false, $"Para el préstamo que solicitas, necesitas al menos comprobar ingresos por: {Math.Round(prestamoMaximo).ToString("C", CultureInfo.CurrentCulture)}, en caso de no poder hacerlo, reduce el valor de la vivienda, aumenta el enganche o aumenta plazo.");
            else
                return (true, null);
        }

        decimal PorcentajeProyecto(string proyecto) {
            return proyecto switch
            {
                "Compra de casa o departamento" => _constantesSettings.ProyectoAdquisicion,
                "Adquisición de terreno" => _constantesSettings.ProyectoAdquisicionTerreno,
                "Mejorar la hipoteca actual" => _constantesSettings.ProyectoMejorarHipotecaActual,
                "Obtener liquidez" => _constantesSettings.ProyectoObtenerLiquidez,
                _ => 0,
            };
        }

        bool ValidaDemuestroIngresos(string demuestroIngreso)
        {
            return demuestroIngreso switch
            {
                "Recibos de Nomina" => false,
                "declaración anual de impuestos" => false,
                "estado de cuenta de cheques" => false,
                "carta laboral" => false,
                "estado de cuenta de nomina" => false,
                "declaraciones parciales de impuesto del ejercicio en curso" => false,
                "estados financieros" => false,
                _ => true
            };
        }

        bool ValidaBanco(string banco)
        {
            return banco switch
            {
                "Banorte" => false,
                "Santander" => false,
                "HSBC" => false,
                "Banamex" => false,
                "ScotiaBank" => false,
                "Inbursa" => false,
                "Afirme" => false,
                "VEPORMAS" => false,
                "BANREGIO" => false,
                "BBVA Bancomer" => false,
                "Mifel" => false,
                _ => true
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<RespuestaCuestionario> PostCuestionario(CuestionarioCompleto model)
        {
            //string porcentajeAdquisicion = GastosNotariales(model.gn1);
            //if (string.IsNullOrEmpty(porcentajeAdquisicion)) {
            //    throw new Exception("El porcentaje de adquisición no es valido.");
            //}
            Bancos listaBancos = null;

            string usoCredito = UsoCredito(model.uso_credito);
            if (string.IsNullOrEmpty(usoCredito))
                throw new Exception("Campo 'uso_credito' no valido.");

            if (ValidaPlazo(model.plazo_credito))
                throw new Exception("El plazo no puede ser menor a 5, en intervalos de 5 hasta llegar a 20.");


            if (model.uso_credito == "Obtener liquidez" && model.plazo_credito > 15)
                throw new Exception("La opción 'Obtener liquidez' para el campo 'uso_credito' solo puede ser <= a 15 años.");

            string mensajeEdad = ValidadEdad(model.edad, model.plazo_credito, model.uso_credito);
            if (!string.IsNullOrEmpty(mensajeEdad))
                throw new Exception(mensajeEdad);

            //"Solo admite 'Persona asalariada', 'Persona fisica con act. Empres. e independiente', 'Empresario' y 'Mixto', como tipo persona."
            string esUsted = EsUsted(model.tipo_persona);
            if (string.IsNullOrEmpty(esUsted))
                throw new Exception("Campo 'tipo_persona' no valido.");

            if (EntidadAfiliada(esUsted, model.afiliacion))
                throw new Exception("Campo 'afiliacion' no valido para este 'tipo_persona'.");

           if (UsarBeneficio(model.afiliacion, model.beneficio_afiliacion))
                throw new Exception("Campo 'beneficio_afiliacion' no valido para 'afiliacion'.");

            if (model.beneficio_afiliacion == "SI")
                model.ahorro_credito += model.monto_afiliacion;

            if(ConCoacreditado(model.con_coacreditado))
                throw new Exception("Campo 'con_coacreditado' no valido.");

            if (Coacreditado(model.quien))
                throw new Exception("Campo 'quien' no valido.");

            (bool, string) validaValorCredito = ValidaValorCredito(model.valor_credito);
            if (!validaValorCredito.Item1)
                throw new Exception(validaValorCredito.Item2);

            (bool, string) validaAhorroCredito = ValidaAhorroCredito(PorcentajeProyecto(model.uso_credito), model.valor_credito, model.ahorro_credito);
            if (!validaAhorroCredito.Item1)
                throw new Exception(validaAhorroCredito.Item2);

            if(ValidaBanco(model.banco))
                throw new Exception("Campo 'banco' no valido.");

            if (ValidaDemuestroIngresos(model.demuestro_ingresos))
                throw new Exception("Campo 'demuestro_ingresos' no valido.");

            if (model.con_coacreditado == "SI")
            {
                (bool, string) validaIngresoCoacreditado = ValidaIngresoBrutoCoacreditado(model.ingreso_coacreditado);
                if (!validaIngresoCoacreditado.Item1)
                    throw new Exception(validaIngresoCoacreditado.Item2);

                if (ValidaDemuestroIngresos(model.demuestro_ingresos_coa))
                    throw new Exception("Campo 'demuestro_ingresos_coa' no valido.");
            }
            else
            {
                model.demuestro_ingresos_coa = model.demuestro_ingresos;
            }

            (bool, string) validaIngreso = ValidaIngresoBruto(model.uso_credito, model.valor_credito, model.ahorro_credito, model.ingreso_bruto, model.ingreso_coacreditado, model.plazo_credito);
            if (!validaIngreso.Item1)
                throw new Exception(validaIngreso.Item2);

            if(ValidaGastosNotariales(model.gn1))
                throw new Exception("Campo 'gn1' no valido.");

            if (model.con_agente == "Si")
            {
                if (string.IsNullOrEmpty(model.nameAgent) && string.IsNullOrEmpty(model.emailAgent) && string.IsNullOrEmpty(model.realStateDevelopment) && string.IsNullOrEmpty(model.mobileAgent))
                    throw new Exception("Campos para agente no validos");
            }
            else
            {
                model.nameAgent = null;
                model.emailAgent = null;
                model.realStateDevelopment = null;
                model.mobileAgent = null;
            }

            //model.afiliacion = afiliacion;
            //model.beneficio_afiliacion = usarbeneficio;
            //model.con_coacreditado = conCoacreditado;
            //model.gn1 = porcentajeAdquisicion;
            model.tipo_persona = esUsted;
            model.uso_credito = usoCredito;
            model.gn2 = _constantesSettings.Liquidez;
            model.tile = _constantesSettings.Tiie;
            model.ejecutivo = _relacionClienteSettings.Ejecutivo;

            int cuestionarioId = await _cuestionarioData.AddCuestionario(model);
            if (cuestionarioId == 0)
                throw new Exception($"No se puede guardar el cuestionario correctamente.");
            
            model.idCuestionario = cuestionarioId;

            if (!model.conBuro)
            {
                listaBancos = await RegresaBancos(model);
                if (listaBancos == null)
                    throw new Exception($"No se pudo generar lalista de bancos.");

                Usuario usuario = await _usuarioData.GetClienteById(model.idCliente);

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

                bool sendMail = await _emailServices.EnviarEmail(usuario.mail, "COMPARATIVO DE CRÉDITO HIPOTECARIO.", MailText);

                if (!sendMail)
                    throw new Exception("No se pudo enviar el correo electronico, favor de comunicarse al area de sistemas.");

            }

            RespuestaCuestionario respuesta = new RespuestaCuestionario()
            {
                IdCuestionario = cuestionarioId,
                Bancos = listaBancos
            };
            return respuesta;
        }


        public async Task<Bancos> RegresaBancos(CuestionarioCompleto model)
        {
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
