using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsMatForecastDemand
    {
        public string ProductId { get; set; }
        public DateTime PlanDate { get; set; }        
        public string UnitId { get; set; }
        public decimal Quantity { get; set; }
    }
}
