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
    public class shopfloor_ConfirmProductionTask
    {
        public long ProductionOrderID { get; set; }
        public string ProductCategory { get; set; }
        public string MainOutputProduct { get; set; }
        public long ProductionTaskID { get; set; }
        public string OperationTypeCode { get; set; }
        public string OperationID { get; set; }
        public string ResourceID { get; set; }
        public string EmployeeID { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public string TotalTimeText { get; set; }
        public decimal? TransConfirmQty { get; set; }
        public int Posted { get; set; }
        public int Canceled { get; set; }
        public string Logs { get; set; }
        public string CancelReason { get; set; }
    }
}
