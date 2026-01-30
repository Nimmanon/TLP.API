using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TLP.API.DbModels
{
    public class DUMPDATA_SAP_MaterialData
    {
        [Key]
        [StringLength(40)]
        public string ProductId { get; set; }

        [StringLength(80)]
        public string ProductName { get; set; }

        [StringLength(10)]
        public string ProductCust { get; set; }

        [StringLength(80)]
        public string ProductDetail { get; set; }

        [StringLength(80)]
        public string ProductCatId { get; set; }

        [Required]
        public decimal ProductWeight { get; set; }

        [StringLength(40)]
        public string AxPartNo { get; set; }

        [StringLength(40)]
        public string UnitCode { get; set; }

        [Required]
        public decimal ProductPacking { get; set; }

        /*************************************************************/

        [Required]
        public decimal PlannedDeliveryDuration { get; set; }

        [Required]
        public decimal MinimumLotSizeQuantity { get; set; }
        [Required]
        public decimal MaximumLotSizeQuantity { get; set; }

        [Required]
        public decimal RM_ProductPacking { get; set; }

        [Required]
        public decimal RM_PlannedDeliveryDuration { get; set; }

        [Required]
        public decimal RM_MinimumLotSizeQuantity { get; set; }
        [Required]
        public decimal RM_MaximumLotSizeQuantity { get; set; }


    }
}
