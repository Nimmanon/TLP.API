using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsPostDeleteSpecDemand
    {
        public string saleOrder { get; set; }
        public List<clsDeleteSpecDemandLine> listLine { get; set; }
    }
}
