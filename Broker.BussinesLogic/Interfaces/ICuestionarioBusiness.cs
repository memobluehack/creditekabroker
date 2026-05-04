using Broker.Models;
using Broker.Models.Common;
using Broker.Models.Response;
using System.Threading.Tasks;

namespace Broker.BusinessLogic.Interfaces
{
    public interface ICuestionarioBusiness
    {
        Task<RespuestaCuestionario> PostCuestionario(CuestionarioCompleto model);
    }
}
