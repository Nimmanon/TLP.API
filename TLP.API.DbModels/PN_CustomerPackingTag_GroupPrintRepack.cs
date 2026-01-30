using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;


namespace TLP.API.DbModels
{
    public class PN_CustomerPackingTag_GroupPrintRepack
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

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
        [StringLength(15)]
        public string ProductionOrder { get; set; }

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

        [StringLength(15)]
        public string ProductType { get; set; }

        [StringLength(10)]
        public string CustomerSeq { get; set; }

        [StringLength(10)]
        public string Line { get; set; }

        [StringLength(10)]
        public string Shop { get; set; }

        [Required]
        public decimal RequestQty { get; set; }

        [Required]
        public decimal PackQty { get; set; }

        [Required]
        public decimal PageQty { get; set; }

        [Required]
        public Int16 PageSplit { get; set; }

        [Required]
        public Int16 PageMax { get; set; }

        [Required]
        [StringLength(10)]
        public string CreateBy { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CreateDate { get; set; }

    }

}
