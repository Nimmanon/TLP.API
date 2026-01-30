using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class AC_PhysicalInventory_TaskDetail
    {
        public AC_PhysicalInventory_TaskDetail()
        {
            AC_PhysicalInventory_Counters = new HashSet<AC_PhysicalInventory_Counter>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("AC_PhysicalInventory_Period")]
        public Int64 AC_PhysicalInventory_PeriodId { get; set; }

        [Required]
        public Int64 TaskID { get; set; }

        [StringLength(40)]
        public string ResponsibleEmployeeID { get; set; }

        [Required]
        public Int32 ItemID { get; set; }

        [Required]
        [StringLength(40)]
        public string LogisticsAreaID { get; set; }

        [StringLength(40)]
        public string ProductCategoryID { get; set; }//-----> Extend

        [Required]
        public decimal StdPacking { get; set; }//-----> Extend

        [StringLength(40)]
        public string ProductID { get; set; }

        [StringLength(80)]
        public string ProductDescription { get; set; }

        [Required]
        public bool ZeroQuantityIndicator { get; set; }

        [Required]
        public decimal CountedQuantity { get; set; }

        [StringLength(40)]
        public string UnitCode { get; set; }

        [StringLength(40)]
        public string LogisticsUnitID { get; set; }

        [Required]
        public decimal LogisticsUnitQuantity { get; set; }

        [StringLength(40)]
        public string IdentifiedStockID { get; set; }

        [Required]
        public bool RestrictedQuantityIndicator { get; set; }

        [Required]
        public bool InspectionQuantityIndicator { get; set; }

        [StringLength(40)]
        public string SerialID { get; set; }

        [Required]
        public bool SerialNumberDeleteIndicator { get; set; }

        public bool AddData { get; set; }

        public virtual AC_PhysicalInventory_Period AC_PhysicalInventory_Period { get; set; }
        public virtual ICollection<AC_PhysicalInventory_Counter> AC_PhysicalInventory_Counters { get; set; }

    }
}
