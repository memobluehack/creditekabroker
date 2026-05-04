using Broker.Models;
using Broker.Models.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace Broker.BusinessLogic.Services
{
    public class TwilioService
    {
        private readonly TwilioSettings _configuration;

        public TwilioService(IOptions<TwilioSettings> configuration)
        {
            _configuration = configuration.Value;
        }

        public async Task<bool> SendSMS(string To, int Nip) {

            string accountSid = _configuration.AccountSid;
            string authToken = _configuration.AuthToken;
            string phoneNumberFrom = _configuration.From;

            TwilioClient.Init(accountSid, authToken);

            var message = await MessageResource.CreateAsync(
                body: $"{Nip} estu codigo de verificación para la consulta de tú credito BrokerAPI",
                from: new Twilio.Types.PhoneNumber(phoneNumberFrom),
                to: new Twilio.Types.PhoneNumber($"+52{To}")
            );

            return !string.IsNullOrEmpty(message.Sid);

        }
    }
}
