using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class DUMPDATA_SAP_PurchaseOrderMonitoring
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [StringLength(40)]
        public string AccountId { get; set; } //รหัส 

        [StringLength(80)]
        public string AccountName { get; set; } 

        [Required]
        public int StatusId { get; set; }

        [Required]
        [StringLength(80)]
        public string StatusName { get; set; }

        [Required]
        [StringLength(40)]
        public string PurchaseOrderId { get; set; }

        [Required]
        public int PurchaseOrderLine { get; set; }

        [Required]
        [StringLength(80)]
        public string ItemId { get; set; }

        [Required]
        [StringLength(80)]
        public string ItemDescription { get; set; }

        [Required]
        public DateTime CreatePurchaseDate { get; set; }

        [Required]
        [StringLength(40)]
        public string Ext_SO { get; set; }
        [Required]
        [StringLength(40)]
        public string Ext_PO { get; set; }
        [Required]
        [StringLength(40)]
        public string Ext_ProductionOrder { get; set; }

        [Required]
        public decimal UnitPrice { get; set; }

        [Required]
        public decimal OderQty { get; set; }

        [Required]
        public decimal DeliveredQty { get; set; }

        [Required]
        public decimal OpenQty { get; set; }// Remain

        [Required]
        public DateTime LastDumpUpdate { get; set; }
        public DateTime? DeliveredDate { get; set; }
    }
}
