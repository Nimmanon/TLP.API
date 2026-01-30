using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels.Dashboard
{
    public class sapPlanBudget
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
            public string CFISCPER { get; set; }
            public string CFISCYEAR { get; set; }
            public string CGLACCT { get; set; }
            public string KCAMTCOMPPLAN { get; set; }
            public string TGLACCT { get; set; }
        }

    }
}
