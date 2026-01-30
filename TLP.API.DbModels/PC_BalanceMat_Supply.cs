using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PC_BalanceMat_Supply
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("PC_BalanceMat_Header")]
        public Int64 PC_BalanceMat_HeaderId { get; set; }

        [Required]
        public Int64 ProductionOrderId { get; set; }

        [Required]
        [StringLength(80)]
        public string ReffKey { get; set; }

        [Required]
        [StringLength(80)]
        public string ProductId { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime LatestEnd { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime EstDate { get; set; }

        [Required]
        [StringLength(40)]
        public string PeriodWeek { get; set; }

        [Required]
        [StringLength(40)]
        public string UnitId { get; set; }

        public decimal PlannedQuantity { get; set; }
        public decimal FulfilledQuantity { get; set; }
        public decimal OpenQuantity { get; set; }

        public virtual PC_BalanceMat_Header PC_BalanceMat_Header { get; set; }
    }
}
