using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapStockOverview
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
            public string CIML_UUID { get; set; }
            public string CISTOCK_UUID { get; set; }
            public string CLOG_AREA_UUID { get; set; }
            public string CMATERIAL_UUID { get; set; }
            public string CPROD_CAT_UUID { get; set; }
            public string KCON_HAND_STOCK { get; set; }
            public string TMATERIAL_UUID { get; set; }
            public string TON_HAND_STOCK_UOM { get; set; }
            public string TPROD_CAT_UUID { get; set; }
        }

    }
}
