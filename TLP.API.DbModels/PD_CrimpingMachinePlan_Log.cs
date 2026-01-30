using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PD_CrimpingMachinePlan_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("PD_CrimpingMachinePlan")]
        public Int64 PD_CrimpingMachinePlanId { get; set; }

        public string From_MachineID { get; set; }
        public int From_PriorityIndex { get; set; }
        public string To_MachineID { get; set; }
        public int To_PriorityIndex { get; set; }
        public string  Ohter_Change { get; set; }
        public DateTime ChangeDate { get; set; }

        public virtual PD_CrimpingMachinePlan PD_CrimpingMachinePlan { get; set; }
    }
}
