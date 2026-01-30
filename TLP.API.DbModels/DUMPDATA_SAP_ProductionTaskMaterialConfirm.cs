using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class DUMPDATA_SAP_ProductionTaskMaterialConfirm
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        public Int64 ProductionOrderID { get; set; } //Production Order ID ID
        public Int64 ProductionLotID { get; set; } //Production Lot ID
        [StringLength(80)]
        public string WO { get; set; } //WO -Cs1ANsE8572199D3A8C11
        [StringLength(40)]
        public string ProductSpecificationID { get; set; } //Product Specification ID -CPRS_ID
        public Int64 TaskID { get; set; } //Task ID ID

        [StringLength(40)]
        public string OperationID { get; set; } //Operation ID

        public Int32 StatusID { get; set; } //Status ID
        [StringLength(40)]
        public string StatusText { get; set; } //Status Text
        [StringLength(40)]
        public string OperationTypeText { get; set; } //Operation Type Text

        [StringLength(40)]
        public string ResourceID { get; set; } 
        [StringLength(80)]
        public string ResourceText { get; set; } //Operation Type Text

        [StringLength(40)]
        public string InputProductID { get; set; } //Input Product ID
        [StringLength(80)]
        public string InputProductText { get; set; } //Input Product Text
        [StringLength(40)]
        public string IdentifiedStockID { get; set; } //Identified Stock ID ID

        public decimal OpenQuantity { get; set; } //Open Quantity
        public decimal PlannedQuantity { get; set; } //Planned Quantity
        public decimal TotalConfirmedQuantity { get; set; } //Total Confirmed Quantity

        [StringLength(40)]
        public string OpenQuantityUom { get; set; } //Open Quantity
        [StringLength(40)]
        public string PlannedQuantityUom { get; set; } //Planned Quantity
        [StringLength(40)]
        public string TotalConfirmedQuantityUom { get; set; } //Total Confirmed Quantity       

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime DumpDateTime { get; set; }
    }
}
