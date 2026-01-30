using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapProductionOrderConfirmation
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
            public string CISTOCK_UUID { get; set; }
            public string CPROD_TASK_ID { get; set; }
            public string CLOG_AREA_UUID { get; set; }
            public string CMATERIAL_UUID { get; set; }
            public string COPERATION_TYPE { get; set; }
            public string CREF_ID { get; set; }
            public string KCINV_QUAN_NORM { get; set; }
            public string TMATERIAL_UUID { get; set; }
        }

    }
}
