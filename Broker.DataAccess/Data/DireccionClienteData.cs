using Broker.DataAccess.Dapper;
using Broker.DataAccess.Interfaces;
using Broker.Models;
using Dapper;
using System.Threading.Tasks;

namespace Broker.DataAccess.Data
{
    public class DireccionClienteData : IDireccionClienteData
    {
        private readonly DapperContext _context;
        public DireccionClienteData(DapperContext context)
        {
            _context = context;
        }

        public async Task<bool> AddDireccionCliente(DomicilioCliente model){
            DynamicParameters parameters =  new DynamicParameters();
            parameters.Add("cEstado", model.Estado);
            parameters.Add("cMunicipio", model.DelegacionMunicipio);
            parameters.Add("cColonia", model.ColoniaPoblacion);
            parameters.Add("cCalle", model.Direccion);
            parameters.Add("cCodigoPostal", model.CP);
            parameters.Add("cClienteId", model.ClienteId);
            return await _context.ExecuteAsync("UpdateClient", parameters) > 0 ? true : false;
        }

        public async Task<DomicilioCliente> GetDomicilioCliente(int clienteId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@clienteId", clienteId);
            return await _context.GetQueryAsync<DomicilioCliente>("SELECT estado AS Estado,municipio AS DelegacionMunicipio,colonia AS ColoniaPoblacion, calle AS Direccion, codigo_postal AS CP FROM clientes WHERE id_cliente=@clienteId", parameters);
        }
    }
}