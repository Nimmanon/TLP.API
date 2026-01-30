using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsBomWithProductionModels
    {
        public string ProductID { get; set; }
        public string ProductType { get; set; }
        public string ProductionModelID { get; set; }
        public string ProductionModelDescription { get; set; }
        public string BomID { get; set; }
        public string BomDescription { get; set; } 
        public string InputProductID { get; set; }
        public string InputProductText { get; set; }
        public decimal InputQuantity { get; set; }
        public string UnitCode { get; set; }
        public string UnitText { get; set; }
    }
}
