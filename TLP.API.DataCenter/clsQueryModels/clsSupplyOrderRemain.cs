using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsSupplyOrderRemain
    {
        public DateTime SortStartDate { get; set; }
        public string OrderStartDate { get; set; }
        public string OrderId { get; set; }
        public string TaskId { get; set; }
        public string MatId { get; set; }
        public string MatName { get; set; }
        public decimal PlanQty { get; set; }
        public decimal ConfirmQty { get; set; }
        public decimal RemainQty => (decimal)(PlanQty - ConfirmQty);
        public string Unit { get; set; }
    }
}
