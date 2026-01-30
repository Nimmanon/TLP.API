using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapPurchaseOrderLineStatusNotFinishRM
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
            public DateTime CITM_DLV_STDT { get; set; }
            public string CITM_ID { get; set; }
            public string CPO_ID { get; set; }
            public string CPRD_UUID { get; set; }
            public string CQUANTITY_UNIT { get; set; }
            public string CSELLER { get; set; }
            public string KCDLVD_QTY { get; set; }
            public string KCNET_PRC_AMT { get; set; }
            public string KCQUANTITY { get; set; }
            public string KCZBF49E591E41450D9627C1F { get; set; }
        }
    }
}
