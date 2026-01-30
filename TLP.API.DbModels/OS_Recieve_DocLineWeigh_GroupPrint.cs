using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class OS_Recieve_DocLineWeigh_GroupPrint
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("OS_Recieve_DocLine")]
        public Int64 OS_Recieve_DocLineId { get; set; }

        [Required]
        public Guid GroupPrintId { get; set; }

        [Required]
        public decimal LotQty { get; set; }

        [Required]
        public decimal PackingQty { get; set; }

        [Required]
        public decimal PageQty { get; set; }

        [Required]
        public Int16 PageSplit { get; set; }

        [Required]
        public Int16 PageMax { get; set; }

        [Required]
        [StringLength(25)]
        public string SumLastPage { get; set; }

        [Required]
        [StringLength(10)]
        public string CreateBy { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CreateDate { get; set; }

        [Required]
        [StringLength(25)]
        public string Zone { get; set; }

        [Required]
        [StringLength(25)]
        public String Location { get; set; }
        
        [StringLength(10)]
        public string ReceiveBy { get; set; }
        
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? ReceiveDate { get; set; }
     
        [StringLength(10)]
        public string IssueBy { get; set; }
    
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? IssueDate { get; set; }

        public virtual OS_Recieve_DocLine OS_Recieve_DocLine { get; set; }
    }
}
