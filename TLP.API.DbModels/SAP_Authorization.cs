using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class SAP_Authorization
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [StringLength(25)]
        public string Tenent { get; set; }

        [Required]
        [StringLength(500)]
        public string Authorization { get; set; }

        [Required]
        [StringLength(2500)]
        public string Cookie { get; set; }

        [Required]
        public int TenentId { get; set; }
    }
}
