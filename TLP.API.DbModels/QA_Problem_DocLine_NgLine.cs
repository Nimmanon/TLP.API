using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class QA_Problem_DocLine_NgLine
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("QA_Problem_DocLine_Ng")]
        public Int64 QA_Problem_DocLine_NgId { get; set; }

        [Required]
        [ForeignKey("QA_Problem_List")]
        public Int64 QA_Problem_ListId { get; set; }

        public decimal DetailNgQty { get; set; }

        public int FixIn { get; set; } // 1 = ซ่อมในไลน์ , 2 = คืนกลุ่มนำไปซ่อม

        public bool FixPass { get; set; }
                
        [StringLength(10)]
        public string FixPassBy { get; set; } //user
                                              
        public virtual QA_Problem_DocLine_Ng QA_Problem_DocLine_Ng { get; set; }
        public virtual QA_Problem_List QA_Problem_List { get; set; }
    }
}
