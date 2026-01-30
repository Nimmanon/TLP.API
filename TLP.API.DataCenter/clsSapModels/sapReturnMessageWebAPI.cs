using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapReturnMessageWebAPI
    {
        public HttpStatusCode StatusCode { get; set; }
        public string GACID { get; set; }
        public string Message { get; set; }
    }
}
