using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TLP.API.DbModels
{
    public class PN_PackingTagMCP_MatchAreaPlateNo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        public long PN_PackingTagMCP_AreaHeader_Id { get; set; }

        public long PN_PackingTagMCP_PlateNos_Id { get; set; }
    }
}
