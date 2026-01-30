using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsStockOverview2
    {
        public string MaterialID { get; set; }
        public string StorageLocationID { get; set; }
        public decimal OnHand { get; set; }        
        public string OnHand_Uom { get; set; }        
    }
}
