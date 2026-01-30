using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsQuery_woso_update2
    {
        public string Csrf { get; set; }
        public string ObjectID { get; set; }
        public string SO_KUT { get; set; }
        public string WO_KUT { get; set; }
        public string ID { get; set; }
        public string LifeCycleStatusCode { get; set; }
        public DateTime? EndDateTime { get; set; }
    }
}
