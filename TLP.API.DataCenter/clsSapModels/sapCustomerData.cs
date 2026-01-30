using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapCustomerData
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
            public __Metadata __metadata { get; set; }
            public string CLIFE_CYCLE_STATUS { get; set; }
            public string CROOT_UUID { get; set; }
            public string TLIFE_CYCLE_STATUS { get; set; }
            public string TROOT_UUID { get; set; }
        }

        public class __Metadata
        {
            public string uri { get; set; }
            public string type { get; set; }
        }

    }
}
