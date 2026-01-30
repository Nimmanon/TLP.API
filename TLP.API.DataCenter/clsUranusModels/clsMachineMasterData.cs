using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsUranusModels
{
    [NotMapped]
    [Keyless]
    public class clsMachineMasterData
    {
        public string MacType { get; set; }
        public string ID { get; set; }
        public string MacName { get; set; }
        public int StdPerHour { get; set; }
        public int MaxTask { get; set; }
        public int ErrorStatus { get; set; }
        public string ErrorReason { get; set; }
    }
}
