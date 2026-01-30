using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapCustInvoice_Item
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
            public string CDOC_UUID { get; set; }
            public string Cs1ANsEF033226F82FBCE { get; set; }
            public string CITM_UUID { get; set; }
            public string CIPR_PROD_UUID { get; set; }
            public string TIPR_PROD_UUID { get; set; }

            public string CYT2RGAT7Y_852B7D004A { get; set; } //[MOD] PO Number ID
            public string CYT2RGAT7Y_62177F76C8 { get; set; } //[MOD] Plant ID
            public string CYT2RGAT7Y_353626896A { get; set; } //OrderItem
            public string CIBR_OD_UUID { get; set; } //Outbound Delivery ID

            public string KCITM_BA_QTY { get; set; }
            public string KCITM_GR_AM_RC { get; set; }
            public string KCITM_NET_AM_RC { get; set; }
            public string KCITM_TX_AM_RC { get; set; }            
        }

    }
}
