using Broker.Models;
using Broker.Models.Response;
using System.Threading.Tasks;

namespace Broker.BusinessLogic.Interfaces
{
    public interface IPreautorizaBusiness
    {
        Task<RespuestaValidaBuro> SaveBuro(Preautoriza preautoriza);
    }
}
