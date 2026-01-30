using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class DUMPDATA_SAP_Notification_NotReleased
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [StringLength(80)]
        public string PurchaseOrderId { get; set; }

        [Required]
        public int PurchaseOrderLine { get; set; }

        [Required]
        [StringLength(80)]
        public string NotificationId { get; set; }

        [Required]
        [StringLength(15)]
        public string NotificationLine { get; set; }

        [StringLength(40)]
        public string DocId { get; set; }

        public bool Cancel { get; set; }

        [Required]
        [StringLength(80)]
        public string ItemId { get; set; }

        [Required]
        public decimal DeliveredQty { get; set; }

        [Required]
        public decimal NetPrice { get; set; }

        [Required]
        [StringLength(40)]
        public string SupplierId { get; set; }
    }
}
