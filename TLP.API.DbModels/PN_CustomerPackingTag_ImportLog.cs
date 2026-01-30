using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PN_CustomerPackingTag_ImportLog
    {
        public PN_CustomerPackingTag_ImportLog()
        {
            PN_CustomerPackingTag_Headers = new HashSet<PN_CustomerPackingTag_Header>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [StringLength(50)]
        public string Remark { get; set; }

        [Required]
        [StringLength(10)]
        public string CreateBy { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CreateDate { get; set; }

        public virtual ICollection<PN_CustomerPackingTag_Header> PN_CustomerPackingTag_Headers { get; set; }
    }
}
