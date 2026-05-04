using Broker.Models;
using System.Threading.Tasks;

namespace Broker.DataAccess.Interfaces     
{
    public interface INumeroNipData
    {
        Task<int> AddNipBuroByClienteId(int clienteId, int nip);
        Task<bool> GetValidaNip(NumeroNip model);
        Task<bool> GetValidaNipByBuroId(int buroId, int nip);
    }
}