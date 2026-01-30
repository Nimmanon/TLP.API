using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class OS_Recieve_DocLine
    {
        public OS_Recieve_DocLine()
        {
            OS_Recieve_DocLineWeighs = new HashSet<OS_Recieve_DocLineWeigh>();
            OS_Recieve_DocLineWeigh_GroupPrints = new HashSet<OS_Recieve_DocLineWeigh_GroupPrint>();
            OS_Recieve_ProcessControlLines = new HashSet<OS_Recieve_ProcessControl_Line>();
            OS_Recieve_DocLine_DocStatusChanges= new HashSet<OS_Recieve_DocLine_DocStatusChange>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]//ไม่ Generate Auto { 210400001 }
        public Int64 DocId { get; set; }

        [Required]
        [ForeignKey("OS_Recieve_DocHeader")]
        public Int64 OS_Recieve_DocHeaderId { get; set; }

        [Required]
        public Int16 Year { get; set; }

        [Required]
        public Int16 Month { get; set; }

        [Required]
        public Int64 RunningNumber { get; set; }

        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? CreatePurchaseDate { get; set; }

        [Required]
        [StringLength(40)]
        public string PurchaseOrderId { get; set; }

        [Required]
        public int PurchaseOrderLine { get; set; }

        [Required]
        [StringLength(80)]
        public string ItemId { get; set; }

        [Required]
        [StringLength(80)]
        public string ItemDescription { get; set; }
                
        [StringLength(15)]
        public string ItemForCustomer { get; set; }

        [Required]
        [StringLength(40)]
        public String AccountId { get; set; }

        [Required]
        [StringLength(40)]
        public string Ext_ProductionOrder { get; set; }

        [StringLength(40)]
        public string Ext_PurchaseOrder { get; set; }

        [Required]
        public decimal DeliveredQty { get; set; }

        public decimal? WeighedQty { get; set; }
     
        public decimal? ConfirmQty { get; set; }

        [StringLength(40)]
        public string SendToLine { get; set; }

        [Required]
        public int DocLineType { get; set; } //{ 0 = งานขาด/งานหาย , 1 = ส่งงาน , 2 = ส่งงานเกิน , 3 = ส่งงาน NG , 4 = คืนงาน}

        [Required]
        public int DocLineStatus { get; set; } //{ 0 = Cancel , 1 = Prepare , 2 = Weighed , 3 = Finish}

        public virtual OS_Recieve_DocHeader OS_Recieve_DocHeader { get; set; }

        public virtual ICollection<OS_Recieve_DocLineWeigh> OS_Recieve_DocLineWeighs { get; set; }
        public virtual ICollection<OS_Recieve_DocLineWeigh_GroupPrint> OS_Recieve_DocLineWeigh_GroupPrints { get; set; }
        public virtual ICollection<OS_Recieve_ProcessControl_Line> OS_Recieve_ProcessControlLines { get; set; }
        public virtual ICollection<OS_Recieve_DocLine_DocStatusChange> OS_Recieve_DocLine_DocStatusChanges { get; set; }
    }
}
