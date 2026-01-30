using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapProductionOrderHeaderLatestEnd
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
            public string CID_CONTENT { get; set; }
            public string CMATERIAL_ID { get; set; }
            public string CLATEST_EXEC_PERIOD_END { get; set; }
            public string CPRS_ID { get; set; }
            public string Cs1ANsE8572199D3A8C11 { get; set; }
        }
    }
}
