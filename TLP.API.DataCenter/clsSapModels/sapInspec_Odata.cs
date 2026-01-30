using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapInspec_Odata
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
            public string ID { get; set; }
            public string LotSizeQuantity { get; set; }
            public string ProductID { get; set; }
            public string IdentifiedStockID { get; set; }
            public string SampleSizeQuantity { get; set; }
            public string PriorityCode { get; set; }
            public DateTime PlannedEndDateTime { get; set; }
            public string Description { get; set; }
            public string SupplierInternalID { get; set; }
            public string InspectionTypeCode { get; set; }
            public string LifeCycleStatusCode { get; set; }
        }
    }
}
