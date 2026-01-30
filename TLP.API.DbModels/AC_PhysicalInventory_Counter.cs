using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class AC_PhysicalInventory_Counter
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("AC_PhysicalInventory_TaskDetail")]
        public Int64 AC_PhysicalInventory_TaskDetailId { get; set; }


        public string CalculatorFuntion { get; set; }

        [Required]
        public decimal Packing { get; set; }

        [Required]
        public decimal CountedQuantity { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CountedDate { get; set; }

        public virtual AC_PhysicalInventory_TaskDetail AC_PhysicalInventory_TaskDetail { get; set; }
    }
}
