using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels.Dashboard
{
    public class sapProduction_ConfirmMatAndTime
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
            public DateTime CBT_DATE { get; set; }
            public string COPERATION_ID { get; set; }
            public string COPERATION_TYPE_CODE { get; set; }
            public string CPL_PRODUCT_ID { get; set; }
            public string CREF_ID { get; set; }
            public string CSTATUS_LIFE_CYCLE_STATUS_CODE { get; set; }
            public string CTASK_ID_CONTENT { get; set; }         
            public string TOPERATION_TYPE_CODE { get; set; }
            public string TPL_PRODUCT_ID { get; set; }
            public string TSTATUS_LIFE_CYCLE_STATUS_CODE { get; set; }

            public string KCZD0F1EBAFDBA6525C4DDECB { get; set; } //(F)Planned - Orders
            public string KCZ6D0D9FB7061C6CC63565BA { get; set; } //(F)Fulfilled - Orders
            public string KCZ103AB6B0627D664FD7E483 { get; set; } //(F) Open - Orders
            public string KCZ1833B47EF2125202C37FB0 { get; set; } //(F)Planned Time (Seconds)
            public string KCZ4ADF18CA616C9B460822C6 { get; set; } //(F)Actual Time (Seconds)
            public string KCPL_PLANNED_QTY { get; set; }
            public string KCPL_TOT_CONF_QTY { get; set; }
            public string KCPL_OPEN_QTY { get; set; }
            public string KCZ9172FB8384F31BF4DB7552 { get; set; } //Diff - Confirmed
        }
    }
}
