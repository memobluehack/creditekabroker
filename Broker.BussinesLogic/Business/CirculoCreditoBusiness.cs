using Broker.BusinessLogic.Interfaces;
using Broker.BusinessLogic.Utilities;
using Broker.DataAccess.Interfaces;
using Broker.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Broker.BusinessLogic.Business
{
    public class CirculoCreditoBusiness : ICirculoCreditoBusiness
    {
        private readonly ICirculoCreditoData _circuloCreditoData;
        private readonly INumeroNipData _numeroNipData;
        public CirculoCreditoBusiness(ICirculoCreditoData circuloCreditoData,
                                        INumeroNipData numeroNipData)
        {
            _circuloCreditoData = circuloCreditoData;
            _numeroNipData = numeroNipData;
        }

        public async Task<Score> GetReporteCC(ReporteBuro reporte)
        {
            var response = new Score();
            var score = new Score();
            var item = new Respuesta();
            var buro = new Buro();
            //using (TransactionScope scope = new TransactionScope())
            //{
            var vburo = _circuloCreditoData.GetValidaBuro(reporte.idBuro);
            if (vburo.Equals(0))
            {
                var xml = await _circuloCreditoData.GetReporteBuro(reporte.consulta, reporte.idBuro);
                if (string.IsNullOrEmpty(xml))
                {
                    throw new Exception("Algo salió mal al consultar el Buro.");
                }
                //var pXml = CirculoCreditoData.PutXmlBuro(score.idBuro, xml);
                //if (pXml)
                //{
                item = Helpers.ValidaXML(xml);

                var puntos = Convert.ToInt32(item.Personas.Persona.Scores.Score[0].Valor);
                if (puntos.Equals(0))
                    throw new Exception("Por algún dato incorrecto nos fue imposible consultar tu Buró de Crédito lo que nos impide procesar tu Preautorización, un ejecutivo se comunicará contigo para apoyarte con la misma. Mientras tanto te invitamos a obtener un comparativo de alternativas existentes en el mercado para ti llenando el cuestionario y respondiendo NO en la pregunta si 'deseas se consulte tu Buro de Crédito ahora'");

                var cuenta = item.Personas.Persona.Cuentas.Cuenta;
                if (cuenta is null)
                    throw new Exception("Por algún dato incorrecto nos fue imposible consultar tu Buró de Crédito lo que nos impide procesar tu Preautorización, un ejecutivo se comunicará contigo para apoyarte con la misma. Mientras tanto te invitamos a obtener un comparativo de alternativas existentes en el mercado para ti llenando el cuestionario y respondiendo NO en la pregunta si 'deseas se consulte tu Buro de Crédito ahora'");

                decimal deuda = 0;
                int comportamiento = 0;
                foreach (var c in cuenta)
                {
                    //deuda = deuda + Convert.ToDecimal(c.MontoPagar) + Convert.ToDecimal(c.SaldoVencido) + Convert.ToDecimal(c.SaldoVencidoPeorAtraso);
                    deuda = deuda + Convert.ToDecimal(c.MontoPagar);
                    if (c.PagoActual != " V")
                    {
                        if (c.PagoActual != "--")
                            comportamiento++;
                    }

                }

                //deuda = cuenta.BanderaPagoActual == "Cuenta Vigente, Pago Puntual" ? Convert.ToDecimal(cuenta.MontoPagar) + Convert.ToDecimal(cuenta.SaldoVencido) + Convert.ToDecimal(cuenta.SaldoVencidoPeorAtraso) : 0;
                var capacidadPago = (Convert.ToDecimal(reporte.brutoMensual) * Convert.ToDecimal(reporte.constCapacidadPago)) - Math.Abs(Convert.ToDecimal(deuda));
                var nivelEndeudamiento = Math.Round((deuda * 100) / reporte.montoDeclarado, 0);
                //var comportamiento = cuenta.BanderaPagoActual == "Cuenta Vigente, Pago Puntual" ? 0 : 1;
                var scores = item.Personas.Persona.Scores.Score;
                foreach (var scr in scores)
                {
                    //scr.idCliente = reporte.idCliente;
                    //scr.idBuro = reporte.idBuro;
                    Buro model = new Buro()
                    {
                        NombreScore = scr.NombreScore,
                        Codigo = scr.Codigo,
                        Valor = scr.Valor,
                        Razon1 = scr.Razon1,
                        Razon2 = scr.Razon2,
                        Razon3 = scr.Razon3,
                        Razon4 = scr.Razon4,
                        Error = scr.Error
                    };
                    var respuesta = await _circuloCreditoData.AddBuro(model);
                    if (!respuesta)
                    {
                        throw new Exception("Algo salió al guardar el Buro.");
                    }
                }
                //score.idBuro = reporte.idBuro;
                //score.Puntos = puntos;
                //score.PagoMensual = deuda;
                //score.CapacidadPago = capacidadPago;
                //score.Endeudamiento = Convert.ToInt32(nivelEndeudamiento);
                //score.Comportamiento = comportamiento;
                //score.idCliente = reporte.idCliente;

                var bdeuda = await _circuloCreditoData.UpdateBuroDeuda(buro);
                if (!bdeuda)
                {
                    throw new Exception("Algo salió mal al modificar los datos del buro.");
                }
                //}
                //else
                //{
                //    throw new Exception($"No se pudo actualizar el xml del buro de crédito.");
                //}
            }
            else
            {
                score = await _circuloCreditoData.GetBuroByBuroId(reporte.idBuro);
                if (score == null)
                {
                    throw new Exception($"No se pudo obtener información del buro de este cliente.");
                }
                //var capacidadPago = (Convert.ToDecimal(reporte.brutoMensual) * Convert.ToDecimal(reporte.constCapacidadPago)) - Math.Abs(Convert.ToDecimal(score.PagoMensual));
                //var nivelEndeudamiento = Math.Round((score.PagoMensual * 100) / reporte.montoDeclarado, 0);
                //score.CapacidadPago = capacidadPago;
                //score.Endeudamiento = Convert.ToInt32(nivelEndeudamiento);
            }
            return response;
        }
        
        public async Task<bool> UpdateBuroDeuda(Buro model)
        {
            return await _circuloCreditoData.UpdateBuroDeuda(model);
        }
    }
}
