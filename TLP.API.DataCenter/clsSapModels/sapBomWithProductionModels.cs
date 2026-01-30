using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapBomWithProductionModels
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
            public string CBOM_DESCRIPTION_CONTENT { get; set; }
            public string CBOM_ID { get; set; }
            public string CINPUT_PRODUCT_ID { get; set; }
            public string COUTPUT_PRODUCT_ID { get; set; }
            public string CPRODUCTION_MODEL_DESCRIPTION { get; set; }
            public string CPRODUCTION_MODEL_ID { get; set; }
            public string KCQUANTITY_CONTENT { get; set; }
            public string TINPUT_PRODUCT_ID { get; set; }
            public string CQUANTITY_UNIT_CODE { get; set; }
            public string TQUANTITY_UNIT_CODE { get; set; }
        }
    }
}
