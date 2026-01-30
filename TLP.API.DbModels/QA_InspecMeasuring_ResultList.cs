using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class QA_InspecMeasuring_ResultList
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("QA_InspecMeasuring_ResultType")]
        public Int64 QA_InspecMeasuring_ResultTypeId { get; set; }

        [Required]
        public int ListSortNum { get; set; }

        [Required]
        [StringLength(50)]
        public string Value { get; set; }

        [Required]
        [StringLength(15)]
        public string CreateBy { get; set; }

        [Required]
        public DateTime CreateDate { get; set; }

        [StringLength(15)]
        public string LastModifyBy { get; set; }

        public DateTime? LastModifyDate { get; set; }

        public virtual QA_InspecMeasuring_ResultType QA_InspecMeasuring_ResultType { get; set; }
    }
}
