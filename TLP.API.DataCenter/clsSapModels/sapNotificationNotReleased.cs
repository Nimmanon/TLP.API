using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapNotificationNotReleased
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
            public string CDEL_CANCELLATION_STATUS { get; set; }
            public string CDEL_ITEM_ID { get; set; }
            public string CDEL_NOTIF_ID { get; set; }
            public string CPO_ITM_UUID { get; set; }
            public string CPO_UUID { get; set; }
            public string CPRODUCT_UUID { get; set; }
            public string Cs1ANs034CC7859FC6DF5 { get; set; }
            //public string Cs1ANs909E856135CD999 { get; set; } //Test
            public string KCDEL_QTY { get; set; }
            public string KCNET_PRC_AMT { get; set; }
            public string TDEL_CANCELLATION_STATUS { get; set; }
            public string CSELLER { get; set; }
        }
    }
}
