using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsDashboardModels
{
    public class clsPurchase_PurchaseOrderAgeing
    {
        public string SupplierID { get; set; }
        public string SupplierText { get; set; }
        public DateTime PurchaseOrderCreationDate { get; set; }
        public DateTime? LastDeliveryDate { get; set; }
        public int Ageing { get; set; }
        public string AgeingRang { get; set; }
        public string PurchaseOrderID { get; set; }
        public string PurchaseOrderItemID { get; set; }
        public string ProductID { get; set; }
        public string ProductText { get; set; }
        public string ProductionOrderID { get; set; }
        public decimal OrderedQuantity { get; set; }
        public decimal DeliveryQuantity { get; set; }
        public decimal DiffRemain { get; set; }
    }
}
