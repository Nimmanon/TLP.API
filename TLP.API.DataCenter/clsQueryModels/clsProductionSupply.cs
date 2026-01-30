using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsProductionSupply
    {
        public Int64 ProductionOrderId { get; set; }
        public string ProductId { get; set; }
        public decimal PlanQuantity { get; set; }
        public decimal FullfillQuantity { get; set; }
        public decimal OpenQuantity { get; set; }
        public string UnitId { get; set; }
    }
}
