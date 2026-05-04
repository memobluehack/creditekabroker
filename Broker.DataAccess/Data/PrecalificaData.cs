using Broker.DataAccess.Dapper;
using Broker.DataAccess.Interfaces;
using Broker.Models;
using Dapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Broker.DataAccess.Data
{
    public class PrecalificaData : IPrecalificaData
    {
        private readonly DapperContext _context;
        public PrecalificaData(DapperContext context)
        {
            _context = context;
        }

        public async Task<int> AddCuestionarioPrequalify(CuestionarioCompleto model, int idCliente)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("cEdad", model.edad);
            parameters.Add("cUsoCredito", model.uso_credito);
            parameters.Add("cTipoPersona", model.tipo_persona);
            parameters.Add("cAfiliacion", model.afiliacion);
            parameters.Add("cBeneficioAfiliacion", model.beneficio_afiliacion);
            parameters.Add("cConCoacreditado", model.con_coacreditado);
            parameters.Add("cQuien", model.quien);
            parameters.Add("cValorBien", model.valor_credito);
            parameters.Add("cAhorroCredito", model.ahorro_credito);
            parameters.Add("cMontoMensual", model.monto_mens_cred);
            parameters.Add("cIngresoBruto", model.ingreso_bruto);
            parameters.Add("cIngresoCoaCreditado", model.ingreso_coacreditado);
            parameters.Add("cDemuestroIngresos", model.demuestro_ingresos);
            parameters.Add("cDemuestroIngresosCoa", model.demuestro_ingresos_coa);
            parameters.Add("cPlazoCredito", model.plazo_credito);
            parameters.Add("cBanco", model.banco);
            parameters.Add("cIdCliente", idCliente);
            parameters.Add("cDiagnostico", model.diagnosticado);
            parameters.Add("cAdquisicion", model.gn1);
            parameters.Add("cLiquidez", model.gn2);
            parameters.Add("cTile", model.tile);
            parameters.Add("idEjecutivo", model.Ejecutivo);
            parameters.Add("cProyecto", model.Proyecto);
            parameters.Add("cEtapa", model.Etapa);
            parameters.Add("cValorCredito", model.ValorCredito);
            return await _context.Insert("AddCuestionarioPrequalify", parameters);
        }

        public async Task<int> AddNewClientPrequialify(Usuario usuario, DomicilioCliente domicilio)
        {
            string clave = Guid.NewGuid().ToString();
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("iNombres", usuario.nombre);
            parameters.Add("iApPaterno", usuario.a_paterno);
            parameters.Add("iApMaterno", usuario.a_materno);
            parameters.Add("iRFC", usuario.rfc);
            parameters.Add("iEstado", domicilio.Estado);
            parameters.Add("iTel", usuario.telefono);
            parameters.Add("iEmail", usuario.mail);
            parameters.Add("iMunicipio", domicilio.DelegacionMunicipio);
            parameters.Add("iColonia", domicilio.ColoniaPoblacion);
            parameters.Add("iCalle", domicilio.Direccion);
            parameters.Add("iCodigoPostal", domicilio.CP);
            parameters.Add("iEjecutivo", usuario.Ejecutivo);
            parameters.Add("Clave", clave);
            return await _context.Insert("AddNewClientPrequalify", parameters);
        }

        public async Task<int> AddNipBuroByClienteId(int idCliente, int nip)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("clienteId", idCliente);
            parameters.Add("numeroNip", nip);
            return await _context.Insert("AddNipByCuestionarioIdPrequalify", parameters);
        }

        public async Task<bool> AddRelacionCliente(Usuario model)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("iClienteId", model.id_cliente);
            parameters.Add("iAsociado", model.Asociado);
            parameters.Add("iEjecutivo", model.Ejecutivo);
            parameters.Add("iDesarrollador", model.Desarrollador);
            parameters.Add("iDesarrollo", model.Desarrollo);
            parameters.Add("iAsesor", model.Asesor);
            return await _context.ExecuteAsync("AddRelacionClientePrequalify", parameters) > 0;
        }

        public async Task<bool> UpdateClientPrequalify(Usuario usuario, DomicilioCliente domicilio)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("iClienteId", usuario.id_cliente);
            parameters.Add("iNombres", usuario.nombre);
            parameters.Add("iApPaterno", usuario.a_paterno);
            parameters.Add("iApMaterno", usuario.a_materno);
            parameters.Add("iEstado", domicilio.Estado);
            parameters.Add("iTel", usuario.telefono);
            parameters.Add("iEmail", usuario.mail);
            parameters.Add("iMunicipio", domicilio.DelegacionMunicipio);
            parameters.Add("iColonia", domicilio.ColoniaPoblacion);
            parameters.Add("iCalle", domicilio.Direccion);
            parameters.Add("iCodigoPostal", domicilio.CP);
            return await _context.ExecuteAsync("UpdateClientPrequalify", parameters) > 0;
        }

        public async Task<bool> UpdateCuestionario(CuestionarioCompleto model)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("cuestionarioId", model.idCuestionario);
            parameters.Add("cValorCredito", model.valor_credito);
            parameters.Add("cMontoMensual", model.monto_mens_cred);
            return await _context.ExecuteAsync("UpdateCuestionario", parameters) > 0;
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
