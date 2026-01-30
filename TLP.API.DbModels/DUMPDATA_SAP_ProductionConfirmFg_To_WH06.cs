using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class DUMPDATA_SAP_ProductionConfirmFg_To_WH06
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Int64 ConfID { get; set; } //	Conf.ID

        public Int32 ConfTypeID { get; set; } // Conf.Type ID

        [StringLength(80)]
        public string ConfTypeText { get; set; } // Conf.Type Text

        public Int32 ReversalStatusID { get; set; } // Reversal Status ID 

        [StringLength(80)]
        public string ReversalStatusText { get; set; } // Reversal Status Text

        public Int64? ReversedConfirmationID { get; set; } // Reversed Confirmation ID

        [StringLength(40)]
        public string CreatedOn { get; set; } // Created On

        public DateTime ActualExecutionOnDate { get; set; } // Actual Execution On (Date)

        [StringLength(40)]
        public string SapProductionOrder { get; set; } // Reference Document ID (SAP Production Order)

        [StringLength(40)]
        public string AxOrderNo { get; set; } // AX Order No. ID

        public Int64 TaskID { get; set; } // Task ID

        [StringLength(40)]
        public string ProductID { get; set; } // Product ID

        [StringLength(80)]
        public string ProductText { get; set; } // Product Text

        [StringLength(40)]
        public string ProductCategoryID { get; set; } // Product Category ID

        [StringLength(80)]
        public string ProductCategoryText { get; set; } // Product Category Text

        [StringLength(40)]
        public string LogisticsAreaID { get; set; } // Logistics Area ID

        [StringLength(40)]
        public string IdentifiedStockID { get; set; } // Identified Stock ID

        public decimal ConfirmedScrapQty { get; set; } // Confirmed Scrap
        public decimal ConfirmedQty { get; set; } // Confirmed Qty
        public decimal IncreasingQty { get; set; } // Increasing Qty
        public decimal DecreasingQty { get; set; } // Decreasing Qty
        public decimal EffectiveQty { get; set; } // Effective Qty

        [StringLength(25)]
        public string RouteCardID { get; set; }

        public bool AddManual { get; set; }
    }
}
