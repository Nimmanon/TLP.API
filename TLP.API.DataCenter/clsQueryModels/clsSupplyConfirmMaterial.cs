using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsSupplyConfirmMaterial
    {
        public DateTime SortStartDate { get; set; }
        public string OrderStartDate { get; set; }
        public string OrderId { get; set; }
        public string TaskId { get; set; }
        public string ConfirmPostingDate { get; set; }
        public string ConfirmId { get; set; }
        public string MatPrefix { get; set; }
        public string MatId { get; set; }
        public string MatName { get; set; }
        public string ConfirmQty { get; set; }
        public string LotId { get; set; }
        public string Status { get; set; }
    }
}
