using Broker.BusinessLogic.Interfaces;
using Broker.DataAccess.Interfaces;
using Broker.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Broker.BusinessLogic.Business
{
    public class DiagnosticadorBusiness : IDiagnosticadorBusiness
    {
        private readonly IDiagnosticadorData _diagnosticadorData;
        private readonly ICirculoCreditoData _circuloCreditoData;
        private readonly ICuestionarioData _cuestionarioData;
        private readonly IBancosData _bancosData;
        public DiagnosticadorBusiness(IDiagnosticadorData diagnosticadorData,
                                      ICirculoCreditoData circuloCreditoData,
                                      ICuestionarioData cuestionarioData,
                                      IBancosData bancosData)
        {
            _diagnosticadorData = diagnosticadorData;
            _circuloCreditoData = circuloCreditoData;
            _cuestionarioData = cuestionarioData;
            _bancosData = bancosData;
        }

        public async Task<Bancos> GetDiagnostico(CuestionarioCompleto model)
        {

            var cuestionario = await _cuestionarioData.GetCuestionarioByClienteId(model.idCliente, model.idCuestionario);
            if (cuestionario == null)
            {
                throw new Exception($"No se encontro ningún cuestionario con el id cliente { model.idCliente }.");
            }

            var listBancos = await _bancosData.GetListBancos();
            if (listBancos.Count() == 0)
            {
                throw new Exception($"No se puede obtener una lista de bancos.");
            }

            var bancos = await _diagnosticadorData.GetDiagnostico(cuestionario, listBancos);
            if (bancos.creciente.Count() == 0 && bancos.fijo.Count() == 0)
            {
                throw new Exception("Si tu nivel de endeudamiento es alto y/o tu comportamiento crediticio no es óptimo, NO IMPLICA UN RECHAZO DEFINITIVO y es necesario analizar tu caso en particular por uno de nuestros ejecutivos para determinar si es sujeto a aclaración. TE INVITAMOS A HACER UN COMPARATIVO SIN CONSULTAR TU BURO PARA QUE VEAS LAS MEJORES ALTERNATIVAS DE CREDITO DISPLONIBLES");
            }

            var buro = new Score();
            if (model.idBuro > 0)
            {
                buro = await _circuloCreditoData.GetBuroByBuroId(model.idBuro);
            }

            var listCreciente = bancos.creciente.ToList();
            var listFijo = bancos.fijo.ToList();

            string tablaCreciente = string.Empty;
            string tablaFijo = string.Empty;

            foreach (var creciente in listCreciente)
            {
                tablaCreciente = tablaCreciente + "<tr>";
                tablaCreciente = tablaCreciente + $"<td nowrap style='width:50px;'>{creciente.Producto}</td>";
                tablaCreciente = tablaCreciente + $"<td nowrap style='width:80px;'>{string.Format("${0:n}", Convert.ToDecimal(creciente.Enganche))}</td>";
                tablaCreciente = tablaCreciente + $"<td style='width:auto;'>{string.Format("${0:n}", Convert.ToDecimal(creciente.GastosInvestigacion))}</td>";
                tablaCreciente = tablaCreciente + $"<td style='width:auto;'>{string.Format("${0:n}", Convert.ToDecimal(creciente.ComisionApertura))}</td>";
                tablaCreciente = tablaCreciente + $"<td style='width:auto;'>{string.Format("${0:n}", Convert.ToDecimal(creciente.CostoAvaluo))}</td>";
                tablaCreciente = tablaCreciente + $"<td style='width:auto;'>{string.Format("${0:n}", Convert.ToDecimal(creciente.GastosNotariales))}</td>";
                tablaCreciente = tablaCreciente + $"<td nowrap style='width:80px;'>{string.Format("${0:n}", Convert.ToDecimal(creciente.PagoInicial))}</td>";
                tablaCreciente = tablaCreciente + $"<td nowrap style='width:80px;'>{string.Format("${0:n}", Convert.ToDecimal(creciente.PagoMensual))}</td>";
                tablaCreciente = tablaCreciente + "</tr>";
            }

            foreach (var fijo in bancos.fijo)
            {
                tablaFijo = tablaFijo + "<tr>";
                tablaFijo = tablaFijo + $"<td nowrap style='width:50px;'>{fijo.Producto}</td>";
                tablaFijo = tablaFijo + $"<td nowrap style='width:80px;'>{string.Format("${0:n}", Convert.ToDecimal(fijo.Enganche))}</td>";
                tablaFijo = tablaFijo + $"<td style='width:auto;'>{string.Format("${0:n}", Convert.ToDecimal(fijo.GastosInvestigacion))}</td>";
                tablaFijo = tablaFijo + $"<td style='width:auto;'>{string.Format("${0:n}", Convert.ToDecimal(fijo.ComisionApertura))}</td>";
                tablaFijo = tablaFijo + $"<td style='width:auto;'>{string.Format("${0:n}", Convert.ToDecimal(fijo.CostoAvaluo))}</td>";
                tablaFijo = tablaFijo + $"<td style='width:auto;'>{string.Format("${0:n}", Convert.ToDecimal(fijo.GastosNotariales))}</td>";
                tablaFijo = tablaFijo + $"<td nowrap style='width:80px;'>{string.Format("${0:n}", Convert.ToDecimal(fijo.PagoInicial))}</td>";
                tablaFijo = tablaFijo + $"<td nowrap style='width:80px;'>{string.Format("${0:n}", Convert.ToDecimal(fijo.PagoMensual))}</td>";
                tablaFijo = tablaFijo + "</tr>";
            }

            //string emailBody = parametros.buro == 0 ? File.ReadAllText(System.Web.HttpContext.Current.Server.MapPath("~/Html/Email/HtmlEmailDiagnosticador.html")) :
            //                                            File.ReadAllText(System.Web.HttpContext.Current.Server.MapPath("~/Html/Email/HtmlEmailPrecalifica.html"));
            //string html = parametros.buro == 0 ? File.ReadAllText(System.Web.HttpContext.Current.Server.MapPath("~/Html/Pdf/HtmlDiagnostico.html")) :
            //                                     File.ReadAllText(System.Web.HttpContext.Current.Server.MapPath("~/Html/Pdf/HtmlPrecalifica.html"));
            //string css = File.ReadAllText(System.Web.HttpContext.Current.Server.MapPath("~/Html/Css/bootstrap.min.css"));
            //string urlLogo = System.Web.HttpContext.Current.Server.MapPath("~/Html/Images/logoCreditekaMail.png");
            //string urlCss = System.Web.HttpContext.Current.Server.MapPath("~/Html/Css/bootstrap.min.css");
            //string logo = ImageToBase64(System.Web.HttpContext.Current.Server.MapPath("~/Html/Images/logoCreditekaMail.png"));
            //string asunto = parametros.buro == 0 ? "COMPARATIVO DE CRÉDITO HIPOTECARIO" : "PREAUTORIZACIÓN DE CREDITO HIPOTECARIO";

            //emailBody = emailBody.Replace("{logo}", logo);
            //emailBody = emailBody.Replace("{nombreCompleto}", parametros.NombreCompleto);
            //emailBody = emailBody.Replace("{fecha}", DateTime.Now.ToString("dd/MM/yyyy"));
            //html = html.Replace("{nombreCompleto}", parametros.NombreCompleto);
            //html = html.Replace("{bodyTableCreciente}", tablaCreciente);
            //html = html.Replace("{bodyTableFijo}", tablaFijo);
            //html = html.Replace("{fecha}", DateTime.Now.ToString("dd/MM/yyyy"));
            //html = html.Replace("{valorInmueble}", cuestionario.valorBien.ToString());
            //html = html.Replace("{importeCredito}", (cuestionario.valorBien - cuestionario.ahorro).ToString());
            //html = html.Replace("{plazoCredito}", cuestionario.plazoCredito.ToString());

            //var scoreFico = buro.Puntos < 500 ? System.Web.HttpContext.Current.Server.MapPath("~/Images/Score/fico_muymalo.png") :
            //                                (buro.Puntos > 500 && buro.Puntos <= 600) ? System.Web.HttpContext.Current.Server.MapPath("~/Images/Score/fico_malo.png") :
            //                                (buro.Puntos > 600 && buro.Puntos <= 650) ? System.Web.HttpContext.Current.Server.MapPath("~/Images/Score/fico_regular.png") :
            //                                (buro.Puntos > 650 && buro.Puntos <= 750) ? System.Web.HttpContext.Current.Server.MapPath("~/Images/Score/fico_bueno.png") :
            //                                buro.Puntos > 750 ? System.Web.HttpContext.Current.Server.MapPath("~/Images/Score/fico_muybueno.png") : "";
            //var tag = buro.Puntos < 500 ? "Bajo" :
            //                                (buro.Puntos > 500 && buro.Puntos <= 600) ? "Regular" :
            //                                (buro.Puntos > 600 && buro.Puntos <= 650) ? "Bueno" :
            //                                (buro.Puntos > 650 && buro.Puntos <= 750) ? "Muy Bueno" :
            //                                buro.Puntos > 750 ? "Excelente" : "";

            //html = html.Replace("{umbral}", scoreFico);
            //html = html.Replace("{min}", "0");
            //html = html.Replace("{max}", "800");
            //html = html.Replace("{tag}", tag);

            //html = html.Replace("{puntos}", buro.Puntos.ToString());
            //html = html.Replace("{buroIngresoDeclarado}", (cuestionario.brutoMensual + cuestionario.brutoCoacreditado).ToString());
            //html = html.Replace("{buroPagoMensual}", buro.PagoMensual.ToString());
            //html = html.Replace("{buroCapacidadPago}", buro.CapacidadPago.ToString());
            //html = html.Replace("{buroNivelEndeudamiento}", buro.Endeudamiento.ToString());
            //html = html.Replace("{buroComportamiento}", buro.Comportamiento.ToString());

            //var url = GetPdf("Diagnosticador", "Diagnostico", @html, @css, urlLogo);
            //if (string.IsNullOrEmpty(url))
            //{
            //    throw new Exception("No se pudo generar el pdf de la simulacón del usuario.");
            //}

            //var emial = EmailData.EnviaEmail(parametros.EmailEntrante, parametros.EmailSaliente, parametros.ServidorSalienteSmtp, parametros.PuertoDeServidorSaliente, parametros.ContrasenaEmailSaliente, asunto, emailBody, url, urlLogo, urlCss);
            //if (!emial)
            //{
            //    throw new Exception("No se pudo enviar el diagnostico al cliente.");
            //}

            return bancos;
        }
    }
}
