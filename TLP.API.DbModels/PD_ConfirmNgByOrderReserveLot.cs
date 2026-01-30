using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PD_ConfirmNgByOrderReserveLot
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("PD_ConfirmNgByOrderDetail")]
        public Int64 PD_ConfirmNgByOrderDetailId { get; set; }

        [Required]
        [StringLength(50)]
        public string IdentifiedStockID { get; set; }

        [Required]
        [StringLength(50)]
        public string SourceLogisticsAreaID { get; set; }

        [Required]
        [StringLength(50)]
        public string UnitCode { get; set; }

        [Required]
        public decimal ReserveQty { get; set; }

        public virtual PD_ConfirmNgByOrderDetail PD_ConfirmNgByOrderDetail { get; set; }
    }
}
