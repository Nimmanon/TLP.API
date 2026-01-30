using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapIdentifiedStock
    {

        public class Rootobject
        {
            public D d { get; set; }
        }

        public class D
        {
            public Result[] results { get; set; }
            public string __next { get; set; }
        }

        public class Result
        {
            public string ObjectID { get; set; }
            public string ID1 { get; set; }
            public string IdentifiedStockTypeCode { get; set; }
            public string LifeCycleStatusCode { get; set; }
            public string InternalID { get; set; } 

            public Materialmaterial MaterialMaterial { get; set; }
        }

        public class Materialmaterial
        {
            public string ObjectID { get; set; }
            public string InternalID { get; set; }
        }

    }
}
