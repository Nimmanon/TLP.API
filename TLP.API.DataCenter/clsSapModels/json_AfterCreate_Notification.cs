using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class json_AfterCreate_Notification
    {

        public class Rootobject
        {
            public Soapenvenvelope soapenvEnvelope { get; set; }
        }

        public class Soapenvenvelope
        {
            public string xmlnssoapenv { get; set; }
            public object soapenvHeader { get; set; }
            public Soapenvbody soapenvBody { get; set; }
        }

        public class Soapenvbody
        {
            public N0Standardinbounddeliverynotificationbundlecreateconfirmation_Sync n0StandardInboundDeliveryNotificationBundleCreateConfirmation_sync { get; set; }
            public Soapenvfault soapenvFault { get; set; }
        }

        public class N0Standardinbounddeliverynotificationbundlecreateconfirmation_Sync
        {
            public string xmlnsn0 { get; set; }
            public string xmlnsprx { get; set; }
            public Standardinbounddeliverynotificationconfirmationbody StandardInboundDeliveryNotificationConfirmationBody { get; set; }
            public Log Log { get; set; }
        }

        public class Log
        {
            public string MaximumLogItemSeverityCode { get; set; }// 1=info, 2 warn , 3 error
            public Item Item { get; set; }
            
        }

        public class Item
        {
            public string TypeID { get; set; }
            public string CategoryCode { get; set; }
            public string SeverityCode { get; set; }
            public string ReferenceObjectNodeSenderTechnicalID { get; set; }
            public string Note { get; set; }
        }

        public class Standardinbounddeliverynotificationconfirmationbody
        {
            public string ReferenceObjectNodeSenderTechnicalID { get; set; }
            public string ChangeStateID { get; set; }
            public string DeliveryNotificationID { get; set; }
            public string UUID { get; set; }
        }

        public class Soapenvfault
        {
            public string faultcode { get; set; }
            public Faultstring faultstring { get; set; }
            public object detail { get; set; }
        }

        public class Faultstring
        {
            public string xmllang { get; set; }
            public string text { get; set; }
        }


    }
}
