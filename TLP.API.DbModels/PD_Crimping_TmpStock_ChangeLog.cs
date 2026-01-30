using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PD_Crimping_TmpStock_ChangeLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        public Int64 ProductionOrderID { get; set; }

        [Required]
        [StringLength(25)]
        public string Zone { get; set; }

        [Required]
        [StringLength(25)]
        public String Location { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime ChangeDate { get; set; }

        public Int32 StatusOfOrder { get; set; } // 1 = รอจับชุด  , 2 = รอ Tube , 3 = ติด สายไฟ , 4 = ติด Terminal
    }
}
