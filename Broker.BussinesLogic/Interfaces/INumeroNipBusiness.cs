using Broker.Models;
using Broker.Models.Response;
using System.Threading.Tasks;

namespace Broker.BusinessLogic.Interfaces
{
    public interface INumeroNipBusiness
    {
        Task<RespuestaGenerarNip> AddNipByCuestionarioId(int clienteId);
        Task<bool> GetValidaNip(NumeroNip model);
    }
}
