using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TLP.API.DbModels
{
    public class PN_PackingTagMCP_RunningNumber
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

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
