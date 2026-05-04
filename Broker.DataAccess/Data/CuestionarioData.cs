using Broker.DataAccess.Dapper;
using Broker.DataAccess.Interfaces;
using Broker.Models;
using Dapper;
using System.Threading.Tasks;

namespace Broker.DataAccess.Data
{
    public class CuestionarioData : ICuestionarioData
    {
        private readonly DapperContext _context;
        public CuestionarioData(DapperContext context)
        {
            _context = context;
        }

        public async Task<int> AddCuestionario(CuestionarioCompleto model)
        {
            DynamicParameters parameters =  new DynamicParameters();
            parameters.Add("cEdad", model.edad);
            parameters.Add("cUsoCredito", model.uso_credito);
            parameters.Add("cTipoPersona", model.tipo_persona);
            parameters.Add("cNombreAgente", model.nameAgent);
            parameters.Add("cEmailAgente", model.emailAgent);
            parameters.Add("cDesInmobiliario", model.realStateDevelopment);
            parameters.Add("cCelAgente", model.mobileAgent);
            parameters.Add("cAfiliacion", model.afiliacion);
            parameters.Add("cBeneficioAfiliacion", model.beneficio_afiliacion);
            parameters.Add("cConCoacreditado", model.con_coacreditado);
            parameters.Add("cQuien", model.quien);
            parameters.Add("cValorCredito", model.valor_credito);
            parameters.Add("cAhorroCredito", model.ahorro_credito);
            parameters.Add("cMontoMensual", model.monto_mens_cred);
            parameters.Add("cIngresoBruto", model.ingreso_bruto);
            parameters.Add("cIngresoCoaCreditado", model.ingreso_coacreditado);
            parameters.Add("cDemuestroIngresos", model.demuestro_ingresos);
            parameters.Add("cDemuestroIngresosCoa", model.demuestro_ingresos_coa);
            parameters.Add("cPlazoCredito", model.plazo_credito);
            parameters.Add("cBanco", model.banco);
            parameters.Add("cAdquisicion", model.gn1);
            parameters.Add("cLiquidez", model.gn2);
            parameters.Add("cTile", model.tile);
            parameters.Add("cIdCliente", model.idCliente);
            parameters.Add("cDiagnostico", 1);
            parameters.Add("idEjecutivo", model.ejecutivo);
            return await _context.Insert("AddCuestionario", parameters);
        }

        public async Task<CuestionarioCompleto> GetCuestionarioByClienteId(int clienteId, int cuestionarioId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@idCliente", clienteId);
            parameters.Add("@idCuestionario", cuestionarioId);
            return await _context.GetAsync<CuestionarioCompleto>("GetCuestionarioByClientId", parameters);
            //return await _context.GetQueryAsync<Cuestionario>("SELECT id_cuestionario, edad,  uso_credito, tipo_persona, afiliacion, beneficio_afiliacion, con_coacreditado, quien, valor_credito, ahorro_credito, monto_mens_cred,  ingreso_bruto, ingreso_coacreditado, demuestro_ingresos, demuestro_ingresos_coa, plazo_credito, banco, id_cliente, diagnosticado, fecha_cuestionario, gn1, gn2, tile, id_usuario FROM cuestionario WHERE id_cliente = @clienteId AND id_cuestionario = @idCuestionario", parameters);
        }
    }
}