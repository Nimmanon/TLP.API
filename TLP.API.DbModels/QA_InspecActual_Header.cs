using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class QA_InspecActual_Header
    {
        public QA_InspecActual_Header()
        {
            QA_InspecActual_TopicDatas = new HashSet<QA_InspecActual_TopicData>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        public int DocType { get; set; } // 1 = Incoming , 2 = Out Going

        public Int64? QA_InspecTemplateReff { get; set; }

        public Int64? QA_InspecSapIdReff { get; set; }

        [Required]
        [ForeignKey("QA_InspecTemplate_HeaderImage")]
        public Int64 QA_InspecTemplate_HeaderImageId { get; set; }

        public bool SystemGen { get; set; }

        [Required]
        [StringLength(40)]
        public string SupplierId { get; set; }

        [Required]
        [StringLength(150)]
        public string SupplierName { get; set; }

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
        [StringLength(50)]
        public string IdentifiStockId { get; set; }

        [Required]
        public decimal Quantity { get; set; }

        [Required]
        public decimal AqlQuantity { get; set; }

        [Required]
        public DateTime InspecDate { get; set; }

        [Required]
        [StringLength(15)]
        public string RoHS_Version { get; set; }

        [Required]
        [StringLength(15)]
        public string CreateBy { get; set; }

        [Required]
        public DateTime CreateDate { get; set; }

        public virtual ICollection<QA_InspecActual_TopicData> QA_InspecActual_TopicDatas { get; set; }

        public virtual QA_InspecTemplate_HeaderImage QA_InspecTemplate_HeaderImage { get; set; }
    }
}
