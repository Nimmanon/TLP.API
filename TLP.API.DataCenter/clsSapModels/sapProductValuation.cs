using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapProductValuation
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
            public string CMATERIAL { get; set; }
            public string KCVALPCOMP { get; set; }
            public string TCOMPCURR { get; set; }
            public string TMATERIAL { get; set; }
            public string TPCH_NA { get; set; }
        }


    }
}
