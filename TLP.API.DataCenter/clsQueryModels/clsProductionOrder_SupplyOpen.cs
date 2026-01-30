using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsProductionOrder_SupplyOpen
    {
        public Int64 ProductionOrderID { get; set; }
        public string InputProductID { get; set; }
        public decimal Open { get; set; }
    }
}
