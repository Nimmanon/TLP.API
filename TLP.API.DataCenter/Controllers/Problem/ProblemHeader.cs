using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.Problem
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class ProblemHeader : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public ProblemHeader(dbDataCenter_Context db)
        {
            this.db = db;
        }

        //[HttpPost("CreateQA_ProblemHeader")]
        //public IActionResult CreateOs_ProblemHeader(QA_Problem_Header header)
        //{
        //    try
        //    {
        //        DateTime now = DateTime.Now;
        //        Int32 yyyy = now.Year;
        //        Int32 mm = now.Month;

        //        List<string> RunningText = DocIdProblemHeaderRunning(yyyy, mm, now);
        //        header.DocId = Convert.ToInt64(RunningText[1]);
        //        header.DocStatus = 1;
        //        header.CreateBy = "3605";
        //        header.CreateDate = now;           
             
        //        db.QA_Problem_Headers.Add(header);
        //        db.SaveChanges();

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult("Success");
        //    }
        //    catch (Exception ex)
        //    {
        //        return new JsonResult(ex.Message);
        //    }
        //}

        [HttpPost("CreateQA_ProblemHeader_ByProcessId/{processId}")]
        public IActionResult CreateQA_ProblemHeader_ByProcessId(Int64 processId)
        {
            try
            {
                string reffId = db.OS_Recieve_ProcessControl_Header.Where(x => x.Id == processId).Select(x => x.DocId).FirstOrDefault();

                if (db.QA_Problem_Headers.Where(x => x.Reff_OS_Recieve_ProcessControl_Header_DocId == reffId).Select(x => x).Count() != 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("เคยสร้างเอกสารอ้างอิงรายการนี้ไปแล้ว !!!");
                }
               // var data = db.OS_Recieve_ProcessControl_Header.Where(x => x.Id == processId && ((x.DocType == 2 && x.DocStatus == 5) || (x.DocType == 3 && x.DocStatus == 1))).Select(x => x).ToList();

                var data = (from x in db.OS_Recieve_ProcessControl_Line
                            where x.OS_Recieve_ProcessControl_Header.Id == processId 
                                  && ((x.OS_Recieve_ProcessControl_Header.DocType == 2 && x.OS_Recieve_ProcessControl_Header.DocStatus == 5) 
                                       || (x.OS_Recieve_ProcessControl_Header.DocType == 3 && x.OS_Recieve_ProcessControl_Header.DocStatus == 1))
                            select new
                            {
                                Reff_OS_Recieve_DocLine_DocId = x.OS_Recieve_DocLine.DocId,
                                Reff_OS_Recieve_ProcessControl_Header_DocId = x.OS_Recieve_ProcessControl_Header.DocId,
                                ProductionOrder = x.OS_Recieve_DocLine.Ext_ProductionOrder,
                                OS_Recieve_DocLine_DocType = x.OS_Recieve_DocLine.DocLineType
                            }).ToList();

                foreach (var item in data)
                {
                    DateTime now = DateTime.Now;
                    Int32 yyyy = now.Year;
                    Int32 mm = now.Month;

                    QA_Problem_Header header = new QA_Problem_Header();

                    List<string> RunningText = DocIdProblemHeaderRunning(yyyy, mm, now);
                    header.DocId = Convert.ToInt64(RunningText[1]);
                    header.Reff_OS_Recieve_DocLine_DocId = item.Reff_OS_Recieve_DocLine_DocId;
                    header.Reff_OS_Recieve_ProcessControl_Header_DocId = item.Reff_OS_Recieve_ProcessControl_Header_DocId;
                    header.ProductionOrder = item.ProductionOrder;
                    //{ 0 = งานขาด/งานหาย , 1 = ส่งงาน , 2 = ส่งงานเกิน , 3 = ส่งงาน NG , 4 = คืนงาน}
                    // 1 = NG จากกลุ่ม , 2 = NG จากไลน์ , 3 = NG จากลูกค้า ,4 = ขาด , 5 = คืน
                    header.DocType = (item.OS_Recieve_DocLine_DocType == 3 ? 1 :
                                      item.OS_Recieve_DocLine_DocType == 0 ? 4 :
                                      item.OS_Recieve_DocLine_DocType == 4 ? 5 : 0);

                    if (header.DocType == 0)
                    {
                        Response.StatusCode = StatusCodes.Status500InternalServerError;
                        return new JsonResult("มีสถานะเอกสารไม่ถูกต้อง !!!");
                    }

                    header.DocStatus = 1;
                    header.CreateBy = "3605";
                    header.CreateDate = now;

                    db.QA_Problem_Headers.Add(header);
                }

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        private List<string> DocIdProblemHeaderRunning(Int32 yyyy, Int32 mm, DateTime now)
        {
            try
            {
                List<string> RunningText = new List<string>();
                string cust = "QA-Problem";

                var LastId = db.QA_Problem_RunningNumberLogs.Where(x => x.Customer == cust && x.Year == yyyy && x.Month == mm).FirstOrDefault();

                if (LastId != null)
                {
                    LastId.RunningNumber = LastId.RunningNumber + 1;
                    var _yyyy = yyyy.ToString();
                    var _mm = (mm.ToString().PadLeft(2, '0'));
                    string Unique = _yyyy + _mm + LastId.RunningNumber.ToString().PadLeft(5, '0');
                    LastId.RunningNumberText = Unique;

                    RunningText.Add(LastId.RunningNumber.ToString());
                    RunningText.Add(Unique);

                    db.SaveChanges();
                }
                else
                {
                    QA_Problem_RunningNumberLog newLog = new QA_Problem_RunningNumberLog();

                    newLog.Customer = cust;
                    newLog.Year = Convert.ToInt16(yyyy);
                    newLog.Month = Convert.ToInt16(mm);
                    newLog.RunningNumber = 1;

                    var _yyyy = yyyy.ToString();
                    var _mm = (mm.ToString().PadLeft(2, '0'));
                    string Unique = _yyyy + _mm + newLog.RunningNumber.ToString().PadLeft(5, '0');
                    newLog.RunningNumberText = Unique;

                    RunningText.Add(newLog.RunningNumber.ToString());
                    RunningText.Add(Unique);

                    db.QA_Problem_RunningNumberLogs.Add(newLog);
                    db.SaveChanges();
                }

                return RunningText;
            }
            catch (Exception)
            {
                return null;
            }
        }

        [HttpGet("GetQA_ProblemHeaderNotFinish")]
        public IActionResult GetQA_ProblemHeaderNotFinish()
        {
            try
            {
                var q = (from x in db.QA_Problem_Headers
                         where (x.DocStatus == 1 || x.DocStatus == 2) && x.Pass == false
                         select new
                         {
                             Id = x.Id,
                             GroupId = db.OS_Recieve_DocLines.Where(y => y.DocId == x.Reff_OS_Recieve_DocLine_DocId).Select(y => y.OS_Recieve_DocHeader.ShortName).FirstOrDefault(),
                             DocId = x.DocId,
                             ReffRecieveDocId = x.Reff_OS_Recieve_DocLine_DocId,
                             ReffProcessId = x.Reff_OS_Recieve_ProcessControl_Header_DocId,
                             ItemName = db.OS_Recieve_DocLines.Where(y => y.DocId == x.Reff_OS_Recieve_DocLine_DocId).Select(y => y.ItemDescription).FirstOrDefault(),
                             DocTypeId = x.DocType,
                             DocTypeName = (x.DocType == 1 ? "NG จากกลุ่ม" :
                                            x.DocType == 2 ? "NG จากไลน์" :
                                            x.DocType == 3 ? "NG จากลูกค้า" :
                                            x.DocType == 4 ? "งานขาด" :
                                            x.DocType == 5 ? "คืนงาน" : ""),// 1 = NG จากกลุ่ม , 2 = NG จากไลน์ , 3 = NG จากลูกค้า , ขาด , คืน
                             DocStatusId = x.DocStatus,
                             DocStatusName = (x.DocStatus == 1 ? "Create" :
                                            x.DocStatus == 2 ? "Inprocess" :
                                            x.DocStatus == 3 ? "Finish" :
                                            x.DocStatus == 0 ? "Cancel" : ""), // 0 = Cancel , 1 = Create , 2 = Inprocess , 3 = Finish
                             
                             //NgPass = ((x.QA_Problem_DocLine_Ngs.Where(y => y.Pass == false).Count()) > 0 ? false : true),
                             //LossPass = ((x.QA_Problem_DocLine_LossMatPickings.Where(y => y.Pass == false).Count()) > 0 ? false : true),
                             //ReturnPass = ((x.QA_Problem_DocLine_Returns.Where(y => y.Pass == false).Count()) > 0 ? false : true),

                             NgPass = (x.QA_Problem_DocLine_Ngs.Count()),
                             LossPass = (x.QA_Problem_DocLine_LossMatPickings.Count()),
                             ReturnPass = (x.QA_Problem_DocLine_Returns.Count()),

                             NgList = x.QA_Problem_DocLine_Ngs,
                             LossList = x.QA_Problem_DocLine_LossMatPickings,
                             ReturnList = x.QA_Problem_DocLine_Returns
                         }).ToList().OrderByDescending(x => x.DocId);    

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("GetQA_ProblemHeaderALL")]
        public IActionResult GetQA_ProblemHeaderALL()
        {
            try
            {
                var q = (from x in db.QA_Problem_Headers
                         select new
                         {
                             Id = x.Id,
                             GroupId = db.OS_Recieve_DocLines.Where(y => y.DocId == x.Reff_OS_Recieve_DocLine_DocId).Select(y => y.OS_Recieve_DocHeader.ShortName).FirstOrDefault(),
                             DocId = x.DocId,
                             ReffRecieveDocId = x.Reff_OS_Recieve_DocLine_DocId,
                             ReffProcessId = x.Reff_OS_Recieve_ProcessControl_Header_DocId,
                             ItemName = db.OS_Recieve_DocLines.Where(y => y.DocId == x.Reff_OS_Recieve_DocLine_DocId).Select(y => y.ItemDescription).FirstOrDefault(),
                             DocTypeId = x.DocType,
                             DocTypeName = (x.DocType == 1 ? "NG จากกลุ่ม" :
                                            x.DocType == 2 ? "NG จากไลน์" :
                                            x.DocType == 3 ? "NG จากลูกค้า" :
                                            x.DocType == 4 ? "งานขาด" :
                                            x.DocType == 5 ? "คืนงาน" : ""),// 1 = NG จากกลุ่ม , 2 = NG จากไลน์ , 3 = NG จากลูกค้า , ขาด , คืน
                             DocStatusId = x.DocStatus,
                             DocStatusName = (x.DocStatus == 1 ? "Create" :
                                            x.DocStatus == 2 ? "Inprocess" :
                                            x.DocStatus == 3 ? "Finish" :
                                            x.DocStatus == 0 ? "Cancel" : ""), // 0 = Cancel , 1 = Create , 2 = Inprocess , 3 = Finish

                             //NgPass = ((x.QA_Problem_DocLine_Ngs.Where(y => y.Pass == false).Count()) > 0 ? false : true),
                             //LossPass = ((x.QA_Problem_DocLine_LossMatPickings.Where(y => y.Pass == false).Count()) > 0 ? false : true),
                             //ReturnPass = ((x.QA_Problem_DocLine_Returns.Where(y => y.Pass == false).Count()) > 0 ? false : true),

                             NgPass = (x.QA_Problem_DocLine_Ngs.Count()),
                             LossPass = (x.QA_Problem_DocLine_LossMatPickings.Count()),
                             ReturnPass = (x.QA_Problem_DocLine_Returns.Count()),

                             NgList = x.QA_Problem_DocLine_Ngs,
                             LossList = x.QA_Problem_DocLine_LossMatPickings,
                             ReturnList = x.QA_Problem_DocLine_Returns
                         }).ToList().OrderByDescending(x => x.DocId);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut("PassQA_Problem/{Id}/{user}")]
        public IActionResult PassQA_Problem(Int64 Id, string user)
        {
            try
            {
                var check = db.QA_Problem_Headers.Where(x => x.Id == Id && x.Pass == false)
                            .Select(x => new { x.DocType, 
                                               DocLine_Ngs = x.QA_Problem_DocLine_Ngs.Count(),
                                               DocLine_LossMatPickings = x.QA_Problem_DocLine_LossMatPickings.Count(),
                                               DocLine_Returns = x.QA_Problem_DocLine_Returns.Count()
                            }).FirstOrDefault();

                if (check == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบรายการ หรือ รายการนี้ผ่านไปแล้ว !!!");
                }

                if (check.DocType == 1 || check.DocType == 2 || check.DocType == 3)
                {
                    if (check.DocLine_Ngs == 0 /*|| check.DocLine_LossMatPickings == 0*/)
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult("เอกสารการดำเนินการไม่ครบ !!!");
                    }
                }
                if (check.DocType == 4)
                {
                    if (check.DocLine_LossMatPickings == 0)
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult("เอกสารการดำเนินการไม่ครบ !!!");
                    }
                }
                if (check.DocType == 5)
                {
                    if (check.DocLine_Returns == 0 /*|| check.DocLine_LossMatPickings == 0*/)
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult("เอกสารการดำเนินการไม่ครบ !!!");
                    }
                }

                var pass = db.QA_Problem_Headers.Where(x => x.Id == Id && x.Pass == false).FirstOrDefault();    

                pass.DocStatus = 3;
                pass.Pass = true;
                pass.PassBy = user;
                pass.PassDate = DateTime.Now;

                db.Update(pass);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

    }
}
