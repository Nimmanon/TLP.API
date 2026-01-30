using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsProductionOrderConfirmation
    {
        public Int64 ProductionOrderID { get; set; }
        public string OperationTypeID { get; set; }
        public Int64 TaskID { get; set; }
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public string LogisticArea { get; set; }
        public string IdentifiedStockID { get; set; }
        public decimal ConfirmQuantity { get; set; }
    }
}
