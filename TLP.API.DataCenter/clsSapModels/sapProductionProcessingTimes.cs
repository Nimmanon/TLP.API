using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapProductionProcessingTimes
    {
        public class Rootobject
        {
            public D d { get; set; }
        }

        public class D
        {
            public Result[] results { get; set; }
        }

        public class Result
        {
            public string CPRD_ORD_UUID { get; set; }
            public string CRESOURCE_UUID { get; set; }
            public string KCRESOURCE_REQ_DUR { get; set; }
            public string TRESOURCE_UUID { get; set; }
        }
    }
}
