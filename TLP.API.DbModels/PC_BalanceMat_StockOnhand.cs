using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PC_BalanceMat_StockOnhand
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("PC_BalanceMat_Header")]
        public Int64 PC_BalanceMat_HeaderId { get; set; }

        [Required]
        [StringLength(80)]
        public string ProductId { get; set; }

        [Required]
        [StringLength(40)]
        public string StorageLocation { get; set; }

        [Required]
        [StringLength(40)]
        public string UnitId { get; set; }

        public decimal OnhandQuantity { get; set; }

        public virtual PC_BalanceMat_Header PC_BalanceMat_Header { get; set; }
    }
}
