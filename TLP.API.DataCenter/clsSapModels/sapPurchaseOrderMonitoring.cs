using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapPurchaseOrderMonitoring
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
            public DateTime CCREATION_DATE { get; set; }
            public string CITM_DESCRIPTION { get; set; }
            public string CITM_ID { get; set; }
            public string CLFCYCLE_ST { get; set; }
            public string CPO_ID { get; set; }
            public string CPRD_UUID { get; set; }
            public string CSELLER { get; set; }
            public string Cs1ANs7669FD15D9310BF { get; set; }
            public string Cs1ANsAB73644F0C5410B { get; set; }
            public string KCDLV_QUANTITY { get; set; }
            public string KCQUANTITY { get; set; }
            public string TLFCYCLE_ST { get; set; }
            public string TPRD_UUID { get; set; }

            public decimal KCNET_PRICE { get; set; }
        }
    }
}
