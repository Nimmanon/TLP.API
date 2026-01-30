using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class CAL_SeqProduction_StockOnhand
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("CAL_SeqProduction_Header")]
        public Int64 CAL_SeqProduction_HeaderId { get; set; }

        [Required]
        [StringLength(50)]
        public string MaterialID { get; set; }

        [Required]
        [StringLength(50)]
        public string StorageLocation { get; set; }

        public decimal OnhandStock { get; set; }

        //public bool Level1 { get; set; }

        //public bool Level2 { get; set; }

        public virtual CAL_SeqProduction_Header CAL_SeqProduction_Header { get; set; }
    }
}
