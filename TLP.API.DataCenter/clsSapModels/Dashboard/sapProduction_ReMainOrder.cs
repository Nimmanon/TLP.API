using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels.Dashboard
{
    public class sapProduction_ReMainOrder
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
            public DateTime CREQUIRED_DATE { get; set; }
            public string CPRODUCTION_ORDER_ID_CONTENT { get; set; }
            public string CREQUIRED_DATE_YEAR_MONTH { get; set; }
            public string CPRS_ID { get; set; }
            public string KCPLANNED_QUANTITY_CONTENT { get; set; }
            public string KCFULFILLED_QUANTITY_CONTENT { get; set; }
            public string KCOPEN_QUANTITY_CONTENT { get; set; }
            
        }
    }
}
