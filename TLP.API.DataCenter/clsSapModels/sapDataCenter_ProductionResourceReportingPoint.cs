using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapDataCenter_ProductionResourceReportingPoint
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
            public string CPRD_ORD_UUID { get; set; } //Production Order ID
            public string CPRD_LOT_ID { get; set; } //Production Lot ID
            public string COPERATION_ID { get; set; } //Operation ID
            public string CRESOURCE_UUID { get; set; } //Resource ID         
            public string CRP_ID { get; set; } //Reporting Point ID
            public bool CCONFIRMATION_FIN { get; set; } //Resource Utilisation Confirmation Finished ID
            public string KCNUM_OF_RES { get; set; } //Number of Resources
            public string KCPLAN_DURATION { get; set; } //Planned Processing Time  (Seconds)
            public string KCDURATION_SEC { get; set; } //Actual Processing Time  (Seconds)

            public string KCPLANNED_QUANTITY { get; set; } //Planned Quantity
            public string KCTOTAL_CONFIRMED_YIELD { get; set; } //Total Confirmed Yield
            public string KCTOTAL_CONFIRMED_SCRAP_QUANTITY { get; set; } //Total Confirmed Scrap
            public string KCOPEN_QUANTITY_CONTENT { get; set; } //Open Quantity

        }

    }
}
