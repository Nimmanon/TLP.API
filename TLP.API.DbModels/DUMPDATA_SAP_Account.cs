using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TLP.API.DbModels
{
    public class DUMPDATA_SAP_Account
    {
        [Key]
        [StringLength(40)]
        public string AccountId { get; set; }

        [StringLength(40)]
        public String ShortName { get; set; }

        [StringLength(80)]
        public string AccountName { get; set; }

        [StringLength(250)]
        public string Address { get; set; }

        [StringLength(250)]
        public string Address2 { get; set; }

        [StringLength(25)]
        public string BranchID { get; set; }

        [StringLength(25)]
        public string BranchName { get; set; }

        [StringLength(25)]
        public string TaxNumber { get; set; }

        [Required]
        public bool Active { get; set; }

        [Required]
        public DateTime LastDumpUpdate { get; set; }
    }
}
