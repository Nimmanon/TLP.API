using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class OS_Recieve_ProcessControl_Line
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("OS_Recieve_ProcessControl_Header")]
        public Int64 OS_Recieve_ProcessControl_HeaderId { get; set; }

        [Required]
        [ForeignKey("OS_Recieve_DocLine")]
        public Int64 OS_Recieve_DocLineId { get; set; }

        [StringLength(40)]
        public string Ref_NotificationId { get; set; }

        [StringLength(40)]
        public string Ref_NotificationLineId { get; set; }

        [StringLength(1000)]
        public string ErrorMsg { get; set; }

        public virtual OS_Recieve_ProcessControl_Header OS_Recieve_ProcessControl_Header { get; set; }
        public virtual OS_Recieve_DocLine OS_Recieve_DocLine { get; set; }
    }
}
