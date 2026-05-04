using Broker.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Broker.DataAccess.Interfaces
{
    public interface IDiagnosticadorData
    {
        Task<Bancos> GetDiagnostico(CuestionarioCompleto model, IEnumerable<Banco> listBancos);
    }
}
