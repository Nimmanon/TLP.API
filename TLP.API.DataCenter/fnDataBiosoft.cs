using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsBioSoftModels;
using TLP.API.DataCenter.dbContext;

namespace TLP.API.DataCenter
{
    public class fnDataBiosoft
    {
        private readonly dbDataCenter_Context db;
        public fnDataBiosoft(dbDataCenter_Context db)
        {
            this.db = db;
        }

        public biosoftEmployee top1FindEmployee (string EmpId)
        {
            try
            {
                var q = db.Get_Employee.FromSqlRaw("EXEC Get_Biosoft_Employee").ToList();

                var find = q.Where(x => x.Code == EmpId).Select(x => x).FirstOrDefault();
                return find;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public List<biosoftEmployee> GetEmployee()
        {
            try
            {
                var q = db.Get_Employee.FromSqlRaw("EXEC Get_Biosoft_Employee").ToList();
              
                return q;
            }
            catch (Exception ex)
            {
                return null;
            }

        }


        public List<biosoftEmployee> GetEmployeeCombineOS()
        {
            try
            {
                List<biosoftEmployee> emp = new List<biosoftEmployee>();
                emp.Add(new biosoftEmployee { Code = "A2001", Name = "คุณ วรัสนันท์ ใจดีเฉย" });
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

                var q = db.Get_Employee.FromSqlRaw("EXEC Get_Biosoft_Employee").ToList();
                foreach (var item in q)
                {
                    biosoftEmployee _emp = new biosoftEmployee();

                    _emp.Code = item.Code;
                    _emp.Name = item.Name;
                    emp.Add(_emp);
                }

                return emp;
           
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public List<biosoftDepartment> GetDepartment()
        {
            try
            {
                var q = db.Get_Department.FromSqlRaw("EXEC Get_Biosoft_Department").ToList();

                return q;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public List<biosoftEmployee_TimeSumByUnitRef> GetEmployee_TimeSumByUnitRef(string type,string fDate,string tDate)
        {
            try
            {
                db.Database.SetCommandTimeout(180);
                var q = db.Get_Employee_TimeSumByUnitRef.FromSqlRaw("EXEC Get_Biosoft_EmployeeTimeSumByUnitRef {0},{1},{2}", type, fDate, tDate).ToList();

                return q;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public List<biosoftEmployee_DepartmentAttendance> GetEmployee_DepartmentAttendance(int year)
        {
            try
            {
                var q = db.Get_Employee_DepartmentAttendance.FromSqlRaw("EXEC Get_Biosoft_Department_Attendance {0}", year).ToList();

                return q;
            }
            catch (Exception ex)
            {
                return null;
            }

        }
        public List<biosoftEmployee_EmployeeTypeAttendance> GetEmployee_EmployeeTypeAttendance(int year)
        {
            try
            {
                var q = db.Get_Employee_EmployeeTypeAttendance.FromSqlRaw("EXEC Get_Biosoft_EmployeeType_Attendance {0}", year).ToList();

                return q;
            }
            catch (Exception ex)
            {
                return null;
            }

        }
        public List<biosoftEmployee_DepartmentAttendance> GetEmployee_DepartmentAttendanceExtend(int year , string dept)
        {
            try
            {
                var q = db.Get_Employee_DepartmentAttendance.FromSqlRaw("EXEC Get_Biosoft_Department_Attendance_Unit {0},{1}", year, dept).ToList();

                return q;
            }
            catch (Exception ex)
            {
                return null;
            }

        }
    }
}
