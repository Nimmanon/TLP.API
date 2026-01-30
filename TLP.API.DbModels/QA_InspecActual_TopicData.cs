using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class QA_InspecActual_TopicData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("QA_InspecActual_Header")]
        public Int64 QA_InspecActual_HeaderId { get; set; }

        [Required]
        public int GroupId { get; set; }

        [Required]
        public int GroupLineNumber { get; set; }

        [Required]
        [StringLength(150)]
        public string TopicDetail { get; set; }

        public decimal? Min { get; set; }

        public decimal? Max { get; set; }

        [Required]
        [ForeignKey("QA_InspecMeasuring_Tool")]
        public Int64 QA_InspecMeasuring_ToolId { get; set; }

        [StringLength(50)]
        public string Value_1 { get; set; }

        [StringLength(50)]
        public string Value_2 { get; set; }

        [StringLength(50)]
        public string Value_3 { get; set; }

        [StringLength(50)]
        public string Value_4 { get; set; }

        [StringLength(50)]
        public string Value_5 { get; set; }

        [StringLength(50)]
        public string Value_Judgement { get; set; }

        [StringLength(50)]
        public string Value_Remark { get; set; }

        public virtual QA_InspecActual_Header QA_InspecActual_Header { get; set; }
        public virtual QA_InspecMeasuring_Tool QA_InspecMeasuring_Tool { get; set; }
    }
}
