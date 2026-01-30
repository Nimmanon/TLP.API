using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PD_PackingTagMCP_Details
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [ForeignKey(nameof(PD_PackingTagMCP_Header_Id))]
        public PD_PackingTagMCP_Header Header { get; set; }

        public long PD_PackingTagMCP_Header_Id { get; set; }

        public Guid? GroupGuid { get; set; }

        [StringLength(20)]
        public string ProductionOrderIDMCP { get; set; }

        [StringLength(10)]
        public string Line { get; set; }

        [StringLength(50)]
        public string ShopName { get; set; }

        [StringLength(10)]
        public string Seq { get; set; }

        [StringLength(100)]
        public string ProductID { get; set; }

        [StringLength(100)]
        public string ProductName { get; set; }

        [StringLength(100)]
        public string ProductDetail { get; set; }

        public int LabelQty { get; set; }

        public int StdPack { get; set; }

        [StringLength(20)]
        public string ProductionOrderIDTLP { get; set; }

        [Required]
        public int Status { get; set; } = 0;

        public string ErrorMessage { get; set; }

        [StringLength(10)]
        public string Pring_ByUser { get; set; }

        public DateTime? Pring_ByDate { get; set; }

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

        public ICollection<PD_PackingTagMCP_Line> Lines { get; set; }
    }
}
