using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsShopFloor
{
    [NotMapped]
    [Keyless]
    public class shopfloor_SM_Bom_WireOnly
    {
        public string BomID { get; set; }
        public string InputProductCategory { get; set; }
        public string SpecProperty { get; set; }
        public string InputProductDescription { get; set; }
    }
}
