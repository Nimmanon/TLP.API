using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PD_AutoMake_Header
    {
        public PD_AutoMake_Header()
        {
            PD_AutoMake_Details = new HashSet<PD_AutoMake_Detail>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [StringLength(50)]
        public string DocumentName { get; set; }

        [StringLength(25)]
        public string DocId { get; set; } = null; //MAKE2305OS-0001

        [Required]
        [StringLength(25)]
        public string MatType { get; set; } = null; //OS , SM , RM , ALL

        public DateTime CreateDate { get; set; } = DateTime.Now;

        public DateTime? MoveDate { get; set; }
        public Int64? MoveConfirmationID { get; set; }

        public DateTime? CompleteDate { get; set; }

        public int Status { get; set; } //0 = Cancel , 1 = Create , 2 = รอตัดรายการ Make ตาม Order , 3 = กำลังทำรายการตัด Make ตาม Order , 4 = หยุดทำรายการตัด Make ตาม Order , 5 = Finish But Some Record Are Wrong , 6 = Complete, 7 = Exception Error ( Make ReserveLot ) , 8 = Moving Goods

        public virtual ICollection<PD_AutoMake_Detail> PD_AutoMake_Details { get; set; }
    }
}
