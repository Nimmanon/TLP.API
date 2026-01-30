using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    [NotMapped]
    [Keyless]
    public class clsScanDoorLock_ByDateAndEmpid
    {
        public int Empid { get; set; }
        public Int64 LocationId { get; set; }
        public string LocationName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? Difftime_Total_Second { get; set; }
        public int? Difftime_Total_Minute { get; set; }
        public int? Breaktime_Total_Second { get; set; }
        public int? Breaktime_Total_Minute { get; set; }
        public bool ErrorStatus { get; set; }
    }
}
