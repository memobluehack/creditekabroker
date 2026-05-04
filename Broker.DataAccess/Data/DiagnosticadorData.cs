using Broker.DataAccess.Dapper;
using Broker.DataAccess.Interfaces;
using Broker.Models;
using Dapper;
using DiagnosticadorWS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace Broker.DataAccess.Data
{
    public class DiagnosticadorData : IDiagnosticadorData
    {
        public readonly string serviceUrl = "http://107.161.67.177:999/Diagnosticar.asmx";
        private readonly EndpointAddress endPointAddress;
        private readonly BasicHttpBinding  basicHttpBinding;
        private readonly DapperContext _context;
        public DiagnosticadorData(DapperContext context)
        {
            endPointAddress = new EndpointAddress(serviceUrl);
            basicHttpBinding = new BasicHttpBinding(endPointAddress.Uri.Scheme.ToLower() == "http" ?
                BasicHttpSecurityMode.None : BasicHttpSecurityMode.Transport);
            basicHttpBinding.OpenTimeout = TimeSpan.MaxValue;
            basicHttpBinding.CloseTimeout = TimeSpan.MaxValue;
            basicHttpBinding.ReceiveTimeout = TimeSpan.MaxValue;
            basicHttpBinding.SendTimeout = TimeSpan.MaxValue;
            _context = context;
        }

        public async Task<DiagnosticarSoapClient> GetInstanceAsync() {
            return await Task.Run(() => new DiagnosticarSoapClient(basicHttpBinding, endPointAddress));
        }

        public async Task<int> AddOpcionesPerfiladorByCuestionario(Instrumento model)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("opProducto", model.Producto);
            parameters.Add("opEnganche", model.Enganche);
            parameters.Add("opGastosInv", model.GastosInvestigacion);
            parameters.Add("opComApertura", model.ComisionApertura);
            parameters.Add("opAvaluo", model.CostoAvaluo);
            parameters.Add("opGtosNotariales", model.GastosNotariales);
            parameters.Add("opPagoInicial", model.PagoInicial);
            parameters.Add("opComAdmin", model.ComisionAdmin);
            parameters.Add("opPagoMenIni", model.PagoMensual);
            parameters.Add("opPrestamoMax", model.PrestamoMax);
            parameters.Add("opTasa", model.Tasa);
            parameters.Add("opPago", model.Pago);
            parameters.Add("opEsquema", model.Esquema);
            parameters.Add("opIdCuestionario", model.CuestionarioId);
            return await _context.Insert("AddOpcionesPerfiladorByCuestionario", parameters);
        }

        public async Task<Bancos> GetDiagnostico(CuestionarioCompleto model, IEnumerable<Banco> listBancos)
        {
            List<string> results;
            var bancos = new Bancos();
            using (var client = await GetInstanceAsync())
            {
                results = client.Cuestionario(model.edad, model.uso_credito, model.tipo_persona, model.afiliacion,
                        model.beneficio_afiliacion, model.con_coacreditado, model.quien, model.valor_credito, model.ahorro_credito, model.monto_mens_cred, model.ingreso_bruto,
                         model.ingreso_coacreditado, model.demuestro_ingresos, model.demuestro_ingresos_coa, model.plazo_credito.ToString(), model.banco,
                         model.gn1, model.gn2, model.tile);
            }

            int count = 0;
            var listElemnt = new List<Instrumento>();
            var element = new Instrumento();
            ////var listBancos = new List<string>() {
            ////"Banorte","Santander","HSBC","ScotiaBank","Inbursa","Afirme","Vepormas","Banregio","Sura","Banamex"
            ////};

            for (var i = 0; i < results.Count; i++)
            {
                if (count > 12) { count = 0; element = new Instrumento(); }
                if (count <= 12)
                {
                    if (count == 0)
                    {
                        element.Producto = results[i];
                    }
                    if (count == 1)
                    {
                        element.Enganche = Decimal.Round(Convert.ToDecimal(results[i]), 2);
                    }
                    if (count == 2)
                    {
                        element.GastosInvestigacion = Decimal.Round(Convert.ToDecimal(results[i]), 2);
                    }
                    if (count == 3)
                    {
                        element.ComisionApertura = Decimal.Round(Convert.ToDecimal(results[i]), 2);
                    }
                    if (count == 4)
                    {
                        element.CostoAvaluo = Decimal.Round(Convert.ToDecimal(results[i]), 2);
                    }
                    if (count == 5)
                    {
                        element.GastosNotariales = Decimal.Round(Convert.ToDecimal(results[i]), 2);
                    }
                    if (count == 6)
                    {
                        element.PagoInicial = Decimal.Round(Convert.ToDecimal(results[i]), 2);
                    }
                    if (count == 7)
                    {
                        element.ComisionAdmin = Decimal.Round(Convert.ToDecimal(results[i]), 2);
                    }
                    if (count == 8)
                    {
                        element.PagoMensual = Decimal.Round(Convert.ToDecimal(results[i]), 2);
                    }
                    if (count == 9)
                    {
                        element.PrestamoMax = Decimal.Round(Convert.ToDecimal(results[i]), 2);
                    }
                    if (count == 10)
                    {
                        element.Tasa = results[i];
                    }
                    if (count == 11)
                    {
                        element.Pago = results[i];
                    }
                    if (count == 12)
                    {
                        element.Esquema = results[i];
                        listElemnt.Add(element);
                    }

                    count = count + 1;

                }
            }

            var fijo = listElemnt.Where(x => x.Pago == "Fijo").ToList();
            var creciente = listElemnt.Where(x => x.Pago != "Fijo").ToList();



            bancos.fijo = fijo;
            bancos.creciente = creciente;

            foreach (var cr in bancos.creciente)
            {
                cr.CuestionarioId = model.idCuestionario;
                _ = AddOpcionesPerfiladorByCuestionario(cr);
            }

            foreach (var fj in bancos.fijo)
            {
                fj.CuestionarioId = model.idCuestionario;
                _ = AddOpcionesPerfiladorByCuestionario(fj);
            }

            bancos.creciente = GetBancos(listBancos.ToList(), creciente).OrderBy(x => x.Producto).Take(9).ToList();
            bancos.fijo = GetBancos(listBancos.ToList(), fijo).OrderBy(x => x.Producto).Take(9).ToList();

            return bancos;
        }

        private static List<Instrumento> GetBancos(List<Banco> listaBancos, List<Instrumento> listaDiagnosticador)
        {
            var elementsFinal = new List<Instrumento>();
            foreach (var banco in listaBancos)
            {
                var elements = new List<Instrumento>();
                foreach (var diagnostico in listaDiagnosticador.Where(x => x.Producto.ToUpper().Split(' ').First().Contains(banco.nombre.ToUpper())))
                {
                    //diagnostico.ProductoNombre = banco.nombre;
                    //diagnostico.Producto = banco.alias;
                    elements.Add(diagnostico);
                }

                if (elements.Count() > 0)
                {
                    var pagoMensual = elements.Select(x => x.PagoMensual).Min();

                    var contador = elements.Where(x => x.PagoMensual == pagoMensual).Count();

                    var pagoInicial = contador > 1 ? elements.Where(x => x.PagoMensual == pagoMensual).Select(x => x.PagoInicial).Min() : 0;

                    var final = pagoInicial > 0 ? elements.Where(x => x.PagoMensual == pagoMensual && x.PagoInicial == pagoInicial).FirstOrDefault() : elements.Where(x => x.PagoMensual == pagoMensual).FirstOrDefault();

                    elementsFinal.Add(final);
                }
            }

            return elementsFinal;
        }
    }
}
