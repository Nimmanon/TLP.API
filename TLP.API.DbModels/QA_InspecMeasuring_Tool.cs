using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class QA_InspecMeasuring_Tool
    {
        public QA_InspecMeasuring_Tool()
        {
            QA_InspecTemplate_Topics = new HashSet<QA_InspecTemplate_Topic>();
            QA_InspecActual_TopicDatas = new HashSet<QA_InspecActual_TopicData>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }
  
        [Required]
        [StringLength(15)]
        public string MeasuringToolId { get; set; }

        [Required]
        [StringLength(50)]
        public string MeasuringToolName { get; set; }

        [Required]
        [ForeignKey("QA_InspecMeasuring_ResultType")]
        public Int64 QA_InspecMeasuring_ResultTypeId { get; set; }

        public bool Active { get; set; }

        [Required]
        [StringLength(15)]
        public string CreateBy { get; set; }

        [Required]
        public DateTime CreateDate { get; set; }

        [StringLength(15)]
        public string LastModifyBy { get; set; }

        public DateTime? LastModifyDate { get; set; }

        public virtual QA_InspecMeasuring_ResultType QA_InspecMeasuring_ResultType { get; set; }
        public virtual ICollection<QA_InspecTemplate_Topic> QA_InspecTemplate_Topics { get; set; }
        public virtual ICollection<QA_InspecActual_TopicData> QA_InspecActual_TopicDatas { get; set; }
    }
}
