using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class AC_PhysicalInventory_RelateLocation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("AC_PhysicalInventory_Period")]
        public Int64 AC_PhysicalInventory_PeriodId { get; set; }

        [Required]
        [StringLength(40)]
        public string LogisticsAreaID { get; set; }

        public bool InUse { get; set; }

        public virtual AC_PhysicalInventory_Period AC_PhysicalInventory_Period { get; set; }
    }
}
