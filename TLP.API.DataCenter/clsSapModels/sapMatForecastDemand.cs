using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapMatForecastDemand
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
            public string CDATE_TIME { get; set; }
            public string CPRODUCT_ID { get; set; }
            public string KCQUANTITY { get; set; }
            public string UCQUANTITY { get; set; }
        }
    }
}
