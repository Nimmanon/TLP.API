using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class OS_Recieve_ProcessControl_Header_DocStatusChange
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("OS_Recieve_ProcessControl_Header")]
        public Int64 OS_Recieve_ProcessControl_HeaderId { get; set; }

        [Required]
        public int DocStatus { get; set; } //{  0 = Cancel , 1 = รอสร้าง Notification , 2 = Complete : Create Notification  , 3 = error : Return Error With Sap , 4 = เตรียมส่งข้อมูลปรับให้ PC : รอส่ง ,5 = ส่งข้อมูลปรับให้ PC : รอปรับ, 6 = PC : ปรับแล้ว } 

        [Required]
        [StringLength(10)]
        public string ProcessBy { get; set; } //user 

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime ProcessDate { get; set; } //วันที่

        public virtual OS_Recieve_ProcessControl_Header OS_Recieve_ProcessControl_Header { get; set; }
    }
}
