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
    public class biosoftEmployee_EmployeeTypeAttendance
    {
        public string MM { get; set; }
        public string EmployeeType { get; set; }
        public decimal Total_WorkTime { get; set; }
        public decimal Actual_Normal_WorkTime { get; set; }
        public decimal Actual_Normal_OT { get; set; }
        public decimal Actual_Offday_Normal { get; set; }
        public decimal Actual_Offday_OT { get; set; }
    }
}
