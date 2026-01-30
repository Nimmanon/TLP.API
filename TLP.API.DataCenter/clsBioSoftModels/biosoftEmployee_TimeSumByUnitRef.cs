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
    public class biosoftEmployee_TimeSumByUnitRef
    {
        public string UnitRef { get; set; }
        public string Line { get; set; }
        public DateTime WorkDate { get; set; }
        public string StrWorkDate { get; set; }
        public Int32 Total_Employee { get; set; }
        public Int32 Working_Employee { get; set; }
        public Int32 NormalWorkCal { get; set; }
        public Int32 Overtime { get; set; }
    }
}
