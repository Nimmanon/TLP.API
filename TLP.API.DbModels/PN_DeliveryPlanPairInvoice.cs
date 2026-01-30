using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PN_DeliveryPlanPairInvoice
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 ID { get; set; }

        [Required]
        [ForeignKey("PN_DeliveryPlan")]
        public Int64 PN_DeliveryPlanID { get; set; }

        [Required]
        [StringLength(15)]
        public string INVOICEREFF { get; set; }

        public int? INVOICELINE { get; set; }

        [Required]
        public decimal INVOICEQTY { get; set; }

        [Required]
        [StringLength(15)]
        public string CREATE_USER { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CREATE_DATE { get; set; }

        [StringLength(15)]
        public string IMPORTREFF { get; set; }

        public Int64? PN_DeliveryPlanCalID { get; set; }

        [StringLength(15)]
        public string DELETE_USER { get; set; }

        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? DELETE_DATE { get; set; }

        public virtual PN_DeliveryPlan PN_DeliveryPlan { get; set; }

    }
}
