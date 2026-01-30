using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class OS_Recieve_ProcessControl_Header
    {        
        public OS_Recieve_ProcessControl_Header()
        {
            OS_Recieve_ProcessControl_Header_DocStatusChanges = new HashSet<OS_Recieve_ProcessControl_Header_DocStatusChange>();
            OS_Recieve_ProcessControl_Lines = new HashSet<OS_Recieve_ProcessControl_Line>();
        }

        [Key]                                            
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        // PD1 = ทำ Notifucation , PD2 = ปรับยอด Open PO
        // ไม่ Generate Auto { G210419-99 , OS-210400001}
        [Required]
        [StringLength(25)]
        public string DocId { get; set; }

        [Required]
        public int DocType { get; set; } //{  1 = Notification , 2 = ปรับยอด Open PO , 3 = Notification NG} 

        [Required]
        public int DocStatus { get; set; } //DocType == 1 , 3 //{  0 = Cancel , 1 = รอสร้าง Notification, 2 = รอนำเข้าข้อมูล Notification ,3 = กำลังนำเข้าข้อมูล Notification, 4 = Complete Notification
                                           //DocType == 2 //  0 = Cancel , 5 = เตรียมส่งข้อมูลปรับให้ PC : รอส่ง ,6 = ส่งข้อมูลปรับให้ PC : รอปรับ, 7 = PC : ปรับแล้ว } 

        [Required]
        [StringLength(40)]
        public String ShortName { get; set; }

        [Required]
        [StringLength(40)]
        public String AccountId { get; set; }

        [StringLength(100)]
        public string Remark { get; set; }

        [StringLength(1000)]
        public string ErrorMsg { get; set; }

        [Required]
        [StringLength(10)]
        public string CreateBy { get; set; } //user 

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CreateDate { get; set; } //วันที่

        public virtual ICollection<OS_Recieve_ProcessControl_Header_DocStatusChange> OS_Recieve_ProcessControl_Header_DocStatusChanges { get; set; }
        public virtual ICollection<OS_Recieve_ProcessControl_Line> OS_Recieve_ProcessControl_Lines { get; set; }
    }
}
