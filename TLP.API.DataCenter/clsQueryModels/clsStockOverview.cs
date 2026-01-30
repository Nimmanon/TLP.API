using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsStockOverview
    {
        public string MaterialID { get; set; }
        public string MaterialName { get; set; }
        public string CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string IdentifiedStockD { get; set; }
        public string LogisticsAreaID { get; set; }
        public string StorageLocationID { get; set; }
        public decimal OnHand { get; set; }        
        public string OnHand_Uom { get; set; }        
    }
}
