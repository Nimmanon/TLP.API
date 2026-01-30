using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsDashboardModels
{
    public class clsGlLineItems
    {
        public string CalendarYear { get; set; }
        public string CalendarYearMonth { get; set; }
        public string AccountId { get; set; }
        public string GL_AccountID { get; set; }
        public string GL_AccountText { get; set; }
        public decimal BalanceCost { get; set; }
    }
}
