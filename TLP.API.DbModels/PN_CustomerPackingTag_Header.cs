using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DbModels
{
    public class PN_CustomerPackingTag_Header
    {
        public PN_CustomerPackingTag_Header()
        {
            PN_CustomerPackingTag_GroupPrints = new HashSet<PN_CustomerPackingTag_GroupPrint>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [StringLength(15)]
        public string Customer { get; set; }

        [Required]
        public Int32 ProdYYYYMM { get; set; }

        [Required]
        [StringLength(50)]
        public string ProdOrderId { get; set; }

        [Required]
        [StringLength(50)]
        public string SaleOrderId { get; set; }

        [StringLength(50)]
        public string CustOrder { get; set; }

        [StringLength(80)]
        public string CustProductId { get; set; }

        [StringLength(80)]
        public string CustProductDetail { get; set; }

        [Required]
        [StringLength(40)]
        public string SapProductId { get; set; }

        [Required]
        [StringLength(80)]
        public string SapProductDescription { get; set; }

        [StringLength(80)]
        public string SapProductDetail { get; set; }

        [Required]
        [StringLength(15)]
        public string ProductType { get; set; }

        [StringLength(10)]
        public string CustomerSeq { get; set; }

        [StringLength(10)]
        public string Line { get; set; }

        [StringLength(10)]
        public string Shop { get; set; }

        [StringLength(15)]
        public string UniqueRemark { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime DueDate { get; set; }

        [Required]
        public decimal LotQty { get; set; }

        [Required]
        public decimal RequestQty { get; set; }

        [Required]
        public decimal UnitPack { get; set; }

        [Required]
        public decimal FullPack { get; set; }

        [Required]
        public decimal Remainpack { get; set; }

        [Required]
        public decimal SumPack { get; set; }

        [Required]
        [StringLength(10)]
        public string CreateBy { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CreateDate { get; set; }

        [Required]
        [ForeignKey("PN_CustomerPackingTag_ImportLog")]
        public Int64 PN_CustomerPackingTag_ImportLogId { get; set; }

        public virtual PN_CustomerPackingTag_ImportLog PN_CustomerPackingTag_ImportLog { get; set; }
        public virtual ICollection<PN_CustomerPackingTag_GroupPrint> PN_CustomerPackingTag_GroupPrints { get; set; }
    }
}
