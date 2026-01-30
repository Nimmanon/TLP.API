using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Xml;

namespace TLP.API.DbModels
{
    public class EXT_SapMakerMaster
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [StringLength(15)]
        public string MakerId { get; set; }

        [StringLength(25)]
        public string MakerName { get; set; }

        [StringLength(15)]
        public string MakerForUse { get; set; }
    }
}
