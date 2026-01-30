using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsDashboardModels
{
    public class clsProductionLot
    {
        public string ProductionLotID { get; set; }
        public string ProductSpecificationID { get; set; }
        public string WO { get; set; }
        public string SO { get; set; }
        public string ProductID { get; set; }
        public string ProductText { get; set; }
        public string ProductCat { get; set; }
        public DateTime PostingDate { get; set; }     
        public decimal OpenQty { get; set; }        
    }
}
