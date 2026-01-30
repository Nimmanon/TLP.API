using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsShopFloor
{
    [NotMapped]
    [Keyless]
    public class shopfloor_Error
    {
        //public Int64 UserWorkingTransactionID { get; set; }
        public Int64 ProductionOrderID { get; set; }
        public Int64 ProductionTaskID { get; set; }
        public string ProductType { get; set; }
        public string MainOutputProduct { get; set; }
        public string OperationID { get; set; }
        //public string ActivityID { get; set; }
        public string EmployeeID { get; set; }
        //public string StartDateTime { get; set; }
        //public string EndDateTime { get; set; }
        public DateTime ErrorDate { get; set; }
        public string UserWorkingTransactionLogs { get; set; }
        public Int64? ProductionOrderSupplyTransID { get; set; }
        public string LineItemGroupID { get; set; }
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal? PlannedQty { get; set; }
        public decimal? AllocatedQty { get; set; }
        public decimal? ConfirmedQty { get; set; }
        public decimal? PostedQty { get; set; }
        public decimal? IssueQty { get; set; }
        public string IdentifiedStockID { get; set; }
        public string LogisticsAreaID { get; set; }
        public string ReplaceProductID { get; set; }
        public string ReplaceOperationID { get; set; }
        public string ReplaceActivityID { get; set; }
        public string ProductionOrderSupplyTransLogs { get; set; }
        public int? Completed { get; set; }
    }
}
