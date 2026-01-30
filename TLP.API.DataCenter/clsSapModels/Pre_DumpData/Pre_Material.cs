using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels.Pre_DumpData
{
    public class Pre_Material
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
            public string InternalID { get; set; }
            public string Description { get; set; }
            public string matprod_LocationID_MODcontent_SDK { get; set; }
            public string matprod_LogisticsAreaID_MODcontent_SDK { get; set; }
            public string BaseMeasureUnitCode { get; set; }
            public string matprod_BoinonboiCode_MOD_SDK { get; set; }
            public string IdentifiedStockTypeCode { get; set; }
            public string matprod_BoinonboiCode_MOD1_SDK { get; set; }
            public DateTime LastChangeDateTime { get; set; }
            public DateTime CreationDateTime { get; set; }
            public string EMaterial_KUT { get; set; }
            public string EType_KUT { get; set; }
            public string ECategory_KUT { get; set; }
        }

    }
}
