using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PN_RouteCard_Header
    {
        public PN_RouteCard_Header()
        {
            PN_RouteCard_ConfirmationDetails = new HashSet<PN_RouteCard_ConfirmationDetail>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }
        
        [Required]
        [StringLength(25)]
        public string RouteCardID { get; set; }

        [Required]
        [StringLength(10)]
        public string Production_LineAssembly { get; set; }

        [Required]
        [StringLength(10)]
        public string CreateBy { get; set; } //user 

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime CreateDate { get; set; } //วันที่

        [Required]
        public int DocStatus { get; set; } // 0 = Cancel , 1= Production Create , 2 = Send To WH , 3 = Error ขั้นตอนนำเข้าข้อมูล, 4 = กำลังนำเข้าข้อมูล ConfirmTransfer , 5 = Transfer สำเร้จ

        public string ErrorMessage { get; set; }

        public Int64? SAP_TransferConfirmationID { get; set; }

        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? SAP_TransferConfirmationDate { get; set; } //วันที่

        public virtual ICollection<PN_RouteCard_ConfirmationDetail> PN_RouteCard_ConfirmationDetails { get; set; }
    }
}
