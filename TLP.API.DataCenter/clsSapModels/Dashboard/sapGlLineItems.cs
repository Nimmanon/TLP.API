using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels.Dashboard
{
    public class sapGlLineItems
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
            public string CBUS_PART_UUID { get; set; }
            public string CFISCPER { get; set; }
            public string CFISCYEAR { get; set; }
            public string CGLACCT { get; set; }
            public string TGLACCT { get; set; }
            public string KCAMTCOMP { get; set; }
        }
    }
}
