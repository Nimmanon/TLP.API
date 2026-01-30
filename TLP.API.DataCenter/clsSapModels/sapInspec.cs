using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapInspec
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
            public string CBTD_REF_ID { get; set; }
            public string CINSPECTION_ID { get; set; }
            public DateTime CINSP_DATE { get; set; }
            public string CINSP_LFC_STATUS { get; set; }
            public string CINSP_QUANTITY { get; set; }
            public string CMATERIAL_UUID { get; set; }
            public string CPRIORITY { get; set; }
            public string CPROD_CAT_UUID { get; set; }
            public string CSUPPLIER_UUID { get; set; }
            public string TMATERIAL_UUID { get; set; }
            public string TPRIORITY { get; set; }
            public string TSUPPLIER_UUID { get; set; }
        }

        public class __Metadata
        {
            public string uri { get; set; }
            public string type { get; set; }
        }

    }
}
