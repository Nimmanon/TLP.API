using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class QA_Problem_DocLine_NgTask
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("QA_Problem_DocLine_Ng")]
        public Int64 QA_Problem_DocLine_NgId { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public Decimal? CalTime { get; set; }

        public Decimal TotalTime { get; set; }

        public decimal TaskQty { get; set; }

        [Required]
        [StringLength(10)]
        public string TaskBy { get; set; } //user 

        public virtual QA_Problem_DocLine_Ng QA_Problem_DocLine_Ng { get; set; }

    }
}
