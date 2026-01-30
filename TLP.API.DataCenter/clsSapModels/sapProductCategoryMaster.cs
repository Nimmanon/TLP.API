using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapProductCategoryMaster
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
            public string CINTERNAL_ID { get; set; }
            public string CPARENT_INT_ID { get; set; }
            public string TINTERNAL_ID { get; set; }
        }

        public class __Metadata
        {
            public string uri { get; set; }
            public string type { get; set; }
        }

    }
}
