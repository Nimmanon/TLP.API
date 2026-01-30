using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class QA_PackingWeighFG
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        public Int64 ProductionOrderID { get; set; }
        public Int64 TaskID { get; set; }

        [Required]
        [StringLength(40)]
        public string ProductId { get; set; }

        public Decimal Weight_PerUnit { get; set; } // น้ำหนักต่อชิ้น
        public Decimal Weight_Gross { get; set; }
        public Decimal Weight_Tare { get; set; }
        public Decimal Weight_Package { get; set; }
        public Decimal Weight_Net { get; set; }
        public int Qty_Convert { get; set; }

        [Required]
        [StringLength(15)]
        public string CreateBy { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CreateDate { get; set; }

        public bool SaveImage { get; set; }

        /*-----------------------------------------------------*/              


    }
}
