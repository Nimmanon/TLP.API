using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsProductionProcessingTimes
    {
        public int ProductionOrderID { get; set; }
        public string ResourceID { get; set; }
        public string ResourceText { get; set; }
        public decimal PlannedProcessingTime { get; set; }
    }
}
