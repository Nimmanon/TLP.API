using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TLP.API.DbModels
{
    public class PD_PackingTagMCP_Line
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }


        [ForeignKey(nameof(PD_PackingTagMCP_Details_Id))]
        public PD_PackingTagMCP_Details Details { get; set; }

        public long PD_PackingTagMCP_Details_Id { get; set; }

        [Required]
        [StringLength(20)]
        public string GenerateDate { get; set; }

        [Required]
        public int LabelSubIndex { get; set; }

        [Required]
        public int Qty { get; set; }

        [Required]
        public int Status { get; set; } = 0;

        [Required]
        public int RePrint { get; set; } = 0;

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
