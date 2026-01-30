using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsProductionOrderInputPlanedByTask
    {
        public Int64 ProductionOrderID { get; set; }
        public Int64 TaskID { get; set; }
        public string OperationTypeID { get; set; }
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal PlanedQuantity { get; set; }
    }
}
