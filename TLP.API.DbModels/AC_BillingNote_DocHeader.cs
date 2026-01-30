using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class AC_BillingNote_DocHeader
    {
        public AC_BillingNote_DocHeader()
        {
            AC_BillingNote_DocLines = new HashSet<AC_BillingNote_DocLine>();
            AC_BillingNote_Receipts = new HashSet<AC_BillingNote_Receipt>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [StringLength(40)]
        public string AccountId { get; set; }

        [StringLength(40)]
        public String ShortName { get; set; }

        [StringLength(80)]
        public string AccountName { get; set; }

        [StringLength(250)]
        public string Address { get; set; }

        [Required]
        [StringLength(25)]
        public string DocId { get; set; } //Bill No

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime BillDate { get; set; } //วันที่

        [Required]
        public int PaymentTerms { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime DueDate { get; set; } //วันที่

        [StringLength(25)]
        public string ReffNo { get; set; }

        [StringLength(250)]
        public string Remark { get; set; }

        [Required]
        [StringLength(250)]
        public string ThaiBahtText { get; set; }

        [Required]
        public decimal TotalNetPrice { get; set; }

        [Required]
        public decimal TotalVatPrice { get; set; }

        [Required]
        public decimal TotalGrossPrice { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CreateDate { get; set; } //วันที่

        public virtual ICollection<AC_BillingNote_DocLine> AC_BillingNote_DocLines { get; set; }
        public virtual ICollection<AC_BillingNote_Receipt> AC_BillingNote_Receipts { get; set; }
    }
}
