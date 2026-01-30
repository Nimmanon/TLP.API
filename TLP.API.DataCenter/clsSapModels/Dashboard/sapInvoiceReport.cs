using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels.Dashboard
{
    public class sapInvoiceReport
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
             public string CDOC_YEAR { get; set; }
            public string CDOC_YEAR_MONTH { get; set; }
            public string CDPY_BUYER_UUID { get; set; }
            public string CIM_OP_IT_STAT { get; set; }
            public string KCITM_GR_AM_RC { get; set; }
            public string KCITM_NET_AM_RC { get; set; }
            public string KCITM_TX_AM_RC { get; set; }
            public string TDOC_YEAR_MONTH { get; set; }
            public string TIM_OP_IT_STAT { get; set; }
        }

    }
}
