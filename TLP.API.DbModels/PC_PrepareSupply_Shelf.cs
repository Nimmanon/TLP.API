using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PC_PrepareSupply_Shelf
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [StringLength(15)]
        public string Responsible { get; set; }

        [Required]
        [StringLength(40)]
        public string Shelf { get; set; }

         public bool UseStatus { get; set; }

        [Required]
        [StringLength(15)]
        public string CreateBy { get; set; }


        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CreateDateTime { get; set; }


        [StringLength(15)]
        public string LastChangeBy { get; set; }


        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? LastChangeDateTime { get; set; }
    }
}
