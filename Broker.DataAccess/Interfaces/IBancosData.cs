using Broker.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Broker.DataAccess.Interfaces
{
    public interface IBancosData
    {
        Task<IEnumerable<Banco>> GetListBancos();
    }
}
