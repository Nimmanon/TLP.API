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
    public class shopfloor_Production_Scrap
    {
        public Int64 ID { get; set; }
        public Int64 ProductionOrderID { get; set; }
        public Int64 ProductionTaskID { get; set; }
        public string OperationID { get; set; }
        public string ActivityID { get; set; }
        public Int32 LineItemGroupID { get; set; }
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal ScrapQty { get; set; }
        public string IdentifiedStockID { get; set; }
        public string ReasonDescription { get; set; }
        public string MacID { get; set; }
        public string MACNAME { get; set; }
        public string USERID { get; set; }
        public string CreateName { get; set; }
        public string DEPARTMENT { get; set; }
        public string DIVISION { get; set; }
        public string UNITREF { get; set; }
        public DateTime CreationDateTime { get; set; }
    }
}
