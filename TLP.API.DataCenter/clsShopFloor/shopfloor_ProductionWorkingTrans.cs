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
    public class shopfloor_ProductionWorkingTrans
    {
        public string EmployeeID { get; set; }
        public string UnitRef { get; set; }
        public string Name { get; set; }
        public Int64 ProductionOrderID { get; set; }
        public Int64 ProductionTaskID { get; set; }
        public string OperationID { get; set; }
        public string MainOutputProduct { get; set; }
        public string MainOutputProductName { get; set; }
        public string TransShift { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }
        public DateTime? EstimateEndTime { get; set; }
        public decimal? PlannedQuantity { get; set; }
        public decimal? PlannedProcessingTime { get; set; }
        public decimal? RemainQty { get; set; }
        public decimal? TransConfirmQty { get; set; }
        public decimal? TotalTimeSecond { get; set; }
        public decimal? PlannedTransConfirmQty { get; set; }

        public decimal? StdTimePerUnit { get; set; }
    }
}
