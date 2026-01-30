using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class DUMPDATA_SAP_ProductionOrderHeader
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Int64 ProductionOrderID { get; set; } //Production Order ID -CID_CONTENT
        public Int64? ProductionOrderID_SM { get; set; } //Production SM
        public Int64 ProductionLotID { get; set; } //Production Lot ID ID -CPRODUCTION_LOT_ID
        public Int32 ProductionOrderStatusID { get; set; } //Production Order Status ID -CSTATUS_LIFE_CYCLE_STATUS_CODE
       
        [StringLength(40)]
        public string ProductionOrderStatusText { get; set; } //Production Order Status Text -TSTATUS_LIFE_CYCLE_STATUS_CODE
        public Int64 ProductionRequestID { get; set; } //Production Request ID -CPROD_REQUEST_ID        
        public bool MainOrder { get; set; }
        [StringLength(150)]
        public string SO { get; set; } //SO -Cs1ANs923BBCE67E40892
        [StringLength(80)]
        public string WO { get; set; } //WO -Cs1ANsE8572199D3A8C11
        [StringLength(40)]
        public string ProductSpecificationID { get; set; } //Product Specification ID -CPRS_ID
        [StringLength(40)]
        public string ReleasedExecutionModelID { get; set; } //Released Execution Model ID -CRELEASED_EXECUTION_MODEL_ID
        [StringLength(15)]
        public string ReleasedExecutionModelVersionID { get; set; } //Released Execution Model Version ID -CREPM_VERSION_ID
        [StringLength(40)]
        public string ProductID { get; set; } //Product ID -CMATERIAL_ID
        [StringLength(80)]
        public string ProductText { get; set; } //Product Text -TMATERIAL_ID
        [StringLength(40)]
        public string ProductCategoryID { get; set; } //Product Category ID -CPRODUCT_CATEGORY_ID

        public int SM_ConsumtionMatStatus { get; set; } // 0 : ไม่พบ Order , 1 : ยังไม่ครบ , 2 : เบิกครบ
        public decimal? SM_Fullfill { get; set; }
        public int AS_ConsumtionMatStatus { get; set; } // 0 : ไม่พบ Order , 1 : ยังไม่ครบ , 2 : เบิกครบ

        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? CreateOn { get; set; } //Created On -CPO_CREATED_ON
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? RequestedStart { get; set; } //Requested Start -CREQUESTED_EXEC_PERIOD_START
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? RequestedEnd { get; set; } //Requested End -CREQUESTED_EXEC_PERIOD_END
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? EarliestStart { get; set; } //Earliest Start -CEARLIEST_EXEC_PERIOD_START
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? LatestStart { get; set; } //Latest Start -CLATEST_EXEC_PERIOD_START
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? EarliestEnd { get; set; } //Earliest End -CEARLIEST_END_DATE_TIME
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? LatestEnd { get; set; } //Latest End -CLATEST_EXEC_PERIOD_END    
        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime ChangedOn { get; set; } //Changed On

        public decimal PlanedQty { get; set; } //kf Plane -KCPLANNED_QUANTITY
        public decimal FullfillQty { get; set; } //kf Fullfill -KCFULFILLED_QUANTITY        
        public decimal ScrapFactor { get; set; } //kf Scrap -KCSCRAP_FACTOR
        public decimal OpenQty { get; set; } //kf Open -KCOPEN_QUANTITY

        public bool? _5000_StatusFinished { get; set; }
        public decimal? _5000_ConfirmQty { get; set; }
        public bool? _5500_StatusFinished { get; set; }
        public decimal? _5500_ConfirmQty { get; set; }
        public bool? _7000_StatusFinished { get; set; }
        public decimal? _7000_ConfirmQty { get; set; }
        public bool? _7100_StatusFinished { get; set; }
        public decimal? _7100_ConfirmQty { get; set; }
        public bool? _7200_StatusFinished { get; set; }
        public decimal? _7200_ConfirmQty { get; set; }
        public bool? _8000_StatusFinished { get; set; }
        public decimal? _8000_ConfirmQty { get; set; }
        public bool? _8900_StatusFinished { get; set; }
        public decimal? _8900_ConfirmQty { get; set; }
        public bool? _9000_StatusFinished { get; set; }
        public decimal? _9000_ConfirmQty { get; set; }

        public decimal? Stock_WH06_Common { get; set; }
        public decimal? Stock_WH06_Customer { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime DumpDateTime { get; set; }
    }
}
