using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class AC_BillingNote_Receipt
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("AC_BillingNote_DocHeader")]
        public Int64 AC_BillingNote_DocHeaderId { get; set; }

        [Required]
        [StringLength(25)]
        public string DocId { get; set; } //Receipt No
      
        [StringLength(250)]
        public string ForPaymentOf { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime ReceiptDate { get; set; } //วันที่

        public bool SelectCheque { get; set; }
        
        [StringLength(25)]
        public string BankCheque { get; set; }

        [StringLength(25)]
        public string ChequeNo { get; set; }

        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? ChequeDate { get; set; } //วันที่

        public bool SelectTransfer { get; set; }

        [StringLength(25)]
        public string BankTransfer { get; set; }

        public bool SelectCash { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CreateDate { get; set; } //วันที่

        public virtual AC_BillingNote_DocHeader AC_BillingNote_DocHeader { get; set; }
    }
}
