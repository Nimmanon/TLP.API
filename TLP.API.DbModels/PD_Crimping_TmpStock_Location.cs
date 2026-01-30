using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PD_Crimping_TmpStock_Location
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [StringLength(25)]
        public string Zone { get; set; }

        [StringLength(25)]
        public string ZoneName { get; set; }

        [Required]
        [StringLength(25)]
        public String Location { get; set; }
    }
}
