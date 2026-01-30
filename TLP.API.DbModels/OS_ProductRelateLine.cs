using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class OS_ProductRelateLine
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [StringLength(40)]
        public string ProductId { get; set; }

        [Required]
        [StringLength(40)]
        public String ShortName { get; set; }

        [Required]
        [StringLength(40)]
        public string SendToLine { get; set; }
    }
}
