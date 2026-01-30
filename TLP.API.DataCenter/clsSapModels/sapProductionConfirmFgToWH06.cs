using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapProductionConfirmFgToWH06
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
            public string CCONF_ID { get; set; } //	Conf.ID
            public string CLOG_CONF_TYPE { get; set; } // Conf.Type ID
            public string TLOG_CONF_TYPE { get; set; } // Conf.Type Text
            public string CCANC_STATUS { get; set; } // Reversal Status ID 
            public string TCANC_STATUS { get; set; } // Reversal Status Text
            public string CCANC_ID { get; set; } //Reversed Confirmation ID
            public string CCR_DATE_TIME { get; set; } // Created On
            public DateTime CTA_DATE { get; set; } // Actual Execution On (Date)
            public string CREF_ID { get; set; } // Reference Document ID (SAP Production Order)
            public string Cs1ANs09EEDBA7B562989 { get; set; } // AX Order No. ID
            public string CPROD_TASK_ID { get; set; } // Task ID
            public string CMATERIAL_UUID { get; set; } // Product ID
            public string TMATERIAL_UUID { get; set; } // Product Text
            public string CCATCP_UUID { get; set; } // Product Category ID
            public string TCATCP_UUID { get; set; } // Product Category Text
            public string CLOG_AREA_UUID { get; set; } // Logistics Area ID
            public string CISTOCK_UUID { get; set; } // Identified Stock ID
            public string KCSCRAP_QUAN { get; set; } // Confirmed Scrap
            public string KCCONF_QUAN { get; set; } // Confirmed Qty
            public string KCINV_QUAN_POS { get; set; } // Increasing Qty
            public string KCINV_QUAN_NEG { get; set; } // Decreasing Qty
            public string KCINV_QUAN_NORM { get; set; } // Effective Qty
        }               
    }
}
