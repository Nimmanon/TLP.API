using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsSapModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.OutSource
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class OS_Tacking : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public OS_Tacking(dbDataCenter_Context db)
        {
            this.db = db;
        }

        // แสดงหน้า Overview ของ Recieve Tacking
        [HttpGet("GetOs_RecieveTacking")]
        public IEnumerable<OS_Recieve_DocLine> GetOs_Recieve()
        {
            var q = (from x in db.OS_Recieve_DocLines
                     where x.DocLineStatus != 0 && x.DocLineStatus != 3

                     select new OS_Recieve_DocLine
                     {
                         Id = x.Id,
                         DocId = x.DocId,
                         OS_Recieve_DocHeaderId = x.OS_Recieve_DocHeaderId,
                         PurchaseOrderId = x.PurchaseOrderId,
                         PurchaseOrderLine = x.PurchaseOrderLine,
                         Ext_ProductionOrder = x.Ext_ProductionOrder,
                         ItemId = x.ItemId,
                         ItemDescription = x.ItemDescription,
                         ItemForCustomer = x.ItemForCustomer,
                         DeliveredQty = x.DeliveredQty,
                         WeighedQty = x.WeighedQty,
                         ConfirmQty = x.ConfirmQty,
                         SendToLine = x.SendToLine,
                         DocLineType = x.DocLineType,
                         DocLineStatus = x.DocLineStatus,
                         AccountId = x.AccountId,
                         OS_Recieve_DocHeader = x.OS_Recieve_DocHeader,
                         OS_Recieve_DocLineWeighs = x.OS_Recieve_DocLineWeighs.ToList(),
                         OS_Recieve_DocLineWeigh_GroupPrints = x.OS_Recieve_DocLineWeigh_GroupPrints.ToList(),
                         OS_Recieve_DocLine_DocStatusChanges = x.OS_Recieve_DocLine_DocStatusChanges.ToList()
                     }).ToList();
            return q;
        }

        // แสดงหน้า Overview ของ Recieve Tacking แบบเลือก กลุ่ม
        [HttpGet("GetOs_RecieveTackingByGroup/{GroupId}")]
        public IEnumerable<OS_Recieve_DocLine> GetOs_RecieveTackingByGroup(string GroupId)
        {
            var q = (from x in db.OS_Recieve_DocLines
                     where x.DocLineStatus != 0 && x.DocLineStatus != 3 && x.OS_Recieve_DocHeader.ShortName == GroupId

                     select new OS_Recieve_DocLine
                     {
                         Id = x.Id,
                         DocId = x.DocId,
                         OS_Recieve_DocHeaderId = x.OS_Recieve_DocHeaderId,
                         PurchaseOrderId = x.PurchaseOrderId,
                         PurchaseOrderLine = x.PurchaseOrderLine,
                         Ext_ProductionOrder = x.Ext_ProductionOrder,
                         ItemId = x.ItemId,
                         ItemDescription = x.ItemDescription,
                         ItemForCustomer = x.ItemForCustomer,
                         DeliveredQty = x.DeliveredQty,
                         WeighedQty = x.WeighedQty,
                         ConfirmQty = x.ConfirmQty,
                         SendToLine = x.SendToLine,
                         DocLineType = x.DocLineType,
                         DocLineStatus = x.DocLineStatus,
                         AccountId = x.AccountId,
                         OS_Recieve_DocHeader = x.OS_Recieve_DocHeader,
                         OS_Recieve_DocLineWeighs = x.OS_Recieve_DocLineWeighs.ToList(),
                         OS_Recieve_DocLineWeigh_GroupPrints = x.OS_Recieve_DocLineWeigh_GroupPrints.ToList(),
                         OS_Recieve_DocLine_DocStatusChanges = x.OS_Recieve_DocLine_DocStatusChanges.ToList()
                     }).ToList();
            return q;
        }

        // สร้างเอกสารปรับยอด
        [HttpPost("CreateOs_ProcessControl_Step1")]
        public IActionResult CreateOs_ProcessControl_Step1(List<Int64> item) //รวมรายการตามกลุ่มงาน
        {
            try
            {
                DateTime now = DateTime.Now;
                Int32 yyyy = now.Year;
                Int32 mm = now.Month;

                string CreateBy = "3605";

                var preData = db.OS_Recieve_DocLines.Where(x => item.Contains(x.Id) && (x.DocLineType == 0 || x.DocLineType == 4) && x.DocLineStatus == 1).Select(x => new { Id = x.Id, g1 = x.OS_Recieve_DocHeader.ShortName, g2 = x.AccountId }).ToList();

                var preGroup = preData.GroupBy(x => new { x.g1, x.g2 })
                .Select(y => y.Key)
                .ToList();

                if (preGroup.Count > 0)
                {
                    foreach (var g in preGroup)
                    {
                        List<string> RunningText = DocIdOutSourceRecieveRunning(yyyy, mm, g.g1);

                        OS_Recieve_ProcessControl_Header process = new OS_Recieve_ProcessControl_Header();

                        process.ShortName = g.g1;
                        process.AccountId = g.g2;
                        process.DocId = RunningText[1].ToString();
                        process.DocType = 2; //2 = ปรับยอด Open PO
                        process.DocStatus = 5; //5 = เตรียมส่งข้อมูลปรับให้ PC : รอส่ง 
                        process.CreateBy = CreateBy;
                        process.CreateDate = now;

                        OS_Recieve_ProcessControl_Header_DocStatusChange processLog = new OS_Recieve_ProcessControl_Header_DocStatusChange();
                        processLog.DocStatus = 5; //5 = เตรียมส่งข้อมูลปรับให้ PC : รอส่ง 
                        processLog.ProcessBy = CreateBy;
                        processLog.ProcessDate = now;
                        process.OS_Recieve_ProcessControl_Header_DocStatusChanges.Add(processLog);

                        foreach (var p in preData.Where(x => x.g1 == g.g1 && x.g2 == g.g2))
                        {
                            OS_Recieve_ProcessControl_Line processLine = new OS_Recieve_ProcessControl_Line();
                            processLine.OS_Recieve_DocLineId = p.Id;
                            process.OS_Recieve_ProcessControl_Lines.Add(processLine);

                            var update = db.OS_Recieve_DocLines.First(x => x.Id == p.Id);

                            update.DocLineStatus = 3; //ปรับเอกสารต้นทางเป็น Finish

                            OS_Recieve_DocLine_DocStatusChange log = new OS_Recieve_DocLine_DocStatusChange();
                            log.OS_Recieve_DocLineId = update.Id;
                            log.DocStatus = 3;//ปรับ Log เอกสารต้นทางเป็น Finish
                            log.ChangeBy = CreateBy;
                            log.ChangeDate = now;

                            update.OS_Recieve_DocLine_DocStatusChanges.Add(log);
                        }

                        db.OS_Recieve_ProcessControl_Header.Add(process);
                    }

                    db.SaveChanges();

                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult("Success");
                }
                else
                {
                    Response.StatusCode = StatusCodes.Status204NoContent;
                    return new JsonResult("ไม่พอรายการปรับยอด");
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex);
            }
        }

        //[HttpPost("CreateOs_ProcessControl_Step1")]
        //public IActionResult CreateOs_ProcessControl_Step1(List<Int64> item) //แยกรายการเอกสาร 1 : 1
        //{
        //    try
        //    {
        //        DateTime now = DateTime.Now;
        //        Int32 yyyy = now.Year;
        //        Int32 mm = now.Month;

        //        string CreateBy = "3605";

        //        var preData = db.OS_Recieve_DocLines.Where(x => item.Contains(x.Id) && (x.DocLineType == 0 || x.DocLineType == 4) && x.DocLineStatus == 1).Select(x => new { Id = x.Id, g1 = x.OS_Recieve_DocHeader.ShortName, g2 = x.AccountId }).ToList();

        //        var preGroup = preData.GroupBy(x => new { x.g1, x.g2 })
        //        .Select(y => y.Key)
        //        .ToList();

        //        if (preGroup.Count > 0)
        //        {
        //            foreach (var g in preGroup)
        //            {                      
        //                foreach (var p in preData.Where(x => x.g1 == g.g1 && x.g2 == g.g2))
        //                {
        //                    //สร้าง Notification ID
        //                    List<string> RunningText = DocIdOutSourceRecieveRunning(yyyy, mm, g.g1);

        //                    OS_Recieve_ProcessControl_Header process = new OS_Recieve_ProcessControl_Header();

        //                    process.ShortName = g.g1;
        //                    process.AccountId = g.g2;
        //                    process.DocId = RunningText[1].ToString();
        //                    process.DocType = 2; //2 = ปรับยอด Open PO
        //                    process.DocStatus = 5; //5 = เตรียมส่งข้อมูลปรับให้ PC : รอส่ง 
        //                    process.CreateBy = CreateBy;
        //                    process.CreateDate = now;

        //                    OS_Recieve_ProcessControl_Header_DocStatusChange processLog = new OS_Recieve_ProcessControl_Header_DocStatusChange();
        //                    processLog.DocStatus = 5; //5 = เตรียมส่งข้อมูลปรับให้ PC : รอส่ง 
        //                    processLog.ProcessBy = CreateBy;
        //                    processLog.ProcessDate = now;
        //                    process.OS_Recieve_ProcessControl_Header_DocStatusChanges.Add(processLog);

        //                    /*********************************************************************************************************************************/

        //                    OS_Recieve_ProcessControl_Line processLine = new OS_Recieve_ProcessControl_Line();
        //                    processLine.OS_Recieve_DocLineId = p.Id;
        //                    process.OS_Recieve_ProcessControl_Lines.Add(processLine);

        //                    var update = db.OS_Recieve_DocLines.First(x => x.Id == p.Id);

        //                    update.DocLineStatus = 3; //ปรับเอกสารต้นทางเป็น Finish

        //                    OS_Recieve_DocLine_DocStatusChange log = new OS_Recieve_DocLine_DocStatusChange();
        //                    log.OS_Recieve_DocLineId = update.Id;
        //                    log.DocStatus = 3;//ปรับ Log เอกสารต้นทางเป็น Finish
        //                    log.ChangeBy = CreateBy;
        //                    log.ChangeDate = now;

        //                    update.OS_Recieve_DocLine_DocStatusChanges.Add(log);

        //                    db.OS_Recieve_ProcessControl_Header.Add(process);
        //                }                
        //            }

        //            db.SaveChanges();

        //            Response.StatusCode = StatusCodes.Status200OK;
        //            return new JsonResult("Success");
        //        }
        //        else
        //        {
        //            Response.StatusCode = StatusCodes.Status204NoContent;
        //            return new JsonResult("ไม่พอรายการปรับยอด");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status400BadRequest;
        //        return new JsonResult(ex);
        //    }
        //}

        // สร้างเอกสารการรับของดี @RE
        [HttpPost("CreateOs_ProcessControl_Step2")]// สร้างเอกสารการรับของดี @RE
        public IActionResult CreateOs_ProcessControl_Step2(List<Int64> item)
        {
            try
            {
                DateTime now = DateTime.Now;
                Int32 yyyy = now.Year;
                Int32 mm = now.Month;

                string CreateBy = "3605";

                var chkRecieveTag = db.OS_Recieve_DocLineWeigh_GroupPrints.Where(x => item.Contains(x.OS_Recieve_DocLineId) && x.ReceiveDate == null).Count();
                if (chkRecieveTag > 0)
                {
                    Response.StatusCode = StatusCodes.Status204NoContent;
                    return new JsonResult("รายการยังรับเข้าไม่ครบ !!");
                }

                var preData = db.OS_Recieve_DocLines.Where(x => item.Contains(x.Id) && (x.DocLineType == 1 || x.DocLineType == 2/* || x.DocLineType == 3*/) && x.DocLineStatus == 2).Select(x => new { Id = x.Id, g1 = x.OS_Recieve_DocHeader.ShortName,g2 = x.AccountId }).ToList();

                var preGroup = preData.GroupBy(x => new { x.g1, x.g2 })
                .Select(y => y.Key)
                .ToList();

                if (preGroup.Count > 0)
                {
                    foreach (var g in preGroup)
                    {
                        //สร้าง Notification ID
                        List<string> RunningText = DocIdOutSourceRecieveRunning(yyyy, mm, g.g1);

                        OS_Recieve_ProcessControl_Header process = new OS_Recieve_ProcessControl_Header();

                        process.ShortName = g.g1;
                        process.AccountId = g.g2;
                        process.DocId = RunningText[1].ToString()+"@RE";
                        process.DocType = 1; //1 = ทำ Notifucation
                        process.DocStatus = 1; //1 = รอสร้าง Notification
                        process.CreateBy = CreateBy;
                        process.CreateDate = now;

                        OS_Recieve_ProcessControl_Header_DocStatusChange processLog = new OS_Recieve_ProcessControl_Header_DocStatusChange();
                        processLog.DocStatus = 1; //1 = รอสร้าง Notification
                        processLog.ProcessBy = CreateBy;
                        processLog.ProcessDate = now;
                        process.OS_Recieve_ProcessControl_Header_DocStatusChanges.Add(processLog);

                        foreach (var p in preData.Where(x => x.g1 == g.g1 && x.g2 == g.g2))
                        {
                            OS_Recieve_ProcessControl_Line processLine = new OS_Recieve_ProcessControl_Line();
                            processLine.OS_Recieve_DocLineId = p.Id;

                            process.OS_Recieve_ProcessControl_Lines.Add(processLine);

                            var update = db.OS_Recieve_DocLines.First(x => x.Id == p.Id);

                            update.DocLineStatus = 3; //ปรับเอกสารต้นทางเป็น Finish

                            OS_Recieve_DocLine_DocStatusChange log = new OS_Recieve_DocLine_DocStatusChange();
                            log.OS_Recieve_DocLineId = update.Id;
                            log.DocStatus = 3;//ปรับ Log เอกสารต้นทางเป็น Finish
                            log.ChangeBy = CreateBy;
                            log.ChangeDate = now;

                            update.OS_Recieve_DocLine_DocStatusChanges.Add(log);
                        }

                        db.OS_Recieve_ProcessControl_Header.Add(process);
                    }

                    db.SaveChanges();

                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult("Success");
                }
                else
                {
                    Response.StatusCode = StatusCodes.Status204NoContent;
                    return new JsonResult("ไม่พบรายการปรับยอด");
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        //[HttpPost("CreateOs_ProcessControl_Step3")]
        //public IActionResult CreateOs_ProcessControl_Step3(List<Int64> item)//รวมรายการตามกลุ่มงาน
        //{
        //    try
        //    {
        //        DateTime now = DateTime.Now;
        //        Int32 yyyy = now.Year;
        //        Int32 mm = now.Month;

        //        string CreateBy = "3605";

        //        var preData = db.OS_Recieve_DocLines.Where(x => item.Contains(x.Id) && (x.DocLineType == 3) && x.DocLineStatus == 2).Select(x => new { Id = x.Id, g1 = x.OS_Recieve_DocHeader.ShortName, g2 = x.AccountId }).ToList();

        //        var preGroup = preData.GroupBy(x => new { x.g1, x.g2 })
        //        .Select(y => y.Key)
        //        .ToList();

        //        if (preGroup.Count > 0)
        //        {
        //            foreach (var g in preGroup)
        //            {
        //                สร้าง Notification ID
        //                List<string> RunningText = DocIdOutSourceRecieveRunning(yyyy, mm, g.g1);

        //                OS_Recieve_ProcessControl_Header process = new OS_Recieve_ProcessControl_Header();

        //                process.ShortName = g.g1;
        //                process.AccountId = g.g2;
        //                process.DocId = RunningText[1].ToString() + "@NG";
        //                process.DocType = 3; //1 = ทำ Notifucation NG
        //                process.DocStatus = 1; //1 = รอสร้าง Notification
        //                process.CreateBy = CreateBy;
        //                process.CreateDate = now;

        //                OS_Recieve_ProcessControl_Header_DocStatusChange processLog = new OS_Recieve_ProcessControl_Header_DocStatusChange();
        //                processLog.DocStatus = 1; //1 = รอสร้าง Notification
        //                processLog.ProcessBy = CreateBy;
        //                processLog.ProcessDate = now;
        //                process.OS_Recieve_ProcessControl_Header_DocStatusChanges.Add(processLog);

        //                foreach (var p in preData.Where(x => x.g1 == g.g1 && x.g2 == g.g2))
        //                {
        //                    OS_Recieve_ProcessControl_Line processLine = new OS_Recieve_ProcessControl_Line();
        //                    processLine.OS_Recieve_DocLineId = p.Id;

        //                    process.OS_Recieve_ProcessControl_Lines.Add(processLine);

        //                    var update = db.OS_Recieve_DocLines.First(x => x.Id == p.Id);

        //                    update.DocLineStatus = 3; //ปรับเอกสารต้นทางเป็น Finish

        //                    OS_Recieve_DocLine_DocStatusChange log = new OS_Recieve_DocLine_DocStatusChange();
        //                    log.OS_Recieve_DocLineId = update.Id;
        //                    log.DocStatus = 3;//ปรับ Log เอกสารต้นทางเป็น Finish
        //                    log.ChangeBy = CreateBy;
        //                    log.ChangeDate = now;

        //                    update.OS_Recieve_DocLine_DocStatusChanges.Add(log);
        //                }

        //                db.OS_Recieve_ProcessControl_Header.Add(process);
        //            }

        //            db.SaveChanges();

        //            Response.StatusCode = StatusCodes.Status200OK;
        //            return new JsonResult("Success");
        //        }
        //        else
        //        {
        //            Response.StatusCode = StatusCodes.Status204NoContent;
        //            return new JsonResult("ไม่พบรายการปรับยอด");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status400BadRequest;
        //        return new JsonResult(ex.Message);
        //    }
        //}

       
        [HttpPost("CreateOs_ProcessControl_Step3")]//แยกรายการเอกสาร 1 : 1  //สร้างเอกสารรับของเสีย NG
        public IActionResult CreateOs_ProcessControl_Step3(List<Int64> item)
        {
            try
            {
                DateTime now = DateTime.Now;
                Int32 yyyy = now.Year;
                Int32 mm = now.Month;

                string CreateBy = "3605";

                var chkRecieveTag = db.OS_Recieve_DocLineWeigh_GroupPrints.Where(x => item.Contains(x.OS_Recieve_DocLineId) && x.ReceiveDate == null).Count();
                if (chkRecieveTag > 0)
                {
                    Response.StatusCode = StatusCodes.Status204NoContent;
                    return new JsonResult("รายการยังรับเข้าไม่ครบ !!");
                }

                var preData = db.OS_Recieve_DocLines.Where(x => item.Contains(x.Id) && (x.DocLineType == 3) && x.DocLineStatus == 2).Select(x => new { Id = x.Id, g1 = x.OS_Recieve_DocHeader.ShortName, g2 = x.AccountId }).ToList();

                var preGroup = preData.GroupBy(x => new { x.g1, x.g2 })
                .Select(y => y.Key)
                .ToList();

                if (preGroup.Count > 0)
                {
                    foreach (var g in preGroup)
                    {                       

                        foreach (var p in preData.Where(x => x.g1 == g.g1 && x.g2 == g.g2))
                        {
                            //สร้าง Notification ID
                            List<string> RunningText = DocIdOutSourceRecieveRunning(yyyy, mm, g.g1);

                            OS_Recieve_ProcessControl_Header process = new OS_Recieve_ProcessControl_Header();

                            process.ShortName = g.g1;
                            process.AccountId = g.g2;
                            process.DocId = RunningText[1].ToString() + "@NG";
                            process.DocType = 3; //1 = ทำ Notifucation NG
                            process.DocStatus = 1; //1 = รอสร้าง Notification
                            process.CreateBy = CreateBy;
                            process.CreateDate = now;

                            OS_Recieve_ProcessControl_Header_DocStatusChange processLog = new OS_Recieve_ProcessControl_Header_DocStatusChange();
                            processLog.DocStatus = 1; //1 = รอสร้าง Notification
                            processLog.ProcessBy = CreateBy;
                            processLog.ProcessDate = now;
                            process.OS_Recieve_ProcessControl_Header_DocStatusChanges.Add(processLog);

                            /**************************************************************************************************************************/

                            OS_Recieve_ProcessControl_Line processLine = new OS_Recieve_ProcessControl_Line();
                            processLine.OS_Recieve_DocLineId = p.Id;

                            process.OS_Recieve_ProcessControl_Lines.Add(processLine);

                            var update = db.OS_Recieve_DocLines.First(x => x.Id == p.Id);

                            update.DocLineStatus = 3; //ปรับเอกสารต้นทางเป็น Finish

                            OS_Recieve_DocLine_DocStatusChange log = new OS_Recieve_DocLine_DocStatusChange();
                            log.OS_Recieve_DocLineId = update.Id;
                            log.DocStatus = 3;//ปรับ Log เอกสารต้นทางเป็น Finish
                            log.ChangeBy = CreateBy;
                            log.ChangeDate = now;

                            update.OS_Recieve_DocLine_DocStatusChanges.Add(log);
                            db.OS_Recieve_ProcessControl_Header.Add(process);

                        }                        
                    }

                    db.SaveChanges();

                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult("Success");
                }
                else
                {
                    Response.StatusCode = StatusCodes.Status204NoContent;
                    return new JsonResult("ไม่พบรายการปรับยอด");
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }//รวมรายการตามกลุ่มงาน

        private List<string> DocIdOutSourceRecieveRunning(Int32 yyyy, Int32 mm, string _group)
        {
            try
            {
                List<string> RunningText = new List<string>();
                string cust = _group;

                var LastId = db.OS_Recieve_RunningNumberLogs.Where(x => x.Customer == cust && x.Year == yyyy && x.Month == mm).FirstOrDefault();

                if (LastId != null)
                {
                    LastId.RunningNumber = LastId.RunningNumber + 1;
                    var _yyyy = yyyy.ToString();
                    var _mm = (mm.ToString().PadLeft(2, '0'));
                    string Unique = _group + "-" + _yyyy + _mm + "-" + LastId.RunningNumber.ToString().PadLeft(5, '0');
                    LastId.RunningNumberText = Unique;

                    RunningText.Add(LastId.RunningNumber.ToString());
                    RunningText.Add(Unique);

                    db.SaveChanges();
                }
                else
                {
                    OS_Recieve_RunningNumberLog newLog = new OS_Recieve_RunningNumberLog();

                    newLog.Customer = _group;
                    newLog.Year = Convert.ToInt16(yyyy);
                    newLog.Month = Convert.ToInt16(mm);
                    newLog.RunningNumber = 1;

                    var _yyyy = yyyy.ToString();
                    var _mm = (mm.ToString().PadLeft(2, '0'));
                    string Unique = _group + "-" + _yyyy + _mm + "-" + newLog.RunningNumber.ToString().PadLeft(5, '0');
                    newLog.RunningNumberText = Unique;

                    RunningText.Add(newLog.RunningNumber.ToString());
                    RunningText.Add(Unique);

                    db.OS_Recieve_RunningNumberLogs.Add(newLog);
                    db.SaveChanges();
                }

                return RunningText;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
