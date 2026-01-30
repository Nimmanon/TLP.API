using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class PD_ProductionOrderUpdateFieldDetail
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        [ForeignKey("PD_ProductionOrderUpdateFieldHeader")]
        public Int64 PD_ProductionOrderUpdateFieldHeaderId { get; set; }

        #region Data Update
        /**********************************************/
        public Int64 ProductionOrderID { get; set; }

        [StringLength(50)]
        public string WO { get; set; }

        [StringLength(50)]
        public string Remark { get; set; }

        public DateTime? LatestEnd { get; set; }
        /**********************************************/
        #endregion

        #region Before Data
        /**********************************************/
        [StringLength(150)]
        public string Bef_ObjectID { get; set; }

        [StringLength(50)]
        public string Bef_WO { get; set; }

        [StringLength(50)]
        public string Bef_Remark { get; set; }

        public DateTime? Bef_LatestEnd { get; set; }
        /**********************************************/
        #endregion

        public DateTime? ChangeDate { get; set; }

        public bool Complete { get; set; } = false;
        public bool ErrorStep { get; set; } = false; //มี Error บางStep
        public string ErrorMessage { get; set; } = null; //Message Error

        public virtual PD_ProductionOrderUpdateFieldHeader PD_ProductionOrderUpdateFieldHeader { get; set; }
    }
}
