using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class DUMPDATA_SAP_TmpInboundForCal
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        public DateTime DeliveryDate { get; set; }

        [Required]
        [StringLength(40)]
        public string PurchaseOrderID { get; set; }

        [Required]
        public Int32 PurchaseOrderItem { get; set; }

        [Required]
        [StringLength(40)]
        public string InboundDeliveryID { get; set; }

        [Required]
        public decimal DeliveredQty { get; set; }
    }
}
