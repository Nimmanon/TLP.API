using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class OS_Recieve_DocLine_DocStatusChange
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("OS_Recieve_DocLine")]
        public Int64 OS_Recieve_DocLineId { get; set; }

        [Required]
        public int DocStatus { get; set; } //{ 0 = Cancel , 1 = Prepare , 2 = Weighed , 3 = Notification ,4 = ส่งข้อมูลปรับให้ PC 

        [Required]
        [StringLength(10)]
        public string ChangeBy { get; set; } //user 

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime ChangeDate { get; set; } //วันที่

        public virtual OS_Recieve_DocLine OS_Recieve_DocLine { get; set; }
    }
}
