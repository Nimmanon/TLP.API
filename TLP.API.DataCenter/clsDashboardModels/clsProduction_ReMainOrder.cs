using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsDashboard
{
    public class clsProduction_ReMainOrder
    {
        public Int64 ProductionOrderID { get; set; }
        public int DuePlan { get; set; }
        public bool Spec { get; set; }
        public string SpecID { get; set; }
        public DateTime RequiredDate { get; set; }    
        public string YearMonth { get; set; }        
        public decimal PlanedQty { get; set; }
        public decimal FullfillQty { get; set; }
        public decimal OpenQty { get; set; }
    }
}
