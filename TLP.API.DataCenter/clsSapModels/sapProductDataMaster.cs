using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapProductDataMaster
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
            public string CMATR_INT_ID { get; set; }
            public string CPROD_CAT_INT_ID { get; set; }
            public string CYT2RGAT7Y_8FCC1FB5EE { get; set; }
            public string KCNET_WEIGHT { get; set; }
            public string TMATR_INT_ID { get; set; }
            public string TYT2RGAT7Y_8FCC1FB5EE { get; set; }
        }

    }
}
