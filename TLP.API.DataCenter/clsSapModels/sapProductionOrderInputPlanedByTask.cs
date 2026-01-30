using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapProductionOrderInputPlanedByTask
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
            public string COPERATION_TYPE { get; set; }
            public string CPL_PRODUCT_ID { get; set; }
            public string CPRODUCTION_ORDER_ID { get; set; }
            public string CTASK_ID { get; set; }
            public string KCPL_PLANNED_QTY { get; set; }
            public string TPL_PRODUCT_ID { get; set; }
        }
    }
}
