using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapBalanceStockFG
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
            public string CMATR_UUID { get; set; } 
            public string TMATR_UUID { get; set; }
            public string TPROD_CATG_UUID { get; set; }
            public string Cs1ANsBA70041D0C844B6 { get; set; } // Cust
            public string Ts1ANsD02695D7EAE84ED { get; set; } // Model

            public string KCON_HAND_STOCK { get; set; }
            public string KCOPEN_QUANTITY_CONTENT { get; set; }
        }
    }
}
