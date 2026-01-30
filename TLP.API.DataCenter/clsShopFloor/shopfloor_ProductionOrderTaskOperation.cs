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

    public class shopfloor_ProductionOrderTaskOperation
    {
         public Int64 ProductionOrderID { get; set; }
         public Int64 ProductionTaskID { get; set; }
         public string OperationID { get; set; }
         public decimal PlannedQuantity { get; set; }
         public decimal TotalConfirmQty { get; set; }
    }
}
