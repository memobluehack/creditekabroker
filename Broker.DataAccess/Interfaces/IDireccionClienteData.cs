using Broker.Models;
using System.Threading.Tasks;

namespace Broker.DataAccess.Interfaces
{
    public interface IDireccionClienteData
    {
        Task<bool> AddDireccionCliente(DomicilioCliente model);
        Task<DomicilioCliente> GetDomicilioCliente(int clienteId);
    }
}