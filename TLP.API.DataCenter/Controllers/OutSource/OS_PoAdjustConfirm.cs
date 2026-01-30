using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.OutSource
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class OS_PoAdjustConfirm : ControllerBase
    {
        private readonly dbDataCenter_Context db;       
        public OS_PoAdjustConfirm(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpGet("PoAdjustConfirm_GetAll")]
        public IActionResult PoAdjustConfirm_GetAll()
        {
            try
            {
                var q = (from x in db.OS_Recieve_ProcessControl_Header
                         where x.DocStatus == 6 && x.DocType == 2
                         select new
                         {
                             Id = x.Id,
                             ShortName = x.ShortName,
                             AccountId = x.AccountId,
                             DocId = x.DocId,
                             DocType = x.DocType,
                             DocTypeName = (x.DocType == 1 ? "Notification" : x.DocType == 2 ? "ปรับยอด Open PO" : ""),
                             DocStatus = x.DocStatus,
                             DocStatusName = (x.DocStatus == 0 ? "Cancel" :
                                              x.DocStatus == 1 ? "รอสร้าง Notification" :
                                              x.DocStatus == 2 ? "รอนำเข้าข้อมูล Notification" :
                                              x.DocStatus == 3 ? "กำลังนำเข้าข้อมูล Notification" :
                                              x.DocStatus == 4 ? "Complete Notification" :
                                              x.DocStatus == 5 ? "เตรียมส่งข้อมูลปรับให้ PC : รอส่ง" :
                                              x.DocStatus == 6 ? "ส่งข้อมูลปรับให้ PC : รอปรับ" :
                                              x.DocStatus == 7 ? "PC : ปรับแล้ว" : ""),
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
                                            OS_Recieve_DocLine_DocStatusChanges = y.OS_Recieve_DocLine.OS_Recieve_DocLine_DocStatusChanges.ToList()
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

        [HttpPost("Queue_Finish/{Id}")]
        public IActionResult Queue_Finish(Int64 Id) //(x.DocType == 2 && x.DocStatus == 6
        {
            DateTime now = DateTime.Now;
            string CreateBy = "3605";

            try
            {
                var update = db.OS_Recieve_ProcessControl_Header.Where(x => x.Id == Id &&  (x.DocType == 2 && x.DocStatus == 6)).First();
                if (update == null)
                {
                    Response.StatusCode = StatusCodes.Status204NoContent;
                    return new JsonResult("เอกสารไม่อยู่ในสถานะ ส่งข้อมูลปรับให้ PC : รอปรับ");
                }

                if (update.DocType == 2)
                {
                    update.DocStatus = 7;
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

        [HttpPost("Queue_FinishList")]
        public IActionResult Queue_FinishList(List<Int64> Id) //x.DocType == 2 && x.DocStatus == 6
        {
            DateTime now = DateTime.Now;
            string CreateBy = "3605";

            try
            {
                var update = db.OS_Recieve_ProcessControl_Header.Where(x => Id.Contains(x.Id) && (x.DocType == 2 && x.DocStatus == 6)).ToList();
                if (update == null)
                {
                    Response.StatusCode = StatusCodes.Status204NoContent;
                    return new JsonResult("เอกสารไม่อยู่ในสถานะ ส่งข้อมูลปรับให้ PC : รอปรับ");
                }

                update.ForEach(u => u.DocStatus = 7);

                foreach (var item in update)
                {
                    OS_Recieve_ProcessControl_Header_DocStatusChange log = new OS_Recieve_ProcessControl_Header_DocStatusChange();
                    log.OS_Recieve_ProcessControl_HeaderId = item.Id;
                    log.DocStatus = item.DocStatus;
                    log.ProcessBy = CreateBy;
                    log.ProcessDate = now;

                    db.OS_Recieve_ProcessControl_Header_DocStatusChange.Add(log);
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

        [HttpPost("Queue_Cancel/{Id}")]//ยกเลิก Queue
        public IActionResult Queue_Cancel(Int64 Id) //x.DocType == 2 && x.DocStatus == 6
        {
            DateTime now = DateTime.Now;
            string CreateBy = "3605";

            try
            {
                var update = db.OS_Recieve_ProcessControl_Header.Where(x => x.Id == Id && (x.DocType == 2 && x.DocStatus == 6)).First();
                if (update == null)
                {
                    Response.StatusCode = StatusCodes.Status204NoContent;
                    return new JsonResult("เอกสารไม่อยู่ในสถานะ ส่งข้อมูลปรับให้ PC : รอปรับ");
                }

                if (update.DocType == 2)
                {
                    update.DocStatus = 5;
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


    }
}
