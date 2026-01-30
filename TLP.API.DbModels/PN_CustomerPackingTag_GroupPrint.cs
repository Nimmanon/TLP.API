using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;


namespace TLP.API.DbModels
{
    public class PN_CustomerPackingTag_GroupPrint
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("PN_CustomerPackingTag_Header")]
        public Int64 PN_CustomerPackingTag_HeaderId { get; set; }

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

        public virtual PN_CustomerPackingTag_Header PN_CustomerPackingTag_Header { get; set; }
    }
}
