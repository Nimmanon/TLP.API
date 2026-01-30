using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;


namespace TLP.API.DbModels
{
    public class DUMPDATA_ProductionProposal_Model
    {             
        [Key]
        public Int64 Id { get; set; }
        public Int64 ProposalId { get; set; }

        [StringLength(50)]
        public string ProductId { get; set; }
        public decimal? PlanningQuantity { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? AvailabilityDate { get; set; }

        [StringLength(25)]
        public string AX_WO { get; set; }

        [StringLength(25)]
        public string AX_SO { get; set; }

        [StringLength(40)]
        public string RPM_Version { get; set; }
    }
}
