using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Text;

namespace TLP.API.DbModels
{
    public class QA_InspecTemplate_Header
    {
        public QA_InspecTemplate_Header()
        {
            QA_InspecTemplate_Topics = new HashSet<QA_InspecTemplate_Topic>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        public int DocType { get; set; } // 1 = Incoming , 2 = Out Going

        [Required]
        [ForeignKey("QA_InspecTemplate_HeaderImage")]
        public Int64 QA_InspecTemplate_HeaderImageId { get; set; }

        [Required]
        [StringLength(50)]
        public string ItemId { get; set; }

        [Required]
        [StringLength(150)]
        public string ItemName { get; set; }

        [Required]
        [StringLength(50)]
        public string ItemType { get; set; }

        [Required]
        [StringLength(15)]
        public string RoHS_Version { get; set; }   

        public bool Active { get; set; }

        [Required]
        [StringLength(15)]
        public string CreateBy { get; set; }

        [Required]
        public DateTime CreateDate { get; set; }

        [StringLength(15)]
        public string ChangeActiveBy { get; set; }

        public DateTime? ChangeActiveDate { get; set; }

        [StringLength(100)]
        public string ChangeActiveRemark { get; set; }

        [StringLength(15)]
        public string LastModifyBy { get; set; }

        public DateTime? LastModifyDate { get; set; }

        public virtual ICollection<QA_InspecTemplate_Topic> QA_InspecTemplate_Topics { get; set; }

        public virtual QA_InspecTemplate_HeaderImage QA_InspecTemplate_HeaderImage { get; set; }
    }
}
