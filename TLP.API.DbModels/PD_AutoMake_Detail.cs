using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PD_AutoMake_Detail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("PD_AutoMake_Header")]
        public Int64 PD_AutoMake_HeadeID { get; set; }

        [Required]
        public Int64 ProductionOrderID { get; set; }

        [Required]
        public Int64 ProductionTaskID { get; set; }

        [Required]
        [StringLength(50)]
        public string OperationID { get; set; }

        [Required]
        [StringLength(50)]
        public string ActivityID { get; set; }

        [Required]
        public int LineItemGroupID { get; set; }

        [Required]
        [StringLength(50)]
        public string ProductID { get; set; }

        [Required]
        [StringLength(150)]
        public string ProductName { get; set; }

        [Required]
        public decimal Quantity { get; set; }

        [Required]
        [StringLength(50)]
        public string ProcessedBy { get; set; }

        [Required]
        [StringLength(50)]
        public string IdentifiedStock { get; set; }

        [Required]
        [StringLength(50)]
        public string UnitCode { get; set; }

        [Required]
        [StringLength(50)]
        public string SourceLogisticsAreaID { get; set; }

        [Required]
        [StringLength(50)]
        public string TargetLogisticsAreaID { get; set; }

        public bool CompleteStep_1 { get; set; } = false; //Query Production Order
        public bool CompleteStep_2 { get; set; } = false; //Restart Task
        public bool CompleteStep_3 { get; set; } = false; //Add Input Material In Task
        public bool CompleteStep_4 { get; set; } = false; //Query Production Order
        public bool CompleteStep_5 { get; set; } = false; //Confirm Input Qty
        public bool CompleteStep_6 { get; set; } = false; //Finish Task
        public bool ErrorStep { get; set; } = false; //มี Error บางStep
        public string ErrorMessage { get; set; } = null; //Message Error
        public string LastXmlText { get; set; } = null; //Message 

        public bool Complete { get; set; } = false; //

        public bool MoveWait { get; set; } = false; //
        public bool MoveComplete { get; set; } = false; //

        public virtual PD_AutoMake_Header PD_AutoMake_Header { get; set; }
    }
}
