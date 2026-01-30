using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels.Dashboard
{
    public class sapProductionLot
    {
        public class Rootobject
        {
            public D d { get; set; }
        }

        public class D
        {
            public Result[] results { get; set; }
        }

        public class Result
        {
            public DateTime CACCPSTDAT { get; set; }
            public string CPEL_ID { get; set; }
            public string CPCH_NA { get; set; }
            public string CPRSVERS { get; set; }
            public string Cs1ANs923BBCE67E40892 { get; set; }
            public string Cs1ANsE8572199D3A8C11 { get; set; }
            public string KCOPEN_QUANTITY { get; set; }
            public string CMATERIAL { get; set; }
            public string TMATERIAL { get; set; }
        }

    }
}
