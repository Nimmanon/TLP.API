using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsPurchaseOrderLineStatusNotFinishRM
    {
        public string Supplier { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string PurchaseOrderId { get; set; }
        public int PurchaseOrderItemId { get; set; }
        public string ProductId { get; set; }
        public string UnitId { get; set; }
        public decimal NetPrice { get; set; }
        public decimal OrderedQuantity { get; set; }
        public decimal DeliveredQuantity { get; set; }
        public decimal RemainQuantity { get; set; }
    }
}
