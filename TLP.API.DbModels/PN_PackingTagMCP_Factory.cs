using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TLP.API.DbModels
{
    public class PN_PackingTagMCP_Factory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [StringLength(10)]
        public string Line { get; set; }

        [StringLength(10)]
        public string Factory { get; set; }
    }
}
