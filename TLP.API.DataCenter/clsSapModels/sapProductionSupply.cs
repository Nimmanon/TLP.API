using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapProductionSupply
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
            public string CPRODUCTION_ORDER_ID_CONTENT { get; set; }
            public string CPRODUCT_ID { get; set; }
            public string KCFULFILLED_QUANTITY_CONTENT { get; set; }
            public string KCOPEN_QUANTITY_CONTENT { get; set; }
            public string KCPLANNED_QUANTITY_CONTENT { get; set; }
            public string COPEN_QUANTITY_UNIT_CODE { get; set; }
        }
    }
}
