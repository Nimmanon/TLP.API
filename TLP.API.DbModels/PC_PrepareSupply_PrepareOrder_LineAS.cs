using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PC_PrepareSupply_PrepareOrder_LineAS
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        public Int64 ProductionOrderID { get; set; }

        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? ProductionOrderRequestedStartDate { get; set; }

        [StringLength(40)]
        public string ProductID { get; set; }
        [StringLength(80)]
        public string ProductText { get; set; }

        public decimal PlanedQty { get; set; }

        public bool PrintDocumentProduction { get; set; }

        [Required]
        [StringLength(15)]
        public string PC_IssueBy { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime PC_IssueDateTime { get; set; }

        [StringLength(15)]
        public string PP_ReceiveBy { get; set; }

        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? PP_ReceiveDateTime { get; set; }

        [StringLength(40)]
        public string PP_ReceiveToShelf { get; set; }

        [StringLength(15)]
        public string PP_IssueBy { get; set; }

        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? PP_IssueDateTime { get; set; }
        public string PP_ToLine { get; set; } //Line
        public bool PP_IssueStatus { get; set; } //false = ขึ้นไลน์ , true = พิจารณา PO      
        public int OS_PoStatus { get; set; } //0 = รอพิจารณา , 1 = จ่าย OS เต็ม Lot , 2 = จ่าย OS ไม่เต็ม Lot , 3 = พิจารณาขึ้นไลน์
    }
}
