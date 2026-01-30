using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsInspecLot_And_IdentifiedStock
    {
        public string InspecId { get; set; }
        public string IdentifiedStockID { get; set; }
        public decimal? LotSizeQuantity { get; set; }
    }
}
