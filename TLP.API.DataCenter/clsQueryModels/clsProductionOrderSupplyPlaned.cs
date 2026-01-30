using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsProductionOrderSupplyPlaned
    {
        public Int64 ProductionOrderID { get; set; }
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal PlanedQuantity { get; set; }
    }
}
