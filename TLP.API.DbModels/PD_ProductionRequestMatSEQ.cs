using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PD_ProductionRequestMatSEQ
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }
        public string SeqName { get; set; }
        public Int64 ProductionOrderID { get; set; }
        public Int64 AS_ProductionOrderID { get; set; }
        public bool AS_MaterialReadyToSupply { get; set; }

        [StringLength(250)]
        public string AS_Remark { get; set; }

        public DateTime CaldateTime { get; set; }
        public int EstimateDays { get; set; }
        public bool SeqActive { get; set; }
        public string ReasonActiveChange { get; set; }

        //public bool CreateSapSEQ { get; set; }

        [Required]
        [StringLength(10)]
        public string CreateBy { get; set; } //user 

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CreateDate { get; set; } //วันที่

        [StringLength(10)]
        public string ChangeBy { get; set; } //user 

        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? ChangeDate { get; set; } //วันที่
    }
}
