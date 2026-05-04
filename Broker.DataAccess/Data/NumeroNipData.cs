using Broker.DataAccess.Dapper;
using Broker.DataAccess.Interfaces;
using Broker.Models;
using Dapper;
using System.Threading.Tasks;

namespace Broker.DataAccess.Data
{
    public class NumeroNipData : INumeroNipData
    {
        private readonly DapperContext _context;
        public NumeroNipData(DapperContext context)
        {
            _context = context;
        }

        public async Task<bool> GetValidaNip(NumeroNip model)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("buroId", model.IdBuro);
            parameters.Add("numeroNip", model.Nip);
            return await _context.ExecuteScalarAsync("GetValidaNip", parameters) > 0;
        }

        public async Task<int> AddNipBuroByClienteId(int clienteId, int nip)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("clienteId", clienteId);
            parameters.Add("numeroNip", nip);
            return await _context.ExecuteScalarAsync("AddNipByCuestionarioId", parameters);
        }

        public async Task<bool> GetValidaNipByBuroId(int buroId, int nip)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("buroId", buroId);
            parameters.Add("numeroNip", nip);
            return await _context.GetAsync<int>("GetValidaNip", parameters) > 0;
        }
    }
}