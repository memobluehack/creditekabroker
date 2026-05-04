using System;
using System.Collections.Generic;
using System.Text;

namespace Broker.Models.Request
{
    public class BroadcasterMobileRequest
    {
        public int ApiKey { get; set; }
        public string Country { get; set; }
        public int Dial { get; set; }
        public string Message { get; set; }
        public string[] Msisdns { get; set; }
        public string Tag { get; set; }
    }
}
