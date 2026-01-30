using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class QA_InspecMeasuring_ResultType
    {
        public QA_InspecMeasuring_ResultType()
        {
            QA_InspecMeasuring_Tools = new HashSet<QA_InspecMeasuring_Tool>();
            QA_InspecMeasuring_ResultLists = new HashSet<QA_InspecMeasuring_ResultList>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [StringLength(50)]
        public string MeasuringResultTypeName { get; set; }

        public bool TypeInt { get; set; }

        public bool TypeDecimal_4Digit { get; set; }

        public bool TypeTextFree { get; set; }

        public bool TypeList { get; set; }

        public bool TypeInt_List { get; set; }

        public bool TypeDecimal_4Digit_List { get; set; }

        public bool TypeTextFree_List { get; set; }

        public bool Active { get; set; }

        [Required]
        [StringLength(15)]
        public string CreateBy { get; set; }

        [Required]
        public DateTime CreateDate { get; set; }

        [StringLength(15)]
        public string LastModifyBy { get; set; }

        public DateTime? LastModifyDate { get; set; }

        public virtual ICollection<QA_InspecMeasuring_Tool> QA_InspecMeasuring_Tools { get; set; }
        public virtual ICollection<QA_InspecMeasuring_ResultList> QA_InspecMeasuring_ResultLists { get; set; }
    }
}
