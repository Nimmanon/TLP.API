using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class json_AfterCreate_IdentifiedStock
    {

        public class Rootobject
        {
            public SoapEnvEnvelope soapenvEnvelope { get; set; }
        }

        public class SoapEnvEnvelope
        {
            public string xmlnssoapenv { get; set; }
            public object soapenvHeader { get; set; }
            public SoapEnvBody soapenvBody { get; set; }
        }

        public class SoapEnvBody
        {
            public N0Identifiedstockmaintainresponsemessage n0IdentifiedStockMaintainResponseMessage { get; set; }
        }

        public class N0Identifiedstockmaintainresponsemessage
        {
            public string xmlnsn0 { get; set; }
            public string xmlnsprx { get; set; }
            public Log Log { get; set; }
            public Identifiedstockresponse IdentifiedStockResponse { get; set; }
        }

        public class Log
        {
            public string MaximumLogItemSeverityCode { get; set; }
            public Item Item { get; set; }
        }

        public class Item
        {
            public string TypeID { get; set; }
            public string CategoryCode { get; set; }
            public string SeverityCode { get; set; }  // 1=info, 2 warn , 3 error
            public string ReferenceObjectNodeSenderTechnicalID { get; set; }
            public string Note { get; set; }
        }

        public class Identifiedstockresponse
        {
            public string ObjectNodeSenderTechnicalID { get; set; }
            public string ChangeStateID { get; set; }
            public string IdentifiedStockID { get; set; }
            public string IdentifiedStockUUID { get; set; }
        }

    }
}
