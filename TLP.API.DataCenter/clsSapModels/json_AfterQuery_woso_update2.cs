using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class json_AfterQuery_woso_update2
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
            public string ObjectID { get; set; }
            public string SO_KUT { get; set; }
            public string WO_KUT { get; set; }
            public string ID { get; set; }
            public string LifeCycleStatusCode { get; set; }
            public DateTime EndDateTime { get; set; }
        }
    }
}
