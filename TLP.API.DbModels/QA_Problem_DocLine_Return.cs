using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class QA_Problem_DocLine_Return
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        //ไม่ Generate Auto { 210400001-RETURN-1 }
        [Required]
        [StringLength(25)]
        public string DocId { get; set; }

        [Required]
        [ForeignKey("QA_Problem_Header")]
        public Int64 QA_Problem_HeaderId { get; set; }

        [Required]
        public DateTime ReturnDate { get; set; }

        [Required]
        [StringLength(40)]
        public String ShortName { get; set; }

        [StringLength(25)]
        public string SO { get; set; }

        [StringLength(25)]
        public string ProductionOrder { get; set; }

        [Required]
        [StringLength(40)]
        public string ProductId { get; set; }

        [StringLength(40)]
        public string AccountId { get; set; }

        [Required]
        public decimal ReturnQty { get; set; }

        public DateTime? PoCreateDate { get; set; }

        [StringLength(25)]
        public string PO { get; set; }

        public DateTime? OldDue { get; set; }
        public DateTime? NewDue { get; set; }

        [StringLength(150)]
        public string Remark { get; set; }

        [Required]
        [StringLength(10)]
        public string CreateBy { get; set; } //user 

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CreateDate { get; set; } //วันที่

        [StringLength(10)]
        public string ReturnBy { get; set; } //user 

        [StringLength(10)]
        public string ReceiveBy { get; set; } //user 

        public bool Pass { get; set; }

        [StringLength(10)]
        public string PassBy { get; set; } //user 

        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? PassDate { get; set; } //วันที่

        public virtual QA_Problem_Header QA_Problem_Header { get; set; }
    }
}
