using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapInspecLot_And_IdentifiedStock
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
            public string ObjectID { get; set; }
            public string ID { get; set; }
            public string LotSizeQuantity { get; set; }
            public string ProductID { get; set; }
            public string IdentifiedStockID { get; set; }
        }

        public class __Metadata
        {
            public string uri { get; set; }
            public string type { get; set; }
        }

    }
}
