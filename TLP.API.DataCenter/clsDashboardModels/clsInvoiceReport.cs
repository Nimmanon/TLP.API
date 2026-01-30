using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsDashboardModels
{
    public class clsInvoiceReport
    {
        public string CalendarYear { get; set; }
        public string CalendarYearMonth { get; set; }
        public string CalendarYearMonth_Text { get; set; }
        public string AccountID { get; set; }
        public int AR_StatusID { get; set; }
        public string AR_StatusText { get; set; }
        public decimal NetAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
