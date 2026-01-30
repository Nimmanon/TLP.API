using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class CAL_SeqProduction_Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("CAL_SeqProduction_Header")]
        public Int64 CAL_SeqProduction_HeaderId { get; set; }

        public DateTime? DueDelivery { get; set; }

        public DateTime RequestEnd { get; set; }

        public bool ProductionProposal { get; set; }
        public bool ProductionRequest { get; set; }
        public bool ProductionOrder { get; set; }

        [Required]
        public Int64 DocID { get; set; }

        [Required]
        [StringLength(25)]
        public string CustomerName { get; set; }

        [Required]
        [StringLength(50)]
        public string TagLocation { get; set; }

        [Required]
        [StringLength(1)]
        public string OrderProductType { get; set; }

        public virtual CAL_SeqProduction_Header CAL_SeqProduction_Header { get; set; }
    }
}
