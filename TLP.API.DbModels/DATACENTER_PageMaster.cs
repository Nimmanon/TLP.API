using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class DATACENTER_PageMaster
    {
        public DATACENTER_PageMaster()
        {
            DATACENTER_PageRoles = new HashSet<DATACENTER_PageRole>();
        }

        [Key]
        [Required]
        [StringLength(25)]
        public string ID { get; set; }

        [Required]
        [StringLength(250)]
        public string PageName { get; set; }

        [StringLength(500)]
        public string PageDescription { get; set; }

        [StringLength(250)]
        public string MenuName { get; set; }

        [Required]
        [StringLength(25)]
        public string CreateBy { get; set; }

        public DateTime CreateDate { get; set; }

        public bool SelectPage { get; set; } // 0 = Not Select , 1 = Select

        public bool ActivePage { get; set; } // 0 = Not Active , 1 = Active

        public DateTime ChangeActiveDate { get; set; }

        public virtual ICollection<DATACENTER_PageRole> DATACENTER_PageRoles { get; set; }

    }
}
