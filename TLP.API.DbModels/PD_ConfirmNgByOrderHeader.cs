using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PD_ConfirmNgByOrderHeader
    {
        public PD_ConfirmNgByOrderHeader()
        {
            PD_ConfirmNgByOrderDetails = new HashSet<PD_ConfirmNgByOrderDetail>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [StringLength(50)]
        public string DocumentName { get; set; }

        public DateTime NgStatrDate { get; set; }
        public DateTime NgEndDate { get; set; }

        [Required]
        [StringLength(2)]
        public string Section { get; set; } // SM , AS

        public DateTime? CalDate { get; set; }
        public DateTime? MoveDate { get; set; }
        public Int64? MoveConfirmationID { get; set; }
        public DateTime? CompleteDate { get; set; }

        [StringLength(25)]
        public string DocId { get; set; } = null; //NG No

        public int Status { get; set; } //0 = Cancel , 1 = Create , 2 = Cal , 3= Move, 4 = กำลังทำรายการตัด NG ตาม Order , 5 = Finish But Some Record Are Wrong , 6 = Complete , 7 = Exception Error ( Make ReserveLot )
        public DateTime CreateDate { get; set; } = DateTime.Now;

        public virtual ICollection<PD_ConfirmNgByOrderDetail> PD_ConfirmNgByOrderDetails { get; set; }
    }
}
