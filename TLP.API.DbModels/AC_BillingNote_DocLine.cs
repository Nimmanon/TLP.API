using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class AC_BillingNote_DocLine
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("AC_BillingNote_DocHeader")]
        public Int64 AC_BillingNote_DocHeaderId { get; set; }

        [Required]
        [StringLength(25)]
        public string InvoiceId { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime InvoiceDate { get; set; } //วันที่

        [Required]
        public decimal NetPrice { get; set; }

        [Required]
        public decimal VatPrice { get; set; }

        [Required]
        public decimal GrossPrice { get; set; }

        public virtual AC_BillingNote_DocHeader AC_BillingNote_DocHeader { get; set; }
    }
}
