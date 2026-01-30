using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class OS_Recieve_DocLineWeigh
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("OS_Recieve_DocLine")]
        public Int64 OS_Recieve_DocLineId { get; set; }

        [Required]
        public decimal UnitWeigh { get; set; }

        [Required]
        public decimal GrossWeigh { get; set; }

        [Required]
        public decimal TareWeigh { get; set; }

        [Required]
        public decimal NetWeigh { get; set; }

        [Required]
        public decimal Qty { get; set; }

        [Required]
        [StringLength(10)]
        public string WeighedBy { get; set; } //user คนส่ง

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime WeighedDate { get; set; } //วันที่ระบบรับ

        public virtual OS_Recieve_DocLine OS_Recieve_DocLine { get; set; }
    }
}
