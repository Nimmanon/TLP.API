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
    public class shopfloor_WorkingTimeDaily
    {
        public string EmployeeID { get; set; }
        public string Line { get; set; }
        public Int64 ProductionOrderID { get; set; }
        public Int64 ProductionTaskID { get; set; }
        public string ProductText { get; set; }
        public string ShortName { get; set; }
        public string ResourceID { get; set; }
        public string OperationID { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public int WorkTime { get; set; }
        public int BeforeLoss { get; set; }
        public decimal TransConfirmQty { get; set; }
        public Int64 PlanTime { get; set; }
        public decimal? Per_WorkTime { get; set; }
    }
}
