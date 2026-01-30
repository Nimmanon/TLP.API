using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class DUMPDATA_SAP_TmpTaskOrder
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 ID { get; set; }

        public Int64 OrderID { get; set; }

        [StringLength(40)]
        public string OrderStatus { get; set; }

        [StringLength(40)]
        public string OutputProductID { get; set; }

        [StringLength(80)]
        public string OutputProductText { get; set; }
        public Int64 TaskID { get; set; }

        [StringLength(40)]
        public string OperationType { get; set; }

        [StringLength(40)]
        public string TaskStatus { get; set; }

        [StringLength(40)]
        public string InputProductID { get; set; }

        [StringLength(80)]
        public string InputProductText { get; set; }

        [StringLength(40)]
        public string ResourceID { get; set; }

        [StringLength(80)]
        public string ResourceText { get; set; }

        public decimal PlaneQty { get; set; }
        public decimal ConfirmQty { get; set; }
        public decimal OpenQty { get; set; }

        //[Required]
        //[DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        //public DateTime DumpDateTime { get; set; }

    }
}
