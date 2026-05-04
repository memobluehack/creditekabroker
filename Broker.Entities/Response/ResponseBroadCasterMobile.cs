using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models.Response
{
    public class ResponseBroadCasterMobile
    {
        public int Code { get; set; }
        public Int64 MailingId { get; set; }
        public string Result { get; set; }
    }
}
