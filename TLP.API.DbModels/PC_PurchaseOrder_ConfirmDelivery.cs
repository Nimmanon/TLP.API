using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PC_PurchaseOrder_ConfirmDelivery
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [StringLength(40)]
        public string SupplierID { get; set; }

        [StringLength(150)]
        public string SupplierName { get; set; }

        [Required]
        [StringLength(40)]
        public string PurchaseOrderID { get; set; }

        [Required]
        public Int32 PurchaseOrderItem { get; set; }

        [StringLength(40)]
        public string ProductID { get; set; }

        [StringLength(80)]
        public string ProductName { get; set; }

        [Required]
        public DateTime ConfirmDate { get; set; }

        [Required]
        public TimeSpan ConfirmTime { get; set; }

        [Required]
        public decimal ConfirmQty { get; set; }

        [Required]
        public decimal BalanceQty { get; set; }

        [Required]
        public decimal RemainQty { get; set; }

        [Required]
        public bool Active { get; set; }

        [Required]
        public Int32 Status { get; set; }  //0.Cancel Confirm //1.Confirm //2.Change Confirm //3.Balance Fullfill //4.Auto Cancel

        [StringLength(100)]
        public string BalanceInboundText { get; set; }

        [StringLength(250)]
        public string Remark { get; set; }

        [Required]
        [StringLength(15)]
        public string CreateBy { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CreateDateTime { get; set; }

        [StringLength(15)]
        public string ChangeBy { get; set; }

        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? ChangeDateTime { get; set; }

    }
}
