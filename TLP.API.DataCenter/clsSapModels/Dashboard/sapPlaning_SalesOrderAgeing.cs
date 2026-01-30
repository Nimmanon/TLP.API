using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels.Dashboard
{
    public class sapPlaning_SalesOrderAgeing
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
            public string CIPY_BUYER_PTY { get; set; }
            public string TIPY_BUYER_PTY { get; set; }
            public DateTime CDOC_CREATED_DT { get; set; }
            public DateTime CITV_FSTREQ_E_DT { get; set; }
            public string CDOC_UUID { get; set; }
            public string CITM_UUID { get; set; }
            public string CIPR_PRODUCT { get; set; }
            public string TIPR_PRODUCT { get; set; }

            public string CYT2RGAT7Y_353626896A { get; set; }
            public string CYT2RGAT7Y_852B7D004A { get; set; }
            public string CYT2RGAT7Y_62177F76C8 { get; set; }

            public string KCITV_REQU_QTY_BU { get; set; }
            public string KCITV_NET_AMT_RC { get; set; }
            public string KCIAV_INV_QTY_BU { get; set; }       
            
            
        }
    }
}
