using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsBioSoftModels;
using TLP.API.DataCenter.dbContext;

namespace TLP.API.DataCenter.Controllers.Biosoft
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class QueryBiosoft : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly fnDataBiosoft fnDataBiosoft;
        public QueryBiosoft(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpGet("GetDepartment")]
        public IEnumerable<biosoftDepartment> GetDepartment()
        {
            try
            {
                var q = db.Get_Department.FromSqlRaw("EXEC Get_Biosoft_Department").ToList();

                return q;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        [HttpGet("GetEmployee")]
        public IEnumerable<biosoftEmployee> GetEmployee()
        {
            try
            {
                var q = db.Get_Employee.FromSqlRaw("EXEC Get_Biosoft_Employee").ToList();

                return q;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
     
        [HttpGet("GetEmployeeCombineOS")]
        public IEnumerable<biosoftEmployee> GetEmployeeCombineOS()
        {
            List<biosoftEmployee> emp = new List<biosoftEmployee>();
            try
            {
                emp.Add(new biosoftEmployee { Code = "A2001", Name = "คุณ วรัส ใจดีเฉย" });
                emp.Add(new biosoftEmployee { Code = "A3001", Name = "คุณ ทองใบ (บจก.เอส.เอส)" });
                emp.Add(new biosoftEmployee { Code = "A4001", Name = "คุณ สุดยอด ดวงจิต" });
                emp.Add(new biosoftEmployee { Code = "A5001", Name = "คุณ ดุษฎี จุติ" });
                emp.Add(new biosoftEmployee { Code = "A6001", Name = "คุณ ทัศน์พล บริบูรณ์อังกูร" });
                emp.Add(new biosoftEmployee { Code = "C0001", Name = "คุณ สุนทร ชำนาญไพร" });
                emp.Add(new biosoftEmployee { Code = "E0001", Name = "คุณ อิทธิพงษ์ ฉลองชัยเจริญ" });
                emp.Add(new biosoftEmployee { Code = "L0001", Name = "คุณ ทิพยจุฑา นาคจู" });
                emp.Add(new biosoftEmployee { Code = "O0001", Name = "คุณ ศุชนะพัณณ์ พ้นภัย" });
                emp.Add(new biosoftEmployee { Code = "Q0001", Name = "คุณ วรรณา โอฬารวงศาการณ์" });
                emp.Add(new biosoftEmployee { Code = "P0001", Name = "คุณ ภัทชา ชำนาญไพร" });
                emp.Add(new biosoftEmployee { Code = "F0001", Name = "คุณ สมบูรณ์ ยงยุทธ" });
                emp.Add(new biosoftEmployee { Code = "N0001", Name = "คุณ ณัคตีรา ยอดดวงจิตร" });
                var q = db.Get_Employee.FromSqlRaw("EXEC Get_Biosoft_Employee").ToList();
                foreach (var item in q)
                {
                    biosoftEmployee _emp = new biosoftEmployee();

                    _emp.Code = item.Code;
                    _emp.Name = item.Name;
                    emp.Add(_emp);
                }

                //var emp = fnDataBiosoft.GetEmployeeCombineOS();

                return emp;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        [HttpGet("FindEmployee/{EmpID}")]
        public biosoftEmployee FindEmployee(string EmpID)
        {
            try
            {
                var q = db.Get_Employee.FromSqlRaw("EXEC Get_Biosoft_Employee").ToList();
                var find = q.Where(x => x.Code == EmpID).Select(x => x).FirstOrDefault();

                return find;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
    }
}
