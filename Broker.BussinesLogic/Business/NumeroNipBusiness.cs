using Broker.BusinessLogic.Interfaces;
using Broker.BusinessLogic.Services;
using Broker.BusinessLogic.Utilities;
using Broker.DataAccess.Interfaces;
using Broker.Models;
using Broker.Models.Common;
using Broker.Models.Response;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Broker.BusinessLogic.Business
{
    public class NumeroNipBusiness : INumeroNipBusiness
    {
        private readonly INumeroNipData _numeroNipData;
        private readonly IUsuariosData _usuariosData;
        private readonly IOptions<TwilioSettings> _twilioSettings;
        private readonly TwilioService _twilioService;
        private readonly BroadCasterMobileServices _broadCaster;
        public NumeroNipBusiness(INumeroNipData numeroNipData,
                                 IUsuariosData usuariosData,
                                 IOptions<TwilioSettings> twilioSettings)
        {
            _numeroNipData = numeroNipData;
            _usuariosData = usuariosData;
            _twilioSettings = twilioSettings;
            _twilioService = new TwilioService(_twilioSettings);
            _broadCaster = new BroadCasterMobileServices();
        }

        public async Task<bool> GetValidaNip(NumeroNip model)
        {
            var response = await _numeroNipData.GetValidaNip(model);
            if (response)
                return true;

            return false;
        }

        public async Task<RespuestaGenerarNip> AddNipByCuestionarioId(int clienteId)
        {
            var nip = Helpers.GenerarSerieNip();
            var buroId = await _numeroNipData.AddNipBuroByClienteId(clienteId, nip);
            if (buroId == 0)
                throw new Exception("Algo salió mal al generar el Nip.");

            var usuario = await _usuariosData.GetClienteById(clienteId);
            if (usuario.Equals(0))
                throw new Exception("Algo salió mal al obtener información del cliente.");

            bool twilioSMS = await _broadCaster.SendSmsNip(usuario.telefono, nip, 2);

            if (!twilioSMS)
                throw new Exception("Algo salió mal, el sms no se envío.");

            return _ = new RespuestaGenerarNip
            {
                BuroId = buroId
            };
        }
    }
}
