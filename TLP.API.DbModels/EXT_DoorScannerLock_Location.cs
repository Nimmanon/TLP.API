using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class EXT_DoorScannerLock_Location
    {
        public EXT_DoorScannerLock_Location()
        {
            EXT_DoorScannerLock_UseLogs = new HashSet<EXT_DoorScannerLock_UseLog>();
            EXT_DoorScannerLock_Summarizes = new HashSet<EXT_DoorScannerLock_Summarize>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [StringLength(150)]
        public string LocationName { get; set; }

        public bool Status { get; set; }

        public virtual ICollection<EXT_DoorScannerLock_UseLog> EXT_DoorScannerLock_UseLogs { get; set; }
        public virtual ICollection<EXT_DoorScannerLock_Summarize> EXT_DoorScannerLock_Summarizes { get; set; }
    }
}
