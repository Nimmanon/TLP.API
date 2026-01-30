using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class QA_Problem_Header
    {
        public QA_Problem_Header()
        {
            QA_Problem_DocLine_Ngs = new HashSet<QA_Problem_DocLine_Ng>();
            QA_Problem_DocLine_LossMatPickings = new HashSet<QA_Problem_DocLine_LossMatPicking>();
            QA_Problem_DocLine_Returns = new HashSet<QA_Problem_DocLine_Return>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]//ไม่ Generate Auto { 210400001 }
        public Int64 DocId { get; set; }
       
        public Int64? Reff_OS_Recieve_DocLine_DocId { get; set; }

        [StringLength(25)]
        public string Reff_OS_Recieve_ProcessControl_Header_DocId { get; set; }

        [Required]
        [StringLength(25)]
        public string ProductionOrder { get; set; }

        [Required]
        public int DocType { get; set; } // 1 = NG จากกลุ่ม , 2 = NG จากไลน์ , 3 = NG จากลูกค้า ,4 = ขาด , 5 = คืน

        [Required]
        public int DocStatus { get; set; } // 0 = Cancel , 1 = Create , 2 = Inprocess , 3 = Finish , 4 = Cancel As Finish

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

        public virtual ICollection<QA_Problem_DocLine_Ng> QA_Problem_DocLine_Ngs { get; set; }
        public virtual ICollection<QA_Problem_DocLine_LossMatPicking> QA_Problem_DocLine_LossMatPickings { get; set; }
        public virtual ICollection<QA_Problem_DocLine_Return> QA_Problem_DocLine_Returns { get; set; }
    }
}
