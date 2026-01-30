using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsCustInvoice_Header
    {
        public string AccountID { get; set; }
        public string AccountName { get; set; }
        public string BillType { get; set; }
        public string InvoiceID { get; set; }
        public string InvoiceGroup { get; set; }        
        public DateTime InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string PaymentTerms { get; set; }

        public string PaymentTermsCurrentInvoice { get; set; }
        public string PaymentTermsByAccount { get; set; }

        public string AX_Reff { get; set; }
        public string ShowText { get; set; }
    }
}
