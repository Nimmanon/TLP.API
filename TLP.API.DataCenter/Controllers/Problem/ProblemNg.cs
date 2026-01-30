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
    public class ProblemNg : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataBiosoft fnDataBiosoft;
        public ProblemNg(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataBiosoft = new fnDataBiosoft(db);
        }

        [HttpGet("SyncQA_Problem_Ng/{problemId}")]
        public IActionResult SyncQA_Problem_Ng(Int64 problemId)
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

                QA_Problem_DocLine_NgFine fine = new QA_Problem_DocLine_NgFine();
                QA_Problem_DocLine_NgLine line = new QA_Problem_DocLine_NgLine();

                var ng = (from x in db.OS_Recieve_DocLines
                          where x.DocId == problemHeader.ReffRecieveDocId
                          select new QA_Problem_DocLine_Ng
                          {
                              QA_Problem_HeaderId = problemId,
                              NgQty = (decimal)((x.DocLineType == 1 || x.DocLineType == 3) ? x.ConfirmQty : x.DeliveredQty),
                              PriceOfOverHead_Hours = 75,
                              PriceOfStartCost_Fix = (decimal)(37.5),
                              Pass = false,
                              FromLine = x.SendToLine
                          }).FirstOrDefault();

                ng.QA_Problem_DocLine_NgFines.Add(fine);
                ng.QA_Problem_DocLine_NgLines.Add(line);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(ng);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("GetQA_Problem_NgList")]
        public IActionResult GetQA_Problem_NgList()
        {
            try
            {
                var q = db.QA_Problem_Lists.Where(x => x.Status ==true).Select(x => x).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("CreateQA_Problem_Ng")]
        public IActionResult CreateQA_Problem_Ng(QA_Problem_DocLine_Ng problemNg)
        {
            try
            {
                var find = db.QA_Problem_Headers.Where(x => x.Id == problemNg.QA_Problem_HeaderId).Select(x => new { DocId = x.DocId,Pass = x.Pass, CountNg = x.QA_Problem_DocLine_Ngs.Count() }).FirstOrDefault();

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
                if (find.CountNg > 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ถูกล๊อคไว้ให้ทำแค่ 1 รายการ !!!");
                }

                problemNg.DocId = find.DocId + "-NG-" + (find == null ? 0 : find.CountNg + 1);
                problemNg.CreateBy = "3605";
                problemNg.CreateDate = DateTime.Now;

                db.QA_Problem_DocLine_Ngs.Add(problemNg);
                db.SaveChanges();

                CalTotal(problemNg.Id);
                UpdateStatus(problemNg.QA_Problem_HeaderId, 2);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("GetQA_Problem_Ng/{ngId}")]
        public IActionResult GetQA_Problem_Ng(Int64 ngId)
        {
            try
            {
                var q = (from x in db.QA_Problem_DocLine_Ngs
                         where x.Id == ngId
                         select new QA_Problem_DocLine_Ng
                         {
                             Id = x.Id,
                             DocId = x.DocId,
                             QA_Problem_HeaderId = x.QA_Problem_HeaderId,
                             NgQty = x.NgQty,
                             PriceOfOverHead_Hours = x.PriceOfOverHead_Hours,
                             PriceOfStartCost_Fix = x.PriceOfStartCost_Fix,
                             TotalServicelCost = x.TotalServicelCost,
                             TotalMaterialCost = x.TotalMaterialCost,
                             TotalfineCost = x.TotalfineCost,
                             TotalSummarize = x.TotalSummarize,
                             Remark = x.Remark,
                             CreateBy = x.CreateBy,
                             CreateDate = x.CreateDate,
                             Pass = x.Pass,
                             PassBy = x.PassBy,
                             PassDate = x.PassDate,
                             FromLine = x.FromLine,
                             QA_Problem_DocLine_NgFines = x.QA_Problem_DocLine_NgFines.ToList(),
                             QA_Problem_DocLine_NgLines = x.QA_Problem_DocLine_NgLines.ToList(),
                             QA_Problem_DocLine_NgTasks = x.QA_Problem_DocLine_NgTasks.ToList()
                         }).ToList();

                List<biosoftEmployee> emp = fnDataBiosoft.GetEmployeeCombineOS();

                foreach (var item in q.FirstOrDefault().QA_Problem_DocLine_NgTasks)
                {
                    item.TaskBy = emp.Where(x => x.Code == item.TaskBy).Select(x => x.Name).FirstOrDefault();
                }

                var docId = db.QA_Problem_Headers.Where(x => x.Id == q.FirstOrDefault().QA_Problem_HeaderId).Select(x => x.Reff_OS_Recieve_DocLine_DocId).FirstOrDefault();
                var doc = db.OS_Recieve_DocLines.Where(x => x.DocId == docId).Select(d => new { d, d.OS_Recieve_DocHeader.ShortName }).FirstOrDefault();
                var po = db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(x => x.PurchaseOrderId == doc.d.PurchaseOrderId && x.PurchaseOrderLine == Convert.ToInt64(doc.d.PurchaseOrderLine)).Select(x => x).FirstOrDefault();

                var data = (from x in q
                            where x.Id == ngId
                            select new 
                            {
                                Id = x.Id,
                                QA_Problem_HeaderId = x.QA_Problem_HeaderId,
                                DocId = x.DocId,
                                GroupId = doc.ShortName,
                                Po = doc.d.PurchaseOrderId,
                                OrderQty = po.OderQty,
                                CreatePurchaseDate = po.CreatePurchaseDate,
                                ProductionOrder = doc.d.Ext_ProductionOrder,                               
                                ItemId = doc.d.ItemId,
                                ItemName = doc.d.ItemDescription,
                                NgQty = x.NgQty,
                                PriceOfOverHead_Hours = x.PriceOfOverHead_Hours,
                                PriceOfStartCost_Fix = x.PriceOfStartCost_Fix,
                                TotalServicelCost = x.TotalServicelCost,
                                TotalMaterialCost = x.TotalMaterialCost,
                                TotalfineCost = x.TotalfineCost,
                                TotalSummarize = x.TotalSummarize,
                                Remark = x.Remark,
                                CreateBy = x.CreateBy,
                                CreateDate = x.CreateDate,
                                Pass = x.Pass,
                                PassBy = x.PassBy,
                                PassDate = x.PassDate,
                                FromLine = x.FromLine,
                                QA_Problem_DocLine_NgFines = x.QA_Problem_DocLine_NgFines.ToList(),
                                QA_Problem_DocLine_NgLines = x.QA_Problem_DocLine_NgLines.ToList(),
                                QA_Problem_DocLine_NgTasks = x.QA_Problem_DocLine_NgTasks.ToList()
                            
                            }).FirstOrDefault();


                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("GetQA_Problem_Loss/{ngId}")]
        public IActionResult GetQA_Problem_Loss(Int64 ngId)
        {
            try
            {
                var hId = db.QA_Problem_DocLine_Ngs.Where(x => x.Id == ngId).Select(x => x.QA_Problem_HeaderId).FirstOrDefault();
          
                var q = db.QA_Problem_DocLine_LossMatPickingLines
                        .Where(x => x.QA_Problem_DocLine_LossMatPicking.QA_Problem_HeaderId == hId && x.Qty > 0)
                        .GroupBy(x => new { x.MatId,x.MatName,x.EditPrice,x.Remark})
                        .Select(g => new {
                            MatId = g.Key.MatId,
                            MatName = g.Key.MatName,
                            EditPrice = g.Key.EditPrice,
                            Qty = g.Sum(x => x.Qty),
                            TotalPrice = g.Sum(x => x.TotalPrice),
                            Remark = g.Key.Remark
                        });

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut("UpdateQA_Problem_Ng")]
        public IActionResult UpdateQA_Problem_Ng(QA_Problem_DocLine_Ng problemNg)
        {
            try
            {
                var find = db.QA_Problem_DocLine_Ngs.Where(x => x.Id == problemNg.Id).Select(x => new { DocId = x.QA_Problem_Header.DocId, Pass = x.QA_Problem_Header.Pass, CountNg = x.QA_Problem_Header.QA_Problem_DocLine_Ngs.Count() }).FirstOrDefault();
               // var find = db.QA_Problem_Headers.Where(x => x.Id == problemNg.QA_Problem_HeaderId).Select(x => new { DocId = x.DocId, Pass = x.Pass, CountNg = x.QA_Problem_DocLine_Ngs.Count() }).FirstOrDefault();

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

                db.Update(problemNg);
                db.SaveChanges();

                CalTotal(problemNg.Id);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        //[HttpPut("CalQA_Problem_Ng/{ngId}")]
        //public IActionResult CalQA_Problem_Ng(Int64 ngId)
        //{
        //    try
        //    {
        //        var q = (from x in db.QA_Problem_DocLine_Ngs
        //                 where x.Id == ngId
        //                 select new 
        //                 {                       
        //                     PriceOfOverHead_Hours = x.PriceOfOverHead_Hours,
        //                     PriceOfStartCost_Fix = x.PriceOfStartCost_Fix,
        //                     QA_Problem_DocLine_LossMatPickingLines = db.QA_Problem_DocLine_LossMatPickingLines.Where(y => y.QA_Problem_DocLine_LossMatPicking.QA_Problem_HeaderId == x.QA_Problem_HeaderId).ToList(),
        //                     QA_Problem_DocLine_NgFines = x.QA_Problem_DocLine_NgFines.ToList(),
        //                     QA_Problem_DocLine_NgTasks = x.QA_Problem_DocLine_NgTasks.ToList()
        //                 }).FirstOrDefault();

        //        decimal TotalServicelCost = q.PriceOfOverHead_Hours * (q.QA_Problem_DocLine_NgTasks.Sum(x => x.TotalTime) / 60 );
        //        decimal TotalMaterialCost = q.QA_Problem_DocLine_LossMatPickingLines.Sum(x => x.TotalPrice);
        //        decimal TotalfineCost = q.QA_Problem_DocLine_NgFines.Sum(x => x.Total);
        //        decimal TotalSummarize = q.PriceOfStartCost_Fix + TotalServicelCost + TotalMaterialCost + TotalfineCost;

        //        var update = db.QA_Problem_DocLine_Ngs.Where(x => x.Id == ngId).FirstOrDefault();

        //        update.TotalServicelCost = TotalServicelCost;
        //        update.TotalMaterialCost = TotalMaterialCost;
        //        update.TotalfineCost = TotalfineCost;
        //        update.TotalSummarize = TotalSummarize;

        //        db.Update(update);
        //        db.SaveChanges();



        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult("Success");
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex.Message);
        //    }
        //}

        [HttpDelete("DeleteQA_Problem_Ng_Fine/{Id}")]
        public ActionResult DeleteQA_Problem_Ng_Fine(Int64 Id)
        {
            try
            {
                var find = db.QA_Problem_DocLine_NgFines.Where(x => x.Id == Id).Select(x => new { QA_Problem_DocLine_NgId = x.QA_Problem_DocLine_NgId, Pass = x.QA_Problem_DocLine_Ng.QA_Problem_Header.Pass}).FirstOrDefault();

                if (find.Pass == true)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("รายการนี้จบการทำงานไม่อนุญาติให้ เพิ่ม หรือ แก้ไข !!!");
                }

                //var Pass = db.QA_Problem_DocLine_NgFines.Where(x => x.Id == Id).Select(x => new { x.QA_Problem_DocLine_NgId, x.QA_Problem_DocLine_Ng.Pass }).FirstOrDefault();
                //if (Pass.Pass == true)
                //{
                //    Response.StatusCode = StatusCodes.Status400BadRequest;
                //    return new JsonResult("รายการนี้ไม่สามารถ Update ได้ !!!");
                //}

                var item = new QA_Problem_DocLine_NgFine { Id = Id };

                db.Remove(item);
                db.SaveChanges();

                CalTotal(find.QA_Problem_DocLine_NgId);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Delete");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpDelete("DeleteQA_Problem_Ng_NgLine/{Id}")]
        public ActionResult DeleteQA_Problem_Ng_NgLine(Int64 Id)
        {
            try
            {
                var find = db.QA_Problem_DocLine_NgLines.Where(x => x.Id == Id).Select(x => new { QA_Problem_DocLine_NgId = x.QA_Problem_DocLine_NgId, Pass = x.QA_Problem_DocLine_Ng.QA_Problem_Header.Pass }).FirstOrDefault();

                if (find.Pass == true)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("รายการนี้จบการทำงานไม่อนุญาติให้ เพิ่ม หรือ แก้ไข !!!");
                }

                //var Pass = db.QA_Problem_DocLine_NgLines.Where(x => x.Id == Id).Select(x => new { x.QA_Problem_DocLine_NgId, x.QA_Problem_DocLine_Ng.Pass }).FirstOrDefault();
                //if (Pass.Pass == true)
                //{
                //    Response.StatusCode = StatusCodes.Status400BadRequest;
                //    return new JsonResult("รายการนี้ไม่สามารถ Update ได้ !!!");
                //}

                var item = new QA_Problem_DocLine_NgLine { Id = Id };

                db.Remove(item);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Delete");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpDelete("DeleteQA_Problem_Ng_NgTask/{Id}")]
        public ActionResult DeleteQA_Problem_Ng_NgTask(Int64 Id)
        {
            try
            {               
                var find = db.QA_Problem_DocLine_NgTasks.Where(x => x.Id == Id).Select(x => new { QA_Problem_DocLine_NgId = x.QA_Problem_DocLine_NgId, Pass = x.QA_Problem_DocLine_Ng.QA_Problem_Header.Pass }).FirstOrDefault();

                if (find.Pass == true)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("รายการนี้จบการทำงานไม่อนุญาติให้ เพิ่ม หรือ แก้ไข !!!");
                }

                //var Pass = db.QA_Problem_DocLine_NgTasks.Where(x => x.Id == Id).Select(x => new {x.QA_Problem_DocLine_NgId, x.QA_Problem_DocLine_Ng.Pass} ).FirstOrDefault();
                //if (Pass.Pass == true)
                //{
                //    Response.StatusCode = StatusCodes.Status400BadRequest;
                //    return new JsonResult("รายการนี้ไม่สามารถ Update ได้ !!!");
                //}

                var item = new QA_Problem_DocLine_NgTask { Id = Id };

                db.Remove(item);
                db.SaveChanges();

                CalTotal(find.QA_Problem_DocLine_NgId);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Delete");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        /*--------------------------------------------------------------------------------------------------------------------------------------------------*/

        [HttpGet("GetQA_Problem_NgTask/{user}")]
        public IActionResult GetQA_Problem_NgTask(string user)
        {
            try
            {
                var emp = db.Get_Employee.FromSqlRaw("EXEC Get_Biosoft_Employee").ToList();

                if (emp.Where(x => x.Code == user).FirstOrDefault() == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Not Found User !!");
                }

                //var emp = db.Get_Employee.FromSqlRaw("EXEC Get_Biosoft_Employee_Name").FirstOrDefault();

                //if (emp == null)
                //{
                //    Response.StatusCode = StatusCodes.Status400BadRequest;
                //    return new JsonResult("Not Found User !!");
                //}

                var ng = (from x in db.QA_Problem_DocLine_NgTasks
                          join y in db.OS_Recieve_DocLines on x.QA_Problem_DocLine_Ng.QA_Problem_Header.Reff_OS_Recieve_DocLine_DocId equals y.DocId into yy
                          from z in yy.DefaultIfEmpty()
                          where x.TaskBy == user && (x.StartTime != null && x.EndTime == null)
                          select new
                          {
                              NgDocId = x.QA_Problem_DocLine_Ng.DocId,
                              ReffProcessId = x.QA_Problem_DocLine_Ng.QA_Problem_Header.Reff_OS_Recieve_ProcessControl_Header_DocId,
                              ReffRecieveDocId = x.QA_Problem_DocLine_Ng.QA_Problem_Header.Reff_OS_Recieve_DocLine_DocId,
                              ShotName = (z != null ? z.OS_Recieve_DocHeader.ShortName : ""),
                              ProductionOrder = (z != null ? z.Ext_ProductionOrder : ""),
                              Po = (z != null ? z.PurchaseOrderId : ""),
                              ItemId = (z != null ? z.ItemId : ""),
                              ItemName = (z != null ? z.ItemDescription : ""),
                              Cust = (z != null ? z.ItemForCustomer : ""),
                              NgQty = x.QA_Problem_DocLine_Ng.NgQty,
                              NgTask = new QA_Problem_DocLine_NgTask 
                                       {
                                            Id = x.Id,
                                            QA_Problem_DocLine_NgId = x.QA_Problem_DocLine_NgId,
                                            StartTime = x.StartTime,
                                            EndTime = null,
                                            CalTime = null,
                                            TotalTime = 0,
                                            TaskQty = 0,
                                            TaskBy = x.TaskBy
                                       }

                          }).FirstOrDefault();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(ng);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut("UpdateQA_Problem_NgTask")]
        public IActionResult UpdateQA_Problem_NgTask(QA_Problem_DocLine_NgTask ngTask)
        {
            try
            {
                var find = db.QA_Problem_DocLine_Ngs.Where(x => x.Id == ngTask.QA_Problem_DocLine_NgId).Select(x => new { QA_Problem_DocLine_NgId = x.Id, Pass = x.QA_Problem_Header.Pass }).FirstOrDefault();
              
                if (find.Pass == true)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("รายการนี้จบการทำงานไม่อนุญาติให้ เพิ่ม หรือ แก้ไข !!!");
                }

                //var Pass = db.QA_Problem_DocLine_Ngs.Where(x => x.Id == ngTask.QA_Problem_DocLine_NgId).Select(x => x.Pass).FirstOrDefault();
                //if (Pass == true)
                //{
                //    Response.StatusCode = StatusCodes.Status400BadRequest;
                //    return new JsonResult("รายการนี้ไม่สามารถ Update ได้ !!!");
                //}

                DateTime now = DateTime.Now;
                ngTask.EndTime = now;

                DateTime date1 = (DateTime)(ngTask.StartTime == null ? now : ngTask.StartTime);
                DateTime date2 = (DateTime)(ngTask.EndTime == null ? now : ngTask.EndTime); ;

                TimeSpan ts = (date2 - date1);
                ngTask.CalTime = ((int)ts.TotalSeconds);
                ngTask.TotalTime = ((int)ts.TotalMinutes);

                db.Update(ngTask);
                db.SaveChanges();

                CalTotal(ngTask.QA_Problem_DocLine_NgId);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("GetQA_Problem_NgTask/{user}/{ngDocId}")]
        public IActionResult GetQA_Problem_NgTask(string user,string ngDocId)
        {
            try
            {


                var ng = (from x in db.QA_Problem_DocLine_Ngs
                          join y in db.OS_Recieve_DocLines on x.QA_Problem_Header.Reff_OS_Recieve_DocLine_DocId equals y.DocId into yy
                          from z in yy.DefaultIfEmpty()
                          where x.DocId == ngDocId
                          select new
                          {
                              NgDocId = x.DocId,
                              ReffProcessId = x.QA_Problem_Header.Reff_OS_Recieve_ProcessControl_Header_DocId,
                              ReffRecieveDocId = x.QA_Problem_Header.Reff_OS_Recieve_DocLine_DocId,
                              ShotName = (z != null ? z.OS_Recieve_DocHeader.ShortName : ""),
                              ProductionOrder = (z != null ? z.Ext_ProductionOrder : ""),
                              Po = (z != null ? z.PurchaseOrderId : ""),
                              ItemId = (z != null ? z.ItemId : ""),
                              ItemName = (z != null ? z.ItemDescription : ""),
                              Cust = (z != null ? z.ItemForCustomer : ""),
                              NgQty = x.NgQty,
                              NgTask = new QA_Problem_DocLine_NgTask
                              {
                                  QA_Problem_DocLine_NgId = x.Id,
                                  StartTime = null,
                                  EndTime = null,
                                  CalTime = null,
                                  TotalTime = 0,
                                  TaskQty = 0,
                                  TaskBy = user
                              }
                         }).FirstOrDefault();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(ng);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("CreateQA_Problem_NgTask")]
        public IActionResult CreateQA_Problem_NgTask(QA_Problem_DocLine_NgTask ngTask)
        {
            try
            {
                var find = db.QA_Problem_DocLine_Ngs.Where(x => x.Id == ngTask.QA_Problem_DocLine_NgId).Select(x => new { Pass = x.QA_Problem_Header.Pass }).FirstOrDefault();

                if (find.Pass == true)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("รายการนี้จบการทำงานไม่อนุญาติให้ เพิ่ม หรือ แก้ไข !!!");
                }

                ngTask.StartTime = DateTime.Now;               

                db.QA_Problem_DocLine_NgTasks.Add(ngTask);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(ngTask);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        /*--------------------------------------------------------------------------------------------------------------------------------------------------*/

        //[HttpPut("PassQA_Problem_Ng/{Id}/{user}")]
        //public IActionResult PassQA_Problem_Ng(Int64 Id,string user)
        //{
        //    try
        //    {
        //        var find = db.QA_Problem_DocLine_Ngs.Where(x => x.Id == Id && x.Pass == false).Select(x => new { DocId = x.DocId, TaskNotEnd = x.QA_Problem_DocLine_NgTasks.Where(y => y.EndTime == null).Count() }).FirstOrDefault();

        //        if (find == null)
        //        {
        //            Response.StatusCode = StatusCodes.Status400BadRequest;
        //            return new JsonResult("ไม่พบรายการ หรือ รายการนี้ผ่านไปแล้ว !!!");
        //        }
        //        if (find.TaskNotEnd > 0)
        //        {
        //            Response.StatusCode = StatusCodes.Status400BadRequest;
        //            return new JsonResult("ยังมี Task ที่ยังไม่จบกระบวณการ !!!");
        //        }

        //        var pass = db.QA_Problem_DocLine_Ngs.Where(x => x.Id == Id && x.Pass == false).FirstOrDefault();

        //        pass.Pass = true;
        //        pass.PassBy = user;
        //        pass.PassDate = DateTime.Now;

        //        db.Update(pass);
        //        db.SaveChanges();

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult("Success");
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex.Message);
        //    }
        //}

        private void CalTotal(Int64 problemNgId)
        {
            var q = (from x in db.QA_Problem_DocLine_Ngs
                     where x.Id == problemNgId
                     select new
                     {
                         PriceOfOverHead_Hours = x.PriceOfOverHead_Hours,
                         PriceOfStartCost_Fix = x.PriceOfStartCost_Fix,
                         QA_Problem_DocLine_LossMatPickingLines = db.QA_Problem_DocLine_LossMatPickingLines.Where(y => y.QA_Problem_DocLine_LossMatPicking.QA_Problem_HeaderId == x.QA_Problem_HeaderId).ToList(),
                         QA_Problem_DocLine_NgFines = x.QA_Problem_DocLine_NgFines.ToList(),
                         QA_Problem_DocLine_NgTasks = x.QA_Problem_DocLine_NgTasks.ToList()
                     }).FirstOrDefault();

            if (q != null)
            {
                decimal TotalServicelCost = (q.QA_Problem_DocLine_NgTasks.Sum(x => x.TotalTime) > 30 /*  ถ้าการทำงานมากกว่า 30 นาที  */
                                           ? q.PriceOfOverHead_Hours * (q.QA_Problem_DocLine_NgTasks.Sum(x => x.TotalTime) / 60) /* คิดค่าแรงการทำงานจริง */
                                           : q.PriceOfStartCost_Fix); /* Fix */
                decimal TotalMaterialCost = q.QA_Problem_DocLine_LossMatPickingLines.Sum(x => x.TotalPrice);
                decimal TotalfineCost = q.QA_Problem_DocLine_NgFines.Sum(x => x.Total);
                decimal TotalSummarize = TotalServicelCost + TotalMaterialCost + TotalfineCost;

                var update = db.QA_Problem_DocLine_Ngs.Where(x => x.Id == problemNgId).FirstOrDefault();

                update.TotalServicelCost = TotalServicelCost;
                update.TotalMaterialCost = TotalMaterialCost;
                update.TotalfineCost = TotalfineCost;
                update.TotalSummarize = TotalSummarize;

                db.Update(update);
                db.SaveChanges();
            }
        }

        private void UpdateStatus(Int64 problemId, int status)
        {
            var problem = new QA_Problem_Header { Id = problemId };

            problem.DocStatus = status;
            db.QA_Problem_Headers.Attach(problem);
            db.Entry(problem).Property(x => x.DocStatus).IsModified = true;
            db.SaveChanges();
        }
    }
}
