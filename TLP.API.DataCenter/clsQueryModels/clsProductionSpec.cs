using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsProductionSpec
    {
        public string SpecCode { get; set; }
        public string SpecName { get; set; }
        public string Remark { get; set; }        
        public DateTime ValidfromDate { get; set; }
        public DateTime ValidToDate { get; set; }
        public bool ActiveIndicator { get; set; }

        public string Code { get; set; }
        public decimal Quantity { get; set; }
        public string Value { get; set; }
        public string Torrance { get; set; }  
        public string unitCode { get; set; }

    }
}
