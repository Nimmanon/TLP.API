using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels.Dashboard
{
    public class sapProduction_OutPut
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
            public string CCONF_ID { get; set; }
            public string CBT_DATE { get; set; }
            public string CBT_DATE_TIME { get; set; }
            public string CREF_ID { get; set; }
            public string COPERATION_ID { get; set; }

            public string CMATERIAL_UUID { get; set; }        
            public string TMATERIAL_UUID { get; set; }
            public string KCCONF_QUAN { get; set; }
            public string KCZA952DDB10001503A663C2A { get; set; }
            public string KCZCED1FC2320F4273ECF89F1 { get; set; }

        }

    }
}
