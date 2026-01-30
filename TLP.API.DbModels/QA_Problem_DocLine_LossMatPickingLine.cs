using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class QA_Problem_DocLine_LossMatPickingLine
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("QA_Problem_DocLine_LossMatPicking")]
        public Int64 QA_Problem_DocLine_LossMatPickingId { get; set; }

        public int LineNum { get; set; }
            
        [StringLength(40)]
        public string MatType { get; set; }

        [Required]
        [StringLength(40)]
        public string MatId { get; set; }

        [Required]
        [StringLength(80)]
        public string MatName { get; set; }

        [Required]
        public decimal OriginPrice { get; set; }
             
        public decimal? EditPrice { get; set; }

        [Required]
        public decimal Qty { get; set; }

        [Required]
        public decimal TotalPrice { get; set; }

        [StringLength(250)]
        public string Remark { get; set; }

        public virtual QA_Problem_DocLine_LossMatPicking QA_Problem_DocLine_LossMatPicking { get; set; }

    }
}
