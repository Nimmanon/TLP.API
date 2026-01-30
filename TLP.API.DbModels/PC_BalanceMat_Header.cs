using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PC_BalanceMat_Header
    {
        public PC_BalanceMat_Header()
        {
            PC_BalanceMat_Forecasts = new HashSet<PC_BalanceMat_Forecast>();
            PC_BalanceMat_Supplys = new HashSet<PC_BalanceMat_Supply>();
            PC_BalanceMat_PurchaseMonitors = new HashSet<PC_BalanceMat_PurchaseMonitor>();
            PC_BalanceMat_StockOnhands = new HashSet<PC_BalanceMat_StockOnhand>();
            PC_BalanceMat_Confirms = new HashSet<PC_BalanceMat_Confirm>();
            PC_BalanceMat_QuantityConversions = new HashSet<PC_BalanceMat_QuantityConversion>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CreateDate { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime LastChangeDate { get; set; }

        /* 1 = Wait , 2 = Dumping , 3 = Complete , 0 = Error */
        #region Status Process 
        [Required]
        public int DumpForecast { get; set; } 

        [Required]
        public int DumpSupply { get; set; }

        [Required]
        public int DumpPurchaseMonitor { get; set; }

        [Required]
        public int DumpStockOnhand { get; set; }

        [Required]
        public int DumpQuantityConversions { get; set; }
        //public int CalBalance { get; set; }
        #endregion

        #region View
        public bool BalanceForecast { get; set; }
        public bool BalancePurchaseDelivery { get; set; }
        #endregion

        public virtual ICollection<PC_BalanceMat_Forecast> PC_BalanceMat_Forecasts { get; set; }
        public virtual ICollection<PC_BalanceMat_Supply> PC_BalanceMat_Supplys { get; set; }
        public virtual ICollection<PC_BalanceMat_PurchaseMonitor> PC_BalanceMat_PurchaseMonitors { get; set; }
        public virtual ICollection<PC_BalanceMat_StockOnhand> PC_BalanceMat_StockOnhands { get; set; }
        public virtual ICollection<PC_BalanceMat_Confirm> PC_BalanceMat_Confirms { get; set; }
        public virtual ICollection<PC_BalanceMat_QuantityConversion> PC_BalanceMat_QuantityConversions { get; set; }
    }
}
