using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels.Dashboard
{
    public class sapPurchase_PurchaseOrderAgeing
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
            public string CITM_ID { get; set; }
            public string CPO_ID { get; set; }
            public string CPRD_UUID { get; set; }
            public string CSELLER { get; set; }
            public string Cs1ANs18E2284CE8D0741 { get; set; }
            public string KCBU_ORDER_QUAN { get; set; }
            public string KFDLV_DATE { get; set; }
            public string KCDLV_BU_QTY { get; set; }
            //public string KCZB6365AF0D5F99D53DE2BE4 { get; set; }
            public string TPRD_UUID { get; set; }
            public string TSELLER { get; set; }
        }

    }
}
