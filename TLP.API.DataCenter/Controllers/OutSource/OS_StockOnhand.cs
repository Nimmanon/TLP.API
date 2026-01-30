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
    public class OS_StockOnhand : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public OS_StockOnhand(dbDataCenter_Context db)
        {
            this.db = db;
        }

        //[HttpGet("GetOs_StockZone")]
        //public IActionResult GetOs_StockZone()
        //{
        //    try
        //    {
        //        var zone = db.OS_ReceiveLocations.GroupBy(x => x.Zone)
        //               .Select(y => new { zone = y.Key } )
        //               .ToList();

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(zone);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex.Message);
        //    }
        //}

        class onhand
        {
            public int DocLineType { get; set; }
            public string DocLineTypeName { get; set; }
            public int Status { get; set; }
            public string StatusName { get; set; }
            public string Zone { get; set; }
            public string location { get; set; }
            public long DocOriginId { get; set; } //OS_Recieve_DocLines.Id
            public long DocId { get; set; }
            public string ShortName { get; set; }
            public string Page { get; set; }
            public string PurchaseOrderId { get; set; }
            public string ItemCust { get; set; }
            public string ItemId { get; set; }
            public string ItemDescription { get; set; }
            public string Ext_ProductionOrder { get; set; }
            public string SendToLine { get; set; }            
            public DateTime? DeliveryDate { get; set; }
            public DateTime? ReceiveDate { get; set; }
            public DateTime? IssueDate { get; set; }
            public decimal Qty { get; set; }
            public string SumLastPage { get; set; }
        }


        [HttpGet("Receive/{stockKey}")]
        public IActionResult GetDocReceive(string stockKey)
        {
            try
            {
                string[] keyWord = stockKey.Split('-');
                long docId;
                int page;

                if (keyWord.Length != 2)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบรายการ !!!");
                }
                else
                {
                    try
                    {
                        docId = Convert.ToInt64(keyWord[0]);
                        page = Convert.ToInt32(keyWord[1]);
                    }
                    catch (Exception ex)
                    {
                        Response.StatusCode = StatusCodes.Status500InternalServerError;
                        return new JsonResult(ex.Message);
                    }

                }

                var q = (from x in db.OS_Recieve_DocLineWeigh_GroupPrints
                         where (x.ReceiveDate == null && x.IssueDate == null) && (x.OS_Recieve_DocLine.DocId == docId && x.PageSplit == page)
                         select new
                         {
                             DocLineType = x.OS_Recieve_DocLine.DocLineType,
                             DocLineTypeName = (x.OS_Recieve_DocLine.DocLineType == 0 ? "งานขาด" :
                                                x.OS_Recieve_DocLine.DocLineType == 1 ? "ส่งงาน" :
                                                x.OS_Recieve_DocLine.DocLineType == 2 ? "ส่งงานเกิน" :
                                                x.OS_Recieve_DocLine.DocLineType == 3 ? "ส่งงาน NG" :
                                                x.OS_Recieve_DocLine.DocLineType == 4 ? "คืนงาน" : ""),
                             Status = ((x.ReceiveDate == null && x.IssueDate == null) ? 2 :
                                        (x.ReceiveDate != null && x.IssueDate == null) ? 3 : 0),
                             StatusName = ((x.ReceiveDate == null && x.IssueDate == null) ? "จอง" :
                                        (x.ReceiveDate != null && x.IssueDate == null) ? "รับเข้า" : ""),
                             Zone = x.Zone,
                             location = x.Location,
                             DocId = x.OS_Recieve_DocLine.DocId,
                             ShortName = x.OS_Recieve_DocLine.OS_Recieve_DocHeader.ShortName,
                             Page = x.PageSplit + "/" + x.PageMax,
                             PurchaseOrderId = x.OS_Recieve_DocLine.PurchaseOrderId,
                             ItemCust = x.OS_Recieve_DocLine.ItemForCustomer,
                             ItemId = x.OS_Recieve_DocLine.ItemId,
                             ItemDescription = x.OS_Recieve_DocLine.ItemDescription,
                             Ext_ProductionOrder = x.OS_Recieve_DocLine.Ext_ProductionOrder,
                             SendToLine = x.OS_Recieve_DocLine.SendToLine,
                             DeliveryDate = x.OS_Recieve_DocLine.OS_Recieve_DocHeader.ReceiveDate,
                             ReceiveDate = x.ReceiveDate,
                             IssueDate = x.IssueDate,
                             Qty = x.PageQty,
                             SumLastPage = x.SumLastPage
                         }).ToList();//.OrderBy(x => x.Zone).ThenBy(x => Convert.ToInt32(x.location));

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut("Receive/{stockKey}")]
        public IActionResult Receive(string stockKey)
        {
            try
            {
                string[] keyWord = stockKey.Split('-');
                long docId;
                int page;

                if (keyWord.Length != 2)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบรายการ !!!");
                }
                else
                {
                    try
                    {
                        docId = Convert.ToInt64(keyWord[0]);
                        page = Convert.ToInt32(keyWord[1]);
                    }
                    catch (Exception ex)
                    {
                        Response.StatusCode = StatusCodes.Status500InternalServerError;
                        return new JsonResult(ex.Message);
                    }
                    
                }

                var update = db.OS_Recieve_DocLineWeigh_GroupPrints.Where(x => x.OS_Recieve_DocLine.DocId == docId && x.PageSplit == page).FirstOrDefault();

                if (update != null)
                {
                    if (!(update.ReceiveDate == null && update.IssueDate == null))
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult("รายการนี้ไม่อยู่ใน สถานะ ที่จะรับเข้า !!!");
                    }

                    DateTime now = DateTime.Now;

                    update.ReceiveDate = now;
                    db.Update(update);
                    db.SaveChanges();

                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult("Success");
                }
                else
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบรายการนี้ !!!");
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("Issue/{stockKey}")]
        public IActionResult GetDocIssue(string stockKey)
        {
            try
            {
                string[] keyWord = stockKey.Split('-');
                long docId;
                int page;

                if (keyWord.Length != 2)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบรายการ !!!");
                }
                else
                {
                    try
                    {
                        docId = Convert.ToInt64(keyWord[0]);
                        page = Convert.ToInt32(keyWord[1]);
                    }
                    catch (Exception ex)
                    {
                        Response.StatusCode = StatusCodes.Status500InternalServerError;
                        return new JsonResult(ex.Message);
                    }

                }

                var q = (from x in db.OS_Recieve_DocLineWeigh_GroupPrints
                         where (x.ReceiveDate != null && x.IssueDate == null) && (x.OS_Recieve_DocLine.DocId == docId && x.PageSplit == page)
                         select new
                         {
                             DocLineType = x.OS_Recieve_DocLine.DocLineType,
                             DocLineTypeName = (x.OS_Recieve_DocLine.DocLineType == 0 ? "งานขาด" :
                                                     x.OS_Recieve_DocLine.DocLineType == 1 ? "ส่งงาน" :
                                                     x.OS_Recieve_DocLine.DocLineType == 2 ? "ส่งงานเกิน" :
                                                     x.OS_Recieve_DocLine.DocLineType == 3 ? "ส่งงาน NG" :
                                                     x.OS_Recieve_DocLine.DocLineType == 4 ? "คืนงาน" : ""),
                             Status = ((x.ReceiveDate == null && x.IssueDate == null) ? 2 :
                                             (x.ReceiveDate != null && x.IssueDate == null) ? 3 : 0),
                             StatusName = ((x.ReceiveDate == null && x.IssueDate == null) ? "จอง" :
                                             (x.ReceiveDate != null && x.IssueDate == null) ? "รับเข้า" : ""),
                             Zone = x.Zone,
                             location = x.Location,
                             DocId = x.OS_Recieve_DocLine.DocId,
                             ShortName = x.OS_Recieve_DocLine.OS_Recieve_DocHeader.ShortName,
                             Page = x.PageSplit + "/" + x.PageMax,
                             PurchaseOrderId = x.OS_Recieve_DocLine.PurchaseOrderId,
                             ItemCust = x.OS_Recieve_DocLine.ItemForCustomer,
                             ItemId = x.OS_Recieve_DocLine.ItemId,
                             ItemDescription = x.OS_Recieve_DocLine.ItemDescription,
                             Ext_ProductionOrder = x.OS_Recieve_DocLine.Ext_ProductionOrder,
                             SendToLine = x.OS_Recieve_DocLine.SendToLine,
                             DeliveryDate = x.OS_Recieve_DocLine.OS_Recieve_DocHeader.ReceiveDate,
                             ReceiveDate = x.ReceiveDate,
                             IssueDate = x.IssueDate,
                             Qty = x.PageQty,
                             SumLastPage = x.SumLastPage
                         }).ToList();//.OrderBy(x => x.Zone).ThenBy(x => Convert.ToInt32(x.location));

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut("Issue/{stockKey}")]
        public IActionResult Issue(string stockKey)
        {
            try
            {
                string[] keyWord = stockKey.Split('-');
                long docId;
                int page;

                if (keyWord.Length != 2)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบรายการ !!!");
                }
                else
                {
                    try
                    {
                        docId = Convert.ToInt64(keyWord[0]);
                        page = Convert.ToInt32(keyWord[1]);
                    }
                    catch (Exception ex)
                    {
                        Response.StatusCode = StatusCodes.Status500InternalServerError;
                        return new JsonResult(ex.Message);
                    }

                }

                var update = db.OS_Recieve_DocLineWeigh_GroupPrints.Where(x => x.OS_Recieve_DocLine.DocId == docId && x.PageSplit == page).FirstOrDefault();

                if (update != null)
                {
                    if (!(update.ReceiveDate != null && update.IssueDate == null))
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult("รายการนี้ไม่อยู่ใน สถานะ ที่จะเบิกออก !!!");
                    }

                    var processControl = (from x in db.OS_Recieve_ProcessControl_Line
                                          where x.OS_Recieve_ProcessControl_Header.DocStatus != 0 && x.OS_Recieve_DocLineId == update.OS_Recieve_DocLineId
                                          select new
                                          {
                                              DocOriginId = x.OS_Recieve_DocLineId,
                                              ProcessControlDocId = x.OS_Recieve_ProcessControl_Header.DocId,
                                              ProcessControlStatus = (x.OS_Recieve_ProcessControl_Header.DocStatus != 4 ? 0 : 1), // 0 = ไม่พร้อมจ่าย , 1 = พร้อมจ่าย
                                              Notification = (db.DUMPDATA_SAP_Notification_NotReleaseds.Where(y => y.NotificationId == x.OS_Recieve_ProcessControl_Header.DocId).Count() > 0 ? 0 : 1)
                                          }).FirstOrDefault();

                    // ยกเลิก Function การตรวจสอบยอดรับเข้า SAP
                    //if (processControl == null || !(processControl.ProcessControlStatus == 1 && processControl.Notification == 1))
                    //{
                    //    Response.StatusCode = StatusCodes.Status400BadRequest;
                    //    return new JsonResult("รายการนี้ไม่อยู่ใน สถานะ ที่จะเบิกออก !!!");
                    //}

                    DateTime now = DateTime.Now;

                    update.IssueDate = now;
                    db.Update(update);
                    db.SaveChanges();

                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult("Success");
                }
                else
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบรายการนี้ !!!");
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        class tagIssue
        {
            public Int64 DocId { get; set; }
            public Int16 page { get; set; }
        }

        [HttpPost("Issue_TagTaskId")]
        public IActionResult Issue_TagTaskId(List<string> stockKey)
        {
            try
            {
                List<tagIssue> DocId = new List<tagIssue>();

                foreach (var item in stockKey)
                {
                    string[] keyWord = item.Split('-');
                    tagIssue tag = new tagIssue();
                    tag.DocId = db.OS_Recieve_DocLines.Where(x=>x.DocId == Convert.ToInt64(keyWord[0])).Select(x=>x.Id).FirstOrDefault() ;
                    tag.page = Convert.ToInt16(keyWord[1]);
                    DocId.Add(tag);
                }

                var q = (from doc in DocId
                         join print in db.OS_Recieve_DocLineWeigh_GroupPrints on new { OS_Recieve_DocLineId = doc.DocId , PageSplit = doc.page } equals new { print.OS_Recieve_DocLineId , print.PageSplit } into dd
                         from d1 in dd.DefaultIfEmpty()
                         join rec in db.OS_Recieve_DocLines on d1.OS_Recieve_DocLineId equals rec.Id into cc
                         from c1 in cc.DefaultIfEmpty()
                         join log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs on new { c1.PurchaseOrderId, c1.PurchaseOrderLine } equals new { log.PurchaseOrderId, log.PurchaseOrderLine } into aa
                         from a1 in aa.DefaultIfEmpty()
                         join order in db.DUMPDATA_SAP_ProductionOrderHeaders on a1.ProductionOrderID equals order.ProductionOrderID into bb
                         from b1 in bb.DefaultIfEmpty()
                         where /*x.DocId == DocId[0].DocId && x.pa && */(b1 != null && b1.MainOrder == true)
                         select new
                         {
                             DocId = c1.DocId.ToString() + " / " + d1.PageSplit,
                             ProductionOrderID = b1.ProductionOrderID,
                             WO = b1.WO,
                             SpecId = b1.ProductSpecificationID,
                             ProductText = b1.ProductText,
                             PlanedQty = d1.PageQty
                         }).ToList();

                //var q = (from x in db.OS_Recieve_DocLines
                //         join log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs on new { x.PurchaseOrderId, x.PurchaseOrderLine } equals new { log.PurchaseOrderId, log.PurchaseOrderLine } into aa
                //         from a1 in aa.DefaultIfEmpty()
                //         join order in db.DUMPDATA_SAP_ProductionOrderHeaders on a1.ProductionOrderID equals order.ProductionOrderID into bb
                //         from b1 in bb.DefaultIfEmpty()
                //         where DocId.Contains(x.DocId) && (b1 != null && b1.MainOrder == true)
                //         select new
                //         {
                //             DocId = x.DocId,
                //             ProductionOrderID = b1.ProductionOrderID,
                //             WO = b1.WO,
                //             SpecId = b1.ProductSpecificationID,
                //             ProductText = b1.ProductText,
                //             PlanedQty = b1.PlanedQty
                //        }).ToList();



                List<Int64> ProductionOrderID = new List<Int64>();
                foreach (var item in q)
                {
                    ProductionOrderID.Add(Convert.ToInt64(item.ProductionOrderID));
                }

                var r = (from g in db.DUMPDATA_SAP_ProductionTaskMaterialConfirms
                         where ProductionOrderID.Contains(g.ProductionOrderID) && (g.ResourceText != "" || g.ResourceText != "Not Assigned") && (g.OperationTypeText == "Make" || g.OperationTypeText == "Check")
                         select new
                         {
                             ProductionOrderID = g.ProductionOrderID,
                             ResourceID = g.ResourceID,
                             ResourceText = g.ResourceText,
                             TaskID = g.TaskID
                         }).GroupBy(g => new { g.ProductionOrderID, g.ResourceID, g.ResourceText, g.TaskID })
                         .Select(g => new
                         {
                             ProductionOrderID = g.Key.ProductionOrderID,
                             ResourceID = g.Key.ResourceID,
                             ResourceText = g.Key.ResourceText,
                             TaskID = g.Key.TaskID
                         }).ToList();

                var data = (from x in q
                            select new
                            {
                                DocId = x.DocId,
                                ProductionOrderID = x.ProductionOrderID,
                                WO = x.WO,
                                SpecId = x.SpecId,
                                ProductText = x.ProductText,
                                PlanedQty = x.PlanedQty,
                                TaskList = r.Where(y => y.ProductionOrderID == x.ProductionOrderID).ToList()
                            }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Issue_TagTask_OrderID")]
        public IActionResult Issue_TagTask_OrderID(string OrderID)
        {
            try
            {
                List<tagIssue> DocId = new List<tagIssue>();
                
                string[] keyWord = OrderID.Split('-');
                tagIssue tag = new tagIssue();
                tag.DocId = Convert.ToInt64(keyWord[0]);
                tag.page = Convert.ToInt16(keyWord[1]);
                DocId.Add(tag);

                var q = (from print in db.OS_Recieve_DocLineWeigh_GroupPrints                    
                         join rec in db.OS_Recieve_DocLines on print.OS_Recieve_DocLineId equals rec.Id into cc
                         from c1 in cc.DefaultIfEmpty()
                         join log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs on new { c1.PurchaseOrderId, c1.PurchaseOrderLine } equals new { log.PurchaseOrderId, log.PurchaseOrderLine } into aa
                         from a1 in aa.DefaultIfEmpty()
                         join order in db.DUMPDATA_SAP_ProductionOrderHeaders on a1.ProductionOrderID equals order.ProductionOrderID into bb
                         from b1 in bb.DefaultIfEmpty()
                         where print.OS_Recieve_DocLine.DocId == DocId[0].DocId && print.PageSplit == DocId[0].page && (b1 != null && b1.MainOrder == true)
                         select new
                         {
                             DocId = c1.DocId.ToString() + " / " + print.PageSplit,
                             ProductionOrderID = b1.ProductionOrderID,
                             WO = b1.WO,
                             SpecId = b1.ProductSpecificationID,
                             ProductText = b1.ProductText,
                             PlanedQty = print.PageQty
                         }).ToList();

                List<Int64> ProductionOrderID = new List<Int64>();
                foreach (var item in q)
                {
                    ProductionOrderID.Add(Convert.ToInt64(item.ProductionOrderID));
                }

                var r = (from g in db.DUMPDATA_SAP_ProductionTaskMaterialConfirms
                         where ProductionOrderID.Contains(g.ProductionOrderID) && (g.ResourceText != "" || g.ResourceText != "Not Assigned") && (g.OperationTypeText == "Make" || g.OperationTypeText == "Check")
                         select new
                         {
                             ProductionOrderID = g.ProductionOrderID,
                             ResourceID = g.ResourceID,
                             ResourceText = g.ResourceText,
                             TaskID = g.TaskID
                         }).GroupBy(g => new { g.ProductionOrderID, g.ResourceID, g.ResourceText, g.TaskID })
                         .Select(g => new
                         {
                             ProductionOrderID = g.Key.ProductionOrderID,
                             ResourceID = g.Key.ResourceID,
                             ResourceText = g.Key.ResourceText,
                             TaskID = g.Key.TaskID
                         }).ToList();

                var data = (from x in q
                            select new
                            {
                                DocId = x.DocId,
                                ProductionOrderID = x.ProductionOrderID,
                                WO = x.WO,
                                SpecId = x.SpecId,
                                ProductText = x.ProductText,
                                PlanedQty = x.PlanedQty,
                                TaskList = r.Where(y => y.ProductionOrderID == x.ProductionOrderID).ToList()
                            }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Issue_TagTask_WorkOrder")]
        public IActionResult Issue_TagTask_WorkOrder(string WorkOrder)
        {
            try
            {
                var q = (from order in db.DUMPDATA_SAP_ProductionOrderHeaders 
                         where  order.WO == WorkOrder && order.MainOrder == true
                         select new
                         {
                             DocId = "Re Print (ยอด Planed)",
                             ProductionOrderID = order.ProductionOrderID,
                             WO = order.WO,
                             SpecId = order.ProductSpecificationID,
                             ProductText = order.ProductText,
                             PlanedQty = order.PlanedQty
                         }).ToList();

                List<Int64> ProductionOrderID = new List<Int64>();
                foreach (var item in q)
                {
                    ProductionOrderID.Add(Convert.ToInt64(item.ProductionOrderID));
                }

                var r = (from g in db.DUMPDATA_SAP_ProductionTaskMaterialConfirms
                         where ProductionOrderID.Contains(g.ProductionOrderID) && (g.ResourceText != "" || g.ResourceText != "Not Assigned") && (g.OperationTypeText == "Make" || g.OperationTypeText == "Check")
                         select new
                         {
                             ProductionOrderID = g.ProductionOrderID,
                             ResourceID = g.ResourceID,
                             ResourceText = g.ResourceText,
                             TaskID = g.TaskID
                         }).GroupBy(g => new { g.ProductionOrderID, g.ResourceID, g.ResourceText, g.TaskID })
                         .Select(g => new
                         {
                             ProductionOrderID = g.Key.ProductionOrderID,
                             ResourceID = g.Key.ResourceID,
                             ResourceText = g.Key.ResourceText,
                             TaskID = g.Key.TaskID
                         }).ToList();

                var data = (from x in q
                            select new
                            {
                                DocId = x.DocId,
                                ProductionOrderID = x.ProductionOrderID,
                                WO = x.WO,
                                SpecId = x.SpecId,
                                ProductText = x.ProductText,
                                PlanedQty = x.PlanedQty,
                                TaskList = r.Where(y => y.ProductionOrderID == x.ProductionOrderID).ToList()
                            }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        //[HttpGet("GetOs_StockOnhand")]
        //public IActionResult GetOs_StockOnhand()
        //{
        //    try
        //    {
        //        var zone = db.OS_ReceiveLocations.GroupBy(x => x.Zone)
        //               .Select(y => y.Key)
        //               .ToList();

        //        var onhand = (from x in db.OS_ReceiveLocations
        //                 select new 
        //                 {
        //                     Zone = x.Zone,
        //                     Location = x.Location,
        //                     BookSlot = (db.OS_Recieve_DocLineWeigh_GroupPrints
        //                                .Where(y => (y.Zone == x.Zone && y.Location == x.Location) && (y.ReceiveDate == null && y.IssueDate == null))
        //                                .Select(y => new { y.OS_Recieve_DocLine.DocId ,
        //                                                   y.PageSplit,y.PageMax,
        //                                                   y.OS_Recieve_DocLine.OS_Recieve_DocHeader.ShortName,
        //                                                   y.OS_Recieve_DocLine.PurchaseOrderId,
        //                                                   y.OS_Recieve_DocLine.ItemDescription,
        //                                                   y.OS_Recieve_DocLine.Ext_ProductionOrder,
        //                                                   y.OS_Recieve_DocLine.SendToLine,
        //                                                   y.PageQty,
        //                                                   y.SumLastPage
        //                                })).ToList(),
        //                     OnhandSlot = (db.OS_Recieve_DocLineWeigh_GroupPrints
        //                                  .Where(y => (y.Zone == x.Zone && y.Location == x.Location) && (y.ReceiveDate != null && y.IssueDate == null))
        //                                  .Select(y => new { y.OS_Recieve_DocLine.DocId,
        //                                                     y.PageSplit,
        //                                                     y.PageMax,
        //                                                     y.OS_Recieve_DocLine.OS_Recieve_DocHeader.ShortName,
        //                                                     y.OS_Recieve_DocLine.PurchaseOrderId,
        //                                                     y.OS_Recieve_DocLine.ItemDescription,
        //                                                     y.OS_Recieve_DocLine.Ext_ProductionOrder,
        //                                                     y.OS_Recieve_DocLine.SendToLine,
        //                                                     y.PageQty,
        //                                                     y.SumLastPage
        //                                  })).ToList(),
        //                 }).ToList();

        //        var q = (from x in zone
        //                 select new
        //                 {
        //                     zone = x,
        //                     slotOnhand = onhand.Where(y => y.Zone == x).Select( y => y).ToList()
        //                 }).ToList();

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(q);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex.Message);
        //    }
        //}


        [HttpGet("View_StockOnhand_Sum")]
        public IActionResult View_StockOnhand_Sum()
        {
            try
            {
                List<onhand> union = new List<onhand>();

                //{ 0 = งานขาด/งานหาย , 1 = ส่งงาน , 2 = ส่งงานเกิน , 3 = ส่งงาน NG , 4 = คืนงาน}

                var beforeWeight = (from x in db.OS_Recieve_DocLines
                                    where x.OS_Recieve_DocLineWeigh_GroupPrints.Count == 0 && x.DocLineStatus == 1
                                    select new onhand
                                    {
                                        DocLineType = x.DocLineType,
                                        DocLineTypeName = (x.DocLineType == 0 ? "งานขาด" :
                                                           x.DocLineType == 1 ? "ส่งงาน" :
                                                           x.DocLineType == 2 ? "ส่งงานเกิน" :
                                                           x.DocLineType == 3 ? "ส่งงาน NG" :
                                                           x.DocLineType == 4 ? "คืนงาน" : ""),
                                        Status = 1,
                                        StatusName = "รอชั่ง นน.",
                                        Zone = "",
                                        location = "",
                                        DocOriginId = x.Id,
                                        DocId = x.DocId,
                                        ShortName = x.OS_Recieve_DocHeader.ShortName,
                                        Page = "",
                                        PurchaseOrderId = x.PurchaseOrderId,
                                        ItemCust = x.ItemForCustomer,
                                        ItemId = x.ItemId,
                                        ItemDescription = x.ItemDescription,
                                        Ext_ProductionOrder = x.Ext_ProductionOrder,
                                        SendToLine = "",
                                        DeliveryDate = x.OS_Recieve_DocHeader.ReceiveDate,
                                        ReceiveDate = null,
                                        IssueDate = null,
                                        Qty = x.DeliveredQty,
                                        SumLastPage = ""
                                    }).ToList();

                var onhand = (from x in db.OS_Recieve_DocLineWeigh_GroupPrints
                              where (x.ReceiveDate == null && x.IssueDate == null) || (x.ReceiveDate != null && x.IssueDate == null) && x.OS_Recieve_DocLine.DocLineStatus != 1 && x.OS_Recieve_DocLine.DocLineStatus != 0
                              select new onhand
                              {
                                  DocLineType = x.OS_Recieve_DocLine.DocLineType,
                                  DocLineTypeName = (x.OS_Recieve_DocLine.DocLineType == 0 ? "งานขาด" :
                                                     x.OS_Recieve_DocLine.DocLineType == 1 ? "ส่งงาน" :
                                                     x.OS_Recieve_DocLine.DocLineType == 2 ? "ส่งงานเกิน" :
                                                     x.OS_Recieve_DocLine.DocLineType == 3 ? "ส่งงาน NG" :
                                                     x.OS_Recieve_DocLine.DocLineType == 4 ? "คืนงาน" : ""),
                                  Status = ((x.ReceiveDate == null && x.IssueDate == null) ? 2 :
                                             (x.ReceiveDate != null && x.IssueDate == null) ? 3 : 0),
                                  StatusName = ((x.ReceiveDate == null && x.IssueDate == null) ? "จอง" :
                                             (x.ReceiveDate != null && x.IssueDate == null) ? "รับเข้า" : ""),
                                  Zone = x.Zone,
                                  location = x.Location,
                                  DocOriginId = x.OS_Recieve_DocLine.Id,
                                  DocId = x.OS_Recieve_DocLine.DocId,
                                  ShortName = x.OS_Recieve_DocLine.OS_Recieve_DocHeader.ShortName,
                                  Page = x.PageSplit + "/" + x.PageMax,
                                  PurchaseOrderId = x.OS_Recieve_DocLine.PurchaseOrderId,
                                  ItemCust = x.OS_Recieve_DocLine.ItemForCustomer,
                                  ItemId = x.OS_Recieve_DocLine.ItemId,
                                  ItemDescription = x.OS_Recieve_DocLine.ItemDescription,
                                  Ext_ProductionOrder = x.OS_Recieve_DocLine.Ext_ProductionOrder,
                                  SendToLine = x.OS_Recieve_DocLine.SendToLine,
                                  DeliveryDate = x.OS_Recieve_DocLine.OS_Recieve_DocHeader.ReceiveDate,
                                  ReceiveDate = x.ReceiveDate,
                                  IssueDate = x.IssueDate,
                                  Qty = x.PageQty,
                                  SumLastPage = x.SumLastPage
                              }).ToList().OrderBy(x => x.Zone);

                foreach (var item in beforeWeight)
                {
                    union.Add(item);
                }
                foreach (var item in onhand)
                {
                    union.Add(item);
                }

                var listDocId = union.GroupBy(x => x.DocOriginId).Select(x => x.Key).ToList();

                var processControl = (from x in db.OS_Recieve_ProcessControl_Line
                                      where x.OS_Recieve_ProcessControl_Header.DocStatus != 0 && listDocId.Contains(x.OS_Recieve_DocLineId)
                                      select new
                                      {
                                          DocOriginId = x.OS_Recieve_DocLineId,
                                          ProcessControlDocId = x.OS_Recieve_ProcessControl_Header.DocId,
                                          ProcessControlStatus = (x.OS_Recieve_ProcessControl_Header.DocStatus != 4 ? 0 : 1), // 0 = ไม่พร้อมจ่าย , 1 = พร้อมจ่าย
                                          Notification = (db.DUMPDATA_SAP_Notification_NotReleaseds.Where(y => y.NotificationId == x.OS_Recieve_ProcessControl_Header.DocId).Count() > 0 ? 0 : 1)
                                      }).ToList();

                var q = (from x in union
                         join y in processControl on x.DocOriginId equals y.DocOriginId into y2
                         from z in y2.DefaultIfEmpty()
                         select new
                         {
                             DocLineType = x.DocLineType,
                             DocLineTypeName = x.DocLineTypeName,
                             Status = x.Status,
                             StatusName = x.StatusName,                      
                             ItemCust = x.ItemCust,
                             ItemId = x.ItemId,
                             ItemDescription = x.ItemDescription,
                             Qty = x.Qty,                        
                             IssueStatus = ((z != null ? z.ProcessControlStatus : 0) == 1 && (z != null ? z.Notification : 0) == 1 ? 1 : 0),
                             IssueStatusName = ((z != null ? z.ProcessControlStatus : 0) == 1 && (z != null ? z.Notification : 0) == 1 ? "พร้อมจ่ายออก" : "")
                         }).GroupBy(s => new { s.DocLineType, s.DocLineTypeName, s.Status, s.StatusName, s.ItemCust, s.ItemId, s.ItemDescription, s.IssueStatus, s.IssueStatusName })
                         .Select(g => 
                         new {
                             DocLineType= g.Key.DocLineType,
                             DocLineTypeName = g.Key.DocLineTypeName,
                             Status = g.Key.Status,
                             StatusName = g.Key.StatusName,
                             ItemCust = g.Key.ItemCust,
                             ItemId = g.Key.ItemId,
                             ItemDescription = g.Key.ItemDescription,
                             qty = g.Sum( x=> x.Qty),
                             IssueStatus = g.Key.IssueStatus,
                             IssueStatusName = g.Key.IssueStatusName,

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

        [HttpGet("View_StockOnhand_Detail")]
        public IActionResult View_StockOnhand_Detail()
        {
            try
            {
                List<onhand> union = new List<onhand>();

                //{ 0 = งานขาด/งานหาย , 1 = ส่งงาน , 2 = ส่งงานเกิน , 3 = ส่งงาน NG , 4 = คืนงาน}

                //ก่อนชั่ง
                var beforeWeight = (from x in db.OS_Recieve_DocLines
                                    where x.OS_Recieve_DocLineWeigh_GroupPrints.Count == 0 && x.DocLineStatus == 1 && ( x.DocLineType == 1 || x.DocLineType == 3)
                                    select new onhand
                                    {
                                        DocLineType = x.DocLineType,
                                        DocLineTypeName = (x.DocLineType == 0 ? "งานขาด" :
                                                           x.DocLineType == 1 ? "ส่งงาน" :
                                                           x.DocLineType == 2 ? "ส่งงานเกิน" :
                                                           x.DocLineType == 3 ? "ส่งงาน NG" :
                                                           x.DocLineType == 4 ? "คืนงาน" : ""),
                                        Status = 1,
                                        StatusName = "รอชั่ง นน.",
                                        Zone = "",
                                        location = "",
                                        DocOriginId = x.Id,
                                        DocId = x.DocId,
                                        ShortName = x.OS_Recieve_DocHeader.ShortName,
                                        Page = "",
                                        PurchaseOrderId = x.PurchaseOrderId,
                                        ItemCust = x.ItemForCustomer,
                                        ItemId = x.ItemId,
                                        ItemDescription = x.ItemDescription,
                                        Ext_ProductionOrder = x.Ext_ProductionOrder,
                                        SendToLine = "",
                                        DeliveryDate = x.OS_Recieve_DocHeader.ReceiveDate,
                                        ReceiveDate = null,
                                        IssueDate = null,
                                        Qty = x.DeliveredQty,
                                        SumLastPage = ""
                                    }).ToList();

                //เข้า Stock
                var onhand = (from x in db.OS_Recieve_DocLineWeigh_GroupPrints
                              where (x.ReceiveDate == null && x.IssueDate == null) || (x.ReceiveDate != null && x.IssueDate == null) && x.OS_Recieve_DocLine.DocLineStatus != 1 && x.OS_Recieve_DocLine.DocLineStatus != 0
                              select new onhand
                              {
                                  DocLineType = x.OS_Recieve_DocLine.DocLineType,
                                  DocLineTypeName = (x.OS_Recieve_DocLine.DocLineType == 0 ? "งานขาด" :
                                                     x.OS_Recieve_DocLine.DocLineType == 1 ? "ส่งงาน" :
                                                     x.OS_Recieve_DocLine.DocLineType == 2 ? "ส่งงานเกิน" :
                                                     x.OS_Recieve_DocLine.DocLineType == 3 ? "ส่งงาน NG" :
                                                     x.OS_Recieve_DocLine.DocLineType == 4 ? "คืนงาน" : ""),
                                  Status = ((x.ReceiveDate == null && x.IssueDate == null) ? 2 :
                                             (x.ReceiveDate != null && x.IssueDate == null) ? 3 : 0),
                                  StatusName = ((x.ReceiveDate == null && x.IssueDate == null) ? "จอง" :
                                             (x.ReceiveDate != null && x.IssueDate == null) ? "รับเข้า" : ""),
                                  Zone = x.Zone,
                                  location = x.Location,
                                  DocOriginId = x.OS_Recieve_DocLine.Id,
                                  DocId = x.OS_Recieve_DocLine.DocId,
                                  ShortName = x.OS_Recieve_DocLine.OS_Recieve_DocHeader.ShortName,
                                  Page = x.PageSplit + "/" + x.PageMax,
                                  PurchaseOrderId = x.OS_Recieve_DocLine.PurchaseOrderId,
                                  ItemCust = x.OS_Recieve_DocLine.ItemForCustomer,
                                  ItemId = x.OS_Recieve_DocLine.ItemId,
                                  ItemDescription = x.OS_Recieve_DocLine.ItemDescription,
                                  Ext_ProductionOrder = x.OS_Recieve_DocLine.Ext_ProductionOrder,
                                  SendToLine = x.OS_Recieve_DocLine.SendToLine,
                                  DeliveryDate = x.OS_Recieve_DocLine.OS_Recieve_DocHeader.ReceiveDate,
                                  ReceiveDate = x.ReceiveDate,
                                  IssueDate = x.IssueDate,
                                  Qty = x.PageQty,
                                  SumLastPage = x.SumLastPage
                              }).ToList().OrderBy(x => x.Zone);

                foreach (var item in beforeWeight)
                {
                    union.Add(item);
                }
                foreach (var item in onhand)
                {
                    union.Add(item);
                }

                var listDocId = union.GroupBy(x => x.DocOriginId).Select(x =>  x.Key ).ToList();

                var processControl = (from x in db.OS_Recieve_ProcessControl_Line
                                      where x.OS_Recieve_ProcessControl_Header.DocStatus != 0 && listDocId.Contains(x.OS_Recieve_DocLineId)
                                      select new
                                      {
                                          DocOriginId = x.OS_Recieve_DocLineId,
                                          ProcessControlDocId = x.OS_Recieve_ProcessControl_Header.DocId,
                                          ProcessControlStatus = (x.OS_Recieve_ProcessControl_Header.DocStatus != 4 ? 0 :1), // 0 = ไม่พร้อมจ่าย , 1 = พร้อมจ่าย
                                          Notification = (db.DUMPDATA_SAP_Notification_NotReleaseds.Where(y=>y.NotificationId == x.OS_Recieve_ProcessControl_Header.DocId).Count() > 0 ? 0 : 1)
                                      }).ToList();

                var q = (from x in union
                         join y in processControl on x.DocOriginId equals y.DocOriginId into y2
                         from z in y2.DefaultIfEmpty()
                         select new
                         {
                             DocLineType = x.DocLineType,
                             DocLineTypeName = x.DocLineTypeName,
                             Status = x.Status,
                             StatusName = x.StatusName,
                             Zone = x.Zone,
                             location = x.location,
                             DocOriginId = x.DocOriginId,
                             DocId = x.DocId,
                             ShortName = x.ShortName,
                             Page = x.Page,
                             PurchaseOrderId = x.PurchaseOrderId,
                             ItemCust = x.ItemCust,
                             ItemId = x.ItemId,
                             ItemDescription = x.ItemDescription,
                             Ext_ProductionOrder = x.Ext_ProductionOrder,
                             SendToLine = x.SendToLine,
                             DeliveryDate = x.DeliveryDate,
                             ReceiveDate = x.ReceiveDate,
                             IssueDate = x.IssueDate,
                             Qty = x.Qty,
                             SumLastPage = x.SumLastPage,
                             ProcessControlDocId = (z != null ? z.ProcessControlDocId : ""),
                             ProcessControlStatus = (z != null ? z.ProcessControlStatus : 0),
                             Notification = (z != null ? z.Notification : 0),
                             //IssueStatus = ((z != null ? z.ProcessControlStatus : 0) == 1 && (z != null ? z.Notification : 0) == 1 ? 1 :0),
                             //IssueStatusName = ((z != null ? z.ProcessControlStatus : 0) == 1 && (z != null ? z.Notification : 0) == 1 ? "พร้อมจ่ายออก" : "")
                             IssueStatus = ((z != null ? z.ProcessControlStatus : 0) == 1 && (z != null ? z.Notification : 0) == 1 ? 1 : 1),
                             IssueStatusName = ((z != null ? z.ProcessControlStatus : 0) == 1 && (z != null ? z.Notification : 0) == 1 ? "พร้อมจ่ายออก (Recieved)" : "พร้อมจ่ายออก (?)")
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

        //[HttpGet("OverView_StockOnhand_OS_In_Location")]
        //public IActionResult OverView_StockOnhand_OS_In_Location()
        //{
        //    try
        //    {
        //        List<onhand> union = new List<onhand>();

        //        //{ 0 = งานขาด/งานหาย , 1 = ส่งงาน , 2 = ส่งงานเกิน , 3 = ส่งงาน NG , 4 = คืนงาน}

        //        var beforeWeight = (from x in db.OS_Recieve_DocLines
        //                            where x.OS_Recieve_DocLineWeigh_GroupPrints.Count == 0 && x.DocLineStatus == 1 && (x.DocLineType == 1 || x.DocLineType == 3)
        //                            select new onhand
        //                            {
        //                                DocLineType = x.DocLineType,
        //                                DocLineTypeName = (x.DocLineType == 0 ? "งานขาด" :
        //                                                   x.DocLineType == 1 ? "ส่งงาน" :
        //                                                   x.DocLineType == 2 ? "ส่งงานเกิน" :
        //                                                   x.DocLineType == 3 ? "ส่งงาน NG" :
        //                                                   x.DocLineType == 4 ? "คืนงาน" : ""),
        //                                Status = 1,
        //                                StatusName = "รอชั่ง นน.",
        //                                Zone = "",
        //                                location = "",
        //                                DocOriginId = x.Id,
        //                                DocId = x.DocId,
        //                                ShortName = x.OS_Recieve_DocHeader.ShortName,
        //                                Page = "",
        //                                PurchaseOrderId = x.PurchaseOrderId,
        //                                ItemCust = x.ItemForCustomer,
        //                                ItemId = x.ItemId,
        //                                ItemDescription = x.ItemDescription,
        //                                Ext_ProductionOrder = x.Ext_ProductionOrder,
        //                                SendToLine = "",
        //                                DeliveryDate = x.OS_Recieve_DocHeader.ReceiveDate,
        //                                ReceiveDate = null,
        //                                IssueDate = null,
        //                                Qty = x.DeliveredQty,
        //                                SumLastPage = ""
        //                            }).ToList();

        //        var onhand = (from x in db.OS_Recieve_DocLineWeigh_GroupPrints
        //                      where (x.ReceiveDate == null && x.IssueDate == null) || (x.ReceiveDate != null && x.IssueDate == null) && x.OS_Recieve_DocLine.DocLineStatus != 1 && x.OS_Recieve_DocLine.DocLineStatus != 0
        //                      select new onhand
        //                      {
        //                          DocLineType = x.OS_Recieve_DocLine.DocLineType,
        //                          DocLineTypeName = (x.OS_Recieve_DocLine.DocLineType == 0 ? "งานขาด" :
        //                                             x.OS_Recieve_DocLine.DocLineType == 1 ? "ส่งงาน" :
        //                                             x.OS_Recieve_DocLine.DocLineType == 2 ? "ส่งงานเกิน" :
        //                                             x.OS_Recieve_DocLine.DocLineType == 3 ? "ส่งงาน NG" :
        //                                             x.OS_Recieve_DocLine.DocLineType == 4 ? "คืนงาน" : ""),
        //                          Status = ((x.ReceiveDate == null && x.IssueDate == null) ? 2 :
        //                                     (x.ReceiveDate != null && x.IssueDate == null) ? 3 : 0),
        //                          StatusName = ((x.ReceiveDate == null && x.IssueDate == null) ? "จอง" :
        //                                     (x.ReceiveDate != null && x.IssueDate == null) ? "รับเข้า" : ""),
        //                          Zone = x.Zone,
        //                          location = x.Location,
        //                          DocOriginId = x.OS_Recieve_DocLine.Id,
        //                          DocId = x.OS_Recieve_DocLine.DocId,
        //                          ShortName = x.OS_Recieve_DocLine.OS_Recieve_DocHeader.ShortName,
        //                          Page = x.PageSplit + "/" + x.PageMax,
        //                          PurchaseOrderId = x.OS_Recieve_DocLine.PurchaseOrderId,
        //                          ItemCust = x.OS_Recieve_DocLine.ItemForCustomer,
        //                          ItemId = x.OS_Recieve_DocLine.ItemId,
        //                          ItemDescription = x.OS_Recieve_DocLine.ItemDescription,
        //                          Ext_ProductionOrder = x.OS_Recieve_DocLine.Ext_ProductionOrder,
        //                          SendToLine = x.OS_Recieve_DocLine.SendToLine,
        //                          DeliveryDate = x.OS_Recieve_DocLine.OS_Recieve_DocHeader.ReceiveDate,
        //                          ReceiveDate = x.ReceiveDate,
        //                          IssueDate = x.IssueDate,
        //                          Qty = x.PageQty,
        //                          SumLastPage = x.SumLastPage
        //                      }).ToList().OrderBy(x => x.Zone);

        //        foreach (var item in beforeWeight)
        //        {
        //            union.Add(item);
        //        }
        //        foreach (var item in onhand)
        //        {
        //            union.Add(item);
        //        }

        //        var listDocId = union.GroupBy(x => x.DocOriginId).Select(x => x.Key).ToList();

        //        var processControl = (from x in db.OS_Recieve_ProcessControl_Line
        //                              where x.OS_Recieve_ProcessControl_Header.DocStatus != 0 && listDocId.Contains(x.OS_Recieve_DocLineId)
        //                              select new
        //                              {
        //                                  DocOriginId = x.OS_Recieve_DocLineId,
        //                                  ProcessControlDocId = x.OS_Recieve_ProcessControl_Header.DocId,
        //                                  ProcessControlStatus = (x.OS_Recieve_ProcessControl_Header.DocStatus != 4 ? 0 : 1), // 0 = ไม่พร้อมจ่าย , 1 = พร้อมจ่าย
        //                                  Notification = (db.DUMPDATA_SAP_Notification_NotReleaseds.Where(y => y.NotificationId == x.OS_Recieve_ProcessControl_Header.DocId).Count() > 0 ? 0 : 1)
        //                              }).ToList();

        //        var q = (from x in union
        //                 join y in processControl on x.DocOriginId equals y.DocOriginId into y2
        //                 from z in y2.DefaultIfEmpty()
        //                 select new
        //                 {
        //                     DocLineType = x.DocLineType,
        //                     DocLineTypeName = x.DocLineTypeName,
        //                     Status = x.Status,
        //                     StatusName = x.StatusName,
        //                     Zone = x.Zone,
        //                     location = x.location,
        //                     DocOriginId = x.DocOriginId,
        //                     DocId = x.DocId,
        //                     ShortName = x.ShortName,
        //                     Page = x.Page,
        //                     PurchaseOrderId = x.PurchaseOrderId,
        //                     ItemCust = x.ItemCust,
        //                     ItemId = x.ItemId,
        //                     ItemDescription = x.ItemDescription,
        //                     Ext_ProductionOrder = x.Ext_ProductionOrder,
        //                     SendToLine = x.SendToLine,
        //                     DeliveryDate = x.DeliveryDate,
        //                     ReceiveDate = x.ReceiveDate,
        //                     IssueDate = x.IssueDate,
        //                     Qty = x.Qty,
        //                     SumLastPage = x.SumLastPage,
        //                     ProcessControlDocId = (z != null ? z.ProcessControlDocId : ""),
        //                     ProcessControlStatus = (z != null ? z.ProcessControlStatus : 0),
        //                     Notification = (z != null ? z.Notification : 0),
        //                     IssueStatus = ((z != null ? z.ProcessControlStatus : 0) == 1 && (z != null ? z.Notification : 0) == 1 ? 1 : 0),
        //                     IssueStatusName = ((z != null ? z.ProcessControlStatus : 0) == 1 && (z != null ? z.Notification : 0) == 1 ? "พร้อมจ่ายออก" : "")
        //                 }).ToList();

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(q);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex.Message);
        //    }
        //}

    }
}
