using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TLP.API.DbModels
{
    public class PN_PackingTagMCP_Header
    {
        public PN_PackingTagMCP_Header()
        {
            PN_PackingTagMCP_Details = new HashSet<PN_PackingTagMCP_Detail>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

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

        [Required]
        public int LabelQty { get; set; }

        [Required]
        public int StdPack { get; set; }

        [StringLength(80)]
        public string CartonSize { get; set; }

        [StringLength(20)]
        public string ProductionOrderIDTLP { get; set; }

        [Required]
        public int Status { get; set; }

        [StringLength(25)]
        public string RunningNumberText { get; set; }

        [Required]
        [StringLength(10)]
        public string UserInput { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DeliveryDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DeliveryDateTrue { get; set; }

        [StringLength(20)]
        public string DeliveryTimeText { get; set; }

        public int? DeliveryTimeID { get; set; }

        [Required]
        [StringLength(20)]
        public string Po { get; set; }

        [Required]
        [StringLength(10)]
        public string PoItem { get; set; }

        [Required]
        [StringLength(50)]
        public string DoItem { get; set; }

        public string ErrorMessage { get; set; }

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

        // Navigation property
        public virtual ICollection<PN_PackingTagMCP_Detail> PN_PackingTagMCP_Details { get; set; }
    }
}
