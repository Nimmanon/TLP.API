using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsNotification
    {
        public string MaxSeverityCode { get; set; }
        public string ErrorMessage { get; set; }
        public string DeliveryNotificationID { get; set; }
    }
}
