using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapInboundDelivery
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
            public DateTime CDELIVERY_DATE { get; set; }
            public string CDELIVERY_UUID { get; set; }
            public string CREF_PO_ITEM_UUID { get; set; }
            public string CREF_PO_UUID { get; set; }
            public string KCDELIVERED_QUANTITY { get; set; }
        }

    }
}
