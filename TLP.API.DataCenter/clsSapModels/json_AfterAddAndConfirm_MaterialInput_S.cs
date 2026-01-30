using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class json_AfterAddAndConfirm_MaterialInput_S
    {
        public class Rootobject
        {
            public Soapenvenvelope soapenvEnvelope { get; set; }
        }

        public class Soapenvenvelope
        {
            public string soapenvHeader { get; set; }
            public Soapenvbody soapenvBody { get; set; }
        }

        public class Soapenvbody
        {
            public N0prodlotbundlemaintainconfirmation_Sync_V1 n0ProdLotBundleMaintainConfirmation_sync_V1 { get; set; }
        }

        public class N0prodlotbundlemaintainconfirmation_Sync_V1
        {
            public Productionlotresponse ProductionLotResponse { get; set; }
        }

        public class Productionlotresponse
        {
            public string ProductionLotUUID { get; set; }
            public Productionlotlog ProductionLotLog { get; set; }
            //public Productionlotlog[] ProductionLotLog { get; set; }
        }

        public class Productionlotlog
        {
            public string NodeName { get; set; }
            public string NodeID { get; set; }
            public string SeverityCode { get; set; }
            public string Note { get; set; }
        }

    }
}
