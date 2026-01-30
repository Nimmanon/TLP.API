using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsShopFloor
{
    [NotMapped]
    [Keyless]
    public class shopfloor_ProductionOrder_WorkingLog
    {
        public Int64 ProductionOrderID { get; set; }
        public Int64 ProductionTaskID { get; set; }
        public string MainOutputProduct { get; set; }
        public string OperationID { get; set; }
        public string ConfirmMainResourceID { get; set; }
        public decimal? PlannedQuantity { get; set; }
        public decimal? TotalConfirmQty { get; set; }
        public decimal? Remain { get; set; }

        public string EmployeeID { get; set; }
        public DateTime? StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }
        public string TotalTimeText { get; set; }
        public int? Canceled { get; set; }
        public string Logs { get; set; }
        public string CancelReason { get; set; }
    }
}
