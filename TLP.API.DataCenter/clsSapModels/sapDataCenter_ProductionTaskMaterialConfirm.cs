using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapDataCenter_ProductionTaskMaterialConfirm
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
            public string CPL_IDENTIFIED_STOCK_ID { get; set; } //Identified Stock ID ID
            public string CPL_PRODUCT_ID { get; set; } //Input Product ID
            public string CPRODUCTION_LOT_ID { get; set; } //Production Lot ID ID
            public string CPRODUCTION_ORDER_ID { get; set; } //Production Order ID ID
            public string CSTATUS { get; set; } //Status ID
            public string CTASK_ID { get; set; } //Task ID ID
            public string KCPL_OPEN_QTY { get; set; } //Open Quantity
            public string KCPL_PLANNED_QTY { get; set; } //Planned Quantity
            public string KCPL_TOT_CONF_QTY { get; set; } //Total Confirmed Quantity
            public string TOPERATION_TYPE { get; set; } //Operation Type Text
            public string TPL_PRODUCT_ID { get; set; } //Input Product Text
            public string TSTATUS { get; set; } //Status Text
            public string CPT_RESOURCE_ID { get; set; } //Status Text
            public string TPT_RESOURCE_ID { get; set; } //Status Text

            public string TPL_PLANNED_QTY_UOM { get; set; } //Open Text
            public string TPL_TOT_CONF_QTY_UOM { get; set; } //Planned Text
            public string TPL_OPEN_QTY_UOM { get; set; } //Total Confirmed Text
        }

    }
}
