using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PN_CustomerPackingTag_RunningNumberLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [StringLength(15)]
        public string Customer { get; set; }

        [Required]
        public Int16 Year { get; set; }

        [Required]
        public Int16 Month { get; set; }

        [Required]
        public Int64 RunningNumber { get; set; }

        [Required]
        [StringLength(25)]
        public string RunningNumberText { get; set; }
    }
}
