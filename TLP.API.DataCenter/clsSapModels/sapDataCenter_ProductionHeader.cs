using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapDataCenter_ProductionHeader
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
            public string CEARLIEST_END_DATE_TIME  { get; set; } //Earliest End
            public string CEARLIEST_EXEC_PERIOD_START { get; set; } //Earliest Start
            public string CID_CONTENT { get; set; } //Production Order ID
            public string CLATEST_EXEC_PERIOD_END { get; set; } //Latest End
            public string CLATEST_EXEC_PERIOD_START { get; set; } //Latest Start
            public string CMATERIAL_ID { get; set; } //Product ID
            public string CPO_CHANGED_ON { get; set; } //Changed On
            public string CPO_CREATED_ON { get; set; } //Created On
            public string CPRODUCTION_LOT_ID { get; set; } //Production Lot ID ID
            public string CPRODUCT_CATEGORY_ID { get; set; } //Product Category ID
            public string CPROD_REQUEST_ID { get; set; } //Production Request ID
            public string CPRS_ID { get; set; } //Product Specification ID
            public string CRELEASED_EXECUTION_MODEL_ID { get; set; } //Released Execution Model ID
            public string CREPM_VERSION_ID { get; set; } //Released Execution Model Version ID
            public string CREQUESTED_EXEC_PERIOD_END { get; set; } //Requested End
            public string CREQUESTED_EXEC_PERIOD_START { get; set; } //Requested Start
            public string CSTATUS_LIFE_CYCLE_STATUS_CODE { get; set; } //Production Order Status ID
            public string Cs1ANs923BBCE67E40892 { get; set; } //SO
            public string Cs1ANsE8572199D3A8C11 { get; set; } //WO
            public string KCFULFILLED_QUANTITY { get; set; } //kf Fullfill
            public string KCOPEN_QUANTITY { get; set; } //kf Open
            public string KCPLANNED_QUANTITY { get; set; } //kf Plane
            public string KCSCRAP_FACTOR { get; set; } //kf Scrap
            public string TMATERIAL_ID { get; set; } //Product Text
            public string TSTATUS_LIFE_CYCLE_STATUS_CODE { get; set; } //Production Order Status Text
        }

    }
}
