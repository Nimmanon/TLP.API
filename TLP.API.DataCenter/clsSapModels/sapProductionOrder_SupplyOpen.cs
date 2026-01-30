using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapProductionOrder_SupplyOpen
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
            public string CPL_PRODUCT_ID { get; set; }
            public string CPRODUCTION_ORDER_UUID { get; set; }
            public string KCPL_OPEN_QTY { get; set; }
        }
    }
}
