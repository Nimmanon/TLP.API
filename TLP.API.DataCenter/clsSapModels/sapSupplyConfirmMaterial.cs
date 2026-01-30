using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapSupplyConfirmMaterial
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
            public __Metadata __metadata { get; set; }
            public DateTime CBT_POSTING_DATE { get; set; }
            public string CCONF_ID { get; set; }
            public string CISTOCK_UUID { get; set; }
            public string CLATEST_START { get; set; }
            public string CMATERIAL_UUID { get; set; }
            public string CMOVE_DIRECTION { get; set; }
            public string COPERATION_TYPE { get; set; }
            public string CPRODUCTION_ORDER_ID { get; set; }
            public string CPROD_TASK_ID { get; set; }
            public string CSTATUS { get; set; }
            public string CTASK_ID { get; set; }
            public string FCCONF_QUAN { get; set; }
            public string TCONF_UNIT { get; set; }
            public string TMATERIAL_UUID { get; set; }
            public string TOPERATION_TYPE { get; set; }
            public string TSTATUS { get; set; }
        }

        public class __Metadata
        {
            public string uri { get; set; }
            public string type { get; set; }
        }
    }
}
