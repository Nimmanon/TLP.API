using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TLP.API.DbModels
{
    public class PN_PackingTagMCP_PlateNo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        [Required]
        [StringLength(80)]
        public string PlateNo { get; set; }

        [Required]
        public int Status { get; set; }

        [Required]
        public int Print { get; set; }
        
        [Required]
        [StringLength(10)]
        public string Start_ByUser { get; set; }

        [Required]
        public DateTime Start_ByDate { get; set; }

        [StringLength(10)]
        public string End_ByUser { get; set; }

        public DateTime? End_ByDate { get; set; }

        [Required]
        [StringLength(10)]
        public string Create_ByUser { get; set; }

        [Required]
        public DateTime Create_ByDate { get; set; }

        [Required]
        [StringLength(10)]
        public string Update_ByUser { get; set; }

        [Required]
        public DateTime Update_ByDate { get; set; }
    }
}
