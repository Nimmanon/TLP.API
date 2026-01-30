using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsMaterialQuantityConversions
    {
        public string ProductId { get; set; }
        public decimal QuantityQuantity { get; set; }
        public string QuantityUnitId { get; set; }
        public decimal CorrespondingQuantity { get; set; }
        public string CorrespondingUnitId { get; set; }
    }
}
