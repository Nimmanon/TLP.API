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
    public class biosoftEmployee
    {
        public string Code { get; set; }

        public string Name { get; set; }
        public string Department { get; set; }
        public string UnitRef { get; set; }
        public byte[] Image { get; set; }
    }
}
