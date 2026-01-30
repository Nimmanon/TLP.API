using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PN_DeliveryPlan
    {
        public PN_DeliveryPlan()
        {
            PN_DeliveryPlanPairInvoices = new HashSet<PN_DeliveryPlanPairInvoice>();
            PN_DeliveryPlanPairTags = new HashSet<PN_DeliveryPlanPairTag>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 ID { get; set; }

        [Required]
        [StringLength(15)]
        public string CUST { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime DLVDATE { get; set; }

        [Required]
        [StringLength(15)]
        public string PERIOD { get; set; }

        [Required]
        [StringLength(15)]
        public string LINE { get; set; }

        [StringLength(15)]
        public string SEQ { get; set; }

        [Required]
        [StringLength(25)]
        public string PO { get; set; }

        [Required]
        [StringLength(50)]
        public string ITEMID { get; set; }

        [Required]
        public decimal REQUEST { get; set; }

        [StringLength(150)]
        public string REMARK { get; set; }

        [Required]
        [StringLength(15)]
        public string CREATE_USER { get; set; }

        public Int64? SPLIT_ID { get; set; }

        public bool SPLIT_STATUS { get; set; }

        [StringLength(50)]
        public string SPLIT_REMARK { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CREATE_DATE { get; set; }

        public virtual ICollection<PN_DeliveryPlanPairInvoice> PN_DeliveryPlanPairInvoices { get; set; }
        public virtual ICollection<PN_DeliveryPlanPairTag> PN_DeliveryPlanPairTags { get; set; }
    }
}
