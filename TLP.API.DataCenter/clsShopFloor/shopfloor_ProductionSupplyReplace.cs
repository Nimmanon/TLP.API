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
	public class shopfloor_ProductionSupplyReplace
    {
		public Int64 ProductionOrderID { get; set; }
		public Int64 ProductionTaskID { get; set; }
		public string ProductID { get; set; }
		public string ProductName { get; set; }
		public decimal PlannedQty { get; set; }
		public decimal AllocatedQty { get; set; }
		public decimal ConfirmedQty { get; set; }
		public decimal PostedQty { get; set; }
		public decimal IssueQty { get; set; }
		public string UnitCodeText { get; set; }
		public string IdentifiedStockID { get; set; }
		public string ReplaceProductID { get; set; }
		public string ReplaceProductName { get; set; }
		public Int32 ManualAdd { get; set; }
		public Int32 Completed { get; set; }
		public string Logs { get; set; }
		public DateTime CreationDateTime { get; set; }
	}
}
