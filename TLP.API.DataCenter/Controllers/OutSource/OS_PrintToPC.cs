using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;

namespace TLP.API.DataCenter.Controllers.OutSource
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class OS_PrintToPC : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        public OS_PrintToPC(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        [HttpGet("PrintToPC_GetAll/{Dept}")]
        public IActionResult PrintToPC_GetAll(string Dept)
        {
            try
            {
                string[] findDoc = db.DUMPDATA_SAP_Notification_NotReleaseds.Where(x => x.Cancel == false && x.DocId != "").GroupBy(g => g.NotificationId).Select(s => s.Key).ToArray();

                var q = (from x in db.OS_Recieve_ProcessControl_Header
                       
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
                                              x.DocStatus == 7 ? "PC : ปรับแล้ว" : ""),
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
                             ConfirmProcessDate = x.OS_Recieve_ProcessControl_Header_DocStatusChanges.Max(y => y.ProcessDate)
                         }); //.ToList().OrderByDescending(x => x.ConfirmProcessDate);
                if (Dept == "PD")
                {
                    q = q.Where(x => x.DocStatus != 0 && (x.DocType == 1 && x.DocStatus == 4 && findDoc.Contains(x.DocId)));
                }
                else if (Dept == "QA")
                {
                    q = q.Where(x => x.DocStatus != 0 && ( x.DocType == 3 && x.DocStatus == 4 && findDoc.Contains(x.DocId)) || (x.DocType == 2 && x.DocStatus == 6));
                }

                q = q.OrderByDescending(x => x.ConfirmProcessDate);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q.ToList());
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("ProcessControl_Report")]
        public IActionResult ProcessControl_Report(List<Int64> id)
        {
            try
            {
               // var idList = new Int64[] {};

               //var doc = db.OS_Recieve_DocLines.Where(x => idList.Contains(x.Id)).ToList();
               //doc.ForEach(x => x.CreatePurchaseDate = db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(y=>y.PurchaseOrderId == x.PurchaseOrderId).Select(y=>y.CreatePurchaseDate).FirstOrDefault());
               //db.SaveChanges();

                List<Int32> status = new List<int> { 2, 3, 4, 6 };

                var q = (from x in db.OS_Recieve_ProcessControl_Header
                         where status.Contains(x.DocStatus) && id.Contains(x.Id)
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

                                            NetPrice = (db.DUMPDATA_SAP_Notification_NotReleaseds
                                                       .Where(z => z.NotificationId == y.OS_Recieve_ProcessControl_Header.DocId
                                                                && z.PurchaseOrderId == y.OS_Recieve_DocLine.PurchaseOrderId
                                                                && z.PurchaseOrderLine == y.OS_Recieve_DocLine.PurchaseOrderLine)
                                                       .Select(z => z.NetPrice).FirstOrDefault()),
                                            NetAmount = (db.DUMPDATA_SAP_Notification_NotReleaseds
                                                       .Where(z => z.NotificationId == y.OS_Recieve_ProcessControl_Header.DocId
                                                                && z.PurchaseOrderId == y.OS_Recieve_DocLine.PurchaseOrderId
                                                                && z.PurchaseOrderLine == y.OS_Recieve_DocLine.PurchaseOrderLine)
                                                       .Select(z => z.NetPrice).FirstOrDefault()) * (x.DocType == 2 ? y.OS_Recieve_DocLine.DeliveredQty : y.OS_Recieve_DocLine.ConfirmQty),
                                            SendToLine = y.OS_Recieve_DocLine.SendToLine,
                                            DocLineType = y.OS_Recieve_DocLine.DocLineType,
                                            DocLineTypeName = (y.OS_Recieve_DocLine.DocLineType == 0 ? "งานขาด" :
                                                               y.OS_Recieve_DocLine.DocLineType == 1 ? "ส่งงาน" :
                                                               y.OS_Recieve_DocLine.DocLineType == 2 ? "ส่งงานเกิน" :
                                                               y.OS_Recieve_DocLine.DocLineType == 3 ? "ส่งงาน NG" :
                                                               y.OS_Recieve_DocLine.DocLineType == 4 ? "คืนงาน" : ""),
                                            OS_Recieve_DocHeader = y.OS_Recieve_DocLine.OS_Recieve_DocHeader,
                                            CreatePurchaseDate = y.OS_Recieve_DocLine.CreatePurchaseDate == null ? db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(z => z.PurchaseOrderId == y.OS_Recieve_DocLine.PurchaseOrderId).Select(z => z.CreatePurchaseDate).FirstOrDefault().Date.ToString("dd/MM/yyyy") 
                                                                                                                 : Convert.ToDateTime(y.OS_Recieve_DocLine.CreatePurchaseDate).Date.ToString("dd/MM/yyyy")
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
    }
}
