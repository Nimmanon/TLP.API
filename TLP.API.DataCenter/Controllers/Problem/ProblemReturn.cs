using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsBioSoftModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.Problem
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class ProblemReturn : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataBiosoft fnDataBiosoft;
        public ProblemReturn(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataBiosoft = new fnDataBiosoft(db);
        }

        [HttpGet("SyncQA_Problem_Return/{problemId}")]
        public IActionResult SyncQA_Problem_Return(Int64 problemId)
        {
            try
            {
                var problemHeader = (from x in db.QA_Problem_Headers
                                     where x.Id == problemId
                                     select new
                                     {
                                         Id = x.Id,
                                         GroupId = db.OS_Recieve_DocLines.Where(y => y.DocId == x.Reff_OS_Recieve_DocLine_DocId).Select(y => y.OS_Recieve_DocHeader.ShortName).FirstOrDefault(),
                                         DocId = x.DocId,
                                         ReffRecieveDocId = x.Reff_OS_Recieve_DocLine_DocId,
                                         ReffProcessId = x.Reff_OS_Recieve_ProcessControl_Header_DocId
                                     }).FirstOrDefault();

                if (problemHeader.ReffRecieveDocId == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult(null);
                }

                var recieveDocLine = (from x in db.OS_Recieve_DocLines
                                      where x.DocId == problemHeader.ReffRecieveDocId
                                      select new
                                      {
                                          Shotname = x.OS_Recieve_DocHeader.ShortName,
                                          DocDate = x.OS_Recieve_DocHeader.ReceiveDate,
                                          ProductionOrder = x.Ext_ProductionOrder,
                                          ProductId = x.ItemId,
                                          AccountId = db.DUMPDATA_SAP_Accounts.Where(y => y.ShortName == x.ItemForCustomer).Select(y => y.AccountId).FirstOrDefault(),
                                          Qty = ((x.DocLineType == 1 || x.DocLineType == 3) ? x.ConfirmQty : x.DeliveredQty),
                                          Po = x.PurchaseOrderId
                                      }).FirstOrDefault();

                decimal returnQty = ((decimal)(recieveDocLine.Qty == null ? 0 : recieveDocLine.Qty));

                var q = (from x in db.QA_Problem_Headers
                         where x.Id == problemId
                         //select new QA_Problem_DocLine_Return
                         select new 
                         {
                             QA_Problem_HeaderId = problemId,
                             ReturnDate = recieveDocLine.DocDate,
                             ShortName = recieveDocLine.Shotname,
                             ProductionOrder = recieveDocLine.ProductionOrder,
                             ProductId = recieveDocLine.ProductId,
                             ProductName = db.DUMPDATA_SAP_ProductData_OS.Where(y => y.ProductId == recieveDocLine.ProductId).Select(y=> y.ProductName).FirstOrDefault(),
                             AccountId = recieveDocLine.AccountId,
                             ReturnQty = returnQty,
                             PO = recieveDocLine.Po,
                             Pass = false
                         }).ToList();
                    
                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("CreateQA_Problem_Return")]
        public IActionResult CreateQA_Problem_Return(QA_Problem_DocLine_Return problemReturn)
        {
            try
            {               
                var find = db.QA_Problem_Headers.Where(x => x.Id == problemReturn.QA_Problem_HeaderId).Select(x => new { DocId = x.DocId, Pass = x.Pass, CountReturn = x.QA_Problem_DocLine_Returns.Count() }).FirstOrDefault();

                if (find == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบรายการ !!!");
                }
                if (find.Pass == true)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("รายการนี้จบการทำงานไม่อนุญาติให้ เพิ่ม หรือ แก้ไข !!!");
                }
                if (find.CountReturn > 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ถูกล๊อคไว้ให้ทำแค่ 1 รายการ !!!");
                }

                problemReturn.DocId = find.DocId + "-RETURN-" + (find == null ? 0 : find.CountReturn + 1);
                problemReturn.CreateBy = "3605";
                problemReturn.CreateDate = DateTime.Now;

                db.QA_Problem_DocLine_Returns.Add(problemReturn);
                db.SaveChanges();

                UpdateStatus(problemReturn.QA_Problem_HeaderId,2);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("GetQA_Problem_Return/{returnId}")]
        public IActionResult GetQA_Problem_Return(Int64 returnId)
        {
            try
            {
                var q = db.QA_Problem_DocLine_Returns.Where(x => x.Id == returnId).Select(x => x).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut("UpdateQA_Problem_Return")]
        public IActionResult UpdateQA_Problem_Return(QA_Problem_DocLine_Return problemReturn)
        {
            try
            {
                var find = db.QA_Problem_Headers.Where(x => x.Id == problemReturn.QA_Problem_HeaderId).Select(x => new { DocId = x.DocId, Pass = x.Pass, CountReturn = x.QA_Problem_DocLine_Returns.Count() }).FirstOrDefault();

                if (find == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบรายการ !!!");
                }
                if (find.Pass == true)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("รายการนี้จบการทำงานไม่อนุญาติให้ เพิ่ม หรือ แก้ไข !!!");
                }

                db.Update(problemReturn);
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

        [HttpGet("GetQA_Problem_Return_Report/{returnId}")]
        public IActionResult GetQA_Problem_Return_Report(Int64 returnId)
        {
            try
            {          
                List<biosoftEmployee> emp = fnDataBiosoft.GetEmployeeCombineOS();

                var problemReturn = db.QA_Problem_DocLine_Returns.Where(x => x.Id == returnId).ToList();

                var Loss = db.QA_Problem_DocLine_LossMatPickingLines
                           .Where(x => x.QA_Problem_DocLine_LossMatPicking.QA_Problem_HeaderId == problemReturn.FirstOrDefault().QA_Problem_HeaderId && x.Qty > 0)
                           .GroupBy(x => new { x.MatId, x.MatName, x.EditPrice, x.Remark })
                           .Select(g => new {
                               MatId = g.Key.MatId,
                               MatName = g.Key.MatName,
                               EditPrice = g.Key.EditPrice,
                               Qty = g.Sum(x => x.Qty),
                               TotalPrice = g.Sum(x => x.TotalPrice),
                               Remark = g.Key.Remark
                           });

                var Reff_OS_Recieve_DocLine_DocId = db.QA_Problem_Headers.Where(x => x.Id == problemReturn[0].QA_Problem_HeaderId).Select(x => x.Reff_OS_Recieve_DocLine_DocId).FirstOrDefault();

                var doc = db.OS_Recieve_DocLines.Where(x => x.DocId == Reff_OS_Recieve_DocLine_DocId).Select(d => new { d, d.OS_Recieve_DocHeader.ShortName }).FirstOrDefault();
                var po = db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(x => x.PurchaseOrderId == doc.d.PurchaseOrderId && x.PurchaseOrderLine == Convert.ToInt64(doc.d.PurchaseOrderLine)).Select(x => x).FirstOrDefault();

                var q = (from x in problemReturn
                         select new
                         {
                             Id = x.Id,
                             DocId = x.DocId,
                             ReturnDate = x.ReturnDate,
                             ShotName = x.ShortName,
                             So = x.SO,
                             ProductionOrder = x.ProductionOrder,
                             ProductId = x.ProductId,
                             ProductName = db.DUMPDATA_SAP_ProductData_OS.Where(y => y.ProductId == x.ProductId).Select(y => y.ProductName).FirstOrDefault(),
                             AccountName = db.DUMPDATA_SAP_Accounts.Where(y => y.AccountId == x.AccountId).Select(y => y.ShortName).FirstOrDefault(),
                             ReturnQty = x.ReturnQty,
                             PoCreateDate = po.CreatePurchaseDate,
                             Po = x.PO,
                             OrderQty = po.OderQty,
                             OldDue = x.OldDue,
                             NewDue = x.NewDue,
                             Remark = x.Remark,
                             CreateBy = x.CreateBy == null ? null : emp.Where(y => y.Code == x.CreateBy).Select(y => y.Name).FirstOrDefault(),
                             CreateDate = x.CreateDate,
                             ReturnBy = x.ReturnBy == null ? null : emp.Where(y => y.Code == x.ReturnBy).Select(y => y.Name).FirstOrDefault(),
                             ReceiveBy = x.ReceiveBy == null ? null : emp.Where(y => y.Code == x.ReceiveBy).Select(y => y.Name).FirstOrDefault(),
                             Pass = x.Pass,
                             PassBy = x.PassBy == null ? null : emp.Where(y => y.Code == x.PassBy).Select(y => y.Name).FirstOrDefault(),
                             passDate = x.PassDate,
                             matLoss = Loss.ToList()
                         }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        private void UpdateStatus(Int64 problemId, int status)
        {
            var problem = new QA_Problem_Header { Id = problemId };
            problem.DocStatus = status;

            problem.DocStatus = status;
            db.QA_Problem_Headers.Attach(problem);
            db.Entry(problem).Property(x => x.DocStatus).IsModified = true;
            db.SaveChanges();

        }
    }
}
