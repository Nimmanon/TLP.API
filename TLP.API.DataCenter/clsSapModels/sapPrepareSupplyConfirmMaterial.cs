using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapPrepareSupplyConfirmMaterial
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
            public string CPRODUCTION_ORDER_UUID { get; set; } //ProductionOrderID
            public string CPO_STATUS { get; set; }//ProductionOrderStatusID
            public string TPO_STATUS { get; set; }//ProductionOrderStatus
            public DateTime CPO_REQSTART_DATE { get; set; }//ProductionOrderRequestedStart Date
            public DateTime CPO_REQEND_DATE { get; set; }
            public string CPRODUCT_UUID { get; set; }//ProductID
            public string TPRODUCT_UUID { get; set; }//ProductName
            public string CTASK_ID { get; set; }//TaskID
            public string CSTATUS { get; set; }//StatusID
            public string TSTATUS { get; set; }//Status
            public string COPERATION_TYPE { get; set; }//OperationTypeID
            public string TOPERATION_TYPE { get; set; }//OperationType
            public string CPL_PRODUCT_ID { get; set; }//InputProduct
            public string TPL_PRODUCT_ID { get; set; }//InputProductName
            public string CPROD_CATG_UUID { get; set; }//InputProduct Category ID
            public string TPROD_CATG_UUID { get; set; }//InputProduct Category Name
            public string CPL_CONF_FINISHED { get; set; }//Finished
            public string CPL_SRC_LOG_AREA_ID { get; set; }//SourceAreaID
            public string CPL_IDENTIFIED_STOCK_ID { get; set; }//IdentifiedStockID
            public string KCPL_PLANNED_QTY { get; set; }//PlannedQty
            public string TPL_PLANNED_QTY_UOM { get; set; }
            public string KCPL_TOT_CONF_QTY { get; set; }//ConfQty
            public string KCPL_OPEN_QTY { get; set; }//OpenQty

        }



    }
}
