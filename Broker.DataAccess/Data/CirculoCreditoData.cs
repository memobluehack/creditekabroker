using Broker.DataAccess.Dapper;
using Broker.DataAccess.Interfaces;
using Broker.Models;
using Dapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Broker.DataAccess.Data
{
    public class CirculoCreditoData : ICirculoCreditoData
    {
        private readonly DapperContext _context;
        public CirculoCreditoData(DapperContext context)
        {
            _context = context;
        }
        public async Task<bool> AddBuro(Buro model)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("sNombreScore", model.NombreScore);
            parameters.Add("sCodigo", model.Codigo);
            parameters.Add("sValor", model.Valor);
            parameters.Add("sRazon1", model.Razon1);
            parameters.Add("sRazon2", model.Razon2);
            parameters.Add("sRazon3", model.Razon3);
            parameters.Add("sRazon4", model.Razon4);
            parameters.Add("sError", model.Error);
            parameters.Add("Puntos", model.Puntos);
            parameters.Add("PagoMensual", model.PagoMensual);
            parameters.Add("CapacidadPago", model.CapacidadPago);
            parameters.Add("Endeudamiento", model.Endeudamiento);
            parameters.Add("Comportamiento", model.Comportamiento);
            parameters.Add("buroId", model.BuroId);
            return await _context.ExecuteAsync("UpdateBuroCompleto", parameters) > 0;
        }

        public async Task<Buro> GetBuroCompletoByBuroId(int buroId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("buroId", buroId);
            return await _context.GetAsync<Buro>("GetBuroCompletoByBuroId", parameters);
        }

        public async Task<string> GetReporteBuro(Consulta consulta, int buroId)
        {
            string xml = string.Empty;

            XmlDocument xmlConsulta = JsonConvert.DeserializeXmlNode(JsonConvert.SerializeObject(consulta), "Consulta");

            // Create an XML declaration. 
            XmlDeclaration xmldecl;
            xmldecl = xmlConsulta.CreateXmlDeclaration("1.0", "ISO-8859-1", null);
            XmlElement root = xmlConsulta.DocumentElement;
            xmlConsulta.InsertBefore(xmldecl, root);

            XmlNode cuentas = xmlConsulta.SelectSingleNode("/Consulta/Personas/Persona/Cuentas");
            cuentas.ParentNode.RemoveChild(cuentas);
            XmlNode scores = xmlConsulta.SelectSingleNode("/Consulta/Personas/Persona/Scores");
            scores.ParentNode.RemoveChild(scores);

            using (CirculoCreditoWS.CirculoCreditoClient client = new CirculoCreditoWS.CirculoCreditoClient())
            {
                NetworkCredential credential = new NetworkCredential();
                credential.Domain = "MicrosftAccount";
                credential.UserName = "administrator";
                credential.Password = "!QWG,?bqk7^1cn4";

                BasicHttpBinding httpBinding = new BasicHttpBinding();
                httpBinding.MaxReceivedMessageSize = Int32.MaxValue;
                httpBinding.MaxBufferSize = Int32.MaxValue;
                client.ClientCredentials.Windows.ClientCredential = credential;
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                if (await PutXmlEntrada(buroId, xmlConsulta.OuterXml.ToString()))
                {
                    xml = await client.GenerarReporteCCAsync(xmlConsulta.OuterXml);
                    //xml = "<?xml version=\"1.0\" encoding = \"ISO-8859-1\"?><Respuesta xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:noNamespaceSchemaLocation=\"/Respuesta.xsd\"><Personas><Persona><Encabezado><FolioConsultaOtorgante>CreditekaMexico01</FolioConsultaOtorgante><ClaveOtorgante>0025871028</ClaveOtorgante><ExpedienteEncontrado>1</ExpedienteEncontrado><FolioConsulta>970441943</FolioConsulta></Encabezado><Nombre><ApellidoPaterno>TERRON</ApellidoPaterno><ApellidoMaterno>GARCIA</ApellidoMaterno><ApellidoAdicional></ApellidoAdicional><Nombres>EDY DANIEL</Nombres><FechaNacimiento>1993-11-18</FechaNacimiento><RFC>TEGE931118</RFC><CURP></CURP><Nacionalidad>MX</Nacionalidad><Residencia>5</Residencia><EstadoCivil></EstadoCivil><Sexo></Sexo><ClaveElectorIFE></ClaveElectorIFE><NumeroDependientes>0</NumeroDependientes><FechaDefuncion></FechaDefuncion></Nombre><Domicilios><Domicilio><Direccion>NORTE 10 823 14</Direccion><ColoniaPoblacion>concepción</ColoniaPoblacion><DelegacionMunicipio>VALLE DE CHALCO SOLIDARIDAD</DelegacionMunicipio><Ciudad>VALLE DE CHALCO SOLIDARIDAD</Ciudad><Estado>MEX</Estado><CP>56615</CP><FechaResidencia>2022-07-03</FechaResidencia><NumeroTelefono></NumeroTelefono><TipoDomicilio></TipoDomicilio><TipoAsentamiento></TipoAsentamiento><FechaRegistroDomicilio>2022-07-03</FechaRegistroDomicilio></Domicilio><Domicilio><Direccion>NTE 10 823</Direccion><ColoniaPoblacion>CONCEPCION</ColoniaPoblacion><DelegacionMunicipio>VA DE CHALCO SOLIDARIDAD</DelegacionMunicipio><Ciudad></Ciudad><Estado>MEX</Estado><CP>56615</CP><FechaResidencia>2022-06-15</FechaResidencia><NumeroTelefono></NumeroTelefono><TipoDomicilio></TipoDomicilio><TipoAsentamiento>0</TipoAsentamiento><FechaRegistroDomicilio>2022-06-15</FechaRegistroDomicilio></Domicilio><Domicilio><Direccion>NTE 10 823</Direccion><ColoniaPoblacion>CONCEPCION</ColoniaPoblacion><DelegacionMunicipio>VA DE CHALCO SOLIDARIDAD</DelegacionMunicipio><Ciudad></Ciudad><Estado>MEX</Estado><CP>56615</CP><FechaResidencia>2022-06-15</FechaResidencia><NumeroTelefono></NumeroTelefono><TipoDomicilio></TipoDomicilio><TipoAsentamiento>0</TipoAsentamiento><FechaRegistroDomicilio>2022-06-15</FechaRegistroDomicilio></Domicilio></Domicilios><Empleos></Empleos><Mensajes><Mensaje><TipoMensaje>2</TipoMensaje><Leyenda>1</Leyenda></Mensaje></Mensajes><Cuentas><Cuenta><FechaActualizacion>2022-06-16</FechaActualizacion><RegistroImpugnado>0</RegistroImpugnado><ClaveOtorgante></ClaveOtorgante><NombreOtorgante>BANCO</NombreOtorgante><CuentaActual></CuentaActual><TipoResponsabilidad>I</TipoResponsabilidad><TipoCuenta>R</TipoCuenta><TipoCredito>TC</TipoCredito><ClaveUnidadMonetaria>MX</ClaveUnidadMonetaria><ValorActivoValuacion></ValorActivoValuacion><NumeroPagos></NumeroPagos><FrecuenciaPagos>M</FrecuenciaPagos><MontoPagar>530</MontoPagar><FechaAperturaCuenta>2020-03-18</FechaAperturaCuenta><FechaUltimoPago>2022-06-08</FechaUltimoPago><FechaUltimaCompra>2022-06-07</FechaUltimaCompra><FechaCierreCuenta></FechaCierreCuenta><FechaReporte>2022-06-10</FechaReporte><UltimaFechaSaldoCero></UltimaFechaSaldoCero><Garantia></Garantia><CreditoMaximo>28340</CreditoMaximo><SaldoActual>30782</SaldoActual><LimiteCredito>42000</LimiteCredito><SaldoVencido>0</SaldoVencido><NumeroPagosVencidos>0</NumeroPagosVencidos><PagoActual> V</PagoActual><HistoricoPagos> V V V V V V V V V V V V V V V V-- V V------------</HistoricoPagos><FechaRecienteHistoricoPagos></FechaRecienteHistoricoPagos><FechaAntiguaHistoricoPagos></FechaAntiguaHistoricoPagos><ClavePrevencion>IA</ClavePrevencion><TotalPagosReportados></TotalPagosReportados><PeorAtraso>00</PeorAtraso><FechaPeorAtraso></FechaPeorAtraso><SaldoVencidoPeorAtraso>0</SaldoVencidoPeorAtraso></Cuenta><Cuenta><FechaActualizacion>2022-06-10</FechaActualizacion><RegistroImpugnado>0</RegistroImpugnado><ClaveOtorgante></ClaveOtorgante><NombreOtorgante>BANCO</NombreOtorgante><CuentaActual></CuentaActual><TipoResponsabilidad>I</TipoResponsabilidad><TipoCuenta>F</TipoCuenta><TipoCredito>PP</TipoCredito><ClaveUnidadMonetaria>MX</ClaveUnidadMonetaria><ValorActivoValuacion></ValorActivoValuacion><NumeroPagos>24</NumeroPagos><FrecuenciaPagos>M</FrecuenciaPagos><MontoPagar>5243</MontoPagar><FechaAperturaCuenta>2021-07-05</FechaAperturaCuenta><FechaUltimoPago>2022-05-30</FechaUltimoPago><FechaUltimaCompra>2021-07-05</FechaUltimaCompra><FechaCierreCuenta></FechaCierreCuenta><FechaReporte>2022-05-31</FechaReporte><UltimaFechaSaldoCero></UltimaFechaSaldoCero><Garantia></Garantia><CreditoMaximo>83500</CreditoMaximo><SaldoActual>51874</SaldoActual><LimiteCredito>0</LimiteCredito><SaldoVencido>0</SaldoVencido><NumeroPagosVencidos>0</NumeroPagosVencidos><PagoActual> V</PagoActual><HistoricoPagos> V V V V V V V V V V V-- V</HistoricoPagos><FechaRecienteHistoricoPagos></FechaRecienteHistoricoPagos><FechaAntiguaHistoricoPagos></FechaAntiguaHistoricoPagos><ClavePrevencion></ClavePrevencion><TotalPagosReportados></TotalPagosReportados><PeorAtraso>00</PeorAtraso><FechaPeorAtraso></FechaPeorAtraso><SaldoVencidoPeorAtraso>0</SaldoVencidoPeorAtraso></Cuenta></Cuentas><ConsultasEfectuadas><ConsultaEfectuada><FechaConsulta>2022-07-03</FechaConsulta><ClaveOtorgante></ClaveOtorgante><NombreOtorgante>CREDITEKA</NombreOtorgante><TipoCredito>E</TipoCredito><ClaveUnidadMonetaria>MX</ClaveUnidadMonetaria><ImporteCredito>1</ImporteCredito><TipoResponsabilidad></TipoResponsabilidad></ConsultaEfectuada><ConsultaEfectuada><FechaConsulta>2022-06-15</FechaConsulta><ClaveOtorgante></ClaveOtorgante><NombreOtorgante>SIC</NombreOtorgante><TipoCredito>F</TipoCredito><ClaveUnidadMonetaria>MX</ClaveUnidadMonetaria><ImporteCredito>0</ImporteCredito><TipoResponsabilidad></TipoResponsabilidad></ConsultaEfectuada><ConsultaEfectuada><FechaConsulta>2022-04-06</FechaConsulta><ClaveOtorgante></ClaveOtorgante><NombreOtorgante>CREDITEKA</NombreOtorgante><TipoCredito>E</TipoCredito><ClaveUnidadMonetaria>MX</ClaveUnidadMonetaria><ImporteCredito>1</ImporteCredito><TipoResponsabilidad></TipoResponsabilidad></ConsultaEfectuada><ConsultaEfectuada><FechaConsulta>2021-11-23</FechaConsulta><ClaveOtorgante></ClaveOtorgante><NombreOtorgante>CREDITEKA</NombreOtorgante><TipoCredito>E</TipoCredito><ClaveUnidadMonetaria>MX</ClaveUnidadMonetaria><ImporteCredito>1</ImporteCredito><TipoResponsabilidad></TipoResponsabilidad></ConsultaEfectuada><ConsultaEfectuada><FechaConsulta>2021-11-16</FechaConsulta><ClaveOtorgante></ClaveOtorgante><NombreOtorgante>CREDITEKA</NombreOtorgante><TipoCredito>E</TipoCredito><ClaveUnidadMonetaria>MX</ClaveUnidadMonetaria><ImporteCredito>1</ImporteCredito><TipoResponsabilidad></TipoResponsabilidad></ConsultaEfectuada><ConsultaEfectuada><FechaConsulta>2021-07-05</FechaConsulta><ClaveOtorgante></ClaveOtorgante><NombreOtorgante>SIC</NombreOtorgante><TipoCredito>F</TipoCredito><ClaveUnidadMonetaria>MX</ClaveUnidadMonetaria><ImporteCredito>0</ImporteCredito><TipoResponsabilidad></TipoResponsabilidad></ConsultaEfectuada><ConsultaEfectuada><FechaConsulta>2021-06-15</FechaConsulta><ClaveOtorgante></ClaveOtorgante><NombreOtorgante>SIC</NombreOtorgante><TipoCredito>F</TipoCredito><ClaveUnidadMonetaria>MX</ClaveUnidadMonetaria><ImporteCredito>0</ImporteCredito><TipoResponsabilidad></TipoResponsabilidad></ConsultaEfectuada><ConsultaEfectuada><FechaConsulta>2021-05-26</FechaConsulta><ClaveOtorgante></ClaveOtorgante><NombreOtorgante>CREDITEKA</NombreOtorgante><TipoCredito>E</TipoCredito><ClaveUnidadMonetaria>MX</ClaveUnidadMonetaria><ImporteCredito>1</ImporteCredito><TipoResponsabilidad></TipoResponsabilidad></ConsultaEfectuada><ConsultaEfectuada><FechaConsulta>2021-04-26</FechaConsulta><ClaveOtorgante></ClaveOtorgante><NombreOtorgante>CREDITEKA</NombreOtorgante><TipoCredito>E</TipoCredito><ClaveUnidadMonetaria>MX</ClaveUnidadMonetaria><ImporteCredito>1</ImporteCredito><TipoResponsabilidad></TipoResponsabilidad></ConsultaEfectuada><ConsultaEfectuada><FechaConsulta>2020-08-11</FechaConsulta><ClaveOtorgante></ClaveOtorgante><NombreOtorgante>CREDITEKA</NombreOtorgante><TipoCredito>E</TipoCredito><ClaveUnidadMonetaria>MX</ClaveUnidadMonetaria><ImporteCredito>1</ImporteCredito><TipoResponsabilidad></TipoResponsabilidad></ConsultaEfectuada><ConsultaEfectuada><FechaConsulta>2020-08-07</FechaConsulta><ClaveOtorgante></ClaveOtorgante><NombreOtorgante>CREDITEKA</NombreOtorgante><TipoCredito>E</TipoCredito><ClaveUnidadMonetaria>MX</ClaveUnidadMonetaria><ImporteCredito>1</ImporteCredito><TipoResponsabilidad></TipoResponsabilidad></ConsultaEfectuada><ConsultaEfectuada><FechaConsulta>2020-07-31</FechaConsulta><ClaveOtorgante></ClaveOtorgante><NombreOtorgante>CREDITEKA</NombreOtorgante><TipoCredito>E</TipoCredito><ClaveUnidadMonetaria>MX</ClaveUnidadMonetaria><ImporteCredito>1</ImporteCredito><TipoResponsabilidad></TipoResponsabilidad></ConsultaEfectuada><ConsultaEfectuada><FechaConsulta>2020-07-30</FechaConsulta><ClaveOtorgante></ClaveOtorgante><NombreOtorgante>CREDITEKA</NombreOtorgante><TipoCredito>E</TipoCredito><ClaveUnidadMonetaria>MX</ClaveUnidadMonetaria><ImporteCredito>1</ImporteCredito><TipoResponsabilidad></TipoResponsabilidad></ConsultaEfectuada><ConsultaEfectuada><FechaConsulta>2022-06-15</FechaConsulta><ClaveOtorgante></ClaveOtorgante><NombreOtorgante>CONSUMIDOR FINAL</NombreOtorgante><TipoCredito>NC</TipoCredito><ClaveUnidadMonetaria></ClaveUnidadMonetaria><ImporteCredito>0</ImporteCredito><TipoResponsabilidad>I</TipoResponsabilidad></ConsultaEfectuada><ConsultaEfectuada><FechaConsulta>2021-07-05</FechaConsulta><ClaveOtorgante></ClaveOtorgante><NombreOtorgante>BANCO</NombreOtorgante><TipoCredito>TC</TipoCredito><ClaveUnidadMonetaria></ClaveUnidadMonetaria><ImporteCredito>0</ImporteCredito><TipoResponsabilidad>I</TipoResponsabilidad></ConsultaEfectuada><ConsultaEfectuada><FechaConsulta>2021-06-15</FechaConsulta><ClaveOtorgante></ClaveOtorgante><NombreOtorgante>CONSUMIDOR FINAL</NombreOtorgante><TipoCredito>NC</TipoCredito><ClaveUnidadMonetaria></ClaveUnidadMonetaria><ImporteCredito>0</ImporteCredito><TipoResponsabilidad>I</TipoResponsabilidad></ConsultaEfectuada><ConsultaEfectuada><FechaConsulta>2020-07-13</FechaConsulta><ClaveOtorgante></ClaveOtorgante><NombreOtorgante>AUTOMOTRIZ</NombreOtorgante><TipoCredito>CA</TipoCredito><ClaveUnidadMonetaria></ClaveUnidadMonetaria><ImporteCredito>0</ImporteCredito><TipoResponsabilidad>I</TipoResponsabilidad></ConsultaEfectuada></ConsultasEfectuadas><DeclaracionesConsumidor></DeclaracionesConsumidor><Scores><Score><NombreScore>FICO</NombreScore><Codigo>26</Codigo><Valor>587</Valor><Razon1>E2</Razon1><Razon2>P6</Razon2><Razon3>J0</Razon3><Razon4>E0</Razon4><Error>0</Error></Score></Scores></Persona></Personas></Respuesta>";
                    if (!string.IsNullOrEmpty(xml))
                        if (!await PutXmlBuro(buroId, xml))
                            throw new Exception("Algo salió mal insertar el xml de respuesta.");

                }
                else
                {
                    throw new Exception("Algo salió mal insertar el xml de consulta.");
                }
            }

            return xml;
        }

        public async Task<bool> GetValidaBuro(int buroId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("buroId", buroId);
            return await _context.GetAsync<int>("GetValidaBuro", parameters) > 0;
        }

        public async Task<bool> PutXmlBuro(int buroId, string xml)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("buroId", buroId);
            parameters.Add("xmlBuro", xml);
            return await _context.ExecuteAsync("PutXmlBuro", parameters) > 0;
        }

        public async Task<bool> PutXmlEntrada(int buroId, string xml)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("buroId", buroId);
            parameters.Add("xmlEntrada", xml);
            return await _context.ExecuteAsync("PutXmlEntrada", parameters) > 0;
        }
    }
}
