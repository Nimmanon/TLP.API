using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsDashboardModels
{
    public class clsPlanBudget
    {
        public string CalendarYear { get; set; }
        public string CalendarYearMonth { get; set; }
        public string GlAccountID { get; set; }
        public string GlAccountText { get; set; }
        public decimal PlanAmount { get; set; }
    }
}
