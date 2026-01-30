using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PD_CrimpingMachinePlan
    {
        public PD_CrimpingMachinePlan()
        {
            PD_CrimpingMachinePlan_Logs = new HashSet<PD_CrimpingMachinePlan_Log>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [StringLength(40)]
        public string MachineID { get; set; }

        public int PriorityIndex { get; set; }

        public int PlanStatus { get; set; } // 0 = Cancel , 1 = In Plan , 2 = Queue , 3 = Running Task , 4 = Finished, 5 = Stop , 6 = Stop In Plan

        public Int64 TaskID { get; set; }

        public Int64 ProductionOrderID { get; set; }
        public string OperationID { get; set; }
        public decimal Planed { get; set; }

        [StringLength(80)]
        public string ProductName { get; set; }

        [StringLength(40)]
        public string Cust { get; set; }

        public DateTime CreateDate { get; set; }
        public DateTime? ActualOn { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? RequestPlanEND { get; set; }
        public bool Provoke { get; set; }

        [StringLength(150)]
        public string ProvokeRemark { get; set; }
        public bool Urgent { get; set; }
        [StringLength(150)]
        public string Remark { get; set; }

        public DateTime? FinishedDate { get; set; }
        public bool FinishedAuto { get; set; }

        public bool AleartMessage { get; set; }
        public bool PrintPlanDetail { get; set; }
        public virtual ICollection<PD_CrimpingMachinePlan_Log> PD_CrimpingMachinePlan_Logs { get; set; }
    }
}
