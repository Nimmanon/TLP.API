using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class DATACENTER_Login
    {
        public DATACENTER_Login()
        {
            DATACENTER_PageRoles = new HashSet<DATACENTER_PageRole>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [StringLength(25)]
        public string EmployeeID { get; set; }

        [Required]
        [StringLength(25)]
        public string Username { get; set; }

        [Required]
        public byte[] PasswordHash { get; set; }

        [Required]
        public byte[] PasswordSalt { get; set; }

        public DateTime CreateDate { get; set; }

        public bool ActiveUser { get; set; } // 0 = Not Active , 1 = Active

        public DateTime ChangeActiveDate { get; set; }

        public virtual ICollection<DATACENTER_PageRole> DATACENTER_PageRoles { get; set; }
    }
}
