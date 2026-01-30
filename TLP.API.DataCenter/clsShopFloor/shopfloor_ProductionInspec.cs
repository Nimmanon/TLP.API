using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsShopFloor
{
    [NotMapped]
    [Keyless]
    public class shopfloor_ProductionInspec
    {
        public string ProductionOrderID { get; set; }
        public Int64 ProductionTaskID { get; set; }
        public string OperationID { get; set; }
        public string ActivityID { get; set; }
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public string LineItemGroupID { get; set; }
        public int FormType { get; set; }
        public string Color { get; set; }
        public decimal Length { get; set; }
        public string Tolerance { get; set; }
        public decimal LengthBefore1 { get; set; }
        public decimal LengthBefore2 { get; set; }
        public decimal LengthBefore3 { get; set; }
        public decimal LengthBetween1 { get; set; }
        public decimal LengthBetween2 { get; set; }
        public decimal LengthBetween3 { get; set; }
        public decimal LengthAfter1 { get; set; }
        public decimal LengthAfter2 { get; set; }
        public decimal LengthAfter3 { get; set; }
        public string CONCH { get; set; }
        public string CCHStd { get; set; }
        public string S { get; set; }
        public string H { get; set; }
        public string M { get; set; }
        public string I { get; set; }
        public string CCIStd { get; set; }
        public string T { get; set; }
        public string TW { get; set; }
        public string JOINT { get; set; }
        public string SOLDER { get; set; }
        public decimal CCHBefore { get; set; }
        public decimal CCIBefore { get; set; }
        public decimal TensileBefore { get; set; }
        public decimal CCHBetween { get; set; }
        public decimal CCIBetween { get; set; }
        public decimal TensileBetween { get; set; }
        public decimal CCHAfter { get; set; }
        public decimal CCIAfter { get; set; }
        public decimal TensileAfter { get; set; }

    }
}
