using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels.Pre_DumpData
{
    public class Pre_ProductionPlanningOrder
    {
        public class Rootobject
        {
            public D d { get; set; }
        }

        public class D
        {
            public string __count { get; set; }
            public Result[] results { get; set; }
        }

        public class Result
        {
            public string ObjectID { get; set; }
            //public string MODProPlanOr_WOcontent_SDK { get; set; }
            //public string MODProPlanOr_SOcontent_SDK { get; set; }
            public string WO_KUT { get; set; }
            public string SO_KUT { get; set; }
            public string ID { get; set; }
            public string SourceOfSupplyLogisticRelationshipUUID { get; set; }
            public DateTime EndDateTime { get; set; }
            public DateTime StartDateTime { get; set; }
            public string Quantity { get; set; }//Ext By Horse
            public string Description { get; set; }//Ext By Horse
            public DateTime AvailabilityDateTime { get; set; }//Ext By Horse
            public string MaterialUUID { get; set; }//Ext By Horse
            public Productionplanningordermainmaterialoutput[] ProductionPlanningOrderMainMaterialOutput { get; set; }
        }

        public class Productionplanningordermainmaterialoutput
        {
            public string ObjectID { get; set; }
            public string ParentObjectID { get; set; }
            public string Quantity { get; set; }
            public string Description { get; set; }
            public string UUID { get; set; }
            public DateTime AvailabilityDateTime { get; set; }
            public string MaterialUUID { get; set; }
        }
    }




}
