using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsBioSoftModels;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.Problem
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class ProblemLoss : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        private readonly TLP.API.DataCenter.fnDataBiosoft fnDataBiosoft;
        public ProblemLoss(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
            this.fnDataBiosoft = new fnDataBiosoft(db);
        }

        [HttpGet("SyncQA_Problem_Loss/{problemId}")]
        public IActionResult SyncQA_Problem_Loss(Int64 problemId)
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

                List<clsBomByItemWithPrice> bom = fnDataSap.Get_BomByItem("Prod", recieveDocLine.ProductId).Where(x => x.ProductId.StartsWith("01-")).ToList();

                string strFilter = "";
                foreach (var item in bom.Where(x => x.ProductId.StartsWith("01-")))
                {
                    //strFilter = strFilter + (strFilter.Length > 0 ? " or ":"") + "CPRD_UUID eq '" + item.ProductId + "'";

                    strFilter = strFilter + (strFilter.Length > 0 ? " or " : "") + "CMATERIAL eq '" + item.ProductId + "'";
                }

                List<clsBomByItemWithPrice> avgprice = fnDataSap.Get_MaterialPrice_OS("Prod", strFilter);

                var bomByItemWithPrice = (from x in bom
                         join y in avgprice on x.ProductId equals y.ProductId into y2
                         from z in y2.DefaultIfEmpty()
                         select new clsBomByItemWithPrice
                         {
                             ProductId = x.ProductId,
                             ProductName = x.ProductName,
                             Unit = x.Unit,
                             Price = (z == null ? 0 : Convert.ToDecimal(z.Price) * (x.Unit == "Meter" ? Convert.ToDecimal(x.Qty.Replace(" Meter","")) : 1)),
                             Currency = (z == null ? "-" : z.Currency)
                         }).ToList();

                var lossMatPicking = (from x in db.QA_Problem_Headers
                         where x.Id == problemId
                         select new QA_Problem_DocLine_LossMatPicking
                         {
                             QA_Problem_HeaderId = problemId,                         
                             Pass = false
                         }).ToList();

               
                foreach (var picking in lossMatPicking)
                {
                    int i = 1;
                    foreach (var item in bomByItemWithPrice)
                    {
                        QA_Problem_DocLine_LossMatPickingLine pick = new QA_Problem_DocLine_LossMatPickingLine();
                        pick.LineNum = i;
                        pick.MatId = item.ProductId;
                        pick.MatName = item.ProductName;
                        pick.OriginPrice = Math.Round(item.Price,4);

                        picking.QA_Problem_DocLine_LossMatPickingLines.Add(pick);

                         i = i+1;
                    }
                }
                          
                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(lossMatPicking);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("CreateQA_Problem_Loss")]
        public IActionResult CreateQA_Problem_Loss(QA_Problem_DocLine_LossMatPicking problemLoss)
        {
            try
            {
                var find = db.QA_Problem_Headers.Where(x => x.Id == problemLoss.QA_Problem_HeaderId).Select(x => new { DocId = x.DocId, Pass = x.Pass, CountLoss = x.QA_Problem_DocLine_LossMatPickings.Count() }).FirstOrDefault();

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
             
                problemLoss.DocId = find.DocId + "-LOSS-" + (find == null ? 0 : find.CountLoss + 1);
                problemLoss.CreateBy = "3605";
                problemLoss.CreateDate = DateTime.Now;

                foreach (var item in problemLoss.QA_Problem_DocLine_LossMatPickingLines)
                {
                    item.TotalPrice = (decimal)(item.EditPrice == null ? (item.OriginPrice * item.Qty) : (item.EditPrice * item.Qty));
                }

                db.QA_Problem_DocLine_LossMatPickings.Add(problemLoss);
                db.SaveChanges();


                var problemNgId = db.QA_Problem_DocLine_Ngs.Where(x => x.QA_Problem_HeaderId == problemLoss.QA_Problem_HeaderId).Select(x => x.Id).FirstOrDefault();
                CalTotal(problemNgId);

                UpdateStatus(problemLoss.QA_Problem_HeaderId, 2);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("GetQA_Problem_Loss/{LossId}")]
        public IActionResult GetQA_Problem_Loss(Int64 LossId)
        {
            try
            {
                //var q = db.QA_Problem_DocLine_LossMatPickings.Where(x => x.Id == LossId).Select(x => x).FirstOrDefault();

                var q = (from x in db.QA_Problem_DocLine_LossMatPickings
                         where x.Id == LossId
                         select new QA_Problem_DocLine_LossMatPicking
                         {
                             Id = x.Id,
                             DocId = x.DocId,
                             QA_Problem_HeaderId = x.QA_Problem_HeaderId,
                             Department = x.Department,
                             Cause = x.Cause,
                             Remark = x.Remark,
                             LossBy = x.LossBy,
                             CreateBy = x.CreateBy,
                             CreateDate = x.CreateDate,
                             Pass = x.Pass,
                             QA_Problem_DocLine_LossMatPickingLines = x.QA_Problem_DocLine_LossMatPickingLines
                         }).FirstOrDefault();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut("UpdateQA_Problem_Loss")]
        public IActionResult UpdateQA_Problem_Loss(QA_Problem_DocLine_LossMatPicking problemLoss)
        {
            try
            {
                var find = db.QA_Problem_Headers.Where(x => x.Id == problemLoss.QA_Problem_HeaderId).Select(x => new { DocId = x.DocId, Pass = x.Pass, CountLoss = x.QA_Problem_DocLine_LossMatPickings.Count() }).FirstOrDefault();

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

                foreach (var item in problemLoss.QA_Problem_DocLine_LossMatPickingLines)
                {
                    item.TotalPrice = (decimal)(item.EditPrice == null ? (item.OriginPrice * item.Qty) : (item.EditPrice * item.Qty));
                }

                db.Update(problemLoss);
                db.SaveChanges();

                var problemNgId = db.QA_Problem_DocLine_Ngs.Where(x => x.QA_Problem_HeaderId == problemLoss.QA_Problem_HeaderId).Select(x => x.Id).FirstOrDefault();
                CalTotal(problemNgId);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("GetQA_Problem_Loss_Report/{LossId}")]
        public IActionResult GetQA_Problem_Loss_Report(Int64 LossId)
        {
            try
            {
                //List<biosoftEmployee> emp = new List<biosoftEmployee>();
                //emp.Add(new biosoftEmployee { Code = "A2001", Name = "คุณ วรัส ใจดีเฉย" });
                //emp.Add(new biosoftEmployee { Code = "A3001", Name = "คุณ ทองใบ (บจก.เอส.เอส)" });
                //emp.Add(new biosoftEmployee { Code = "A5001", Name = "คุณ ดุษฎี จุติ" });
                //emp.Add(new biosoftEmployee { Code = "A6001", Name = "คุณ ทัศน์พล บริบูรณ์อังกูร" });
                //emp.Add(new biosoftEmployee { Code = "C0001", Name = "คุณ สุนทร ชำนาญไพร" });
                //emp.Add(new biosoftEmployee { Code = "L0001", Name = "คุณ ทิพยจุฑา นาคจู" });
                //emp.Add(new biosoftEmployee { Code = "O0001", Name = "คุณ ศุชนะพัณณ์ พ้นภัย" });
                //emp.Add(new biosoftEmployee { Code = "Q0001", Name = "คุณ วรรณา โอฬารวงศาการณ์" });

                //var y = db.Get_Employee.FromSqlRaw("EXEC Get_Biosoft_Employee").ToList();
                //foreach (var item in y)
                //{
                //    biosoftEmployee _emp = new biosoftEmployee();

                //    _emp.Code = item.Code;
                //    _emp.Name = item.Name;
                //    emp.Add(_emp);
                //}


                List<biosoftEmployee> emp = fnDataBiosoft.GetEmployeeCombineOS();

                var loss = db.QA_Problem_DocLine_LossMatPickings.Where(x => x.Id == LossId).ToList();

                var q = (from x in loss
                         select new QA_Problem_DocLine_LossMatPicking
                         {
                             Id = x.Id,
                             DocId = x.DocId,
                             QA_Problem_HeaderId = x.QA_Problem_HeaderId,
                             Department = x.Department,
                             Cause = x.Cause,
                             Remark = x.Remark,
                             LossBy = x.LossBy == null ? null : emp.Where(y => y.Code == x.LossBy).Select(y => y.Name).FirstOrDefault(),
                             CreateBy = x.CreateBy == null ? null : emp.Where(y => y.Code == x.CreateBy).Select(y => y.Name).FirstOrDefault(),
                             CreateDate = x.CreateDate,
                             Pass = x.Pass,
                             QA_Problem_DocLine_LossMatPickingLines = (from y in db.QA_Problem_DocLine_LossMatPickingLines
                                                                       where y.QA_Problem_DocLine_LossMatPickingId == x.Id && y.Qty > 0
                                                                       select new QA_Problem_DocLine_LossMatPickingLine
                                                                       { 
                                                                            Id = y.Id,
                                                                            QA_Problem_DocLine_LossMatPickingId = y.QA_Problem_DocLine_LossMatPickingId,
                                                                            LineNum = y.LineNum,
                                                                            MatType = y.MatType,
                                                                            MatId = y.MatId,
                                                                            MatName = y.MatName,
                                                                            OriginPrice = y.OriginPrice,
                                                                            EditPrice = y.EditPrice,
                                                                            Qty = y.Qty,
                                                                            TotalPrice = y.TotalPrice,
                                                                            Remark = y.Remark
                                                                       }).ToList()
                         }).ToList();

                var docId = db.QA_Problem_Headers.Where(x => x.Id == q.FirstOrDefault().QA_Problem_HeaderId).Select(x => x.Reff_OS_Recieve_DocLine_DocId).FirstOrDefault();
                var doc = db.OS_Recieve_DocLines.Where(x => x.DocId == docId).Select(d => new { d,d.OS_Recieve_DocHeader.ShortName}).FirstOrDefault();

                var data = (from x in q
                            select new
                            {
                                Id = x.Id,
                                DocId = x.DocId,
                                GroupId = doc.ShortName,
                                Po = doc.d.PurchaseOrderId,
                                ProductionOrder = doc.d.Ext_ProductionOrder,
                                ItemId = doc.d.ItemId,
                                ItemName = doc.d.ItemDescription,
                                Department = x.Department,
                                Cause = x.Cause,
                                Remark = x.Remark,
                                LossBy = x.LossBy,
                                CreateBy = x.CreateBy,
                                CreateDate = x.CreateDate,
                                Pass = x.Pass,
                                QA_Problem_DocLine_LossMatPickingLines = x.QA_Problem_DocLine_LossMatPickingLines.ToList()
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

        //[HttpPut("PassQA_Problem_Report/{Id}/{user}")]
        //public IActionResult PassQA_Problem_Loss_Report(Int64 Id, string user)
        //{
        //    try
        //    {
        //        var pass = db.QA_Problem_DocLine_Ngs.Where(x => x.Id == Id && x.Pass == false).FirstOrDefault();

        //        if (pass == null)
        //        {
        //            Response.StatusCode = StatusCodes.Status400BadRequest;
        //            return new JsonResult("ไม่พบรายการ หรือ รายการนี้ผ่านไปแล้ว !!!");
        //        }             
               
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

            problem.DocStatus = status;
            db.QA_Problem_Headers.Attach(problem);
            db.Entry(problem).Property(x => x.DocStatus).IsModified = true;
            db.SaveChanges();

        }
    }
}
