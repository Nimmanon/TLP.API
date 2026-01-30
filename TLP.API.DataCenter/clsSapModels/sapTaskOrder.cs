using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapTaskOrder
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
       
            public string CPL_PRODUCT_ID { get; set; }
            public string CPRODUCTION_ORDER_ID { get; set; }
            public string CPRODUCT_UUID { get; set; }
            public string CPT_RESOURCE_ID { get; set; }
            public string CTASK_ID { get; set; }
            public string KCPL_OPEN_QTY { get; set; }
            public string KCPL_PLANNED_QTY { get; set; }
            public string KCPL_TOT_CONF_QTY { get; set; }
            public string TOPERATION_TYPE { get; set; }
            public string TPL_PRODUCT_ID { get; set; }
            public string TPO_STATUS { get; set; }
            public string TPRODUCT_UUID { get; set; }
            public string TPT_RESOURCE_ID { get; set; }
            public string TSTATUS { get; set; }
        }

       

    }
}
