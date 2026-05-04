using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Broker.Models.Common
{
    public class Response<T>
    {
        public T ObjectResult { get; set; }
        public HttpStatusCode Status { get; set;}
        public Error Error { get; set; }
    }
}
