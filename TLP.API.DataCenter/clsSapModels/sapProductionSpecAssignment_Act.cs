using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapProductionSpecAssignment_Act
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
            public string ActivityID { get; set; }
            public bool AllowSpecAssignment { get; set; }
            public string ConnectionText_Operation { get; set; }
            public string ConnectionText_Activity { get; set; }
            public string ConnectionText_Mat { get; set; }
            public bool MaterialContain { get; set; }
            public string OperationTypeCode { get; set; }
            public string OperationID { get; set; }
            public string Prodspc1_Code { get; set; }
            public string Prodspc2_Code { get; set; }
            public string Prodspc1_Name { get; set; }
            public string Prodspc2_Name { get; set; }
            public string Remark { get; set; }
            public string SAP_UUID { get; set; }
        }
    }
}
