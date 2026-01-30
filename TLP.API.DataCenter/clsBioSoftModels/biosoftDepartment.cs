using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsBioSoftModels
{
    [NotMapped]
    [Keyless]
    public class biosoftDepartment
    {
        public string DepartmentId { get; set; }
        public string DepartmentName { get; set; }
    }
}
