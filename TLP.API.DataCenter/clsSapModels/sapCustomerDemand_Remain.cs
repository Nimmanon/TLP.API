using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapCustomerDemand_Remain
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
            public string CPRODUCT { get; set; }
            public string KCZF7E9EBFEA64F62FB8537E6 { get; set; }
        }
    }
}
