using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PN_RouteCard_ConfirmationDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("PN_RouteCard_Header")]
        public Int64 PN_RouteCard_HeaderId { get; set; }

        [Required]
        public Int64 ConfID { get; set; } // Conf.ID

        public decimal? SampleConfirmedQty { get; set; } // Confirmed Qty

        public bool Cancel { get; set; }

        [StringLength(150)]
        public string PostedErrorMessage { get; set; }

        [StringLength(10)]
        public string CancelBy { get; set; } //user 

        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? CancelDate { get; set; } //วันที่

        public virtual PN_RouteCard_Header PN_RouteCard_Header { get; set; }
    }
}
