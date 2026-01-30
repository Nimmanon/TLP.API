using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsProductionOrderHeaderLatestEnd
    {
        public Int64 ProductionOrderId { get; set; }
        public string ProductId { get; set; }
        public DateTime LatestEndDate { get; set; }
        public string SpecId { get; set; }
        public string Wo { get; set; }
    }
}
