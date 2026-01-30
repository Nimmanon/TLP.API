using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapStockOverview2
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
            public string CLOG_AREA_UUID { get; set; }
            public string CMATERIAL_UUID { get; set; }
            public string KCON_HAND_STOCK { get; set; }
            public string CON_HAND_STOCK_UOM { get; set; }
        }

    }
}
