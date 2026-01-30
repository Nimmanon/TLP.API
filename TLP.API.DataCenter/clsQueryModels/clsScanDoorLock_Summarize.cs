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
    public class clsScanDoorLock_Summarize
    {
        public int Employee { get; set; }
        public string Sex { get; set; }
        public string Name { get; set; }
        public string Division { get; set; }
        public string DivisionName { get; set; }
        public string UnitRef { get; set; }
        public string UnitName { get; set; }
        public int? Total_Minute { get; set; }
        public int? Give_UseTime { get; set; }
        public int? Use_Time { get; set; }
        public decimal? Percent_Use_Time { get; set; }
        public int? Count_Use { get; set; }
        public int? Count_Error { get; set; }
        public int? Locat_1 { get; set; }
        public int? Locat_2 { get; set; }
        public int? Locat_3 { get; set; }
        public int? Locat_4 { get; set; }
        public int? Locat_5 { get; set; }
        public int? Locat_6 { get; set; }
    }
}
