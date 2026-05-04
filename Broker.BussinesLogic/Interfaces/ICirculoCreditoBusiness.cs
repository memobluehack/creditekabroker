using Broker.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Broker.BusinessLogic.Interfaces
{
    public interface ICirculoCreditoBusiness
    {
        Task<Score> GetReporteCC(ReporteBuro reporte);
        Task<bool> UpdateBuroDeuda(Buro score);
    }
}
