using Broker.Models;
using Broker.Models.Common;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Broker.BusinessLogic.Interfaces
{
    public interface IPrecalificaBusiness
    {
        Task<Precalifica> SavePrequalify(Precalificate precalificate);
        Task<Buro> SaveBuro(Precalifica precalificate);
    }
}
