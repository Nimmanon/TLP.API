using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsBillingNote
    {
        public string AccountId { get; set; }
        public string InvoiceId { get; set; }
        public string InvoiceGroup { get; set; }
        public string InvoiceOriginal { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal NetPrice { get; set; }
        public decimal TaxPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public string AR_StatusId { get; set; }
        public string AR_StatusName { get; set; }
    }
}
