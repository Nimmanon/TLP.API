using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class QA_PackingWeighTag
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        public Int64 QA_PackingWeighFGId { get; set; }

        [Required]
        public Int16 Year { get; set; }

        [Required]
        public Int16 Month { get; set; }

        [Required]
        public Int64 RunningNumber { get; set; }

        [Required]
        [StringLength(100)]
        public string QrId { get; set; }

        [Required]
        public Guid GroupPrintId { get; set; }

        public Int64? RunningNumberForCustomer { get; set; }

        [Required]
        [StringLength(100)]
        public string TagId { get; set; }

        [StringLength(100)]
        public string UniqueForCustomer { get; set; }

        [Required]
        [StringLength(15)]
        public string Customer { get; set; }

        [Required]
        [StringLength(80)]
        public string ProductDescription { get; set; }

        [StringLength(80)]
        public string ProductDetail { get; set; }

        public Int64 LotQty { get; set; }

        [StringLength(20)]
        public string CustPO { get; set; }

        [StringLength(10)]
        public string CustLine { get; set; }

        [StringLength(10)]
        public string CustSeq { get; set; }

        [StringLength(10)]
        public string CustShop { get; set; }

        public int AdjQty { get; set; }

        [StringLength(10)]
        public string ConfirmAdjBy { get; set; }

        [Required]
        [StringLength(10)]
        public string CreateBy { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CreateDate { get; set; }
    }
}
