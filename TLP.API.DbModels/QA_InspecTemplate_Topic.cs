using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class QA_InspecTemplate_Topic
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("QA_InspecTemplate_Header")]
        public Int64 QA_InspecTemplate_HeaderId { get; set; }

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

        [Required]
        [StringLength(15)]
        public string CreateBy { get; set; }

        [Required]
        public DateTime CreateDate { get; set; }

        [StringLength(15)]
        public string LastModifyBy { get; set; }

        public DateTime? LastModifyDate { get; set; }

        [StringLength(50)]
        public string Remark { get; set; }


        public virtual QA_InspecTemplate_Header QA_InspecTemplate_Header { get; set; }
        public virtual QA_InspecMeasuring_Tool QA_InspecMeasuring_Tool { get; set; }
    }
}
