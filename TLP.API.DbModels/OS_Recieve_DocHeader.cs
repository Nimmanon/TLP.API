using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class OS_Recieve_DocHeader
    {
        public OS_Recieve_DocHeader()
        {
            OS_Recieve_DocLines = new HashSet<OS_Recieve_DocLine>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [StringLength(40)]
        public String ShortName { get; set; }

        [Required]
        [StringLength(80)]
        public String Remark { get; set; }

        [Required]
        [StringLength(10)]
        public string DeliveredBy { get; set; } //user คนส่ง

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime ReceiveDate { get; set; } //วันที่ระบบรับ

        public virtual ICollection<OS_Recieve_DocLine> OS_Recieve_DocLines { get; set; }
    }
}
