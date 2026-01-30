using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TLP.API.DbModels
{
    public class DUMPDATA_SAP_ProductData
    {
        [Key]
        [StringLength(40)]
        public string ProductId { get; set; }

        [StringLength(80)]
        public string ProductName { get; set; }

        [StringLength(10)]
        public string ProductCust { get; set; }

        [StringLength(80)]
        public string ProductDetail { get; set; }

        [StringLength(80)]
        public string ProductCatId { get; set; }

        [Required]
        public decimal ProductWeight { get; set; }

        [StringLength(40)]
        public string AxPartNo { get; set; }

        [StringLength(40)]
        public string UnitCode { get; set; }

        [Required]
        public decimal ProductPacking { get; set; }
        [Required]
        public decimal PackingWeight { get; set; }

        [StringLength(80)]
        public string CartonSize { get; set; }

        [StringLength(15)]
        public string GroupOS { get; set; }

        [StringLength(120)]
        public string Line { get; set; }
    }
}
