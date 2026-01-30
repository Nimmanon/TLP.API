using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsProductionSpecAssignment_Act
    {
        public string ID { get; set; }
        public string ProductionSpecAssignmentID { get; set; }
        public string OperationID { get; set; }
        public string ActivityID { get; set; }
        public string Prodspc1_Code { get; set; }
        public string Prodspc1_Name { get; set; }
        public string Prodspc2_Code { get; set; }     
        public string Prodspc2_Name { get; set; }
    }
}
