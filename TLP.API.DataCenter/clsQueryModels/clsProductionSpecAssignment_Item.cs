using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsProductionSpecAssignment_Item
    {
        public string ID { get; set; }
        public string ProductionSpecAssignment_ActID { get; set; }
        public string ColumnText { get; set; }
        public bool InUseProdspc1_Code { get; set; }
        public bool InUseProdspc2_Code { get; set; }
        public string State_MaterialProductID { get; set; }
        public string State_MaterialProductDescription { get; set; }
        public string State_Quantity { get; set; }
        public string unitCode { get; set; }

    }
}
