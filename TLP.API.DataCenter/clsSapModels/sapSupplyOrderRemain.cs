using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapSupplyOrderRemain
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
            public __Metadata __metadata { get; set; }
            public string CLATEST_START { get; set; }
            public string CPL_PRODUCT_ID { get; set; }
            public string CPRODUCTION_ORDER_ID { get; set; }
            public string CSTATUS { get; set; }
            public string CTASK_CATEGORY { get; set; }
            public string CTASK_ID { get; set; }
            public string KCPL_PLANNED_QTY { get; set; }
            public string KCPL_TOT_CONF_QTY { get; set; }
            public string TPL_PRODUCT_ID { get; set; }
            public string TSTATUS { get; set; }
            public string TTASK_CATEGORY { get; set; }
            public string TPL_PLANNED_QTY_UOM { get; set; }
        }

        public class __Metadata
        {
            public string uri { get; set; }
            public string type { get; set; }
        }
    }
}
