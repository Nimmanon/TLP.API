using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class CAL_SeqProduction_SupplyOpen
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("CAL_SeqProduction_Header")]
        public Int64 CAL_SeqProduction_HeaderId { get; set; }

        public int CalSequence { get; set; }

        [Required]
        public Int64 DocID { get; set; }

        [Required]
        [StringLength(50)]
        public string InputMaterialID { get; set; }

        public decimal Open { get; set; }

        public decimal BomRegular_StockLevel1_Onhand { get; set; }
        public decimal BomRegular_StockLevel1_UsedBefore { get; set; }
        public decimal BomRegular_StockLevel1_Balance { get; set; }
        public decimal BomRegular_StockLevel1_Use { get; set; }
        public decimal BomRegular_StockLevel1_Remain { get; set; }
        public decimal BomRegular_StockLevel2_Onhand { get; set; }
        public decimal BomRegular_StockLevel2_UsedBefore { get; set; }
        public decimal BomRegular_StockLevel2_Balance { get; set; }
        public decimal BomRegular_StockLevel2_Use { get; set; }
        public decimal BomRegular_StockLevel2_Remain { get; set; }
        public bool BomRegular_Case1 { get; set; }
        public bool BomRegular_Case2 { get; set; }

        [Required]
        [StringLength(50)]
        public string BomChangeInputMaterialID { get; set; }
        public decimal BomChange_StockLevel1_Onhand { get; set; }
        public decimal BomChange_StockLevel1_UsedBefore { get; set; }
        public decimal BomChange_StockLevel1_Balance { get; set; }
        public decimal BomChange_StockLevel1_Use { get; set; }
        public decimal BomChange_StockLevel1_Remain { get; set; }
        public decimal BomChange_StockLevel2_Onhand { get; set; }
        public decimal BomChange_StockLevel2_UsedBefore { get; set; }
        public decimal BomChange_StockLevel2_Balance { get; set; }
        public decimal BomChange_StockLevel2_Use { get; set; }
        public decimal BomChange_StockLevel2_Remain { get; set; }
        public bool BomChange_Case1 { get; set; }
        public bool BomChange_Case2 { get; set; }

        public decimal NotEnough { get; set; }
        public bool Case3 { get; set; }

        public virtual CAL_SeqProduction_Header CAL_SeqProduction_Header { get; set; }
    }
}
