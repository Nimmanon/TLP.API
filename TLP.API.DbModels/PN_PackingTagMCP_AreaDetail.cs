using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PN_PackingTagMCP_AreaDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public long PN_PackingTagMCP_AreaHeader_Id { get; set; }
        public long PD_PackingTagMCP_Details_Id { get; set; }

        [Required]
        [StringLength(10)]
        public string Create_ByUser { get; set; }

        [Required]
        public DateTime Create_ByDate { get; set; }

        [Required]
        [StringLength(10)]
        public string Update_ByUser { get; set; }

        [Required]
        public DateTime Update_ByDate { get; set; }
    }
}