using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class QA_InspecTemplate_HeaderImage
    {
        public QA_InspecTemplate_HeaderImage()
        {
            QA_InspecActual_Headers = new HashSet<QA_InspecActual_Header>();
            QA_InspecTemplate_Headers = new HashSet<QA_InspecTemplate_Header>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        public int DocType { get; set; }

        public string ImageReff { get; set; }

        [Required]
        public string ImageBase64 { get; set; }

        public bool Active { get; set; }

        [Required]
        [StringLength(15)]
        public string CreateBy { get; set; }

        [Required]
        public DateTime CreateDate { get; set; }
            
        [StringLength(15)]
        public string ChangeActiveBy { get; set; }
           
        public DateTime? ChangeActiveDate { get; set; }

        public virtual ICollection<QA_InspecActual_Header> QA_InspecActual_Headers { get; set; }
        public virtual ICollection<QA_InspecTemplate_Header> QA_InspecTemplate_Headers { get; set; }
    }
}
