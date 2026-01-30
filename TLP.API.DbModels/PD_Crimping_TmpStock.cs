using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PD_Crimping_TmpStock
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        public Int64 ProductionOrderID { get; set; }

        [Required]
        public Int64 TaskID { get; set; }

        [StringLength(40)]
        public string OperationID { get; set; } //Operation ID

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime RevieveDate { get; set; }

        [Required]
        [StringLength(15)]
        public string RevieveBy { get; set; }

       
    }
}
