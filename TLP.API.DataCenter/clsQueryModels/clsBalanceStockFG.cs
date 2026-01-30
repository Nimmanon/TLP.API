using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsBalanceStockFG
    {
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public string ProductCategory { get; set; }
        public string Model { get; set; } // Model

        public decimal OpenOrder { get; set; }
        //public decimal Outsource { get; set; }
        //public decimal Outsource_NG { get; set; }
        //public decimal TLP_Weight { get; set; }
        //public decimal TLP_Floor3 { get; set; }
        //public decimal InLine { get; set; }
        public decimal StockOnhand { get; set; }
    }
}
