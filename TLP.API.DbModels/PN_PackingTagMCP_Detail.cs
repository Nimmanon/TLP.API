using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TLP.API.DbModels
{
    public class PN_PackingTagMCP_Detail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        [Required]
        [ForeignKey(nameof(PN_PackingTagMCP_Header))]
        public long PN_PackingTagMCP_Headers_ID { get; set; }

        [Required]
        [StringLength(20)]
        public string GenerateDate { get; set; }

        [Required]
        public int LabelSubIndex { get; set; }

        [Required]
        public int Qty { get; set; }

        [Required]
        public int Status { get; set; }

        [Required]
        public bool CheckDelivery { get; set; }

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

        public long PN_PackingTagMCP_PlateNo_ID { get; set; }

        [StringLength(10)]
        public string Check_ByUser { get; set; }

        public DateTime? Check_ByDate { get; set; }

        [Required]
        public int RePrint { get; set; } = 0;

        public virtual PN_PackingTagMCP_Header PN_PackingTagMCP_Header { get; set; }

    }
}
