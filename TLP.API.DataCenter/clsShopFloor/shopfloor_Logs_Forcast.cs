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
    public class shopfloor_Logs_Forcast
    {
        public Int64 ImportId { get; set; }
        public string ImportDescription { get; set; }
        public string ImportFileName { get; set; }
        public DateTime ImportPostedDate { get; set; }
        public string ImportLogs { get; set; }
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductDetail { get; set; }
        public string ShortName { get; set; }
        public string ReqDate { get; set; }
        public string ReqPeriod { get; set; }
        public decimal Qty { get; set; }
        public string UnitId { get; set; }
        public string LineStatus { get; set; }
        public string Logs { get; set; }
        public string LastImportReqPeriod { get; set; }
    }
}
