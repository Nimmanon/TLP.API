using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels.Pre_DumpData
{
    public class Pre_ReleasedPlanningProductionModel
    {

        public class Rootobject
        {
            public D d { get; set; }
        }

        public class D
        {
            public string __count { get; set; }
            public Result[] results { get; set; }
            public string __next { get; set; }
        }

        public class Result
        {
            public string ObjectID { get; set; }
            public string ProductionModelID { get; set; }
            public string ProductionModelUUID { get; set; }
            public string UUID { get; set; }
            public string VersionID { get; set; }
            public string RelationshipUUID { get; set; } //Ext By Horse
            public Sourceofsupplysourceofsupplylogisticrelationship SourceOfSupplySourceOfSupplyLogisticRelationship { get; set; }
        }

        public class Sourceofsupplysourceofsupplylogisticrelationship
        {        
            public string ObjectID { get; set; }
            public string UUID { get; set; }
        }


    }
}
