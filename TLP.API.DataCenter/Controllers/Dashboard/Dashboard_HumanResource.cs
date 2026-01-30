using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;

namespace TLP.API.DataCenter.Controllers.Dashboard
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class Dashboard_HumanResource : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataBiosoft fnDataBiosoft;
        public Dashboard_HumanResource(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataBiosoft = new fnDataBiosoft(db);
        }

        class  clsOvertime
        {
            public string OvertimeType { get; set; }
            public decimal Overtime { get; set; }
        }

        [HttpGet("AttendanceByMonth/{year}")]
        public IActionResult AttendanceByMonth(int year)
        {
            try
            {
                var month = DateTimeFormatInfo.CurrentInfo.MonthNames
                                   .Where(p => !string.IsNullOrEmpty(p))
                                   .Select((item, index) => new { MM = (index + 1).ToString().PadLeft(2,'0'), monthName = item });

                var dep = fnDataBiosoft.GetDepartment();
                var attDetail = fnDataBiosoft.GetEmployee_DepartmentAttendance(year);

                int otTarget = 20;
                int leaveTarget = 2;
                var attSum = attDetail.GroupBy(x => new { x.MM, x.Department }).Select(x => new
                {
                    MM = x.Key.MM,
                    DepartmentID = x.Key.Department,
                    totalWorkTime = x.Sum(y=>y.Total_WorkTime),
                    target_OT = otTarget,
                    percent_OT = (x.Sum(y => y.Actual_Normal_OT + y.Actual_Offday_Normal + y.Actual_Offday_OT) / x.Sum(y => y.Total_WorkTime)) * 100,
                    ot_Normal_OT = x.Sum(y => y.Actual_Normal_OT),
                    ot_Offday_Normal = x.Sum(y => y.Actual_Offday_Normal),
                    ot_Offday_OT = x.Sum(y => y.Actual_Offday_OT),
                    target_Leave = leaveTarget,
                    percent_Leave = (x.Sum(y => y.Leave) / x.Sum(y => y.Total_WorkTime)) * 100,
                    actual_Leave = x.Sum(y => y.Leave),
                    actual_Normal_WorkTime = x.Sum(y => y.Actual_Normal_WorkTime)
                });

                List<clsOvertime> listOvetime = new List<clsOvertime>();
                listOvetime.Add(new clsOvertime { OvertimeType = "OT หลังเลิกงานวันปกติ", Overtime = attSum.Sum(x => x.ot_Normal_OT) });
                listOvetime.Add(new clsOvertime { OvertimeType = "OT เวลาปกติ วันหยุด", Overtime = attSum.Sum(x => x.ot_Offday_Normal) });
                listOvetime.Add(new clsOvertime { OvertimeType = "OT หลังเลิกงาน วันหยุด", Overtime = attSum.Sum(x => x.ot_Offday_OT) });

                var data = new
                {
                    monthSummarize = (from x in month
                                      select new
                                      {
                                          monthName = x.monthName,
                                          totalWorkTime = attSum.Where(y => y.MM == x.MM).Select(y => y.totalWorkTime).DefaultIfEmpty(0).Sum(),
                                          ot_Normal_OT = attSum.Where(y => y.MM == x.MM).Select(y => y.ot_Normal_OT).DefaultIfEmpty(0).Sum(),
                                          ot_Offday_Normal = attSum.Where(y => y.MM == x.MM).Select(y => y.ot_Offday_Normal).DefaultIfEmpty(0).Sum(),
                                          ot_Offday_OT = attSum.Where(y => y.MM == x.MM).Select(y => y.ot_Offday_OT).DefaultIfEmpty(0).Sum(),
                                          actual_Leave = attSum.Where(y => y.MM == x.MM).Select(y => y.actual_Leave).DefaultIfEmpty(0).Sum(),
                                          actual_Normal_WorkTime = attSum.Where(y => y.MM == x.MM).Select(y => y.actual_Normal_WorkTime).DefaultIfEmpty(0).Sum(),
                                          depForMonth = (from y in dep
                                                         join z in attSum on new { x.MM, DepartmentID = y.DepartmentId } equals new { z.MM, z.DepartmentID } into z1
                                                         from zz in z1.DefaultIfEmpty()
                                                         select new
                                                         {
                                                             MM = x.MM,
                                                             depID = y.DepartmentId,
                                                             depName = y.DepartmentName,
                                                             totalWorkTime = (zz == null ? 0 : zz.totalWorkTime),
                                                             ot_Normal_OT = (zz == null ? 0 : zz.ot_Normal_OT),
                                                             ot_Offday_Normal = (zz == null ? 0 : zz.ot_Offday_Normal),
                                                             ot_Offday_OT = (zz == null ? 0 : zz.ot_Offday_OT),
                                                             actual_Leave = (zz == null ? 0 : zz.actual_Leave),
                                                             actual_Normal_WorkTime = (zz == null ? 0 : zz.actual_Normal_WorkTime),
                                                         })
                                      }),
                    monthLeavePie = attDetail.Where(x=>x.LeaveType != "").GroupBy(x => x.LeaveType).Select(x => new { LeaveType = x.Key , Leave = x.Sum(y => y.Leave) }),
                    monthLeave = (from x in month
                                  select new
                                  {
                                      monthName = x.monthName,
                                      target_Leave = leaveTarget,
                                      percent_Leave = (attSum.Where(y => y.MM == x.MM).Select(y => y.actual_Leave).DefaultIfEmpty(0).Sum() == 0 ? 0 : (attSum.Where(y => y.MM == x.MM).Select(y => y.actual_Leave).DefaultIfEmpty(0).Sum() / attSum.Where(y => y.MM == x.MM).Select(y => y.totalWorkTime).DefaultIfEmpty(0).Sum())*100),
                                      depForMonth = (from y in dep
                                                     join z in attSum on new { x.MM, DepartmentID = y.DepartmentId } equals new { z.MM, z.DepartmentID } into z1
                                                     from zz in z1.DefaultIfEmpty()
                                                     select new
                                                     {
                                                         MM = x.MM,
                                                         depID = y.DepartmentId,
                                                         depName = y.DepartmentName,
                                                         target_Leave = (zz == null ? 0 : zz.target_Leave),
                                                         percent_Leave = (zz == null ? 0 : zz.percent_Leave)
                                                     })
                                  }),
                    monthOvertimePie = listOvetime,
                    monthOvertime = (from x in month
                                     select new
                                     {
                                         monthName = x.monthName,
                                         target_OT = otTarget,
                                         percent_OT = (attSum.Where(y => y.MM == x.MM).Select(y => y.ot_Normal_OT + y.ot_Offday_Normal +y.ot_Offday_OT).DefaultIfEmpty(0).Sum() == 0 ? 0 : (attSum.Where(y => y.MM == x.MM).Select(y => y.ot_Normal_OT + y.ot_Offday_Normal + y.ot_Offday_OT).DefaultIfEmpty(0).Sum() / attSum.Where(y => y.MM == x.MM).Select(y => y.totalWorkTime).DefaultIfEmpty(0).Sum()) * 100),
                                         depForMonth = (from y in dep
                                                        join z in attSum on new { x.MM, DepartmentID = y.DepartmentId } equals new { z.MM, z.DepartmentID } into z1
                                                        from zz in z1.DefaultIfEmpty()
                                                        select new
                                                        {
                                                            MM = x.MM,
                                                            depID = y.DepartmentId,
                                                            depName = y.DepartmentName,
                                                            target_OT = (y.DepartmentId == "MK" ? 15 :
                                                                         y.DepartmentId == "PN" ? 20 :
                                                                         y.DepartmentId == "PC" ? 20 :
                                                                         y.DepartmentId == "PD" ? 20 :
                                                                         y.DepartmentId == "HR" ? 10 :
                                                                         y.DepartmentId == "QA" ? 10 :
                                                                         y.DepartmentId == "EN" ? 20 :
                                                                         y.DepartmentId == "AC" ? 15 :
                                                                         y.DepartmentId == "IT" ? 10 :
                                                                         y.DepartmentId == "OH" ? 10 : 0),
                                                            percent_OT = (zz == null ? 0 : zz.percent_OT)
                                                        })
                                     }),
                };

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpGet("AttendanceByDepartment/{year}")]
        public IActionResult AttendanceByDepartment(int year)
        {
            try
            {
                var month = DateTimeFormatInfo.CurrentInfo.MonthNames
                                   .Where(p => !string.IsNullOrEmpty(p))
                                   .Select((item, index) => new { MM = (index + 1).ToString().PadLeft(2, '0'), monthName = item });

                var dep = fnDataBiosoft.GetDepartment();
                var attDetail = fnDataBiosoft.GetEmployee_DepartmentAttendance(year);

                int otTarget = 20;
                int leaveTarget = 2;
                var attSum = attDetail.GroupBy(x => new { x.MM, x.Department }).Select(x => new
                {
                    MM = x.Key.MM,
                    DepartmentID = x.Key.Department,
                    totalWorkTime = x.Sum(y => y.Total_WorkTime),
                    target_OT = otTarget,
                    percent_OT = (x.Sum(y => y.Actual_Normal_OT + y.Actual_Offday_Normal + y.Actual_Offday_OT) / x.Sum(y => y.Total_WorkTime)) * 100,
                    ot_Normal_OT = x.Sum(y => y.Actual_Normal_OT),
                    ot_Offday_Normal = x.Sum(y => y.Actual_Offday_Normal),
                    ot_Offday_OT = x.Sum(y => y.Actual_Offday_OT),
                    target_Leave = leaveTarget,
                    percent_Leave = (x.Sum(y => y.Leave) / x.Sum(y => y.Total_WorkTime)) * 100,
                    actual_Leave = x.Sum(y => y.Leave),
                    actual_Normal_WorkTime = x.Sum(y => y.Actual_Normal_WorkTime)
                });

                var data = new
                {
                    depSummarize = (from x in dep
                                    select new
                                      {
                                          depName = x.DepartmentName,
                                          totalWorkTime = attSum.Where(y => y.DepartmentID == x.DepartmentId).Select(y => y.totalWorkTime).DefaultIfEmpty(0).Sum(),
                                          ot_Normal_OT = attSum.Where(y => y.DepartmentID == x.DepartmentId).Select(y => y.ot_Normal_OT).DefaultIfEmpty(0).Sum(),
                                          ot_Offday_Normal = attSum.Where(y => y.DepartmentID == x.DepartmentId).Select(y => y.ot_Offday_Normal).DefaultIfEmpty(0).Sum(),
                                          ot_Offday_OT = attSum.Where(y => y.DepartmentID == x.DepartmentId).Select(y => y.ot_Offday_OT).DefaultIfEmpty(0).Sum(),
                                          actual_Leave = attSum.Where(y => y.DepartmentID == x.DepartmentId).Select(y => y.actual_Leave).DefaultIfEmpty(0).Sum(),
                                          actual_Normal_WorkTime = attSum.Where(y => y.DepartmentID == x.DepartmentId).Select(y => y.actual_Normal_WorkTime).DefaultIfEmpty(0).Sum(),
                                          monthForDep = (from y in month
                                                         join z in attSum on new { y.MM, DepartmentID = x.DepartmentId } equals new { z.MM, z.DepartmentID } into z1
                                                         from zz in z1.DefaultIfEmpty()
                                                         select new
                                                         {
                                                             MM = y.MM,
                                                             monthName = y.monthName,
                                                             totalWorkTime = (zz == null ? 0 : zz.totalWorkTime),
                                                             ot_Normal_OT = (zz == null ? 0 : zz.ot_Normal_OT),
                                                             ot_Offday_Normal = (zz == null ? 0 : zz.ot_Offday_Normal),
                                                             ot_Offday_OT = (zz == null ? 0 : zz.ot_Offday_OT),
                                                             actual_Leave = (zz == null ? 0 : zz.actual_Leave),
                                                             actual_Normal_WorkTime = (zz == null ? 0 : zz.actual_Normal_WorkTime),
                                                         })
                                      }),
                    depLeave = (from x in dep
                                select new
                                  {
                                      depName = x.DepartmentName,
                                      target_Leave = leaveTarget,
                                      percent_Leave = (attSum.Where(y => y.DepartmentID == x.DepartmentId).Select(y => y.actual_Leave).DefaultIfEmpty(0).Sum() == 0 ? 0 : (attSum.Where(y => y.DepartmentID == x.DepartmentId).Select(y => y.actual_Leave).DefaultIfEmpty(0).Sum() / attSum.Where(y => y.DepartmentID == x.DepartmentId).Select(y => y.totalWorkTime).DefaultIfEmpty(0).Sum()) * 100),
                                      depForMonth = (from y in month
                                                     join z in attSum on new { y.MM, DepartmentID = x.DepartmentId } equals new { z.MM, z.DepartmentID } into z1
                                                     from zz in z1.DefaultIfEmpty()
                                                     select new
                                                     {
                                                         MM = y.MM,
                                                         monthName = y.monthName,
                                                         target_Leave = (zz == null ? 0 : zz.target_Leave),
                                                         percent_Leave = (zz == null ? 0 : zz.percent_Leave)
                                                     })
                                  }),
                    depOvertime = (from x in dep
                                   select new
                                     {
                                       depName = x.DepartmentName,
                                       target_OT = (x.DepartmentId == "MK" ? 15 :
                                                    x.DepartmentId == "PN" ? 20 :
                                                    x.DepartmentId == "PC" ? 20 :
                                                    x.DepartmentId == "PD" ? 20 :
                                                    x.DepartmentId == "HR" ? 10 :
                                                    x.DepartmentId == "QA" ? 10 :
                                                    x.DepartmentId == "EN" ? 20 :
                                                    x.DepartmentId == "AC" ? 15 :
                                                    x.DepartmentId == "IT" ? 10 :
                                                    x.DepartmentId == "OH" ? 10 : 0),
                                       percent_OT = (attSum.Where(y => y.DepartmentID == x.DepartmentId).Select(y => y.ot_Normal_OT + y.ot_Offday_Normal + y.ot_Offday_OT).DefaultIfEmpty(0).Sum() == 0 ? 0 : (attSum.Where(y => y.DepartmentID == x.DepartmentId).Select(y => y.ot_Normal_OT + y.ot_Offday_Normal + y.ot_Offday_OT).DefaultIfEmpty(0).Sum() / attSum.Where(y => y.DepartmentID == x.DepartmentId).Select(y => y.totalWorkTime).DefaultIfEmpty(0).Sum()) * 100),
                                       depForMonth = (from y in month
                                                      join z in attSum on new { y.MM, DepartmentID = x.DepartmentId } equals new { z.MM, z.DepartmentID } into z1
                                                      from zz in z1.DefaultIfEmpty()
                                                      select new
                                                      {
                                                          MM = y.MM,
                                                          monthName = y.monthName,
                                                          target_OT = zz == null ? 0 : 
                                                                      (zz.DepartmentID == "MK" ? 15 :
                                                                       zz.DepartmentID == "PN" ? 20 :
                                                                       zz.DepartmentID == "PC" ? 20 :
                                                                       zz.DepartmentID == "PD" ? 20 :
                                                                       zz.DepartmentID == "HR" ? 10 :
                                                                       zz.DepartmentID == "QA" ? 10 :
                                                                       zz.DepartmentID == "EN" ? 20 :
                                                                       zz.DepartmentID == "AC" ? 15 :
                                                                       zz.DepartmentID == "IT" ? 10 :
                                                                       zz.DepartmentID == "OH" ? 10 : 0),
                                                          percent_OT = (zz == null ? 0 : zz.percent_OT)
                                                      })
                                     }),
                };

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpGet("AttendanceByEmployeeType/{year}")]
        public IActionResult AttendanceByEmployeeType(int year)
        {
            try
            {
                var month = DateTimeFormatInfo.CurrentInfo.MonthNames
                                   .Where(p => !string.IsNullOrEmpty(p))
                                   .Select((item, index) => new { MM = (index + 1).ToString().PadLeft(2, '0'), monthName = item });

                var attDetail = fnDataBiosoft.GetEmployee_EmployeeTypeAttendance(year).GroupBy(x=>new { x.MM , x.EmployeeType })
                                             .Select(x=> new
                                             { 
                                                 MM = x.Key.MM, 
                                                 EmployeeType  = x.Key.EmployeeType,
                                                 NormalTime = x.Sum(y=>y.Actual_Normal_WorkTime),
                                                 OtTime = x.Sum(y=>(y.Actual_Normal_OT + y.Actual_Offday_Normal + y.Actual_Offday_OT))
                                             });

                var totalTime = attDetail.GroupBy(x => x.MM).Select(x => new { MM = x.Key , Total = x.Sum(y => (y.NormalTime + y.OtTime))});

                List<object> data = new List<object>();

                var data1 = (from x in month
                            select new
                            {
                                MM = x.MM,
                                MonthName = x.monthName,
                                Daily_Normal = new 
                                {
                                    Value = attDetail.Where(y=>y.MM == x.MM && y.EmployeeType == "Daily").Select(y=>y.NormalTime).DefaultIfEmpty(0).Sum(),
                                    Percent = totalTime.Where(y => y.MM == x.MM).Select(y => y.Total).DefaultIfEmpty(0).Sum() == 0 ? 0 : (attDetail.Where(y => y.MM == x.MM && y.EmployeeType == "Daily").Select(y => y.NormalTime).DefaultIfEmpty(0).Sum() / totalTime.Where(y => y.MM == x.MM).Select(y => y.Total).DefaultIfEmpty(0).Sum()) * 100
                                },
                                Daily_Ot = new
                                {
                                    Value = attDetail.Where(y => y.MM == x.MM && y.EmployeeType == "Daily").Select(y => y.OtTime).DefaultIfEmpty(0).Sum(),
                                    Percent = totalTime.Where(y => y.MM == x.MM).Select(y => y.Total).DefaultIfEmpty(0).Sum() == 0 ? 0 : (attDetail.Where(y => y.MM == x.MM && y.EmployeeType == "Daily").Select(y => y.OtTime).DefaultIfEmpty(0).Sum() / totalTime.Where(y => y.MM == x.MM).Select(y => y.Total).DefaultIfEmpty(0).Sum()) * 100
                                },
                                Monthly_Normal = new
                                {
                                    Value = attDetail.Where(y => y.MM == x.MM && y.EmployeeType == "Monthly").Select(y => y.NormalTime).DefaultIfEmpty(0).Sum(),
                                    Percent = totalTime.Where(y => y.MM == x.MM).Select(y => y.Total).DefaultIfEmpty(0).Sum() == 0 ? 0 : (attDetail.Where(y => y.MM == x.MM && y.EmployeeType == "Monthly").Select(y => y.NormalTime).DefaultIfEmpty(0).Sum() / totalTime.Where(y => y.MM == x.MM).Select(y => y.Total).DefaultIfEmpty(0).Sum()) * 100
                                },
                                Monthly_Ot = new
                                {
                                    Value = attDetail.Where(y => y.MM == x.MM && y.EmployeeType == "Monthly").Select(y => y.OtTime).DefaultIfEmpty(0).Sum(),
                                    Percent = totalTime.Where(y => y.MM == x.MM).Select(y => y.Total).DefaultIfEmpty(0).Sum() == 0 ? 0 : (attDetail.Where(y => y.MM == x.MM && y.EmployeeType == "Monthly").Select(y => y.OtTime).DefaultIfEmpty(0).Sum() / totalTime.Where(y => y.MM == x.MM).Select(y => y.Total).DefaultIfEmpty(0).Sum()) * 100
                                }
                            });
                data.Add(data1);

                var data2 = new
                            {
                                Year = year,
                                Daily_Normal = new
                                {
                                    Value = attDetail.Where(y => y.EmployeeType == "Daily").Select(y => y.NormalTime).DefaultIfEmpty(0).Sum(),
                                    Percent = totalTime.Select(y => y.Total).DefaultIfEmpty(0).Sum() == 0 ? 0 : (attDetail.Where(y =>  y.EmployeeType == "Daily").Select(y => y.NormalTime).DefaultIfEmpty(0).Sum() / totalTime.Select(y => y.Total).DefaultIfEmpty(0).Sum()) * 100
                                },
                                Daily_Ot = new
                                {
                                    Value = attDetail.Where(y => y.EmployeeType == "Daily").Select(y => y.OtTime).DefaultIfEmpty(0).Sum(),
                                    Percent = totalTime.Select(y => y.Total).DefaultIfEmpty(0).Sum() == 0 ? 0 : (attDetail.Where(y => y.EmployeeType == "Daily").Select(y => y.OtTime).DefaultIfEmpty(0).Sum() / totalTime.Select(y => y.Total).DefaultIfEmpty(0).Sum()) * 100
                                },
                                Monthly_Normal = new
                                {
                                    Value = attDetail.Where(y => y.EmployeeType == "Monthly").Select(y => y.NormalTime).DefaultIfEmpty(0).Sum(),
                                    Percent = totalTime.Select(y => y.Total).DefaultIfEmpty(0).Sum() == 0 ? 0 : (attDetail.Where(y => y.EmployeeType == "Monthly").Select(y => y.NormalTime).DefaultIfEmpty(0).Sum() / totalTime.Select(y => y.Total).DefaultIfEmpty(0).Sum()) * 100
                                },
                                Monthly_Ot = new
                                {
                                    Value = attDetail.Where(y => y.EmployeeType == "Monthly").Select(y => y.OtTime).DefaultIfEmpty(0).Sum(),
                                    Percent = totalTime.Select(y => y.Total).DefaultIfEmpty(0).Sum() == 0 ? 0 : (attDetail.Where(y => y.EmployeeType == "Monthly").Select(y => y.OtTime).DefaultIfEmpty(0).Sum() / totalTime.Select(y => y.Total).DefaultIfEmpty(0).Sum()) * 100
                                }
                            };
                data.Add(data2);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpGet("AttendanceByDepartmentExtend/{year}/{department}")]
        public IActionResult AttendanceByDepartmentExtend(int year,string department)
        {
            try
            {
                var month = DateTimeFormatInfo.CurrentInfo.MonthNames
                                   .Where(p => !string.IsNullOrEmpty(p))
                                   .Select((item, index) => new { MM = (index + 1).ToString().PadLeft(2, '0'), monthName = item });

                var attDetail = fnDataBiosoft.GetEmployee_DepartmentAttendanceExtend(year, department);

                #region Pre Data
                int otTarget = 20;
                int leaveTarget = 2;

                var division = attDetail.GroupBy(x => new { x.Division, x.DivisionName }).Select(x => new { Division = x.Key.Division, DivisionName = x.Key.DivisionName }).OrderBy(x => x.Division).ToList();
                var unitref = attDetail.GroupBy(x => new { x.Division, x.Unitref, x.UnitrefName }).Select(x => new { Division = x.Key.Division, Unitref = x.Key.Unitref, UnitrefName = x.Key.UnitrefName }).OrderBy(x => x.Unitref).ToList();

                var attSumDivision = attDetail.GroupBy(x => new { x.MM, x.Division }).Select(x => new
                {
                    MM = x.Key.MM,
                    Division = x.Key.Division,
                    totalWorkTime = x.Sum(y => y.Total_WorkTime),
                    target_OT = otTarget,
                    percent_OT = (x.Sum(y => y.Actual_Normal_OT + y.Actual_Offday_Normal + y.Actual_Offday_OT) / x.Sum(y => y.Total_WorkTime)) * 100,
                    ot_Normal_OT = x.Sum(y => y.Actual_Normal_OT),
                    ot_Offday_Normal = x.Sum(y => y.Actual_Offday_Normal),
                    ot_Offday_OT = x.Sum(y => y.Actual_Offday_OT),
                    target_Leave = leaveTarget,
                    percent_Leave = (x.Sum(y => y.Leave) / x.Sum(y => y.Total_WorkTime)) * 100,
                    actual_Leave = x.Sum(y => y.Leave),
                    actual_Normal_WorkTime = x.Sum(y => y.Actual_Normal_WorkTime)
                });

                var attSumUnitref = attDetail.GroupBy(x => new { x.MM, x.Division, x.Unitref }).Select(x => new
                {
                    MM = x.Key.MM,
                    Division = x.Key.Division,
                    Unitref = x.Key.Unitref,
                    totalWorkTime = x.Sum(y => y.Total_WorkTime),
                    target_OT = otTarget,
                    percent_OT = (x.Sum(y => y.Actual_Normal_OT + y.Actual_Offday_Normal + y.Actual_Offday_OT) / x.Sum(y => y.Total_WorkTime)) * 100,
                    ot_Normal_OT = x.Sum(y => y.Actual_Normal_OT),
                    ot_Offday_Normal = x.Sum(y => y.Actual_Offday_Normal),
                    ot_Offday_OT = x.Sum(y => y.Actual_Offday_OT),
                    target_Leave = leaveTarget,
                    percent_Leave = (x.Sum(y => y.Leave) / x.Sum(y => y.Total_WorkTime)) * 100,
                    actual_Leave = x.Sum(y => y.Leave),
                    actual_Normal_WorkTime = x.Sum(y => y.Actual_Normal_WorkTime)
                });
                #endregion

                List<object> data = new List<object>();
                data.Add(division);

                #region Data 1
                var Data1 = new
                {
                    divSummarize = (from x in division
                                    select new
                                    {
                                        divName = x.DivisionName,
                                        totalWorkTime = attSumDivision.Where(y => y.Division == x.Division).Select(y => y.totalWorkTime).DefaultIfEmpty(0).Sum(),
                                        ot_Normal_OT = attSumDivision.Where(y => y.Division == x.Division).Select(y => y.ot_Normal_OT).DefaultIfEmpty(0).Sum(),
                                        ot_Offday_Normal = attSumDivision.Where(y => y.Division == x.Division).Select(y => y.ot_Offday_Normal).DefaultIfEmpty(0).Sum(),
                                        ot_Offday_OT = attSumDivision.Where(y => y.Division == x.Division).Select(y => y.ot_Offday_OT).DefaultIfEmpty(0).Sum(),
                                        actual_Leave = attSumDivision.Where(y => y.Division == x.Division).Select(y => y.actual_Leave).DefaultIfEmpty(0).Sum(),
                                        actual_Normal_WorkTime = attSumDivision.Where(y => y.Division == x.Division).Select(y => y.actual_Normal_WorkTime).DefaultIfEmpty(0).Sum(),
                                        monthForDivision = (from y in month
                                                            join z in attSumDivision on new { y.MM, Division = x.Division } equals new { z.MM, z.Division } into z1
                                                            from zz in z1.DefaultIfEmpty()
                                                            select new
                                                            {
                                                                MM = y.MM,
                                                                monthName = y.monthName,
                                                                totalWorkTime = (zz == null ? 0 : zz.totalWorkTime),
                                                                ot_Normal_OT = (zz == null ? 0 : zz.ot_Normal_OT),
                                                                ot_Offday_Normal = (zz == null ? 0 : zz.ot_Offday_Normal),
                                                                ot_Offday_OT = (zz == null ? 0 : zz.ot_Offday_OT),
                                                                actual_Leave = (zz == null ? 0 : zz.actual_Leave),
                                                                actual_Normal_WorkTime = (zz == null ? 0 : zz.actual_Normal_WorkTime),
                                                            })
                                    }),
                    divLeave = (from x in division
                                select new
                                {
                                    divName = x.DivisionName,
                                    target_Leave = leaveTarget,
                                    percent_Leave = (attSumDivision.Where(y => y.Division == x.Division).Select(y => y.actual_Leave).DefaultIfEmpty(0).Sum() == 0 ? 0 : (attSumDivision.Where(y => y.Division == x.Division).Select(y => y.actual_Leave).DefaultIfEmpty(0).Sum() / attSumDivision.Where(y => y.Division == x.Division).Select(y => y.totalWorkTime).DefaultIfEmpty(0).Sum()) * 100),
                                    divForMonth = (from y in month
                                                   join z in attSumDivision on new { y.MM, Division = x.Division } equals new { z.MM, z.Division } into z1
                                                   from zz in z1.DefaultIfEmpty()
                                                   select new
                                                   {
                                                       MM = y.MM,
                                                       monthName = y.monthName,
                                                       target_Leave = (zz == null ? 0 : zz.target_Leave),
                                                       percent_Leave = (zz == null ? 0 : zz.percent_Leave)
                                                   })
                                }),
                    divOvertime = (from x in division
                                   select new
                                   {
                                       divName = x.DivisionName,
                                       target_OT = (department == "MK" ? 15 :
                                                    department == "PN" ? 20 :
                                                    department == "PC" ? 20 :
                                                    department == "PD" ? 20 :
                                                    department == "HR" ? 10 :
                                                    department == "QA" ? 10 :
                                                    department == "EN" ? 20 :
                                                    department == "AC" ? 15 :
                                                    department == "IT" ? 10 :
                                                    department == "OH" ? 10 : 0),
                                       percent_OT = (attSumDivision.Where(y => y.Division == x.Division).Select(y => y.ot_Normal_OT + y.ot_Offday_Normal + y.ot_Offday_OT).DefaultIfEmpty(0).Sum() == 0 ? 0 : (attSumDivision.Where(y => y.Division == x.Division).Select(y => y.ot_Normal_OT + y.ot_Offday_Normal + y.ot_Offday_OT).DefaultIfEmpty(0).Sum() / attSumDivision.Where(y => y.Division == x.Division).Select(y => y.totalWorkTime).DefaultIfEmpty(0).Sum()) * 100),
                                       depForMonth = (from y in month
                                                      join z in attSumDivision on new { y.MM, Division = x.Division } equals new { z.MM, z.Division } into z1
                                                      from zz in z1.DefaultIfEmpty()
                                                      select new
                                                      {
                                                          MM = y.MM,
                                                          monthName = y.monthName,
                                                          target_OT = zz == null ? 0 :
                                                                      (department == "MK" ? 15 :
                                                                       department == "PN" ? 20 :
                                                                       department == "PC" ? 20 :
                                                                       department == "PD" ? 20 :
                                                                       department == "HR" ? 10 :
                                                                       department == "QA" ? 10 :
                                                                       department == "EN" ? 20 :
                                                                       department == "AC" ? 15 :
                                                                       department == "IT" ? 10 :
                                                                       department == "OH" ? 10 : 0),
                                                          percent_OT = (zz == null ? 0 : zz.percent_OT)
                                                      })
                                   })
                };

                data.Add(Data1);
                #endregion

                #region Data 2
                var Data2 = new
                {
                    unitSummarize = (from x in unitref
                                    select new
                                    {
                                        divID = x.Division,
                                        unitName = x.UnitrefName, 
                                        totalWorkTime = attSumUnitref.Where(y => y.Division == x.Division && y.Unitref == x.Unitref).Select(y => y.totalWorkTime).DefaultIfEmpty(0).Sum(),
                                        ot_Normal_OT = attSumUnitref.Where(y => y.Division == x.Division && y.Unitref == x.Unitref).Select(y => y.ot_Normal_OT).DefaultIfEmpty(0).Sum(),
                                        ot_Offday_Normal = attSumUnitref.Where(y => y.Division == x.Division && y.Unitref == x.Unitref).Select(y => y.ot_Offday_Normal).DefaultIfEmpty(0).Sum(),
                                        ot_Offday_OT = attSumUnitref.Where(y => y.Division == x.Division && y.Unitref == x.Unitref).Select(y => y.ot_Offday_OT).DefaultIfEmpty(0).Sum(),
                                        actual_Leave = attSumUnitref.Where(y => y.Division == x.Division && y.Unitref == x.Unitref).Select(y => y.actual_Leave).DefaultIfEmpty(0).Sum(),
                                        actual_Normal_WorkTime = attSumUnitref.Where(y => y.Division == x.Division && y.Unitref == x.Unitref).Select(y => y.actual_Normal_WorkTime).DefaultIfEmpty(0).Sum(),
                                        monthForUnit = (from y in month
                                                            join z in attSumUnitref on new { y.MM, Division = x.Division , Unitref = x.Unitref } equals new { z.MM, z.Division, z.Unitref } into z1
                                                            from zz in z1.DefaultIfEmpty()
                                                            select new
                                                            {
                                                                MM = y.MM,
                                                                monthName = y.monthName,
                                                                totalWorkTime = (zz == null ? 0 : zz.totalWorkTime),
                                                                ot_Normal_OT = (zz == null ? 0 : zz.ot_Normal_OT),
                                                                ot_Offday_Normal = (zz == null ? 0 : zz.ot_Offday_Normal),
                                                                ot_Offday_OT = (zz == null ? 0 : zz.ot_Offday_OT),
                                                                actual_Leave = (zz == null ? 0 : zz.actual_Leave),
                                                                actual_Normal_WorkTime = (zz == null ? 0 : zz.actual_Normal_WorkTime),
                                                            })
                                    }),
                    unitLeave = (from x in unitref
                                select new
                                {
                                    divID = x.Division,
                                    unitName = x.UnitrefName,
                                    target_Leave = leaveTarget,
                                    percent_Leave = (attSumUnitref.Where(y => y.Division == x.Division && y.Unitref == x.Unitref).Select(y => y.actual_Leave).DefaultIfEmpty(0).Sum() == 0 ? 0 : (attSumUnitref.Where(y => y.Division == x.Division && y.Unitref == x.Unitref).Select(y => y.actual_Leave).DefaultIfEmpty(0).Sum() / attSumUnitref.Where(y => y.Division == x.Division && y.Unitref == x.Unitref).Select(y => y.totalWorkTime).DefaultIfEmpty(0).Sum()) * 100),
                                    unitForMonth = (from y in month
                                                   join z in attSumUnitref on new { y.MM, Division = x.Division, Unitref = x.Unitref } equals new { z.MM, z.Division, z.Unitref } into z1
                                                   from zz in z1.DefaultIfEmpty()
                                                   select new
                                                   {
                                                       MM = y.MM,
                                                       monthName = y.monthName,
                                                       target_Leave = (zz == null ? 0 : zz.target_Leave),
                                                       percent_Leave = (zz == null ? 0 : zz.percent_Leave)
                                                   })
                                }),
                    unitOvertime = (from x in unitref
                                   select new
                                   {
                                       divID = x.Division,
                                       unitName = x.UnitrefName,
                                       target_OT = (department == "MK" ? 15 :
                                                    department == "PN" ? 20 :
                                                    department == "PC" ? 20 :
                                                    department == "PD" ? 20 :
                                                    department == "HR" ? 10 :
                                                    department == "QA" ? 10 :
                                                    department == "EN" ? 20 :
                                                    department == "AC" ? 15 :
                                                    department == "IT" ? 10 :
                                                    department == "OH" ? 10 : 0),
                                       percent_OT = (attSumUnitref.Where(y => y.Division == x.Division && y.Unitref == x.Unitref).Select(y => y.ot_Normal_OT + y.ot_Offday_Normal + y.ot_Offday_OT).DefaultIfEmpty(0).Sum() == 0 ? 0 : (attSumUnitref.Where(y => y.Division == x.Division && y.Unitref == x.Unitref).Select(y => y.ot_Normal_OT + y.ot_Offday_Normal + y.ot_Offday_OT).DefaultIfEmpty(0).Sum() / attSumUnitref.Where(y => y.Division == x.Division && y.Unitref == x.Unitref).Select(y => y.totalWorkTime).DefaultIfEmpty(0).Sum()) * 100),
                                       unitForMonth = (from y in month
                                                      join z in attSumUnitref on new { y.MM, Division = x.Division, Unitref = x.Unitref } equals new { z.MM, z.Division, z.Unitref } into z1
                                                      from zz in z1.DefaultIfEmpty()
                                                      select new
                                                      {
                                                          MM = y.MM,
                                                          monthName = y.monthName,
                                                          target_OT = zz == null ? 0 :
                                                                      (department == "MK" ? 15 :
                                                                       department == "PN" ? 20 :
                                                                       department == "PC" ? 20 :
                                                                       department == "PD" ? 20 :
                                                                       department == "HR" ? 10 :
                                                                       department == "QA" ? 10 :
                                                                       department == "EN" ? 20 :
                                                                       department == "AC" ? 15 :
                                                                       department == "IT" ? 10 :
                                                                       department == "OH" ? 10 : 0),
                                                          percent_OT = (zz == null ? 0 : zz.percent_OT)
                                                      })
                                   })
                };

                data.Add(Data2);
                #endregion

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

    }
}
