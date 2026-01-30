using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapProductAveragePrice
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
            public string CPRD_UUID { get; set; }
            public string KCAVERAGE_PURCHASE_ORDER_PRICE { get; set; }
            public string RCAVERAGE_PURCHASE_ORDER_PRICE { get; set; }
        }
    }
}
