using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class EXT_DoorScannerLock_Summarize
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("EXT_DoorScannerLock_Location")]
        public Int64 EXT_DoorScannerLock_LocationId { get; set; }

        [Required]
        [StringLength(15)]
        public string EmpId { get; set; }

        public bool BreakRecord { get; set; }

        public DateTime TransDate { get; set; }

        public bool BreakIn { get; set; }

        public DateTime? DateTimeIn { get; set; }

        public bool BreakOut { get; set; }

        public DateTime? DateTimeOut { get; set; }

        public int? TotalTimeSecond { get; set; }

        public int? TotalBreakSecond  { get; set; }

        public bool Error { get; set; }

        public virtual EXT_DoorScannerLock_Location EXT_DoorScannerLock_Location { get; set; }
    }
}
