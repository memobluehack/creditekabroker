using Broker.Models;
using System.Threading.Tasks;

namespace Broker.DataAccess.Interfaces
{
    public interface ICirculoCreditoData
    {
        Task<string> GetReporteBuro(Consulta consulta, int buroId);
        Task<bool> PutXmlEntrada(int buroId, string xml);
        Task<bool> PutXmlBuro(int buroId, string xml);
        Task<bool> AddBuro(Buro model);
        Task<bool> GetValidaBuro(int buroId);
        Task<Buro> GetBuroCompletoByBuroId(int buroId);
    }
}
