using Broker.BusinessLogic.Interfaces;
using Broker.DataAccess.Interfaces;
using Broker.Models;
using Broker.Models.Common;
using Broker.Models.Response;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Broker.BusinessLogic.Business
{
    public class DireccionClienteBusiness : IDireccionClienteBusiness
    {
        private readonly IDireccionClienteData _direccionClienteData;
        public DireccionClienteBusiness(IDireccionClienteData direccionClienteData)
        {
            _direccionClienteData = direccionClienteData;
        }

        public async Task<RespuestaDomicilio> PostDireccionCliente(DomicilioCliente model)
        {
            RespuestaDomicilio respuestaDomicilio = new RespuestaDomicilio
            {
                Respuesta = await _direccionClienteData.AddDireccionCliente(model)
            };

            return respuestaDomicilio;
        }
    }
}
