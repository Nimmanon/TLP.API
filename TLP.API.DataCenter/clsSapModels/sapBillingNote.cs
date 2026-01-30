using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapBillingNote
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
            public string CDPY_BUYER_UUID { get; set; }
            public string CDOC_UUID { get; set; }
            public string Cs1ANsEF033226F82FBCE { get; set; }
            public DateTime CDOC_INV_DATE { get; set; }
            public string KCITM_NET_AM_RC { get; set; }
            public string KCITM_TX_AM_RC { get; set; }
            public string KCITM_GR_AM_RC { get; set; }
            public string CIM_OP_IT_STAT { get; set; }
            public string TIM_OP_IT_STAT { get; set; }
        }
    }
}
