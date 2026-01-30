using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapCustInvoice_Header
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
            public string CBILL_FROM_PTY { get; set; }
            public DateTime CDOC_INV_DATE { get; set; }
            public string CDOC_UUID { get; set; }
            public string Cs1ANsEF033226F82FBCE { get; set; }
            public string CDPY_BUYER_UUID { get; set; }
            //public DateTime? CSP_CDT_F_DATE { get; set; }
            public string Cs1ANs6679882FECF3942 { get; set; }
            public string Cs1ANsA68D7CED11F58FA { get; set; }
            public string TDPY_BUYER_UUID { get; set; }
            //public string TPAY_DESC { get; set; }
            //public string TCASH_DSCNT_TERM { get; set; }
            public string TDOC_PAYMENT_TERM_CODE { get; set; }
            public DateTime? CDOC_PAYMENT_DUE_DATE { get; set; }
         
        }

    }
}
