using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TLP.API.DbModels
{
    public class AC_PhysicalInventory_Period
    {
        public AC_PhysicalInventory_Period()
        {
            AC_PhysicalInventory_TaskDetails = new HashSet<AC_PhysicalInventory_TaskDetail>();
            AC_PhysicalInventory_RelateLocations = new HashSet<AC_PhysicalInventory_RelateLocation>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Int64 Id { get; set; }

        [Required]
        public Guid AuditGroupGUID { get; set; }

        [Required]
        public int PeriodYear { get; set; }

        [Required]
        public int PeriodMonth { get; set; }

        [Required]
        [StringLength(50)]
        public string AuditGroupName { get; set; }

        [Required]
        public int Status { get; set; }  //0= Cancel  //1= Uploaded //2= Preparaion   //3= Preparaion Data Success  //4= Started  //5= Breake  //6= Fished

        [Required]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime ImportDate { get; set; }

        [DisplayFormat(DataFormatString = "{dd/MM/yyyy hh:mm:ss.000}", ApplyFormatInEditMode = true)]
        public DateTime? ChangeDate { get; set; }

        public virtual ICollection<AC_PhysicalInventory_TaskDetail> AC_PhysicalInventory_TaskDetails { get; set; }
        public virtual ICollection<AC_PhysicalInventory_RelateLocation> AC_PhysicalInventory_RelateLocations { get; set; }
    }
}
