using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapProductionSpec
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
            public string prodspc_Code { get; set; }
            public string prodspc_Name { get; set; }
            public DateTime prodspc_ValidToDate { get; set; }
            public DateTime prodspc_ValidfromDate { get; set; }
            public string prodspc_AttribConcatenate { get; set; }
            public bool prodspc_ActiveIndicator { get; set; }
            public string prodspc_Remark { get; set; }
            public Productionspec_Listattribute[] ProductionSpec_ListAttribute { get; set; }
        }

        public class Productionspec_Listattribute
        {
            public string ObjectID { get; set; }
            public string ParentObjectID { get; set; }
            public string attrib_ProdspcCode { get; set; }
            public string attrib_Torrance { get; set; }
            public decimal attrib_Quantity { get; set; }
            public string unitCode { get; set; }
            public string unitCodeText { get; set; }
            public string attrib_Value { get; set; }
            public string attrib_Code { get; set; }
            public string attrib_Name { get; set; }
            public object SAP_ToCodeList { get; set; }
        }

    }
}
