using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapMaterialQuantityConversions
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
            public string CCORRESPOND_QUANTITY_UNIT_CODE { get; set; }
            public string CINTERNAL_ID_CONTENT { get; set; }
            public string KCCORRESPOND_QUANTITY_CONTENT { get; set; }
            public string KCQUANTITY_CONTENT { get; set; }
            public string UCQUANTITY_CONTENT { get; set; }
        }
    }
}
