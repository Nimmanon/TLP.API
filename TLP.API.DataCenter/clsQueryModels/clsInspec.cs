using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsInspec
    {
        public DateTime SortInspecDate { get; set; }
        public string InspecDate { get; set; }
        public string InspecId { get; set; }
        public string WarehouseOrderId { get; set; }
        public string PriorityId { get; set; }
        public string PriorityName { get; set; }
        public string SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string ProductTypeId { get; set; }
        public string ProductId { get; set; }
        public string TemplateProduct { get; set; }
        public string ProductName { get; set; }
        public decimal? LotSize { get; set; }
        public decimal? InspecQty { get; set; }
        public string IdentifiedStockId { get; set; }
        public int InspecCount { get; set; }
    }
}
