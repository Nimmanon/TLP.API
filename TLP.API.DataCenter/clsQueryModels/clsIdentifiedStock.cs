using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsIdentifiedStock
    {
        public string ErrorMessage { get; set; }

        public string IdentifiedStockId { get; set; }

        public string ProductId { get; set; }

        public string IdentifiedStockStatus { get; set; }
    }
}
