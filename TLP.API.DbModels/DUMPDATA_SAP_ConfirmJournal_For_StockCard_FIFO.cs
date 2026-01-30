using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class DUMPDATA_SAP_ConfirmJournal_For_StockCard_FIFO
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 ID { get; set; }

        public DateTime Actual_Execution_On { get; set; }
        public DateTime Business_Transaction { get; set; }

        [StringLength(80)]
        public string ProductID { get; set; }

        public Int64 ConfID { get; set; }

        [StringLength(10)]
        public string ConfTypeID { get; set; } //--> DUMPDATA_SAP_CodeList

        [StringLength(10)]
        public string ReversalStatusID { get; set; } //--> DUMPDATA_SAP_CodeList

        public Int64? ReversalConfirmationID { get; set; }

        [StringLength(10)]
        public string ConfDocumentTypeID { get; set; }//--> DUMPDATA_SAP_CodeList

        [StringLength(10)]
        public string InventoryChangeReasonID { get; set; } //--> DUMPDATA_SAP_CodeList

        [StringLength(10)]
        public string ReferenceDocumentTypeID { get; set; } //--> DUMPDATA_SAP_CodeList

        [StringLength(10)]
        public string OperationTypeID { get; set; } //--> DUMPDATA_SAP_CodeList

        [StringLength(40)]
        public string ReferenceDocumentID { get; set; }

        [StringLength(25)]
        public string StorageLocationID { get; set; }

        [StringLength(10)]
        public string UnitID { get; set; } //--> DUMPDATA_SAP_CodeList

        [StringLength(10)]
        public string CurrencyID { get; set; } //--> DUMPDATA_SAP_CodeList

        public decimal ExchangeRate { get; set; }

        public decimal IncreasingQty { get; set; }
        public decimal DecreasingQty { get; set; }
        public decimal EffectiveQty { get; set; }
        public decimal NetPrice { get; set; }
        public decimal PriceQuantity { get; set; }
    }
}
