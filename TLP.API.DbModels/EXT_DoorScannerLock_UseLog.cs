using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class EXT_DoorScannerLock_UseLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        public Int64 KeyUnique { get; set; }

        [Required]
        [ForeignKey("EXT_DoorScannerLock_Location")]
        public Int64 EXT_DoorScannerLock_LocationId { get; set; }

        [Required]
        [StringLength(15)]
        public string EmpId { get; set; }

        [Required]
        [StringLength(10)]
        public string IOMD { get; set; }

        [Required]
        public DateTime UseLogDatetime { get; set; }

        [Required]
        public DateTime ImportDate { get; set; }

        public bool CalSummarize { get; set; }

        public virtual EXT_DoorScannerLock_Location EXT_DoorScannerLock_Location { get; set; }
    }
}
