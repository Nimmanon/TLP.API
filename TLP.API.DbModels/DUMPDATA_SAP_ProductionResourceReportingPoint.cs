using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class DUMPDATA_SAP_ProductionResourceReportingPoint
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        public Int64 ProductionOrderID { get; set; } //Production Order ID
        public Int64 ProductionLotID { get; set; } //Production Lot ID
        [StringLength(80)]
        public string WO { get; set; } //WO -Cs1ANsE8572199D3A8C11
        [StringLength(40)]
        public string ProductSpecificationID { get; set; } //Product Specification ID -CPRS_ID

        [StringLength(40)]
        public string OperationID { get; set; } //Operation ID

        public Int64? TaskID { get; set; } //Task ID ID

        [StringLength(40)]
        public string ResourceID { get; set; } //Resource ID
        [StringLength(40)]                                
        public string ReportingPointID { get; set; } //Reporting Point ID
        public bool ResourceFinished { get; set; } //Resource Utilisation Confirmation Finished ID

        public decimal NumberOfResources { get; set; } //Number of Resources
        public decimal PlannedProcessingTime { get; set; } //Planned Processing Time  (Seconds)
        public decimal ActualProcessingTime { get; set; } //Actual Processing Time  (Seconds)

        public decimal PlannedQuantity { get; set; } //Planned Quantity
        public decimal TotalConfirmedYield { get; set; } //Total Confirmed Yield
        public decimal TotalConfirmedScrap { get; set; } //Total Confirmed Scrap
        public decimal OpenQuantity { get; set; } //Open Quantity

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime DumpDateTime { get; set; }
    }
}
