using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsCustInvoice_Item
    {
        public string InvoiceID { get; set; }
        public int InvoiceLineID { get; set; }
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public string ProductExtended { get; set; }

        public string CustPO { get; set; }
        public string OutBound { get; set; }
        public string OrderItem { get; set; }

        public decimal Qty { get; set; }
        public decimal NetPrice { get; set; }
        public decimal TaxPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
