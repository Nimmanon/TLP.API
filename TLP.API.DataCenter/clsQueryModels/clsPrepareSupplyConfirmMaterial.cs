using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsPrepareSupplyConfirmMaterial
    {
        public string Id { get; set; }
        public bool Add { get; set; }
        public Int64 ProductionOrderID { get; set; }
        public int ProductionOrderStatusID { get; set; }
        public string ProductionOrderStatus { get; set; }
        public DateTime? ProductionOrderRequestedStartDate { get; set; }
        public DateTime? ProductionOrderRequestedEndDate { get; set; }
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public Int64 TaskID { get; set; }
        public int StatusID { get; set; }
        public string Status { get; set; }
        public int OperationTypeID { get; set; }
        public string OperationType { get; set; }
        public string InputProduct { get; set; }
        public string InputProductName { get; set; }
        public string InputProductType { get; set; }
        public string InputProductCategoryID { get; set; }
        public string InputProductCategoryName { get; set; }
        public bool Finished { get; set; }
        public string SourceAreaID { get; set; }
        public string Shelf { get; set; }
        public string IdentifiedStockID { get; set; }
        public decimal PlannedQty { get; set; }
        public string PlannedUom { get; set; }
        public decimal? ConfQty { get; set; }
        public decimal? OpenQty { get; set; }
        public decimal? PreparePacking { get; set; }
        public decimal? Packing { get; set; }

    }
}
