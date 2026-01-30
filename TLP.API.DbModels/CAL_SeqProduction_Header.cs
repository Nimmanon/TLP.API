using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class CAL_SeqProduction_Header
    {
        public CAL_SeqProduction_Header()
        {
            CAL_SeqProduction_StockOnhands = new HashSet<CAL_SeqProduction_StockOnhand>();
            CAL_SeqProduction_StockAdjusts = new HashSet<CAL_SeqProduction_StockAdjust>();
            CAL_SeqProduction_Orders = new HashSet<CAL_SeqProduction_Order>();
            CAL_SeqProduction_SupplyOpens = new HashSet<CAL_SeqProduction_SupplyOpen>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }
        
        [StringLength(25)]
        public string SeqPeriod { get; set; }

        [StringLength(250)]
        public string SeqName { get; set; }

        public int EstimateDays { get; set; }

        public bool BomChange { get; set; }
        public decimal BomChangeRate { get; set; }

        [Required]
        [StringLength(50)]
        public string WH_Level1 { get; set; }
        public bool WH_Level1_Dump_Complete { get; set; }

        [StringLength(50)]
        public string WH_Level2 { get; set; }
        public bool WH_Level2_Dump_Complete { get; set; }

        public bool CalComplete { get; set; }

        [Required]
        [StringLength(10)]
        public string CreateBy { get; set; }

        [Required]
        public DateTime CreateDate { get; set; }

        public virtual ICollection<CAL_SeqProduction_StockOnhand> CAL_SeqProduction_StockOnhands { get; set; }
        public virtual ICollection<CAL_SeqProduction_StockAdjust> CAL_SeqProduction_StockAdjusts { get; set; }
        public virtual ICollection<CAL_SeqProduction_Order> CAL_SeqProduction_Orders { get; set; }
        public virtual ICollection<CAL_SeqProduction_SupplyOpen> CAL_SeqProduction_SupplyOpens { get; set; }
    }
}
