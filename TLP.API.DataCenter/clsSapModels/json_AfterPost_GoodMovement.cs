using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class json_AfterPost_GoodMovement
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
            public N0goodsandactivityconfoirmationgoodsmovementresponse n0GoodsAndActivityConfoirmationGoodsMovementResponse { get; set; }
        }

        public class N0goodsandactivityconfoirmationgoodsmovementresponse
        {
            public Gacdetails GACDetails { get; set; }
        }

        public class Gacdetails
        {
            public string ExternalGACID { get; set; }
            public string GACUUID { get; set; }
            public int GACID { get; set; }
        }

    }
}
