using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PD_ProductionOrderUpdateFieldHeader
    {
        public PD_ProductionOrderUpdateFieldHeader()
        {
            PD_ProductionOrderUpdateFieldDetails = new HashSet<PD_ProductionOrderUpdateFieldDetail>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [StringLength(50)]
        public string DocumentName { get; set; }

        public int Status { get; set; } //0 = Cancel , 1 = Create, 2 = Wait For Update , 3 = Updating , 4 = Stop, 5 = Finish But Some Record Are Wrong , 6 = Complete , 7 = Exception Error

        public DateTime CreateDate { get; set; } = DateTime.Now;
        public DateTime? CompleteDate { get; set; }

        public virtual ICollection<PD_ProductionOrderUpdateFieldDetail> PD_ProductionOrderUpdateFieldDetails { get; set; }
    }
}
