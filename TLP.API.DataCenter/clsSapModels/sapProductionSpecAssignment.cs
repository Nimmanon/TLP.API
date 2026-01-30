using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapProductionSpecAssignment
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
            public string ProductionModelID { get; set; }
            public string VersionID { get; set; }
        }

    }
}
