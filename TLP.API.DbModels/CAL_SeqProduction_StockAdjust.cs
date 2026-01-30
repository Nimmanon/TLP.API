using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class CAL_SeqProduction_StockAdjust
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

        public bool Adj { get; set; }

        [StringLength(250)]
        public string AdjRemark { get; set; }

        public bool Cal { get; set; }
        public Int64? DocID { get; set; }

        public virtual CAL_SeqProduction_Header CAL_SeqProduction_Header { get; set; }
    }
}
