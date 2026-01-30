using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class QA_Problem_List
    {
        public QA_Problem_List()
        {
            QA_Problem_DocLine_NgLines = new HashSet<QA_Problem_DocLine_NgLine>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [StringLength(50)]
        public string ProblemGroup { get; set; }

        [Required]
        [StringLength(150)]
        public string ProblemName { get; set; }

        public bool Status { get; set; }

        [Required]
        [StringLength(10)]
        public string CreateBy { get; set; } //user 

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CreateDate { get; set; } //วันที่

        [StringLength(10)]
        public string LastUpdateBy { get; set; } //user 
       
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? LastUpdateDate { get; set; } //วันที่

        public virtual ICollection<QA_Problem_DocLine_NgLine> QA_Problem_DocLine_NgLines { get; set; }
    }
}
