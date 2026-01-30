using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsDashboard
{
    public class clsProduction_OutPut
    {
        public Int64 ConfID { get; set; }
        public string AccountID { get; set; }
        public string OutPutDate { get; set; }
        public string OutPutDateTime { get; set; }
        public DateTime OutPutDateTime2 { get; set; }
        public string ProductionOrderID { get; set; }
        public string OperationID { get; set; }
        public string OperationKey { get; set; }
        public string ProductID { get; set; }
        public string ProductText { get; set; }
        public decimal ConfirmQty { get; set; }
        public decimal FixedDuration { get; set; }
        public decimal VariableDuration { get; set; }
        public decimal Duration_Confirm { get; set; }
    }
}
