using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class DUMPDATA_SAP_ProductionLogOutsourcePO
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        public Int64 ProductionOrderID { get; set; }

        [StringLength(40)]
        public string Ext_ProductionOrder { get; set; }

        [Required]
        [StringLength(40)]
        public string AccountId { get; set; } 

        [Required]
        [StringLength(40)]
        public string PurchaseOrderId { get; set; }

        [Required]
        public int PurchaseOrderLine { get; set; }

        [Required]
        public DateTime CreatePurchaseDate { get; set; }

        [Required]
        public decimal OderQty { get; set; }

        [Required]
        public decimal UnitPrice { get; set; }

        public decimal? RecieveBefore_Month11 { get; set; }
        public DateTime? DeliveredDate { get; set; }
    }
}
