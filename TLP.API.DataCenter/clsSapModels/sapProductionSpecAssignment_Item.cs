using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapProductionSpecAssignment_Item
    {

        public class Rootobject
        {
            public D d { get; set; }
        }

        public class D
        {
            public Result[] results { get; set; }
        }

        public class Result
        {
            public string ObjectID { get; set; }
            public string ParentObjectID { get; set; }
            public string ColumnText { get; set; }
            public string ItemGroupItemChangeState_Remark { get; set; }
            public bool ItemGroupItemChangeState_InUseProdspc1_Code { get; set; }
            public bool ItemGroupItemChangeState_InUseProdspc2_Code { get; set; }
            public string SAP_UUID { get; set; }
            public string State_MaterialProductID { get; set; }
            public string State_Quantity { get; set; }
            public string unitCode { get; set; }
            public string State_MaterialProductDescription { get; set; }
            public string languageCode { get; set; }
        }
    }
}
