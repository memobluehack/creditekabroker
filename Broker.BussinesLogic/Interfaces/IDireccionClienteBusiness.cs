using Broker.Models;
using Broker.Models.Common;
using Broker.Models.Response;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Broker.BusinessLogic.Interfaces
{
    public interface IDireccionClienteBusiness
    {
        Task<RespuestaDomicilio> PostDireccionCliente(DomicilioCliente model);
    }
}
