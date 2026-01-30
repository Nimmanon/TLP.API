using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PC_BalanceMat_PurchaseMonitor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("PC_BalanceMat_Header")]
        public Int64 PC_BalanceMat_HeaderId { get; set; }

        [Required]
        [StringLength(40)]
        public string SupplierId { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime PurchaseOrderCreateDate { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime DeliveryDate { get; set; }

        [Required]
        [StringLength(40)]
        public string PeriodWeek { get; set; }

        [Required]
        [StringLength(40)]
        public string PurchaseOrderId { get; set; }

        [Required]
        public int PurchaseOrderItemId { get; set; }

        [Required]
        [StringLength(80)]
        public string ProductId { get; set; }

        [Required]
        [StringLength(40)]
        public string UnitId { get; set; }

        public decimal NetPrice { get; set; }
        public decimal OrderedQuantity { get; set; }
        public decimal DeliveredQuantity { get; set; }
        public decimal RemainQuantity { get; set; }

        public virtual PC_BalanceMat_Header PC_BalanceMat_Header { get; set; }
    }
}
