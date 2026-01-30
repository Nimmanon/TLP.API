using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PD_ProductionOrder_Remark
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [StringLength(10)]
        public string Dept { get; set; }

        [Required]
        public Int64 ProductionOrderID { get; set; }

        public bool Import { get; set; }

        public bool Active { get; set; }

        public bool HaveSeqNotShow { get; set; }
              
        public DateTime? ConfirmDate { get; set; }

        [StringLength(500)]
        public string Remark { get; set; }

        [Required]
        [StringLength(10)]
        public string CreateBy { get; set; } //user 

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CreateDate { get; set; } //วันที่
    }
}
