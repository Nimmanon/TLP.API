using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.clsSapModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.OutSource
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class OS_ProcessControl : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        public OS_ProcessControl(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }          

        [HttpGet("ProcessControl_GetAll/{Dept}")]
        public IActionResult ProcessControl_GetAll(string Dept)
        {

            List<Int32> type = new List<int>();

            if (Dept == "QA")
            {
                type = new List<int> { 2, 3 };
            }
            else if (Dept == "PD")
            {
                type = new List<int> { 1 };
            }

            try
            {
                var q = (from x in db.OS_Recieve_ProcessControl_Header
                         where type.Contains(x.DocType) && x.DocStatus != 0 && x.DocStatus != 4 && x.DocStatus != 6 && x.DocStatus != 7
                         select new
                         {
                             Id = x.Id,
                             ShortName = x.ShortName,
                             AccountId = x.AccountId,
                             DocId = x.DocId,
                             DocType = x.DocType,
                             DocTypeName = (x.DocType == 1 ? "Notification" : x.DocType == 2 ? "ปรับยอด Open PO" : x.DocType == 3 ? "Notification NG" : ""),
                             DocStatus = x.DocStatus,
                             DocStatusName = (x.DocStatus == 0 ? "Cancel" :
                                              x.DocStatus == 1 ? "รอสร้าง Notification" :
                                              x.DocStatus == 2 ? "รอนำเข้าข้อมูล Notification" :
                                              x.DocStatus == 3 ? "กำลังนำเข้าข้อมูล Notification" :
                                              x.DocStatus == 4 ? "Complete Notification" :
                                              x.DocStatus == 5 ? "เตรียมส่งข้อมูลปรับให้ PC : รอส่ง" :
                                              x.DocStatus == 6 ? "ส่งข้อมูลปรับให้ PC : รอปรับ" :
                                              x.DocStatus == 7 ? "PC : ปรับแล้ว" : "" ),
                             ProblemCount = db.QA_Problem_Headers.Where(y => y.Reff_OS_Recieve_ProcessControl_Header_DocId == x.DocId).Count(),
                             ProblemPass = db.QA_Problem_Headers.Where(y => y.Reff_OS_Recieve_ProcessControl_Header_DocId == x.DocId && y.Pass == true).Count(),
                             Remark = x.Remark,
                             ErrorMsg = x.ErrorMsg,
                             DocLine = (from y in x.OS_Recieve_ProcessControl_Lines
                                        select new
                                        {
                                            Id = y.OS_Recieve_DocLineId,
                                            DocId = y.OS_Recieve_DocLine.DocId,
                                            PurchaseOrderId = y.OS_Recieve_DocLine.PurchaseOrderId,
                                            PurchaseOrderLine = y.OS_Recieve_DocLine.PurchaseOrderLine,
                                            Ext_ProductionOrder = y.OS_Recieve_DocLine.Ext_ProductionOrder,
                                            ItemId = y.OS_Recieve_DocLine.ItemId,
                                            ItemDescription = y.OS_Recieve_DocLine.ItemDescription,
                                            ItemForCustomer = y.OS_Recieve_DocLine.ItemForCustomer,
                                            DeliveredQty = y.OS_Recieve_DocLine.DeliveredQty,
                                            WeighedQty = y.OS_Recieve_DocLine.WeighedQty,
                                            ConfirmQty = y.OS_Recieve_DocLine.ConfirmQty,
                                            SendToLine = y.OS_Recieve_DocLine.SendToLine,
                                            DocLineType = y.OS_Recieve_DocLine.DocLineType,
                                            DocLineTypeName = (y.OS_Recieve_DocLine.DocLineType == 0 ? "งานขาด" :
                                                               y.OS_Recieve_DocLine.DocLineType == 1 ? "ส่งงาน" :
                                                               y.OS_Recieve_DocLine.DocLineType == 2 ? "ส่งงานเกิน" :
                                                               y.OS_Recieve_DocLine.DocLineType == 3 ? "ส่งงาน NG" :
                                                               y.OS_Recieve_DocLine.DocLineType == 4 ? "คืนงาน" : ""),
                                            DocLineStatus = y.OS_Recieve_DocLine.DocLineStatus,
                                            DocLineStatusName = (y.OS_Recieve_DocLine.DocLineStatus == 0 ? "Cancel" :
                                                                 y.OS_Recieve_DocLine.DocLineStatus == 1 ? "Prepare" :
                                                                 y.OS_Recieve_DocLine.DocLineStatus == 2 ? "Weighed" :
                                                                 y.OS_Recieve_DocLine.DocLineStatus == 3 ? "Finish" : ""),
                                            OS_Recieve_DocHeader = y.OS_Recieve_DocLine.OS_Recieve_DocHeader,
                                            OS_Recieve_DocLineWeighs = y.OS_Recieve_DocLine.OS_Recieve_DocLineWeighs.ToList(),
                                            OS_Recieve_DocLineWeigh_GroupPrints = y.OS_Recieve_DocLine.OS_Recieve_DocLineWeigh_GroupPrints.ToList(),
                                            OS_Recieve_DocLine_DocStatusChanges = y.OS_Recieve_DocLine.OS_Recieve_DocLine_DocStatusChanges.ToList(),
                                            ProblemCount = db.QA_Problem_Headers.Where(z => z.Reff_OS_Recieve_ProcessControl_Header_DocId == x.DocId && z.Reff_OS_Recieve_DocLine_DocId == y.OS_Recieve_DocLine.DocId).Count(),
                                            ProblemPass = db.QA_Problem_Headers.Where(z => z.Reff_OS_Recieve_ProcessControl_Header_DocId == x.DocId && z.Reff_OS_Recieve_DocLine_DocId == y.OS_Recieve_DocLine.DocId && z.Pass == true).Select(z => z.Pass).FirstOrDefault()
                                       }),
                             CreateDate = x.CreateDate
                         }).ToList().OrderByDescending(x => x.CreateDate);

              

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        //[HttpGet("ProcessControl_GetByGroupId/{GroupId}")]
        //public IActionResult ProcessControl_GetByGroupId(string GroupId)
        //{
        //    try
        //    {
        //        var q = (from x in db.OS_Recieve_ProcessControl_Header
        //                 where x.DocStatus != 0 && x.DocStatus != 4 && x.DocStatus != 7 && x.ShortName == GroupId
        //                 select new
        //                 {
        //                     Id = x.Id,
        //                     ShortName = x.ShortName,
        //                     AccountId = x.AccountId,
        //                     DocId = x.DocId,
        //                     DocType = x.DocType,
        //                     DocTypeName = (x.DocType == 1 ? "Notification" : x.DocType == 2 ? "ปรับยอด Open PO" : ""),
        //                     DocStatus = x.DocStatus,
        //                     DocStatusName = (x.DocStatus == 0 ? "Cancel" :
        //                                      x.DocStatus == 1 ? "รอสร้าง Notification" :
        //                                      x.DocStatus == 2 ? "รอนำเข้าข้อมูล Notification" :
        //                                      x.DocStatus == 3 ? "กำลังนำเข้าข้อมูล Notification" :
        //                                      x.DocStatus == 4 ? "Complete Notification" :
        //                                      x.DocStatus == 5 ? "เตรียมส่งข้อมูลปรับให้ PC : รอส่ง" :
        //                                      x.DocStatus == 6 ? "ส่งข้อมูลปรับให้ PC : รอปรับ" :
        //                                      x.DocStatus == 7 ? "PC : ปรับแล้ว" : ""),
        //                     Remark = x.Remark,
        //                     ErrorMsg = x.ErrorMsg,
        //                     DocLine = (from y in x.OS_Recieve_ProcessControl_Lines
        //                                select new
        //                                {
        //                                    Id = y.OS_Recieve_DocLineId,
        //                                    DocId = y.OS_Recieve_DocLine.DocId,
        //                                    PurchaseOrderId = y.OS_Recieve_DocLine.PurchaseOrderId,
        //                                    PurchaseOrderLine = y.OS_Recieve_DocLine.PurchaseOrderLine,
        //                                    Ext_ProductionOrder = y.OS_Recieve_DocLine.Ext_ProductionOrder,
        //                                    ItemId = y.OS_Recieve_DocLine.ItemId,
        //                                    ItemDescription = y.OS_Recieve_DocLine.ItemDescription,
        //                                    ItemForCustomer = y.OS_Recieve_DocLine.ItemForCustomer,
        //                                    DeliveredQty = y.OS_Recieve_DocLine.DeliveredQty,
        //                                    WeighedQty = y.OS_Recieve_DocLine.WeighedQty,
        //                                    ConfirmQty = y.OS_Recieve_DocLine.ConfirmQty,
        //                                    SendToLine = y.OS_Recieve_DocLine.SendToLine,
        //                                    DocLineType = y.OS_Recieve_DocLine.DocLineType,
        //                                    DocLineTypeName = (y.OS_Recieve_DocLine.DocLineType == 0 ? "งานขาด" :
        //                                                       y.OS_Recieve_DocLine.DocLineType == 1 ? "ส่งงาน" :
        //                                                       y.OS_Recieve_DocLine.DocLineType == 2 ? "ส่งงานเกิน" :
        //                                                       y.OS_Recieve_DocLine.DocLineType == 3 ? "ส่งงาน NG" :
        //                                                       y.OS_Recieve_DocLine.DocLineType == 4 ? "คืนงาน" : ""),
        //                                    DocLineStatus = y.OS_Recieve_DocLine.DocLineStatus,
        //                                    DocLineStatusName = (y.OS_Recieve_DocLine.DocLineStatus == 0 ? "Cancel" :
        //                                                         y.OS_Recieve_DocLine.DocLineStatus == 1 ? "Prepare" :
        //                                                         y.OS_Recieve_DocLine.DocLineStatus == 2 ? "Weighed" :
        //                                                         y.OS_Recieve_DocLine.DocLineStatus == 3 ? "Finish" : ""),
        //                                    OS_Recieve_DocHeader = y.OS_Recieve_DocLine.OS_Recieve_DocHeader,
        //                                    OS_Recieve_DocLineWeighs = y.OS_Recieve_DocLine.OS_Recieve_DocLineWeighs.ToList(),
        //                                    OS_Recieve_DocLineWeigh_GroupPrints = y.OS_Recieve_DocLine.OS_Recieve_DocLineWeigh_GroupPrints.ToList(),
        //                                    OS_Recieve_DocLine_DocStatusChanges = y.OS_Recieve_DocLine.OS_Recieve_DocLine_DocStatusChanges.ToList()
        //                                }),
        //                     CreateDate = x.CreateDate
        //                 }).ToList().OrderByDescending(x => x.CreateDate);

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(q);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status400BadRequest;
        //        return new JsonResult(ex.Message);
        //    }
        //}

        [HttpPost("ProcessControl_Cancel/{Id}")]//ยกเลิก เอกสาร
        public IActionResult ProcessControl_Cancel(Int64 Id)
        {
            try
            {
                DateTime now = DateTime.Now;
                string CreateBy = "3605";

                var cancel = db.OS_Recieve_ProcessControl_Header.Where(d => d.Id == Id).First();

                if (cancel != null && ((cancel.DocType == 1 || cancel.DocType == 3)  && cancel.DocStatus == 1) || (cancel.DocType == 2 && cancel.DocStatus == 5))
                {
                    cancel.DocStatus = 0;

                    OS_Recieve_ProcessControl_Header_DocStatusChange log = new OS_Recieve_ProcessControl_Header_DocStatusChange();
                    log.DocStatus = 0;
                    log.ProcessBy = CreateBy;
                    log.ProcessDate = now;

                    cancel.OS_Recieve_ProcessControl_Header_DocStatusChanges.Add(log);
                }

                int backwardStatus = (cancel.DocType == 1 ? 2 : cancel.DocType == 3 ? 2 : cancel.DocType == 2 ? 1 : 0);//มีสถานะ แค่ 1,2 
                if (backwardStatus == 0)
                {
                    Response.StatusCode = StatusCodes.Status204NoContent;
                    return new JsonResult("ประเภทเอกสาร ผิดพลาด !!");
                }

                List<Int64> DocLineID = db.OS_Recieve_ProcessControl_Line.Where(x => x.OS_Recieve_ProcessControl_HeaderId == Id).Select(x => x.OS_Recieve_DocLineId).ToList();

                foreach (var update in db.OS_Recieve_DocLines.Where(x => DocLineID.Contains(x.Id)))
                {
                    //var cancelRecieveLine = db.OS_Recieve_DocLines.Where(d => d.Id == update.OS_Recieve_DocLineId).First();

                    update.DocLineStatus = backwardStatus;

                    OS_Recieve_DocLine_DocStatusChange cancelRecieveLineLog = new OS_Recieve_DocLine_DocStatusChange();
                    cancelRecieveLineLog.OS_Recieve_DocLineId = update.Id;
                    cancelRecieveLineLog.DocStatus = backwardStatus;
                    cancelRecieveLineLog.ChangeBy = CreateBy;
                    cancelRecieveLineLog.ChangeDate = now;

                    update.OS_Recieve_DocLine_DocStatusChanges.Add(cancelRecieveLineLog);
                }

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex);
            }
        }

        [HttpPost("Queue_Create/{Id}")]
        public IActionResult Queue_Create(Int64 Id)
        {
            DateTime now = DateTime.Now;
            string CreateBy = "3605";

            try
            {
                var update = db.OS_Recieve_ProcessControl_Header.Where(x => x.Id == Id && (((x.DocType == 1 || x.DocType == 3) && x.DocStatus == 1) || (x.DocType == 2 && x.DocStatus == 5))).FirstOrDefault();
                if (update == null)
                {
                    Response.StatusCode = StatusCodes.Status204NoContent;
                    return new JsonResult("เอกสารไม่อยู่ในสถานะ รอสร้าง Notification");
                }

                if (update.DocType == 1 || update.DocType == 3)
                {
                    //var find = db.OS_Recieve_ProcessControl_Header.Where(x => x.DocType == 1 && x.DocStatus == 3).Select(x => x).FirstOrDefault();
                    //if (find == null)
                    //{
                    //    update.DocStatus = 3;
                    //}
                    //else
                    //{
                        update.DocStatus = 2;
                    //}
                }
                else if (update.DocType == 2)
                {
                    update.DocStatus = 6;
                }
                else
                {
                    Response.StatusCode = StatusCodes.Status204NoContent;
                    return new JsonResult("ไม่พบประเภทเอกสาร !!");
                }

                OS_Recieve_ProcessControl_Header_DocStatusChange log = new OS_Recieve_ProcessControl_Header_DocStatusChange();
                log.OS_Recieve_ProcessControl_HeaderId = update.Id;
                log.DocStatus = update.DocStatus;
                log.ProcessBy = CreateBy;
                log.ProcessDate = now;

                db.OS_Recieve_ProcessControl_Header_DocStatusChange.Add(log);

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex);
            }
        }

        [HttpPost("Queue_Cancel/{Id}")]//ยกเลิก Queue
        public IActionResult Queue_Cancel(Int64 Id)
        {
            DateTime now = DateTime.Now;
            string CreateBy = "3605";

            try
            {
                var update = db.OS_Recieve_ProcessControl_Header.Where(x => x.Id == Id && (((x.DocType == 1 || x.DocType == 3) && x.DocStatus == 2) /*|| (x.DocType == 2 && x.DocStatus == 6)*/)).First();
                if (update == null)
                {
                    Response.StatusCode = StatusCodes.Status204NoContent;
                    return new JsonResult("เอกสารไม่อยู่ในสถานะ รอสร้าง Notification");
                }

                if (update.DocType == 1 || update.DocType == 3)
                {
                    update.DocStatus = 1;
                }
                //else if (update.DocType == 2)
                //{
                //    update.DocStatus = 5;
                //}
                else
                {
                    Response.StatusCode = StatusCodes.Status204NoContent;
                    return new JsonResult("ไม่พบประเภทเอกสาร !!");
                }

                OS_Recieve_ProcessControl_Header_DocStatusChange log = new OS_Recieve_ProcessControl_Header_DocStatusChange();
                log.OS_Recieve_ProcessControl_HeaderId = update.Id;
                log.DocStatus = update.DocStatus;
                log.ProcessBy = CreateBy;
                log.ProcessDate = now;

                db.OS_Recieve_ProcessControl_Header_DocStatusChange.Add(log);

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex);
            }
        }

        [HttpGet("Queue_Check")]
        public int Queue_Check()
        {
            int countDoc = 0;
            try
            {
                countDoc = db.OS_Recieve_ProcessControl_Header.Where(x => (x.DocType == 1 || x.DocType == 3) && (x.DocStatus == 2 || x.DocStatus == 3)).Count();
                
                Response.StatusCode = StatusCodes.Status200OK;
                return countDoc;
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return countDoc;
            }
        }

        [HttpPost("Queue_Wait")]
        public IActionResult Queue_Wait()
        {
            var find = db.OS_Recieve_ProcessControl_Header.Where(x => (x.DocType == 1 || x.DocType == 3) && x.DocStatus == 3).Select(x => x).FirstOrDefault();
            if (find != null)
            {
                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Found Notification Is Ready");
            }

            DateTime now = DateTime.Now;
            string CreateBy = "3605";

            try
            {
                var update = db.OS_Recieve_ProcessControl_Header.Where(x => ((x.DocType == 1 || x.DocType == 3) && x.DocStatus == 2)).FirstOrDefault();
                if (update == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult("Not Found Notification !!");
                }
                else if (update.DocType == 1 || update.DocType == 3)
                {
                    update.DocStatus = 3;
                }

                OS_Recieve_ProcessControl_Header_DocStatusChange log = new OS_Recieve_ProcessControl_Header_DocStatusChange();
                log.OS_Recieve_ProcessControl_HeaderId = update.Id;
                log.DocStatus = update.DocStatus;
                log.ProcessBy = CreateBy;
                log.ProcessDate = now;

                db.OS_Recieve_ProcessControl_Header_DocStatusChange.Add(log);

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(update.Id + " : " + update.DocId + " : " + "Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex);
            }
        }

        [HttpPost("Queue_Generate")]
        public IActionResult Queue_Generate()
        {
            var find = db.OS_Recieve_ProcessControl_Header.Where(x => (x.DocType == 1 || x.DocType == 3) && x.DocStatus == 3).Select(x => x).FirstOrDefault();
            if (find == null)
            {
                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Not Found Notification Is Ready");
            }

            DateTime nowUTC = DateTime.Now.AddHours(-7);
            string deliveryDateStart = nowUTC.Year.ToString() + "-" + nowUTC.Month.ToString().PadLeft(2, '0') + "-" + nowUTC.Day.ToString().PadLeft(2, '0')
                                  + "T" + nowUTC.Hour.ToString().PadLeft(2,'0') + ":" + nowUTC.Minute.ToString().PadLeft(2, '0') + ":" + nowUTC.Second.ToString().PadLeft(2, '0');
            string deliveryDateEnd = nowUTC.Year.ToString() + "-" + nowUTC.Month.ToString().PadLeft(2, '0') + "-" + nowUTC.Day.ToString().PadLeft(2, '0')
                                  + "T" + (nowUTC.Hour+1).ToString().PadLeft(2, '0') + ":" + nowUTC.Minute.ToString().PadLeft(2, '0') + ":" + nowUTC.Second.ToString().PadLeft(2, '0');
            //2021-02-08T10:58:19
            string CreateBy = "3605";
    
            bool error = false;
            var q = (from x in db.OS_Recieve_ProcessControl_Header
                     where /*x.Id == Id &&*/ x.DocStatus == 3
                     select new
                     {
                         Id = x.Id,
                         ShortName = x.ShortName,
                         AccountId = x.AccountId,
                         DocId = x.DocId,
                         DocLine = (from y in x.OS_Recieve_ProcessControl_Lines
                                    select new
                                    {
                                        Id = y.Id,
                                        RefInternalRecieve = y.OS_Recieve_DocLine.DocId,
                                        PurchaseOrderId = y.OS_Recieve_DocLine.PurchaseOrderId,
                                        PurchaseOrderLine = y.OS_Recieve_DocLine.PurchaseOrderLine,
                                        Ext_ProductionOrder = y.OS_Recieve_DocLine.Ext_ProductionOrder,
                                        ItemId = y.OS_Recieve_DocLine.ItemId,
                                        ItemDescription = y.OS_Recieve_DocLine.ItemDescription,
                                        ItemForCustomer = y.OS_Recieve_DocLine.ItemForCustomer,
                                        DeliveredQty = y.OS_Recieve_DocLine.DeliveredQty,
                                        WeighedQty = y.OS_Recieve_DocLine.WeighedQty,
                                        ConfirmQty = y.OS_Recieve_DocLine.ConfirmQty,
                                        SendToLine = y.OS_Recieve_DocLine.SendToLine,
                                        DocLineType = y.OS_Recieve_DocLine.DocLineType,
                                        DocLineStatus = y.OS_Recieve_DocLine.DocLineStatus
                                    }),
                         CreateDate = x.CreateDate
                     }).FirstOrDefault();

            if (q != null)
            {
                try
                {
                    if (q == null)
                    {
                        Response.StatusCode = StatusCodes.Status204NoContent;
                        return new JsonResult("Not Found Notification Is Ready");
                    }

                    string strXmlHeader = "";
                    string strXmlDetail = "";
                    int detailLineNum = 1;
                    int senderTechnicalID = 1001;

                    foreach (var item in q.DocLine)//Find Identified Stock And Create
                    {
                        string loopXmlDetail = "";

                        clsIdentifiedStock iden = new clsIdentifiedStock();
                        iden = fnDataSap.Get_First_IdentifiedStock("Prod", item.Ext_ProductionOrder + "-OS");                     

                        if (iden.IdentifiedStockId == null && iden.ErrorMessage == "Identified Not Found")
                        {
                            iden = new clsIdentifiedStock();
                            iden = fnDataSap.Post_Create_IdentifiedStock("ProdService", item.ItemId, item.Ext_ProductionOrder + "-OS");
                                                     
                            if (iden.IdentifiedStockId == null)
                            {
                                var errorLineUpdate = db.OS_Recieve_ProcessControl_Line.Where(x => x.Id == item.Id).FirstOrDefault();
                                errorLineUpdate.ErrorMsg = iden.ErrorMessage;
                                db.SaveChanges();
                                error = true;
                            }
                        }

                        if (item.ItemId != iden.ProductId)
                        {
                            iden = new clsIdentifiedStock();
                            iden = fnDataSap.Get_First_IdentifiedStock("Prod", item.Ext_ProductionOrder + "-OS-1");

                            if (iden.IdentifiedStockId == null && iden.ErrorMessage == "Identified Not Found")
                            {
                                iden = fnDataSap.Post_Create_IdentifiedStock("ProdService", item.ItemId, item.Ext_ProductionOrder + "-OS-1");

                                if (iden.IdentifiedStockId == null)
                                {
                                    var errorLineUpdate = db.OS_Recieve_ProcessControl_Line.Where(x => x.Id == item.Id).FirstOrDefault();
                                    errorLineUpdate.ErrorMsg = iden.ErrorMessage;
                                    db.SaveChanges();
                                    error = true;
                                }
                            }                           
                        }

                        loopXmlDetail = "   	    <Item actionCode=\"01\" cancellationItemIndicator=\"false\">\r\n";
                        loopXmlDetail = loopXmlDetail + "                    <SenderTechnicalID>" + senderTechnicalID + "</SenderTechnicalID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                    <LineItemID>" + detailLineNum + "</LineItemID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                    <TypeCode>14</TypeCode>\r\n";
                        loopXmlDetail = loopXmlDetail + "                    <ProcessingTypeCode>INST</ProcessingTypeCode>\r\n";
                        loopXmlDetail = loopXmlDetail + "                    <DeliveryQuantity unitCode=\"Z02\">" + Convert.ToInt32(item.ConfirmQty) + "</DeliveryQuantity>\r\n";
                        loopXmlDetail = loopXmlDetail + "                    <SellerPartyID>" + q.AccountId + "</SellerPartyID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                    <BuyerPartyID>TLP1</BuyerPartyID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                    <IdentifiedStockID>" + iden.IdentifiedStockId + "</IdentifiedStockID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                    <IdentifiedStockProductID>" + iden.ProductId + "</IdentifiedStockProductID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                    <IdentifiedStockTypeCode>02</IdentifiedStockTypeCode>\r\n";
                        loopXmlDetail = loopXmlDetail + "                    <ItemProduct actionCode=\"01\">\r\n";
                        loopXmlDetail = loopXmlDetail + "                        <ProductID>" + iden.ProductId + "</ProductID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                    </ItemProduct>\r\n";
                        loopXmlDetail = loopXmlDetail + "                    <ItemBusinessTransactionDocumentReference actionCode=\"01\">\r\n";
                        loopXmlDetail = loopXmlDetail + "                        <!--Optional:-->\r\n";
                        loopXmlDetail = loopXmlDetail + "                        <PurchaseOrder>\r\n";
                        loopXmlDetail = loopXmlDetail + "                            <ID>" + item.PurchaseOrderId + "</ID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                            <TypeCode>001</TypeCode>\r\n";
                        loopXmlDetail = loopXmlDetail + "                            <ItemID>" + item.PurchaseOrderLine + "</ItemID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                        </PurchaseOrder>\r\n";
                        loopXmlDetail = loopXmlDetail + "                    </ItemBusinessTransactionDocumentReference>\r\n";
                        loopXmlDetail = loopXmlDetail + "                    <a3y:RefInternalRecieve>" + item.RefInternalRecieve + "</a3y:RefInternalRecieve>\r\n"; //Prod
                       /////////// //loopXmlDetail = loopXmlDetail + "                    <a3y:Ref_InternalRecieve>" + item.RefInternalRecieve + "</a3y:Ref_InternalRecieve>\r\n"; //Test ตัวเก่า
                        loopXmlDetail = loopXmlDetail + "                </Item>\r\n";

                        strXmlDetail = strXmlDetail + loopXmlDetail;

                        detailLineNum++;
                        senderTechnicalID++;
                    }

                    if (error == false)
                    {
                        //strXmlHeader = "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:glob=\"http://sap.com/xi/SAPGlobal20/Global\">\r\n";
                        strXmlHeader = "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:glob=\"http://sap.com/xi/SAPGlobal20/Global\" xmlns:a3y=\"http://sap.com/xi/AP/CustomerExtension/BYD/A3YVU\">\r\n";
                        strXmlHeader = strXmlHeader + "    <soapenv:Header/>\r\n";
                        strXmlHeader = strXmlHeader + "    <soapenv:Body>\r\n";
                        strXmlHeader = strXmlHeader + "        <glob:StandardInboundDeliveryNotificationBundleCreateRequest_sync>\r\n";
                        strXmlHeader = strXmlHeader + "            <BasicMessageHeader/>\r\n";
                        strXmlHeader = strXmlHeader + "            <StandardInboundDeliveryNotification actionCode=\"01\" cancellationDocumentIndicator=\"false\" releaseDocumentIndicator=\"false\">\r\n";
                        strXmlHeader = strXmlHeader + "                <DeliveryNotificationID>" + q.DocId + "</DeliveryNotificationID>\r\n";
                        strXmlHeader = strXmlHeader + "                <ProcessingTypeCode>SD</ProcessingTypeCode>\r\n";
                        strXmlHeader = strXmlHeader + "                <DeliveryDate>\r\n";
                        strXmlHeader = strXmlHeader + "                    <StartDateTime timeZoneCode=\"UTC+7\">" + deliveryDateStart + ".000Z</StartDateTime>\r\n";
                        strXmlHeader = strXmlHeader + "                    <EndDateTime timeZoneCode=\"UTC+7\">" + deliveryDateEnd + ".000Z</EndDateTime>\r\n";
                        strXmlHeader = strXmlHeader + "                </DeliveryDate>\r\n";
                        strXmlHeader = strXmlHeader + "                <ProductRecipientID>TLP1</ProductRecipientID>\r\n";
                        strXmlHeader = strXmlHeader + "                <VendorID>" + q.AccountId + "</VendorID>\r\n";
                        strXmlHeader = strXmlHeader + "                <SenderTechnicalID>1</SenderTechnicalID>\r\n";
                        strXmlHeader = strXmlHeader + strXmlDetail;
                        strXmlHeader = strXmlHeader + "           </StandardInboundDeliveryNotification>\r\n";
                        strXmlHeader = strXmlHeader + "        </glob:StandardInboundDeliveryNotificationBundleCreateRequest_sync>\r\n";
                        strXmlHeader = strXmlHeader + "    </soapenv:Body>\r\n";
                        strXmlHeader = strXmlHeader + "</soapenv:Envelope>";

                        clsNotification Noti = fnDataSap.Post_Create_Notification("ProdService", strXmlHeader);

                        Generate_FaultOrSuccess((Noti.DeliveryNotificationID == null ? false : true), q.Id, Noti.ErrorMessage);

                        Response.StatusCode = StatusCodes.Status200OK;
                        return new JsonResult(Noti.DeliveryNotificationID == null ? Noti.ErrorMessage : Noti.DeliveryNotificationID);
                    }
                    else
                    {
                        Generate_FaultOrSuccess(false, q.Id, "Error With Generate Class IdenfiedStockId Loop");
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult("Error");
                    }
                }
                catch (Exception ex)
                {
                    Generate_FaultOrSuccess(false, q.Id, "Error With Generate Funtion");
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult(ex);
                }
            }
            else
            {
                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Not Found Notification");
            }
            
        }//Test
        private void Generate_FaultOrSuccess(bool Status,Int64 ProcessControlId,string ErrorMsg)
        { //Status { 0 = fault , 1 = Success }
            DateTime now = DateTime.Now;
            string CreateBy = "3605";

            var update = db.OS_Recieve_ProcessControl_Header.Where(x => x.Id == ProcessControlId && ((x.DocType == 1 || x.DocType == 3) && x.DocStatus == 3)).First();

                try
                {
                    if (Status == false)
                    {
                        update.DocStatus = 1;
                        update.ErrorMsg = ErrorMsg;
                    }
                    else if (Status == true)
                    {
                        update.DocStatus = 4;                        
                    }

                    OS_Recieve_ProcessControl_Header_DocStatusChange log = new OS_Recieve_ProcessControl_Header_DocStatusChange();
                    log.OS_Recieve_ProcessControl_HeaderId = update.Id;
                    log.DocStatus = update.DocStatus;
                    log.ProcessBy = CreateBy;
                    log.ProcessDate = now;

                    db.OS_Recieve_ProcessControl_Header_DocStatusChange.Add(log);

                    db.SaveChanges();

                }
                catch (Exception ex)
                {

                }
        } 
    }
}
