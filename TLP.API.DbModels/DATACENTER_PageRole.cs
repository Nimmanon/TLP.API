using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class DATACENTER_PageRole
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("DATACENTER_Login")]
        public Int64 DATACENTER_LoginId { get; set; }

        [Required]
        [ForeignKey("DATACENTER_PageMaster")]
        public string DATACENTER_PageMasterId { get; set; }

        [Required]
        [StringLength(25)]
        public string CreateBy { get; set; }

        public DateTime CreateDate { get; set; }

        public bool ActiveUser { get; set; } // 0 = Not Active , 1 = Active

        public DateTime ChangeActiveDate { get; set; }

        public virtual DATACENTER_Login DATACENTER_Login { get; set; }
        public virtual DATACENTER_PageMaster DATACENTER_PageMaster { get; set; }
    }
}
