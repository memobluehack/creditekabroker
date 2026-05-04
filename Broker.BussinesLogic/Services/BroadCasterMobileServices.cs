using Broker.Models.Request;
using Broker.Models.Response;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Broker.BusinessLogic.Services
{
    public class BroadCasterMobileServices
    {
        private readonly RestClient _restClient;

        public BroadCasterMobileServices()
        {
            _restClient = new RestClient("https://api.broadcastermobile.com/brdcstr-endpoint-web/services/");
        }

        private async Task<bool> Send(BroadcasterMobileRequest model) {
            var requestbase = new RestRequest(string.Format("messaging/"), Method.Post);
            requestbase.AddHeader("Content-Type", "application/json");
            requestbase.AddHeader("Authorization", "O0qcwI3meKlB7Vb24ev0pJMg+8E=");
            requestbase.RequestFormat = DataFormat.Json;
            requestbase.AddJsonBody(model);

            var restResponse = await _restClient.ExecuteAsync(requestbase);

            if (restResponse != null && restResponse.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var res = JsonConvert.DeserializeObject<ResponseBroadCasterMobile>(restResponse.Content);
                if (res.Result == "Applied")
                {
                    return true;
                }
            }
            return false;
        }

        public async Task<bool> SendSmsNip(string To, int Nip,
            int BusinessType)
        {
            string business = BusinessType == 1 ? "Crediteka" : "Saturn5";
            var model = new BroadcasterMobileRequest
            {
                ApiKey = 13706,
                Country = "MX",
                Dial = 41414,
                Message = $"{Nip} esté es tu código de verificación para la consulta de tú credito {business}.",
                Msisdns = new string[] { string.Concat("52", To) },
                Tag = "tag-prueba"
            };

            return await Send(model);
        }

        public async Task<bool> SendSmsAsociado(AsociadoRequest request) {
            var model = new BroadcasterMobileRequest
            {
                ApiKey = 13706,
                Country = "MX",
                Dial = 41414,
                Message = request.Message,
                Msisdns = new string[] { string.Concat("52", request.To) },
                Tag = "tag-prueba"
            };
            return await Send(model);
        }
    }
}
