using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsDashboardModels
{
    public class clsProduction_ConfirmMatAndTime
    {
        public string ProductionOrderID { get; set; }
        public DateTime BusinessTransDate { get; set; }
        public string ProductionStatusID { get; set; }
        public string ProductionStatusText { get; set; }
        public string TaskID { get; set; }
        public string OperationTypeID { get; set; }
        public string OperationTypeText { get; set; }
        public string OperationKey { get; set; }
        public string OperationID { get; set; }
        public string InputProductID { get; set; }
        public string InputProductText { get; set; }
        public decimal OrdersPlanned { get; set; } //(F)Planned - Orders
        public decimal OrdersFulfilled { get; set; } //(F)Fulfilled - Orders
        public decimal OrdersOpen { get; set; } //(F) Open - Orders
        public decimal TimePlanned { get; set; } //(F)Planned Time (Seconds)
        public decimal TimeActual { get; set; } //(F)Actual Time (Seconds)
        public decimal ConfirmedPlanned { get; set; }
        public decimal ConfirmedTotal { get; set; }
        public decimal ConfirmedOpen { get; set; }
        public decimal ConfirmedDiff { get; set; } //Diff - Confirmed
    }
}
