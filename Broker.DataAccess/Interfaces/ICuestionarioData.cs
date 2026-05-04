using Broker.Models;
using System.Threading.Tasks;

namespace Broker.DataAccess.Interfaces
{
    public interface ICuestionarioData
    {
        Task<int> AddCuestionario(CuestionarioCompleto model);
        Task<CuestionarioCompleto> GetCuestionarioByClienteId(int clienteId, int cuestionarioId);
    }
}