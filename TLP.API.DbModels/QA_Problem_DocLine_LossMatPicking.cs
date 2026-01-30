using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class QA_Problem_DocLine_LossMatPicking
    {
        public QA_Problem_DocLine_LossMatPicking()
        {
            QA_Problem_DocLine_LossMatPickingLines = new HashSet<QA_Problem_DocLine_LossMatPickingLine>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        //ไม่ Generate Auto { 210400001-LOSS-1 }
        [Required]
        [StringLength(25)]
        public string DocId { get; set; }

        [Required]
        [ForeignKey("QA_Problem_Header")]
        public Int64 QA_Problem_HeaderId { get; set; }

        [Required]
        [StringLength(25)]
        public string Department { get; set; }

        [StringLength(150)]
        public string Cause { get; set; }

        [StringLength(250)]
        public string Remark { get; set; }

        [StringLength(10)]
        public string LossBy { get; set; } //user 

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
        public virtual ICollection<QA_Problem_DocLine_LossMatPickingLine> QA_Problem_DocLine_LossMatPickingLines { get; set; }
    }
}
