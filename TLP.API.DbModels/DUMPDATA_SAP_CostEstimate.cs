using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class DUMPDATA_SAP_CostEstimate
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 ID { get; set; }

        [Required]
        [StringLength(40)]
        public string ProducID { get; set; } //CMATERIAL

        [StringLength(80)]
        public string ProductName { get; set; } //TMATERIAL

        [StringLength(40)]
        public string ProductCatID { get; set; } //CPRDCTGY

        [StringLength(80)]
        public string ProductCatName { get; set; } // TPRDCTGY

        [StringLength(40)]
        public string CostTypeID { get; set; } //CCE_ITEM_TYPE

        [StringLength(80)]
        public string CostTypeName { get; set; } //TCE_ITEM_TYPE

        [StringLength(40)]
        public string MaterialID { get; set; } //CPRODUCT

        [StringLength(80)]
        public string MaterialName { get; set; } //TPRODUCT

        [StringLength(40)]
        public string OriginalGLID { get; set; } //CCOST_REV_ELE

        [StringLength(80)]
        public string OriginalGLName { get; set; } //TCOST_REV_ELE

        [StringLength(40)]
        public string MaterialCostCurrency { get; set; } //RCMATERIAL_COST

        public decimal? MaterialCost { get; set; } //KCMATERIAL_COST

        [StringLength(40)]
        public string ValueQty { get; set; } //FKVALUQTY

        public decimal? ServiceCost { get; set; } //KCSERVICE_COST

        [StringLength(40)]
        public string ServiceCostCurrency { get; set; } //RCSERVICE_COST

        public decimal? OverHeadCost { get; set; } //KCOVERHEAD_COST

        [StringLength(40)]
        public string OverHeadCostCurrency { get; set; } //RCOVERHEAD_COST

        public decimal? TotalCost { get; set; } //KCTOTAL_COST

        [StringLength(40)]
        public string TotalCostCurrency { get; set; } //RCTOTAL_COST

        public DateTime DUMP_Date { get; set; }
    }
}
