using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsOutSource_PurchaseOderRemain
    {
        public string ShortName { get; set; }
        public string AccountId { get; set; }
        public string AccountName { get; set; }
        public DateTime CreatePurchaseOderDate { get; set; }
        public string PurchaseOrderID { get; set; }
        public int PurchaseOrderLine { get; set; }
        public string ProductID { get; set; }
        public string ProductDescription { get; set; }
        public string Ext_PO { get; set; }
        public string Ext_ProductionOrder { get; set; }
        public int OrderQty { get; set; }
        public int DeliveredQty { get; set; }
        public int Remain { get; set; }
        public int? Wait_Negative { get; set; }
        public int? Wait_Plus { get; set; }
        public int? Wait_Finish { get; set; }
        public int? Wait_Remain { get; set; }

        public DateTime LastDumpUpdate { get; set; }
        public DateTime? DeliveredDate { get; set; }
    }
}
