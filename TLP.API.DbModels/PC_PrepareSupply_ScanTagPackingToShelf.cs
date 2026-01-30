using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PC_PrepareSupply_ScanTagPackingToShelf
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        public Int64 ProductionOrderID { get; set; }

        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? ProductionOrderRequestedStartDate { get; set; }

        [Required]
        [StringLength(40)]
        public string InputProduct { get; set; }

        [Required]
        [StringLength(40)]
        public string SourceAreaID { get; set; }

        [Required]
        [StringLength(40)]
        public string IdentifiedStockID { get; set; }

        public decimal PackingQty { get; set; }

        [Required]
        [StringLength(40)]
        public string ToShelf { get; set; }

        [Required]
        [StringLength(15)]
        public string CreateBy { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime StartDateTime { get; set; }


        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? EndDateTime { get; set; }
    }
}
