using Broker.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Broker.BusinessLogic.Interfaces
{
    public interface IDiagnosticadorBusiness
    {
        Task<Bancos> GetDiagnostico(CuestionarioCompleto model);
    }
}
