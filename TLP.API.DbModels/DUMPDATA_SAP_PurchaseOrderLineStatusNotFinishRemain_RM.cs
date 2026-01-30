using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RM
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [StringLength(40)]
        public string SupplierID { get; set; }

        [StringLength(150)]
        public string SupplierName { get; set; }

        [StringLength(40)]
        public string PurchaseOrderID { get; set; }
        public int PurchaseOrderItem { get; set; }
        public DateTime PurchaseOrderCreateDate { get; set; }
        public DateTime? PurchaseOrderDueDate { get; set; }
        public DateTime PurchaseOrderItemLastChange { get; set; }

        [StringLength(40)]
        public string ProductID { get; set; }

        [StringLength(80)]
        public string ProductName { get; set; }

        [StringLength(80)]
        public string CategoryName { get; set; }

        [Required]
        public decimal OrderPlan { get; set; }
        [Required]
        public decimal OrderDelivered { get; set; }
        [Required]
        public decimal OrderRemain { get; set; }

        [StringLength(40)]
        public string Unit { get; set; }

        [Required]
        public DateTime LastDumpUpdate { get; set; }
    }
}
