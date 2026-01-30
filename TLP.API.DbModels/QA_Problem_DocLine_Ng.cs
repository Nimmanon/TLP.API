using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class QA_Problem_DocLine_Ng
    {
        public QA_Problem_DocLine_Ng()
        {
            QA_Problem_DocLine_NgFines = new HashSet<QA_Problem_DocLine_NgFine>();
            QA_Problem_DocLine_NgLines = new HashSet<QA_Problem_DocLine_NgLine>();
            QA_Problem_DocLine_NgTasks = new HashSet<QA_Problem_DocLine_NgTask>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        //ไม่ Generate Auto { 210400001-NG-1 }
        [Required]
        [StringLength(25)]
        public string DocId { get; set; }

        [Required]
        [ForeignKey("QA_Problem_Header")]
        public Int64 QA_Problem_HeaderId { get; set; }

        [Required]
        [StringLength(40)]
        public string FromLine { get; set; }

        [Required]
        public decimal NgQty { get; set; }

        [Required]
        public decimal PriceOfOverHead_Hours { get; set; }

        [Required]
        public decimal PriceOfStartCost_Fix { get; set; }

        [Required]
        public decimal TotalServicelCost { get; set; }
        [Required]
        public decimal TotalMaterialCost { get; set; }
        [Required]
        public decimal TotalfineCost { get; set; }

        [Required]
        public decimal TotalSummarize { get; set; }

        [StringLength(150)]
        public string Remark { get; set; }       

        [Required]
        [StringLength(10)]
        public string CreateBy { get; set; } //user 

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CreateDate { get; set; } //วันที่

        public bool Pass { get; set; }

        [StringLength(10)]
        public string PassBy { get; set; } //user 

        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? PassDate { get; set; } //วันที่

        public virtual QA_Problem_Header QA_Problem_Header { get; set; }

        public virtual ICollection<QA_Problem_DocLine_NgFine> QA_Problem_DocLine_NgFines { get; set; }
        public virtual ICollection<QA_Problem_DocLine_NgLine> QA_Problem_DocLine_NgLines { get; set; }
        public virtual ICollection<QA_Problem_DocLine_NgTask> QA_Problem_DocLine_NgTasks { get; set; }
    }
}
