using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapInboundReport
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
            public string CDELIVERY_UUID { get; set; }
            public string CIDENTIFIED_STOCK_UUID_CONTENT { get; set; }
            public string CITEM_ID { get; set; }
            public string CPO_ID { get; set; }
            public string CPRODUCT_UUID { get; set; }
            public string CSELLER { get; set; }
            public string Cs1ANs7669FD15D9310BF { get; set; }
            public string Cs1ANsAB73644F0C5410B { get; set; }
            public string KCNET_PRC_AMT { get; set; }
            public string KCNET_PRC_QTY { get; set; }
            public string KCQUAN { get; set; }
            public string KCQUANTITY { get; set; }
            public string KCs2ANsB396887BAE515D0 { get; set; }
            public string TNET_PRC_AMT_CUR { get; set; }
            public string TPRODUCT_UUID { get; set; }
            public string TQUANTITY_UNIT { get; set; }
            public string TSELLER { get; set; }
        }

    }
}
