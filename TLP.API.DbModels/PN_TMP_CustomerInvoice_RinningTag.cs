using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PN_TMP_CustomerInvoice_RinningTag
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        public Guid GroupId { get; set; }

        [StringLength(40)]
        public string InvoiceID { get; set; }

        public int InvoiceLineID { get; set; }

        [StringLength(80)]
        public string ProductName { get; set; }

        public int Qty { get; set; }
        public int Pack { get; set; }
        public int TagQty { get; set; }
        public int Page { get; set; }
    }
}
