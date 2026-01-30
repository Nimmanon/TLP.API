using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsBioSoftModels
{
    [NotMapped]
    [Keyless]
    public class biosoftEmployee_DepartmentAttendance
    {
        public string MM { get; set; }
        public string Department { get; set; }
        public string Division { get; set; }
        public string DivisionName { get; set; }
        public string Unitref { get; set; }
        public string UnitrefName { get; set; }
        public decimal Total_WorkTime { get; set; }
        public decimal Leave { get; set; }
        public string LeaveType { get; set; }
        public decimal Actual_Normal_WorkTime { get; set; }
        public decimal Actual_Normal_OT { get; set; }
        public decimal Actual_Offday_Normal { get; set; }
        public decimal Actual_Offday_OT { get; set; }
    }
}
