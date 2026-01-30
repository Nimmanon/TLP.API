using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class QA_Problem_DocLine_NgFine
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("QA_Problem_DocLine_Ng")]
        public Int64 QA_Problem_DocLine_NgId { get; set; }

        public int FineType { get; set; } //1 = เบี้ยปรับ

        public decimal FineQty { get; set; }

        public decimal FineUnitPrice { get; set; }

        public decimal Total { get; set; }

        public virtual QA_Problem_DocLine_Ng QA_Problem_DocLine_Ng { get; set; }
    }
}
