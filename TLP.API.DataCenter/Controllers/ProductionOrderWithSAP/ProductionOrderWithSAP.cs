using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.ProductionOrderWithSAP
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class ProductionOrderWithSAP : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        private readonly TLP.API.DataCenter.fnDataShopFloor fnDataShopFloor;

        public ProductionOrderWithSAP(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
            this.fnDataShopFloor = new fnDataShopFloor(db);
        }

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

        /*********************************************************************************************************/

        //[HttpGet("OverView")]
        //public IActionResult OverView()
        //{
        //    try
        //    {
        //        var q = (from x in db.DUMPDATA_SAP_ProductionOrderHeaders
        //                 where x.MainOrder == true
        //                 select new
        //                 {
        //                     ProductionOrderID = x.ProductionOrderID,
        //                     ProductionOrderStatus = x.ProductionOrderStatusText,
        //                     Ax_SO = x.SO,
        //                     Ax_WO = x.WO,
        //                     ProductSpecificationID = x.ProductSpecificationID,
        //                     Customer = db.DUMPDATA_SAP_Accounts.Where(z => z.AccountId == (db.DUMPDATA_SAP_ProductDatas.Where(y => y.ProductId == x.ProductID).Select(y => y.ProductCust).First())).Select(z => z.ShortName).First(),
        //                     ProductID = x.ProductID,
        //                     ProductText = x.ProductText,
        //                     EarliestEnd = x.EarliestEnd.Value,
        //                     strEarliesEnd = x.EarliestEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.EarliestEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.EarliestEnd.Value.Year 
        //                                     + " " + x.EarliestEnd.Value.Hour.ToString().PadLeft(2,'0') +":"+ x.EarliestEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.EarliestEnd.Value.Second.ToString().PadLeft(2, '0'),
        //                     RequestedEnd = x.RequestedEnd.Value,
        //                     strRequestedEnd = x.RequestedEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.RequestedEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.RequestedEnd.Value.Year
        //                                     + " " + x.RequestedEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.RequestedEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.RequestedEnd.Value.Second.ToString().PadLeft(2, '0'),
        //                     PlanedQty = x.PlanedQty,

        //                     SM_ProductionOrderID = x.ProductionOrderID_SM,
        //                     SM_ConsumtionMatStatus = x.SM_ConsumtionMatStatus,
        //                     SM_Fullfill = x.SM_Fullfill,
        //                     AS_ConsumtionMatStatus = x.AS_ConsumtionMatStatus,

        //                     OsGroup = String.Join(", ", db.DUMPDATA_SAP_Accounts.Where(z=> db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(y => y.ProductionOrderID == x.ProductionOrderID).Select(y => y.AccountId).Contains(z.AccountId)).Select(z=>z.ShortName)),

        //                     OsOderSum = db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(y => y.ProductionOrderID == x.ProductionOrderID).Sum(y=>y.OderQty),

        //                     _5000_StatusFinished = x._5000_StatusFinished,
        //                     _5000_ConfirmQty = x._5000_ConfirmQty,
        //                     _5500_StatusFinished = x._5500_StatusFinished,
        //                     _5500_ConfirmQty = x._5500_ConfirmQty,
        //                     _7000_StatusFinished = x._7000_StatusFinished,
        //                     _7000_ConfirmQty = x._7000_ConfirmQty,
        //                     _7100_StatusFinished = x._7100_StatusFinished,
        //                     _7100_ConfirmQty = x._7100_ConfirmQty,
        //                     _7200_StatusFinished = x._7200_StatusFinished,
        //                     _7200_ConfirmQty = x._7200_ConfirmQty,
        //                     _8000_StatusFinished = x._8000_StatusFinished,
        //                     _8000_ConfirmQty = x._8000_ConfirmQty,
        //                     _8900_StatusFinished = x._8900_StatusFinished,
        //                     _8900_ConfirmQty = x._8900_ConfirmQty,
        //                     _9000_StatusFinished = x._9000_StatusFinished,
        //                     _9000_ConfirmQty = x._9000_ConfirmQty,

        //                     FullfillQty = x.FullfillQty,
        //                     OpenQty = x.OpenQty,
        //                 }).ToList().OrderBy(x => x.EarliestEnd);

        //        List<Int64> listProductionOrderID;
        //        List<Int64?> listSMProductionOrderID;
        //        listProductionOrderID = new List<Int64>(q.GroupBy(x => x.ProductionOrderID).Select(x => x.Key).ToList());
        //        listSMProductionOrderID = new List<Int64?>(q.Where(x => x.SM_ProductionOrderID != null).GroupBy(x => (Int64?)x.SM_ProductionOrderID).Select(x => x.Key).ToList());

        //        var receive = (from po_log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs

        //                       join rec in db.OS_Recieve_DocLines on new { po_log.PurchaseOrderId, po_log.PurchaseOrderLine } equals new { rec.PurchaseOrderId, rec.PurchaseOrderLine } into aa
        //                       from a1 in aa.DefaultIfEmpty()

        //                       join recgp in db.OS_Recieve_DocLineWeigh_GroupPrints on a1.Id equals recgp.OS_Recieve_DocLineId into bb
        //                       from b1 in bb.DefaultIfEmpty()

        //                       join pcl in db.OS_Recieve_ProcessControl_Line on a1.Id equals pcl.OS_Recieve_DocLineId into cc
        //                       from c1 in cc.DefaultIfEmpty()

        //                       join noti in db.DUMPDATA_SAP_Notification_NotReleaseds on c1.OS_Recieve_DocLine.DocId.ToString() equals noti.DocId into dd
        //                       from d1 in dd.DefaultIfEmpty()

        //                       where listProductionOrderID.Contains(po_log.ProductionOrderID) && a1.DocLineStatus != 0 && c1.OS_Recieve_ProcessControl_Header.DocStatus != 0
        //                       select new
        //                       {
        //                           ProductionOrderID = po_log.ProductionOrderID,
        //                           OS_Recieve_DocLineId = a1.DocId,
        //                           //AdjustQty = (a1 == null ? 0 : (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0)),                                
        //                           //AdjustQty = (a1 == null ? 0 : c1 == null ? (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0) : ((a1.DocLineType == 0 || a1.DocLineType == 4) && c1.OS_Recieve_ProcessControl_Header.DocStatus == 4 ? 0 : a1.DeliveredQty)),
        //                           //AdjustQty = (a1 == null ? 0 : ((a1.DocLineType == 0 || a1.DocLineType == 4) && c1 == null ? a1.DeliveredQty : ((a1.DocLineType == 0 || a1.DocLineType == 4) && c1 != null && c1.OS_Recieve_ProcessControl_Header.DocStatus != 4 ? a1.DeliveredQty : 0))),
        //                           AdjustQty = (a1 == null ? 0 : c1 == null ? (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0) : ((a1.DocLineType == 0 || a1.DocLineType == 4) ? (c1.OS_Recieve_ProcessControl_Header.DocStatus == 7 ? 0 : a1.DeliveredQty) : 0)),
        //                           BeforeWeight = (a1 == null ? 0 : ((a1.DocLineType == 1 || a1.DocLineType == 3) && b1 == null ? a1.DeliveredQty : 0)),
        //                           StockPD = (b1 == null ? 0 : ((b1.ReceiveDate == null && b1.IssueDate == null) || (b1.ReceiveDate != null && b1.IssueDate == null) && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0)),
        //                           SendToLine = (b1 == null ? 0 : (b1.IssueDate != null && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0)),
        //                           Noti_NotReleased = (a1.DocLineType == 0 || a1.DocLineType == 4 ? 0 : (a1 != null && a1.DocLineStatus != 4 && b1 == null ? a1.DeliveredQty : (b1 == null && c1 == null ? a1.ConfirmQty : (b1 != null && c1 == null ? b1.PageQty : (b1 != null && c1 != null && c1.OS_Recieve_ProcessControl_Header.DocStatus == 4 && d1 == null ? 0 : b1.PageQty))))),

        //                       }).GroupBy(l => l.ProductionOrderID)
        //                        .Select(cl => new 
        //                        {
        //                            ProductionOrderID = cl.Key,
        //                            AdjustPoQty = cl.Sum(c => c.AdjustQty),
        //                            BeforeWeight = cl.Sum(c => c.BeforeWeight),
        //                            StockPD = cl.Sum(c => c.StockPD),
        //                            SendToLine = cl.Sum(c => c.SendToLine),

        //                            Noti_NotReleased = cl.Sum(c => c.Noti_NotReleased),
        //                        }).ToList();

        //        var po = (from po_log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs
        //                  join poremain in db.DUMPDATA_SAP_PurchaseOrderMonitorings on new { po_log.PurchaseOrderId, po_log.PurchaseOrderLine } equals new { poremain.PurchaseOrderId, poremain.PurchaseOrderLine } into aa
        //                  from a1 in aa.DefaultIfEmpty()

        //                  where listProductionOrderID.Contains(po_log.ProductionOrderID)
        //                  select new
        //                  {
        //                      ProductionOrderID = po_log.ProductionOrderID,
        //                      RecieveBefore_Month11 = po_log.RecieveBefore_Month11,
        //                      OpenQty = (a1 == null ? 0 : a1.OpenQty),                              
        //                  }).GroupBy(l => l.ProductionOrderID)
        //                  .Select(cl => new
        //                  {
        //                      ProductionOrderID = cl.Key,
        //                      RecieveBefore_Month11 = cl.Sum(c => c.RecieveBefore_Month11),
        //                      OpenQty = cl.Sum(c => c.OpenQty),
        //                  }).ToList();

        //        var product = db.DUMPDATA_SAP_ProductDatas.Select(x => x).ToList();

        //        var sendTo = db.PC_PrepareSupply_PrepareOrder_LineASs.Where(x=> listProductionOrderID.Contains(x.ProductionOrderID) && x.PP_IssueStatus == false).Select(x => new { ProductionOrderID = x.ProductionOrderID, PP_ToLine = x.PP_ToLine }).ToList();

        //        var seq = db.PD_ProductionRequestMatSEQs.Where(x => listSMProductionOrderID.Contains(x.ProductionOrderID) && x.SeqActive == true).Select(x => x).OrderByDescending(x => x.CaldateTime).ToList();

        //        var data = (from x in q
        //                    join re in receive on x.ProductionOrderID equals re.ProductionOrderID into aa
        //                    from a1 in aa.DefaultIfEmpty()
        //                    join por in po on x.ProductionOrderID equals por.ProductionOrderID into bb
        //                    from b1 in bb.DefaultIfEmpty()
        //                    join prod in product on x.ProductID equals prod.ProductId into cc
        //                    from c1 in cc.DefaultIfEmpty()
        //                    join send in sendTo on x.ProductionOrderID equals send.ProductionOrderID into dd
        //                    from d1 in dd.DefaultIfEmpty()
        //                    select new
        //                    {
        //                        ProductionOrderID = x.ProductionOrderID,
        //                        ProductionOrderStatus = x.ProductionOrderStatus,
        //                        Ax_SO = x.Ax_SO,
        //                        Ax_WO = x.Ax_WO,
        //                        ProductSpecificationID = x.ProductSpecificationID,
        //                        Customer = x.Customer,
        //                        ProductID = x.ProductID,
        //                        ProductText = x.ProductText,
        //                        ProductDetail = (c1 == null ? "" : c1.ProductDetail),
        //                        strEarliesEnd = x.strEarliesEnd,
        //                        strRequestedEnd = x.strRequestedEnd,
        //                        PlanedQty = x.PlanedQty,
        //                        SM_ProductionOrderID = x.SM_ProductionOrderID,
        //                        SM_Seq = seq.Where(y=>y.ProductionOrderID == x.SM_ProductionOrderID).Select(y=>new { SeqName = y.SeqName, CreateDate = y.CreateDate, CaldateTime = y.CaldateTime.ToString("dd/MM/yyyy"), EstimateEndDate = y.CaldateTime.AddDays(y.EstimateDays).ToString("dd/MM/yyyy") }).OrderByDescending(y=>y).FirstOrDefault(),
        //                        SM_ConsumtionMatStatus = (x.SM_ConsumtionMatStatus == 0 ? "ไม่พบ Order" : x.SM_ConsumtionMatStatus == 1 ? "ยังไม่ครบ" : "เบิกครบ"),
        //                        SM_Fullfill = x.SM_Fullfill,
        //                        AS_ConsumtionMatStatus = (x.AS_ConsumtionMatStatus == 0 ? "ไม่พบ Order" : x.AS_ConsumtionMatStatus == 1 ? "ยังไม่ครบ" : "เบิกครบ"),
        //                        OsGroup = x.OsGroup,
        //                        OsOderSum = x.OsOderSum,
        //                        AdjustPoQty = (a1 == null ? 0 : a1.AdjustPoQty),
        //                        OsRemainSum = (b1 == null ? 0 : b1.OpenQty),
        //                        Noti_NotReleased = (a1 == null ? 0 : a1.Noti_NotReleased),

        //                        BeforeWeight = (a1 == null ? 0 : a1.BeforeWeight),
        //                        StockPD = (a1 == null ? 0 : a1.StockPD),
        //                        SendToLine = ((a1 == null ? (x.AS_ConsumtionMatStatus == 2 ? x.PlanedQty : 0) : a1.SendToLine) + (b1 == null ? 0 : b1.RecieveBefore_Month11)),
        //                        PpSendToLine = (d1 == null ? "" : d1.PP_ToLine),
        //                        _5000_StatusFinished = x._5000_StatusFinished,
        //                        _5000_ConfirmQty = x._5000_ConfirmQty,
        //                        _5500_StatusFinished = x._5500_StatusFinished,
        //                        _5500_ConfirmQty = x._5500_ConfirmQty,
        //                        _7000_StatusFinished = x._7000_StatusFinished,
        //                        _7000_ConfirmQty = x._7000_ConfirmQty,
        //                        _7100_StatusFinished = x._7100_StatusFinished,
        //                        _7100_ConfirmQty = x._7100_ConfirmQty,
        //                        _7200_StatusFinished = x._7200_StatusFinished,
        //                        _7200_ConfirmQty = x._7200_ConfirmQty,
        //                        _8000_StatusFinished = x._8000_StatusFinished,
        //                        _8000_ConfirmQty = x._8000_ConfirmQty,
        //                        _8900_StatusFinished = x._8900_StatusFinished,
        //                        _8900_ConfirmQty = x._8900_ConfirmQty,
        //                        _9000_StatusFinished = x._9000_StatusFinished,
        //                        _9000_ConfirmQty = x._9000_ConfirmQty,

        //                        InLine = ((a1 == null ? (x.AS_ConsumtionMatStatus == 2 ? x.PlanedQty : 0) : a1.SendToLine) + (b1 == null ? 0 : b1.RecieveBefore_Month11)) - x.FullfillQty,
        //                        FullfillQty = x.FullfillQty,
        //                        OpenQty = x.OpenQty,
        //                    }).ToList();

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex.Message);
        //    }
        //}

        //[HttpGet("OverViewTest")]
        //public IActionResult OverViewTest()
        //{
        //    try
        //    {
        //        var q = (from x in db.DUMPDATA_SAP_ProductionOrderHeaders
        //                 where x.MainOrder == true
        //                 select new
        //                 {
        //                     ProductionOrderID = x.ProductionOrderID,
        //                     ProductionOrderStatus = x.ProductionOrderStatusText,
        //                     Ax_SO = x.SO,
        //                     Ax_WO = x.WO,
        //                     ProductSpecificationID = x.ProductSpecificationID,
        //                     Customer = db.DUMPDATA_SAP_Accounts.Where(z => z.AccountId == (db.DUMPDATA_SAP_ProductDatas.Where(y => y.ProductId == x.ProductID).Select(y => y.ProductCust).First())).Select(z => z.ShortName).First(),
        //                     ProductID = x.ProductID,
        //                     ProductText = x.ProductText,
        //                     EarliestEnd = x.EarliestEnd.Value,
        //                     strEarliesEnd = x.EarliestEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.EarliestEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.EarliestEnd.Value.Year
        //                                     + " " + x.EarliestEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.EarliestEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.EarliestEnd.Value.Second.ToString().PadLeft(2, '0'),
        //                     PlanedQty = x.PlanedQty,
        //                     SM_ConsumtionMatStatus = x.SM_ConsumtionMatStatus,
        //                     SM_Fullfill = x.SM_Fullfill,
        //                     AS_ConsumtionMatStatus = x.AS_ConsumtionMatStatus,

        //                     OsGroup = String.Join(", ", db.DUMPDATA_SAP_Accounts.Where(z => db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(y => y.ProductionOrderID == x.ProductionOrderID).Select(y => y.AccountId).Contains(z.AccountId)).Select(z => z.ShortName)),

        //                     OsOderSum = db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(y => y.ProductionOrderID == x.ProductionOrderID).Sum(y => y.OderQty),

        //                     _5000_StatusFinished = x._5000_StatusFinished,
        //                     _5000_ConfirmQty = x._5000_ConfirmQty,
        //                     _5500_StatusFinished = x._5500_StatusFinished,
        //                     _5500_ConfirmQty = x._5500_ConfirmQty,
        //                     _7000_StatusFinished = x._7000_StatusFinished,
        //                     _7000_ConfirmQty = x._7000_ConfirmQty,
        //                     _7100_StatusFinished = x._7100_StatusFinished,
        //                     _7100_ConfirmQty = x._7100_ConfirmQty,
        //                     _7200_StatusFinished = x._7200_StatusFinished,
        //                     _7200_ConfirmQty = x._7200_ConfirmQty,
        //                     _8000_StatusFinished = x._8000_StatusFinished,
        //                     _8000_ConfirmQty = x._8000_ConfirmQty,
        //                     _8900_StatusFinished = x._8900_StatusFinished,
        //                     _8900_ConfirmQty = x._8900_ConfirmQty,
        //                     _9000_StatusFinished = x._9000_StatusFinished,
        //                     _9000_ConfirmQty = x._9000_ConfirmQty,

        //                     FullfillQty = x.FullfillQty,
        //                     OpenQty = x.OpenQty,
        //                 }).ToList().OrderBy(x => x.EarliestEnd);

        //        List<Int64> listProductionOrderID = new List<Int64>(q.GroupBy(x => x.ProductionOrderID).Select(x => x.Key).ToList());

        //        var receivePo = (from po_log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs
        //                         join rec in db.OS_Recieve_DocLines on new { po_log.PurchaseOrderId, po_log.PurchaseOrderLine } equals new { rec.PurchaseOrderId, rec.PurchaseOrderLine } into aa
        //                         from a1 in aa.DefaultIfEmpty()
        //                         where listProductionOrderID.Contains(po_log.ProductionOrderID) //&& a1.DocLineStatus != 0
        //                         select new
        //                         {
        //                             Id = a1.Id,
        //                             ProductionOrderID = po_log.ProductionOrderID,
        //                             DocId = a1.DocId,
        //                             DocLineType = a1.DocLineType,
        //                             DocLineStatus = a1.DocLineStatus,
        //                             DeliveredQty = a1.DeliveredQty,
        //                             ConfirmQty = a1.ConfirmQty
        //                         }).ToList();

        //        List<Int64> listOS_Recieve_DocLinesID = new List<Int64>(receivePo.GroupBy(x => x.Id).Select(x => x.Key).ToList());

        //        var recgp = db.OS_Recieve_DocLineWeigh_GroupPrints.Where(x => listOS_Recieve_DocLinesID.Contains(x.OS_Recieve_DocLineId)).Select(x => x).ToList();
        //        var pcl = db.OS_Recieve_ProcessControl_Line.Where(x => listOS_Recieve_DocLinesID.Contains(x.OS_Recieve_DocLineId)).Select(x => x).ToList();

        //        List<string> listOS_Recieve_ProcessControl_LineDocID = new List<string>(pcl.GroupBy(x => x.OS_Recieve_DocLine.DocId.ToString()).Select(x => x.Key).ToList());

        //        var noti = db.DUMPDATA_SAP_Notification_NotReleaseds.Where(x => listOS_Recieve_ProcessControl_LineDocID.Contains(x.DocId)).Select(x => x).ToList();

        //        //var receive = (from a1 in receivePo
        //        //               join b in recgp on a1.Id equals recgp.OS_Recieve_DocLineId into bb
        //        //               from b1 in bb.DefaultIfEmpty()

        //        //               join pcl in db.OS_Recieve_ProcessControl_Line on a1.Id equals pcl.OS_Recieve_DocLineId into cc
        //        //               from c1 in cc.DefaultIfEmpty()

        //        //               join noti in db.DUMPDATA_SAP_Notification_NotReleaseds on c1.OS_Recieve_DocLine.DocId.ToString() equals noti.DocId into dd
        //        //               from d1 in dd.DefaultIfEmpty()

        //        //               where listProductionOrderID.Contains(po_log.ProductionOrderID) && a1.DocLineStatus != 0 && c1.OS_Recieve_ProcessControl_Header.DocStatus != 0
        //        //               select new
        //        //               {
        //        //                   ProductionOrderID = po_log.ProductionOrderID,
        //        //                   OS_Recieve_DocLineId = a1.DocId,
        //        //                   AdjustQty = (a1 == null ? 0 : c1 == null ? (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0) : ((a1.DocLineType == 0 || a1.DocLineType == 4) ? (c1.OS_Recieve_ProcessControl_Header.DocStatus == 7 ? 0 : a1.DeliveredQty) : 0)),
        //        //                   BeforeWeight = (a1 == null ? 0 : ((a1.DocLineType == 1 || a1.DocLineType == 3) && b1 == null ? a1.DeliveredQty : 0)),
        //        //                   StockPD = (b1 == null ? 0 : ((b1.ReceiveDate == null && b1.IssueDate == null) || (b1.ReceiveDate != null && b1.IssueDate == null) && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0)),
        //        //                   SendToLine = (b1 == null ? 0 : (b1.IssueDate != null && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0)),
        //        //                   Noti_NotReleased = (a1.DocLineType == 0 || a1.DocLineType == 4 ? 0 : (a1 != null && a1.DocLineStatus != 4 && b1 == null ? a1.DeliveredQty : (b1 == null && c1 == null ? a1.ConfirmQty : (b1 != null && c1 == null ? b1.PageQty : (b1 != null && c1 != null && c1.OS_Recieve_ProcessControl_Header.DocStatus == 4 && d1 == null ? 0 : b1.PageQty))))),
        //        //               }).GroupBy(l => l.ProductionOrderID)
        //        //                                   .Select(cl => new
        //        //                                   {
        //        //                                       ProductionOrderID = cl.Key,
        //        //                                       AdjustPoQty = cl.Sum(c => c.AdjustQty),
        //        //                                       BeforeWeight = cl.Sum(c => c.BeforeWeight),
        //        //                                       StockPD = cl.Sum(c => c.StockPD),
        //        //                                       SendToLine = cl.Sum(c => c.SendToLine),
        //        //                                       Noti_NotReleased = cl.Sum(c => c.Noti_NotReleased)
        //        //                                   }).ToList();

        //        var po = (from po_log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs

        //                  join poremain in db.DUMPDATA_SAP_PurchaseOrderMonitorings on new { po_log.PurchaseOrderId, po_log.PurchaseOrderLine } equals new { poremain.PurchaseOrderId, poremain.PurchaseOrderLine } into aa
        //                  from a1 in aa.DefaultIfEmpty()

        //                  where listProductionOrderID.Contains(po_log.ProductionOrderID)
        //                  select new
        //                  {
        //                      ProductionOrderID = po_log.ProductionOrderID,
        //                      RecieveBefore_Month11 = po_log.RecieveBefore_Month11,
        //                      OpenQty = (a1 == null ? 0 : a1.OpenQty),
        //                  }).GroupBy(l => l.ProductionOrderID)
        //                  .Select(cl => new
        //                  {
        //                      ProductionOrderID = cl.Key,
        //                      RecieveBefore_Month11 = cl.Sum(c => c.RecieveBefore_Month11),
        //                      OpenQty = cl.Sum(c => c.OpenQty),
        //                  }).ToList();

        //        var product = db.DUMPDATA_SAP_ProductDatas.Select(x => x).ToList();

        //        var data = (from x in q
        //                    //join re in receive on x.ProductionOrderID equals re.ProductionOrderID into aa
        //                    //from a1 in aa.DefaultIfEmpty()
        //                    join por in po on x.ProductionOrderID equals por.ProductionOrderID into bb
        //                    from b1 in bb.DefaultIfEmpty()
        //                    join prod in product on x.ProductID equals prod.ProductId into cc
        //                    from c1 in cc.DefaultIfEmpty()
        //                    select new
        //                    {
        //                        ProductionOrderID = x.ProductionOrderID,
        //                        ProductionOrderStatus = x.ProductionOrderStatus,
        //                        Ax_SO = x.Ax_SO,
        //                        Ax_WO = x.Ax_WO,
        //                        ProductSpecificationID = x.ProductSpecificationID,
        //                        Customer = x.Customer,
        //                        ProductID = x.ProductID,
        //                        ProductText = x.ProductText,
        //                        ProductDetail = (c1 == null ? "" : c1.ProductDetail),
        //                        strEarliesEnd = x.strEarliesEnd,
        //                        PlanedQty = x.PlanedQty,
        //                        SM_ConsumtionMatStatus = (x.SM_ConsumtionMatStatus == 0 ? "ไม่พบ Order" : x.SM_ConsumtionMatStatus == 1 ? "ยังไม่ครบ" : "เบิกครบ"),
        //                        SM_Fullfill = x.SM_Fullfill,
        //                        AS_ConsumtionMatStatus = (x.AS_ConsumtionMatStatus == 0 ? "ไม่พบ Order" : x.AS_ConsumtionMatStatus == 1 ? "ยังไม่ครบ" : "เบิกครบ"),
        //                        OsGroup = x.OsGroup,
        //                        OsOderSum = x.OsOderSum,
        //                        //AdjustPoQty = (a1 == null ? 0 : a1.AdjustPoQty),
        //                        //OsRemainSum = (b1 == null ? 0 : b1.OpenQty),
        //                        //Noti_NotReleased = (a1 == null ? 0 : a1.Noti_NotReleased),

        //                        //BeforeWeight = (a1 == null ? 0 : a1.BeforeWeight),
        //                        //StockPD = (a1 == null ? 0 : a1.StockPD),
        //                        //SendToLine = ((a1 == null ? (x.AS_ConsumtionMatStatus == 2 ? x.PlanedQty : 0) : a1.SendToLine) + (b1 == null ? 0 : b1.RecieveBefore_Month11)),
        //                        _5000_StatusFinished = x._5000_StatusFinished,
        //                        _5000_ConfirmQty = x._5000_ConfirmQty,
        //                        _5500_StatusFinished = x._5500_StatusFinished,
        //                        _5500_ConfirmQty = x._5500_ConfirmQty,
        //                        _7000_StatusFinished = x._7000_StatusFinished,
        //                        _7000_ConfirmQty = x._7000_ConfirmQty,
        //                        _7100_StatusFinished = x._7100_StatusFinished,
        //                        _7100_ConfirmQty = x._7100_ConfirmQty,
        //                        _7200_StatusFinished = x._7200_StatusFinished,
        //                        _7200_ConfirmQty = x._7200_ConfirmQty,
        //                        _8000_StatusFinished = x._8000_StatusFinished,
        //                        _8000_ConfirmQty = x._8000_ConfirmQty,
        //                        _8900_StatusFinished = x._8900_StatusFinished,
        //                        _8900_ConfirmQty = x._8900_ConfirmQty,
        //                        _9000_StatusFinished = x._9000_StatusFinished,
        //                        _9000_ConfirmQty = x._9000_ConfirmQty,

        //                        //InLine = ((a1 == null ? (x.AS_ConsumtionMatStatus == 2 ? x.PlanedQty : 0) : a1.SendToLine) + (b1 == null ? 0 : b1.RecieveBefore_Month11)) - x.FullfillQty,
        //                        FullfillQty = x.FullfillQty,
        //                        OpenQty = x.OpenQty,
        //                    }).ToList();

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex.Message);
        //    }
        //}

        public class ReceiveSummary
        {
            public long ProductionOrderID { get; set; }
            public decimal AdjustPoQty { get; set; }
            public decimal BeforeWeight { get; set; }
            public decimal StockPD { get; set; }
            public decimal SendToLine { get; set; }
            public decimal Noti_NotReleased { get; set; }
        }

        [HttpGet("OverView_ByDay")]
        public IActionResult OverView_ByDay(int lastDay, bool notFinished)
        {
            try
            {
                DateTime now = DateTime.Now;
                List<Int32> listStatus = new List<int>() { 1, 2, 3, 4 };

                if (notFinished == true)
                {
                    listStatus.RemoveAll(item => item == 4);
                }

                var pd = (from x in db.DUMPDATA_SAP_ProductionOrderHeaders
                          where x.MainOrder == true && (x.ChangedOn >= now.AddDays(-lastDay) && x.ChangedOn <= now) && listStatus.Contains(x.ProductionOrderStatusID)
                          select new
                          {
                              ProductionOrderID = x.ProductionOrderID,
                              ProductionOrderStatusID = x.ProductionOrderStatusID,
                              ProductionOrderStatus = x.ProductionOrderStatusText,
                              Ax_SO = x.SO,
                              Ax_WO = x.WO,
                              ProductSpecificationID = x.ProductSpecificationID,
                              Customer = db.DUMPDATA_SAP_Accounts.Where(z => z.AccountId == (db.DUMPDATA_SAP_ProductDatas.Where(y => y.ProductId == x.ProductID).Select(y => y.ProductCust).First())).Select(z => z.ShortName).First(),
                              ProductID = x.ProductID,
                              ProductText = x.ProductText,
                              EarliestEnd = x.EarliestEnd.Value,
                              strEarliesEnd = x.EarliestEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.EarliestEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.EarliestEnd.Value.Year
                                             + " " + x.EarliestEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.EarliestEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.EarliestEnd.Value.Second.ToString().PadLeft(2, '0'),
                              RequestedEnd = x.RequestedEnd.Value,
                              strRequestedEnd = x.RequestedEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.RequestedEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.RequestedEnd.Value.Year
                                             + " " + x.RequestedEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.RequestedEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.RequestedEnd.Value.Second.ToString().PadLeft(2, '0'),
                              strLatestEnd = x.LatestEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.LatestEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.LatestEnd.Value.Year
                                             + " " + x.LatestEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.LatestEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.LatestEnd.Value.Second.ToString().PadLeft(2, '0'),
                              ChangedOn = x.ChangedOn,
                              PlanedQty = x.PlanedQty,

                              SM_ProductionOrderID = x.ProductionOrderID_SM,
                              SM_ConsumtionMatStatus = x.SM_ConsumtionMatStatus,
                              SM_Fullfill = x.SM_Fullfill,
                              AS_ConsumtionMatStatus = x.AS_ConsumtionMatStatus,

                              OsGroup = String.Join(", ", db.DUMPDATA_SAP_Accounts.Where(z => db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(y => y.ProductionOrderID == x.ProductionOrderID).Select(y => y.AccountId).Contains(z.AccountId)).Select(z => z.ShortName)),

                              OsOderSum = db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(y => y.ProductionOrderID == x.ProductionOrderID).Sum(y => y.OderQty),

                              _5000_StatusFinished = x._5000_StatusFinished,
                              _5000_ConfirmQty = x._5000_ConfirmQty,
                              _5500_StatusFinished = x._5500_StatusFinished,
                              _5500_ConfirmQty = x._5500_ConfirmQty,
                              _7000_StatusFinished = x._7000_StatusFinished,
                              _7000_ConfirmQty = x._7000_ConfirmQty,
                              _7100_StatusFinished = x._7100_StatusFinished,
                              _7100_ConfirmQty = x._7100_ConfirmQty,
                              _7200_StatusFinished = x._7200_StatusFinished,
                              _7200_ConfirmQty = x._7200_ConfirmQty,
                              _8000_StatusFinished = x._8000_StatusFinished,
                              _8000_ConfirmQty = x._8000_ConfirmQty,
                              _8900_StatusFinished = x._8900_StatusFinished,
                              _8900_ConfirmQty = x._8900_ConfirmQty,
                              _9000_StatusFinished = x._9000_StatusFinished,
                              _9000_ConfirmQty = x._9000_ConfirmQty,

                              FullfillQty = x.FullfillQty,
                              OpenQty = x.OpenQty,
                          });

                //if (notFinished == true)
                //{
                //    pd = pd.Where(x => x.ProductionOrderStatusID != 4);
                //}

                var q = pd.OrderByDescending(x => x.ChangedOn).ToList();

                //List<Int64> listProductionOrderID;
                //List<Int64?> listSMProductionOrderID;
                //listProductionOrderID = new List<Int64>(q.GroupBy(x => x.ProductionOrderID).Select(x => x.Key).ToList());
                //listSMProductionOrderID = new List<Int64?>(q.Where(x => x.SM_ProductionOrderID != null).GroupBy(x => (Int64?)x.SM_ProductionOrderID).Select(x => x.Key).ToList());

                //var receive = (from po_log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs

                //               join rec in db.OS_Recieve_DocLines on new { po_log.PurchaseOrderId, po_log.PurchaseOrderLine } equals new { rec.PurchaseOrderId, rec.PurchaseOrderLine } into aa
                //               from a1 in aa.DefaultIfEmpty()

                //               join recgp in db.OS_Recieve_DocLineWeigh_GroupPrints on a1.Id equals recgp.OS_Recieve_DocLineId into bb
                //               from b1 in bb.DefaultIfEmpty()

                //               join pcl in db.OS_Recieve_ProcessControl_Line on a1.Id equals pcl.OS_Recieve_DocLineId into cc
                //               from c1 in cc.DefaultIfEmpty()

                //               join noti in db.DUMPDATA_SAP_Notification_NotReleaseds on c1.OS_Recieve_DocLine.DocId.ToString() equals noti.DocId into dd
                //               from d1 in dd.DefaultIfEmpty()

                //               where listProductionOrderID.Contains(po_log.ProductionOrderID) && a1.DocLineStatus != 0 && c1.OS_Recieve_ProcessControl_Header.DocStatus != 0
                //               select new
                //               {
                //                   ProductionOrderID = po_log.ProductionOrderID,
                //                   OS_Recieve_DocLineId = a1.DocId,
                //                   //AdjustQty = (a1 == null ? 0 : (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0)),                                
                //                   //AdjustQty = (a1 == null ? 0 : c1 == null ? (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0) : ((a1.DocLineType == 0 || a1.DocLineType == 4) && c1.OS_Recieve_ProcessControl_Header.DocStatus == 4 ? 0 : a1.DeliveredQty)),
                //                   //AdjustQty = (a1 == null ? 0 : ((a1.DocLineType == 0 || a1.DocLineType == 4) && c1 == null ? a1.DeliveredQty : ((a1.DocLineType == 0 || a1.DocLineType == 4) && c1 != null && c1.OS_Recieve_ProcessControl_Header.DocStatus != 4 ? a1.DeliveredQty : 0))),
                //                   AdjustQty = (a1 == null ? 0 : c1 == null ? (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0) : ((a1.DocLineType == 0 || a1.DocLineType == 4) ? (c1.OS_Recieve_ProcessControl_Header.DocStatus == 7 ? 0 : a1.DeliveredQty) : 0)),
                //                   BeforeWeight = (a1 == null ? 0 : ((a1.DocLineType == 1 || a1.DocLineType == 3) && b1 == null ? a1.DeliveredQty : 0)),
                //                   StockPD = (b1 == null ? 0 : ((b1.ReceiveDate == null && b1.IssueDate == null) || (b1.ReceiveDate != null && b1.IssueDate == null) && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0)),
                //                   SendToLine = (b1 == null ? 0 : (b1.IssueDate != null && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0)),
                //                   Noti_NotReleased = (a1.DocLineType == 0 || a1.DocLineType == 4 ? 0 : (a1 != null && a1.DocLineStatus != 4 && b1 == null ? a1.DeliveredQty : (b1 == null && c1 == null ? a1.ConfirmQty : (b1 != null && c1 == null ? b1.PageQty : (b1 != null && c1 != null && c1.OS_Recieve_ProcessControl_Header.DocStatus == 4 && d1 == null ? 0 : b1.PageQty))))),

                //               }).GroupBy(l => l.ProductionOrderID)
                //                .Select(cl => new
                //                {
                //                    ProductionOrderID = cl.Key,
                //                    AdjustPoQty = cl.Sum(c => c.AdjustQty),
                //                    BeforeWeight = cl.Sum(c => c.BeforeWeight),
                //                    StockPD = cl.Sum(c => c.StockPD),
                //                    SendToLine = cl.Sum(c => c.SendToLine),

                //                    Noti_NotReleased = cl.Sum(c => c.Noti_NotReleased),
                //                }).ToList();

                List<Int64> listProductionOrderID = new List<Int64>(q.GroupBy(x => x.ProductionOrderID).Select(x => x.Key).ToList());
                List<Int64?> listSMProductionOrderID = new List<Int64?>(q.Where(x => x.SM_ProductionOrderID != null).GroupBy(x => (Int64?)x.SM_ProductionOrderID).Select(x => x.Key).ToList());

                List<ReceiveSummary> receive = new List<ReceiveSummary>();

                int batchSize = 10000;
                int totalBatches = (int)Math.Ceiling((double)listProductionOrderID.Count / batchSize);

                for (int i = 0; i < totalBatches; i++)
                {
                    var batchIds = listProductionOrderID.Skip(i * batchSize).Take(batchSize).ToList();

                    var batchResult = (from po_log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs
                                       join rec in db.OS_Recieve_DocLines on new { po_log.PurchaseOrderId, po_log.PurchaseOrderLine } equals new { rec.PurchaseOrderId, rec.PurchaseOrderLine } into aa
                                       from a1 in aa.DefaultIfEmpty()

                                       join recgp in db.OS_Recieve_DocLineWeigh_GroupPrints on a1.Id equals recgp.OS_Recieve_DocLineId into bb
                                       from b1 in bb.DefaultIfEmpty()

                                       join pcl in db.OS_Recieve_ProcessControl_Line on a1.Id equals pcl.OS_Recieve_DocLineId into cc
                                       from c1 in cc.DefaultIfEmpty()

                                       join noti in db.DUMPDATA_SAP_Notification_NotReleaseds on c1.OS_Recieve_DocLine.DocId.ToString() equals noti.DocId into dd
                                       from d1 in dd.DefaultIfEmpty()

                                       where batchIds.Contains(po_log.ProductionOrderID)
                                             && a1.DocLineStatus != 0
                                             && c1.OS_Recieve_ProcessControl_Header.DocStatus != 0

                                       select new
                                       {
                                           ProductionOrderID = po_log.ProductionOrderID,
                                           OS_Recieve_DocLineId = a1.DocId,
                                           AdjustQty = (a1 == null ? 0 : c1 == null ? (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0) : ((a1.DocLineType == 0 || a1.DocLineType == 4) ? (c1.OS_Recieve_ProcessControl_Header.DocStatus == 7 ? 0 : a1.DeliveredQty) : 0)),
                                           BeforeWeight = (a1 == null ? 0 : ((a1.DocLineType == 1 || a1.DocLineType == 3) && b1 == null ? a1.DeliveredQty : 0)),
                                           StockPD = (b1 == null ? 0 : ((b1.ReceiveDate == null && b1.IssueDate == null) || (b1.ReceiveDate != null && b1.IssueDate == null) && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0)),
                                           SendToLine = (b1 == null ? 0 : (b1.IssueDate != null && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0)),
                                           Noti_NotReleased = (a1.DocLineType == 0 || a1.DocLineType == 4 ? 0 : (a1 != null && a1.DocLineStatus != 4 && b1 == null ? a1.DeliveredQty : (b1 == null && c1 == null ? a1.ConfirmQty : (b1 != null && c1 == null ? b1.PageQty : (b1 != null && c1 != null && c1.OS_Recieve_ProcessControl_Header.DocStatus == 4 && d1 == null ? 0 : b1.PageQty)))))
                                       })
                                       .GroupBy(l => l.ProductionOrderID)
                                       .Select(cl => new ReceiveSummary
                                       {
                                           ProductionOrderID = cl.Key,
                                           AdjustPoQty = cl.Sum(c => c.AdjustQty),
                                           BeforeWeight = cl.Sum(c => c.BeforeWeight),
                                           StockPD = cl.Sum(c => c.StockPD),
                                           SendToLine = cl.Sum(c => c.SendToLine),
                                           Noti_NotReleased = cl.Sum(c => c.Noti_NotReleased).GetValueOrDefault(),
                                       })
                                       .ToList();

                    receive.AddRange(batchResult);
                }

                var po = (from po_log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs

                          join poremain in db.DUMPDATA_SAP_PurchaseOrderMonitorings on new { po_log.PurchaseOrderId, po_log.PurchaseOrderLine } equals new { poremain.PurchaseOrderId, poremain.PurchaseOrderLine } into aa
                          from a1 in aa.DefaultIfEmpty()

                          where listProductionOrderID.Contains(po_log.ProductionOrderID)
                          select new
                          {
                              ProductionOrderID = po_log.ProductionOrderID,
                              RecieveBefore_Month11 = po_log.RecieveBefore_Month11,
                              OpenQty = (a1 == null ? 0 : a1.OpenQty),
                          }).GroupBy(l => l.ProductionOrderID)
                          .Select(cl => new
                          {
                              ProductionOrderID = cl.Key,
                              RecieveBefore_Month11 = cl.Sum(c => c.RecieveBefore_Month11),
                              OpenQty = cl.Sum(c => c.OpenQty),
                          }).ToList();

                var product = db.DUMPDATA_SAP_ProductDatas.Select(x => x).ToList();

                var sendTo = db.PC_PrepareSupply_PrepareOrder_LineASs.Where(x => listProductionOrderID.Contains(x.ProductionOrderID) && x.PP_IssueStatus == false).Select(x => new { ProductionOrderID = x.ProductionOrderID, PP_ToLine = x.PP_ToLine }).ToList();

                var seq = db.PD_ProductionRequestMatSEQs.Where(x => listSMProductionOrderID.Contains(x.ProductionOrderID) && x.SeqActive == true).Select(x => x).OrderByDescending(x => x.CaldateTime).ToList();

                var data = (from x in q
                            join re in receive on x.ProductionOrderID equals re.ProductionOrderID into aa
                            from a1 in aa.DefaultIfEmpty()
                            join por in po on x.ProductionOrderID equals por.ProductionOrderID into bb
                            from b1 in bb.DefaultIfEmpty()
                            join prod in product on x.ProductID equals prod.ProductId into cc
                            from c1 in cc.DefaultIfEmpty()
                            join send in sendTo on x.ProductionOrderID equals send.ProductionOrderID into dd
                            from d1 in dd.DefaultIfEmpty()
                            select new
                            {
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderStatus = x.ProductionOrderStatus,
                                Ax_SO = x.Ax_SO,
                                Ax_WO = x.Ax_WO,
                                ProductSpecificationID = x.ProductSpecificationID,
                                Customer = x.Customer,
                                ProductID = x.ProductID,
                                ProductText = x.ProductText,
                                ProductDetail = (c1 == null ? "" : c1.ProductDetail),
                                strEarliesEnd = x.strEarliesEnd,
                                strRequestedEnd = x.strRequestedEnd,
                                strLatestEnd = x.strLatestEnd,
                                PlanedQty = x.PlanedQty,
                                SM_ProductionOrderID = x.SM_ProductionOrderID,
                                SM_Seq = seq.Where(y => y.ProductionOrderID == x.SM_ProductionOrderID).Select(y => new { SeqName = y.SeqName, CreateDate = y.CreateDate, CaldateTime = y.CaldateTime.ToString("dd/MM/yyyy"), EstimateEndDate = y.CaldateTime.AddDays(y.EstimateDays).ToString("dd/MM/yyyy") }).OrderByDescending(y => y).FirstOrDefault(),
                                SM_ConsumtionMatStatus = (x.SM_ConsumtionMatStatus == 0 ? "ไม่พบ Order" : x.SM_ConsumtionMatStatus == 1 ? "ยังไม่ครบ" : "เบิกครบ"),
                                SM_Fullfill = x.SM_Fullfill,
                                AS_ConsumtionMatStatus = (x.AS_ConsumtionMatStatus == 0 ? "ไม่พบ Order" : x.AS_ConsumtionMatStatus == 1 ? "ยังไม่ครบ" : "เบิกครบ"),
                                AS_MatReadyToSupply = seq.Where(y => y.AS_ProductionOrderID == x.ProductionOrderID && y.AS_MaterialReadyToSupply == true).Select(y => new { Remark = "PC คำนวนพร้อมจ่าย" + Environment.NewLine + y.AS_Remark }).FirstOrDefault(),
                                OsGroup = x.OsGroup,
                                OsOderSum = x.OsOderSum,
                                AdjustPoQty = (a1 == null ? 0 : a1.AdjustPoQty),
                                OsRemainSum = (b1 == null ? 0 : b1.OpenQty),
                                Noti_NotReleased = (a1 == null ? 0 : a1.Noti_NotReleased),

                                BeforeWeight = (a1 == null ? 0 : a1.BeforeWeight),
                                StockPD = (a1 == null ? 0 : a1.StockPD),
                                SendToLine = ((a1 == null ? (x.AS_ConsumtionMatStatus == 2 ? x.PlanedQty : 0) : a1.SendToLine) + (b1 == null ? 0 : b1.RecieveBefore_Month11)),
                                PpSendToLine = (d1 == null ? "" : d1.PP_ToLine),
                                _5000_StatusFinished = x._5000_StatusFinished,
                                _5000_ConfirmQty = x._5000_ConfirmQty,
                                _5500_StatusFinished = x._5500_StatusFinished,
                                _5500_ConfirmQty = x._5500_ConfirmQty,
                                _7000_StatusFinished = x._7000_StatusFinished,
                                _7000_ConfirmQty = x._7000_ConfirmQty,
                                _7100_StatusFinished = x._7100_StatusFinished,
                                _7100_ConfirmQty = x._7100_ConfirmQty,
                                _7200_StatusFinished = x._7200_StatusFinished,
                                _7200_ConfirmQty = x._7200_ConfirmQty,
                                _8000_StatusFinished = x._8000_StatusFinished,
                                _8000_ConfirmQty = x._8000_ConfirmQty,
                                _8900_StatusFinished = x._8900_StatusFinished,
                                _8900_ConfirmQty = x._8900_ConfirmQty,
                                _9000_StatusFinished = x._9000_StatusFinished,
                                _9000_ConfirmQty = x._9000_ConfirmQty,

                                InLine = ((a1 == null ? (x.AS_ConsumtionMatStatus == 2 ? x.PlanedQty : 0) : a1.SendToLine) + (b1 == null ? 0 : b1.RecieveBefore_Month11)) - x.FullfillQty,
                                FullfillQty = x.FullfillQty,
                                OpenQty = x.OpenQty,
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

        //[HttpGet("OverView_Filter/{orderID}")]
        //public IActionResult OverView_Filter(Int64 orderID)
        //{
        //    try
        //    {
        //        DateTime now = DateTime.Now;

        //        var pd = (from x in db.DUMPDATA_SAP_ProductionOrderHeaders
        //                  where x.MainOrder == true && x.ProductionOrderID == orderID
        //                  select new
        //                  {
        //                      ProductionOrderID = x.ProductionOrderID,
        //                      ProductionOrderStatusID = x.ProductionOrderStatusID,
        //                      ProductionOrderStatus = x.ProductionOrderStatusText,
        //                      Ax_SO = x.SO,
        //                      Ax_WO = x.WO,
        //                      ProductSpecificationID = x.ProductSpecificationID,
        //                      Customer = db.DUMPDATA_SAP_Accounts.Where(z => z.AccountId == (db.DUMPDATA_SAP_ProductDatas.Where(y => y.ProductId == x.ProductID).Select(y => y.ProductCust).First())).Select(z => z.ShortName).First(),
        //                      ProductID = x.ProductID,
        //                      ProductText = x.ProductText,
        //                      EarliestEnd = x.EarliestEnd.Value,
        //                      strEarliesEnd = x.EarliestEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.EarliestEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.EarliestEnd.Value.Year
        //                                      + " " + x.EarliestEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.EarliestEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.EarliestEnd.Value.Second.ToString().PadLeft(2, '0'),
        //                      ChangedOn = x.ChangedOn,
        //                      PlanedQty = x.PlanedQty,
        //                      SM_ConsumtionMatStatus = x.SM_ConsumtionMatStatus,
        //                      SM_Fullfill = x.SM_Fullfill,
        //                      AS_ConsumtionMatStatus = x.AS_ConsumtionMatStatus,
        //                      //OsGroup = String.Join(", ", db.DUMPDATA_SAP_Accounts.Where(z => z.AccountId == (db.DUMPDATA_SAP_ProductionLogOutsourcePOs
        //                      //                                                              .Where(y => y.ProductionOrderID == x.ProductionOrderID)
        //                      //                                                              .Select(y => y.AccountId).First())
        //                      //                                                              ).Select(z => z.ShortName).ToArray()),

        //                      OsGroup = String.Join(", ", db.DUMPDATA_SAP_Accounts.Where(z => db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(y => y.ProductionOrderID == x.ProductionOrderID).Select(y => y.AccountId).Contains(z.AccountId)).Select(z => z.ShortName)),

        //                      OsOderSum = db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(y => y.ProductionOrderID == x.ProductionOrderID).Sum(y => y.OderQty),

        //                      _5000_StatusFinished = x._5000_StatusFinished,
        //                      _5000_ConfirmQty = x._5000_ConfirmQty,
        //                      _5500_StatusFinished = x._5500_StatusFinished,
        //                      _5500_ConfirmQty = x._5500_ConfirmQty,
        //                      _7000_StatusFinished = x._7000_StatusFinished,
        //                      _7000_ConfirmQty = x._7000_ConfirmQty,
        //                      _7100_StatusFinished = x._7100_StatusFinished,
        //                      _7100_ConfirmQty = x._7100_ConfirmQty,
        //                      _7200_StatusFinished = x._7200_StatusFinished,
        //                      _7200_ConfirmQty = x._7200_ConfirmQty,
        //                      _8000_StatusFinished = x._8000_StatusFinished,
        //                      _8000_ConfirmQty = x._8000_ConfirmQty,
        //                      _8900_StatusFinished = x._8900_StatusFinished,
        //                      _8900_ConfirmQty = x._8900_ConfirmQty,
        //                      _9000_StatusFinished = x._9000_StatusFinished,
        //                      _9000_ConfirmQty = x._9000_ConfirmQty,

        //                      FullfillQty = x.FullfillQty,
        //                      OpenQty = x.OpenQty,
        //                  });

        //        ////if (notFinished == true)
        //        ////{
        //        ////    pd = pd.Where(x => x.ProductionOrderStatusID != 4);
        //        ////}

        //        var q = pd.OrderByDescending(x => x.ChangedOn).ToList();

        //        List<Int64> listProductionOrderID;
        //        listProductionOrderID = new List<Int64>(q.GroupBy(x => x.ProductionOrderID).Select(x => x.Key).ToList());

        //        var receive = (from po_log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs

        //                       join rec in db.OS_Recieve_DocLines on new { po_log.PurchaseOrderId, po_log.PurchaseOrderLine } equals new { rec.PurchaseOrderId, rec.PurchaseOrderLine } into aa
        //                       from a1 in aa.DefaultIfEmpty()

        //                       join recgp in db.OS_Recieve_DocLineWeigh_GroupPrints on a1.Id equals recgp.OS_Recieve_DocLineId into bb
        //                       from b1 in bb.DefaultIfEmpty()

        //                       join pcl in db.OS_Recieve_ProcessControl_Line on a1.Id equals pcl.OS_Recieve_DocLineId into cc
        //                       from c1 in cc.DefaultIfEmpty()

        //                       join noti in db.DUMPDATA_SAP_Notification_NotReleaseds on c1.OS_Recieve_DocLine.DocId.ToString() equals noti.DocId into dd
        //                       from d1 in dd.DefaultIfEmpty()

        //                       where listProductionOrderID.Contains(po_log.ProductionOrderID) && a1.DocLineStatus != 0 && c1.OS_Recieve_ProcessControl_Header.DocStatus != 0
        //                       select new
        //                       {
        //                           ProductionOrderID = po_log.ProductionOrderID,
        //                           OS_Recieve_DocLineId = a1.DocId,
        //                           //AdjustQty = (a1 == null ? 0 : (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0)),                                
        //                           //AdjustQty = (a1 == null ? 0 : c1 == null ? (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0) : ((a1.DocLineType == 0 || a1.DocLineType == 4) && c1.OS_Recieve_ProcessControl_Header.DocStatus == 4 ? 0 : a1.DeliveredQty)),
        //                           //AdjustQty = (a1 == null ? 0 : ((a1.DocLineType == 0 || a1.DocLineType == 4) && c1 == null ? a1.DeliveredQty : ((a1.DocLineType == 0 || a1.DocLineType == 4) && c1 != null && c1.OS_Recieve_ProcessControl_Header.DocStatus != 4 ? a1.DeliveredQty : 0))),
        //                           AdjustQty = (a1 == null ? 0 : c1 == null ? (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0) : ((a1.DocLineType == 0 || a1.DocLineType == 4) ? (c1.OS_Recieve_ProcessControl_Header.DocStatus == 7 ? 0 : a1.DeliveredQty) : 0)),
        //                           BeforeWeight = (a1 == null ? 0 : ((a1.DocLineType == 1 || a1.DocLineType == 3) && b1 == null ? a1.DeliveredQty : 0)),
        //                           StockPD = (b1 == null ? 0 : ((b1.ReceiveDate == null && b1.IssueDate == null) || (b1.ReceiveDate != null && b1.IssueDate == null) && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0)),
        //                           SendToLine = (b1 == null ? 0 : (b1.IssueDate != null && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0)),
        //                           Noti_NotReleased = (a1.DocLineType == 0 || a1.DocLineType == 4 ? 0 : (a1 != null && a1.DocLineStatus != 4 && b1 == null ? a1.DeliveredQty : (b1 == null && c1 == null ? a1.ConfirmQty : (b1 != null && c1 == null ? b1.PageQty : (b1 != null && c1 != null && c1.OS_Recieve_ProcessControl_Header.DocStatus == 4 && d1 == null ? 0 : b1.PageQty))))),

        //                       }).GroupBy(l => l.ProductionOrderID)
        //                        .Select(cl => new
        //                        {
        //                            ProductionOrderID = cl.Key,
        //                            AdjustPoQty = cl.Sum(c => c.AdjustQty),
        //                            BeforeWeight = cl.Sum(c => c.BeforeWeight),
        //                            StockPD = cl.Sum(c => c.StockPD),
        //                            SendToLine = cl.Sum(c => c.SendToLine),

        //                            Noti_NotReleased = cl.Sum(c => c.Noti_NotReleased),
        //                        }).ToList();

        //        var po = (from po_log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs

        //                  join poremain in db.DUMPDATA_SAP_PurchaseOrderMonitorings on new { po_log.PurchaseOrderId, po_log.PurchaseOrderLine } equals new { poremain.PurchaseOrderId, poremain.PurchaseOrderLine } into aa
        //                  from a1 in aa.DefaultIfEmpty()

        //                  where listProductionOrderID.Contains(po_log.ProductionOrderID)
        //                  select new
        //                  {
        //                      ProductionOrderID = po_log.ProductionOrderID,
        //                      RecieveBefore_Month11 = po_log.RecieveBefore_Month11,
        //                      OpenQty = (a1 == null ? 0 : a1.OpenQty),
        //                  }).GroupBy(l => l.ProductionOrderID)
        //                  .Select(cl => new
        //                  {
        //                      ProductionOrderID = cl.Key,
        //                      RecieveBefore_Month11 = cl.Sum(c => c.RecieveBefore_Month11),
        //                      OpenQty = cl.Sum(c => c.OpenQty),
        //                  }).ToList();

        //        var product = db.DUMPDATA_SAP_ProductDatas.Where(x => x.ProductId == q.Select(y => y.ProductID).Select(x=>x).FirstOrDefault()).ToList();

        //        var data = (from x in q
        //                    join re in receive on x.ProductionOrderID equals re.ProductionOrderID into aa
        //                    from a1 in aa.DefaultIfEmpty()
        //                    join por in po on x.ProductionOrderID equals por.ProductionOrderID into bb
        //                    from b1 in bb.DefaultIfEmpty()
        //                    join prod in product on x.ProductID equals prod.ProductId into cc
        //                    from c1 in cc.DefaultIfEmpty()
        //                    select new
        //                    {
        //                        ProductionOrderID = x.ProductionOrderID,
        //                        ProductionOrderStatus = x.ProductionOrderStatus,
        //                        Ax_SO = x.Ax_SO,
        //                        Ax_WO = x.Ax_WO,
        //                        ProductSpecificationID = x.ProductSpecificationID,
        //                        Customer = x.Customer,
        //                        ProductID = x.ProductID,
        //                        ProductText = x.ProductText,
        //                        ProductDetail = (c1 == null ? "" : c1.ProductDetail),
        //                        strEarliesEnd = x.strEarliesEnd,
        //                        PlanedQty = x.PlanedQty,
        //                        SM_ConsumtionMatStatus = (x.SM_ConsumtionMatStatus == 0 ? "ไม่พบ Order" : x.SM_ConsumtionMatStatus == 1 ? "ยังไม่ครบ" : "เบิกครบ"),
        //                        SM_Fullfill = x.SM_Fullfill,
        //                        AS_ConsumtionMatStatus = (x.AS_ConsumtionMatStatus == 0 ? "ไม่พบ Order" : x.AS_ConsumtionMatStatus == 1 ? "ยังไม่ครบ" : "เบิกครบ"),
        //                        OsGroup = x.OsGroup,
        //                        OsOderSum = x.OsOderSum,
        //                        AdjustPoQty = (a1 == null ? 0 : a1.AdjustPoQty),
        //                        OsRemainSum = (b1 == null ? 0 : b1.OpenQty),
        //                        Noti_NotReleased = (a1 == null ? 0 : a1.Noti_NotReleased),

        //                        BeforeWeight = (a1 == null ? 0 : a1.BeforeWeight),
        //                        StockPD = (a1 == null ? 0 : a1.StockPD),
        //                        SendToLine = ((a1 == null ? (x.AS_ConsumtionMatStatus == 2 ? x.PlanedQty : 0) : a1.SendToLine) + (b1 == null ? 0 : b1.RecieveBefore_Month11)),
        //                        _5000_StatusFinished = x._5000_StatusFinished,
        //                        _5000_ConfirmQty = x._5000_ConfirmQty,
        //                        _5500_StatusFinished = x._5500_StatusFinished,
        //                        _5500_ConfirmQty = x._5500_ConfirmQty,
        //                        _7000_StatusFinished = x._7000_StatusFinished,
        //                        _7000_ConfirmQty = x._7000_ConfirmQty,
        //                        _7100_StatusFinished = x._7100_StatusFinished,
        //                        _7100_ConfirmQty = x._7100_ConfirmQty,
        //                        _7200_StatusFinished = x._7200_StatusFinished,
        //                        _7200_ConfirmQty = x._7200_ConfirmQty,
        //                        _8000_StatusFinished = x._8000_StatusFinished,
        //                        _8000_ConfirmQty = x._8000_ConfirmQty,
        //                        _8900_StatusFinished = x._8900_StatusFinished,
        //                        _8900_ConfirmQty = x._8900_ConfirmQty,
        //                        _9000_StatusFinished = x._9000_StatusFinished,
        //                        _9000_ConfirmQty = x._9000_ConfirmQty,

        //                        InLine = ((a1 == null ? (x.AS_ConsumtionMatStatus == 2 ? x.PlanedQty : 0) : a1.SendToLine) + (b1 == null ? 0 : b1.RecieveBefore_Month11)) - x.FullfillQty,
        //                        FullfillQty = x.FullfillQty,
        //                        OpenQty = x.OpenQty,
        //                    }).ToList();

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex.Message);
        //    }
        //}

        [HttpGet("OverView_Filter")]
        public IActionResult OverView_Filter(Int64 orderID, string productText, string specId, string AccountID)
        {
            try
            {
                if (orderID == 0 && string.IsNullOrEmpty(productText) && string.IsNullOrEmpty(specId) && string.IsNullOrEmpty(AccountID))
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("กรอกข้อมูลไม่ครบ !!!");
                }


                DateTime now = DateTime.Now;

                var pd = (from x in db.DUMPDATA_SAP_ProductionOrderHeaders
                          where x.MainOrder == true /*&& x.ProductionOrderStatusID != 5*/
                          select new
                          {
                              ProductionOrderID = x.ProductionOrderID,
                              ProductionOrderStatusID = x.ProductionOrderStatusID,
                              ProductionOrderStatus = x.ProductionOrderStatusText,
                              Ax_SO = x.SO,
                              Ax_WO = x.WO,
                              ProductSpecificationID = x.ProductSpecificationID,
                              Customer = db.DUMPDATA_SAP_Accounts.Where(z => z.AccountId == (db.DUMPDATA_SAP_ProductDatas.Where(y => y.ProductId == x.ProductID).Select(y => y.ProductCust).First())).Select(z => z.ShortName).First(),
                              ProductID = x.ProductID,
                              ProductText = x.ProductText,
                              EarliestEnd = x.EarliestEnd.Value,
                              strEarliesEnd = x.EarliestEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.EarliestEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.EarliestEnd.Value.Year
                                              + " " + x.EarliestEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.EarliestEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.EarliestEnd.Value.Second.ToString().PadLeft(2, '0'),
                              RequestedEnd = x.RequestedEnd.Value,
                              strRequestedEnd = x.RequestedEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.RequestedEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.RequestedEnd.Value.Year
                                             + " " + x.RequestedEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.RequestedEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.RequestedEnd.Value.Second.ToString().PadLeft(2, '0'),
                              strLatestEnd = x.LatestEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.LatestEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.LatestEnd.Value.Year
                                             + " " + x.LatestEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.LatestEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.LatestEnd.Value.Second.ToString().PadLeft(2, '0'),
                              ChangedOn = x.ChangedOn,
                              PlanedQty = x.PlanedQty,

                              SM_ProductionOrderID = x.ProductionOrderID_SM,
                              SM_ConsumtionMatStatus = x.SM_ConsumtionMatStatus,
                              SM_Fullfill = x.SM_Fullfill,
                              AS_ConsumtionMatStatus = x.AS_ConsumtionMatStatus,
                              //OsGroup = String.Join(", ", db.DUMPDATA_SAP_Accounts.Where(z => z.AccountId == (db.DUMPDATA_SAP_ProductionLogOutsourcePOs
                              //                                                              .Where(y => y.ProductionOrderID == x.ProductionOrderID)
                              //                                                              .Select(y => y.AccountId).First())
                              //                                                              ).Select(z => z.ShortName).ToArray()),

                              OsGroup = String.Join(", ", db.DUMPDATA_SAP_Accounts.Where(z => db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(y => y.ProductionOrderID == x.ProductionOrderID).Select(y => y.AccountId).Contains(z.AccountId)).Select(z => z.ShortName)),

                              OsOderSum = db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(y => y.ProductionOrderID == x.ProductionOrderID).Sum(y => y.OderQty),

                              _5000_StatusFinished = x._5000_StatusFinished,
                              _5000_ConfirmQty = x._5000_ConfirmQty,
                              _5500_StatusFinished = x._5500_StatusFinished,
                              _5500_ConfirmQty = x._5500_ConfirmQty,
                              _7000_StatusFinished = x._7000_StatusFinished,
                              _7000_ConfirmQty = x._7000_ConfirmQty,
                              _7100_StatusFinished = x._7100_StatusFinished,
                              _7100_ConfirmQty = x._7100_ConfirmQty,
                              _7200_StatusFinished = x._7200_StatusFinished,
                              _7200_ConfirmQty = x._7200_ConfirmQty,
                              _8000_StatusFinished = x._8000_StatusFinished,
                              _8000_ConfirmQty = x._8000_ConfirmQty,
                              _8900_StatusFinished = x._8900_StatusFinished,
                              _8900_ConfirmQty = x._8900_ConfirmQty,
                              _9000_StatusFinished = x._9000_StatusFinished,
                              _9000_ConfirmQty = x._9000_ConfirmQty,

                              FullfillQty = x.FullfillQty,
                              OpenQty = x.OpenQty,
                          });

                if (orderID != 0)
                {
                    pd = pd.Where(x => x.ProductionOrderID == orderID || x.SM_ProductionOrderID == orderID);
                }
                if (productText != null)
                {
                    pd = pd.Where(x => x.ProductText.Contains(productText));
                }
                if (specId != null)
                {
                    pd = pd.Where(x => x.ProductSpecificationID.Contains(specId));
                }
                if (AccountID != null)
                {
                    if (orderID == 0 && productText == null && specId == null)
                    {
                        pd = pd.Where(x => x.ProductID.Contains(AccountID) && x.ProductionOrderStatusID != 5);
                    }
                    else
                    {
                        pd = pd.Where(x => x.ProductID.Contains(AccountID));
                    }
                }

                var q = pd.OrderByDescending(x => x.ChangedOn).ToList();

                List<Int64> listProductionOrderID;
                List<Int64?> listSMProductionOrderID;
                listProductionOrderID = new List<Int64>(q.GroupBy(x => x.ProductionOrderID).Select(x => x.Key).ToList());
                listSMProductionOrderID = new List<Int64?>(q.Where(x => x.SM_ProductionOrderID != null).GroupBy(x => (Int64?)x.SM_ProductionOrderID).Select(x => x.Key).ToList());

                var receive = (from po_log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs

                               join rec in db.OS_Recieve_DocLines on new { po_log.PurchaseOrderId, po_log.PurchaseOrderLine } equals new { rec.PurchaseOrderId, rec.PurchaseOrderLine } into aa
                               from a1 in aa.DefaultIfEmpty()

                               join recgp in db.OS_Recieve_DocLineWeigh_GroupPrints on a1.Id equals recgp.OS_Recieve_DocLineId into bb
                               from b1 in bb.DefaultIfEmpty()

                               join pcl in db.OS_Recieve_ProcessControl_Line on a1.Id equals pcl.OS_Recieve_DocLineId into cc
                               from c1 in cc.DefaultIfEmpty()

                               join noti in db.DUMPDATA_SAP_Notification_NotReleaseds on c1.OS_Recieve_DocLine.DocId.ToString() equals noti.DocId into dd
                               from d1 in dd.DefaultIfEmpty()

                               where listProductionOrderID.Contains(po_log.ProductionOrderID) && a1.DocLineStatus != 0 && c1.OS_Recieve_ProcessControl_Header.DocStatus != 0
                               select new
                               {
                                   ProductionOrderID = po_log.ProductionOrderID,
                                   OS_Recieve_DocLineId = a1.DocId,
                                   //AdjustQty = (a1 == null ? 0 : (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0)),                                
                                   //AdjustQty = (a1 == null ? 0 : c1 == null ? (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0) : ((a1.DocLineType == 0 || a1.DocLineType == 4) && c1.OS_Recieve_ProcessControl_Header.DocStatus == 4 ? 0 : a1.DeliveredQty)),
                                   //AdjustQty = (a1 == null ? 0 : ((a1.DocLineType == 0 || a1.DocLineType == 4) && c1 == null ? a1.DeliveredQty : ((a1.DocLineType == 0 || a1.DocLineType == 4) && c1 != null && c1.OS_Recieve_ProcessControl_Header.DocStatus != 4 ? a1.DeliveredQty : 0))),
                                   AdjustQty = (a1 == null ? 0 : c1 == null ? (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0) : ((a1.DocLineType == 0 || a1.DocLineType == 4) ? (c1.OS_Recieve_ProcessControl_Header.DocStatus == 7 ? 0 : a1.DeliveredQty) : 0)),
                                   BeforeWeight = (a1 == null ? 0 : ((a1.DocLineType == 1 || a1.DocLineType == 3) && b1 == null ? a1.DeliveredQty : 0)),
                                   StockPD = (b1 == null ? 0 : ((b1.ReceiveDate == null && b1.IssueDate == null) || (b1.ReceiveDate != null && b1.IssueDate == null) && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0)),
                                   SendToLine = (b1 == null ? 0 : (b1.IssueDate != null && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0)),
                                   Noti_NotReleased = (a1.DocLineType == 0 || a1.DocLineType == 4 ? 0 : (a1 != null && a1.DocLineStatus != 4 && b1 == null ? a1.DeliveredQty : (b1 == null && c1 == null ? a1.ConfirmQty : (b1 != null && c1 == null ? b1.PageQty : (b1 != null && c1 != null && c1.OS_Recieve_ProcessControl_Header.DocStatus == 4 && d1 == null ? 0 : b1.PageQty))))),

                               }).GroupBy(l => l.ProductionOrderID)
                                .Select(cl => new
                                {
                                    ProductionOrderID = cl.Key,
                                    AdjustPoQty = cl.Sum(c => c.AdjustQty),
                                    BeforeWeight = cl.Sum(c => c.BeforeWeight),
                                    StockPD = cl.Sum(c => c.StockPD),
                                    SendToLine = cl.Sum(c => c.SendToLine),

                                    Noti_NotReleased = cl.Sum(c => c.Noti_NotReleased),
                                }).ToList();

                var po = (from po_log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs

                          join poremain in db.DUMPDATA_SAP_PurchaseOrderMonitorings on new { po_log.PurchaseOrderId, po_log.PurchaseOrderLine } equals new { poremain.PurchaseOrderId, poremain.PurchaseOrderLine } into aa
                          from a1 in aa.DefaultIfEmpty()

                          where listProductionOrderID.Contains(po_log.ProductionOrderID)
                          select new
                          {
                              ProductionOrderID = po_log.ProductionOrderID,
                              RecieveBefore_Month11 = po_log.RecieveBefore_Month11,
                              OpenQty = (a1 == null ? 0 : a1.OpenQty),
                          }).GroupBy(l => l.ProductionOrderID)
                          .Select(cl => new
                          {
                              ProductionOrderID = cl.Key,
                              RecieveBefore_Month11 = cl.Sum(c => c.RecieveBefore_Month11),
                              OpenQty = cl.Sum(c => c.OpenQty),
                          }).ToList();

                var product = db.DUMPDATA_SAP_ProductDatas.Where(x => x.ProductId == q.Select(y => y.ProductID).Select(x => x).FirstOrDefault()).ToList();

                var sendTo = db.PC_PrepareSupply_PrepareOrder_LineASs.Where(x => listProductionOrderID.Contains(x.ProductionOrderID) && x.PP_IssueStatus == false).Select(x => new { ProductionOrderID = x.ProductionOrderID, PP_ToLine = x.PP_ToLine }).ToList();

                var seq = db.PD_ProductionRequestMatSEQs.Where(x => listSMProductionOrderID.Contains(x.ProductionOrderID) && x.SeqActive == true).Select(x => x).OrderByDescending(x => x.CaldateTime).ToList();

                var data = (from x in q
                            join re in receive on x.ProductionOrderID equals re.ProductionOrderID into aa
                            from a1 in aa.DefaultIfEmpty()
                            join por in po on x.ProductionOrderID equals por.ProductionOrderID into bb
                            from b1 in bb.DefaultIfEmpty()
                            join prod in product on x.ProductID equals prod.ProductId into cc
                            from c1 in cc.DefaultIfEmpty()
                            join send in sendTo on x.ProductionOrderID equals send.ProductionOrderID into dd
                            from d1 in dd.DefaultIfEmpty()
                            select new
                            {
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderStatus = x.ProductionOrderStatus,
                                Ax_SO = x.Ax_SO,
                                Ax_WO = x.Ax_WO,
                                ProductSpecificationID = x.ProductSpecificationID,
                                Customer = x.Customer,
                                ProductID = x.ProductID,
                                ProductText = x.ProductText,
                                ProductDetail = (c1 == null ? "" : c1.ProductDetail),
                                strEarliesEnd = x.strEarliesEnd,
                                strRequestedEnd = x.strRequestedEnd,
                                strLatestEnd = x.strLatestEnd,
                                PlanedQty = x.PlanedQty,
                                SM_ProductionOrderID = x.SM_ProductionOrderID,
                                SM_Seq = seq.Where(y => y.ProductionOrderID == x.SM_ProductionOrderID).Select(y => new { SeqName = y.SeqName, CreateDate = y.CreateDate, CaldateTime = y.CaldateTime.ToString("dd/MM/yyyy"), EstimateEndDate = y.CaldateTime.AddDays(y.EstimateDays).ToString("dd/MM/yyyy") }).OrderByDescending(y => y).FirstOrDefault(),
                                SM_ConsumtionMatStatus = (x.SM_ConsumtionMatStatus == 0 ? "ไม่พบ Order" : x.SM_ConsumtionMatStatus == 1 ? "ยังไม่ครบ" : "เบิกครบ"),
                                SM_Fullfill = x.SM_Fullfill,
                                AS_ConsumtionMatStatus = (x.AS_ConsumtionMatStatus == 0 ? "ไม่พบ Order" : x.AS_ConsumtionMatStatus == 1 ? "ยังไม่ครบ" : "เบิกครบ"),
                                AS_MatReadyToSupply = seq.Where(y => y.AS_ProductionOrderID == x.ProductionOrderID && y.AS_MaterialReadyToSupply == true).Select(y => new { Remark = "PC คำนวนพร้อมจ่าย" + Environment.NewLine + y.AS_Remark }).FirstOrDefault(),
                                OsGroup = x.OsGroup,
                                OsOderSum = x.OsOderSum,
                                AdjustPoQty = (a1 == null ? 0 : a1.AdjustPoQty),
                                OsRemainSum = (b1 == null ? 0 : b1.OpenQty),
                                Noti_NotReleased = (a1 == null ? 0 : a1.Noti_NotReleased),

                                BeforeWeight = (a1 == null ? 0 : a1.BeforeWeight),
                                StockPD = (a1 == null ? 0 : a1.StockPD),
                                SendToLine = ((a1 == null ? (x.AS_ConsumtionMatStatus == 2 ? x.PlanedQty : 0) : a1.SendToLine) + (b1 == null ? 0 : b1.RecieveBefore_Month11)),
                                PpSendToLine = (d1 == null ? "" : d1.PP_ToLine),
                                _5000_StatusFinished = x._5000_StatusFinished,
                                _5000_ConfirmQty = x._5000_ConfirmQty,
                                _5500_StatusFinished = x._5500_StatusFinished,
                                _5500_ConfirmQty = x._5500_ConfirmQty,
                                _7000_StatusFinished = x._7000_StatusFinished,
                                _7000_ConfirmQty = x._7000_ConfirmQty,
                                _7100_StatusFinished = x._7100_StatusFinished,
                                _7100_ConfirmQty = x._7100_ConfirmQty,
                                _7200_StatusFinished = x._7200_StatusFinished,
                                _7200_ConfirmQty = x._7200_ConfirmQty,
                                _8000_StatusFinished = x._8000_StatusFinished,
                                _8000_ConfirmQty = x._8000_ConfirmQty,
                                _8900_StatusFinished = x._8900_StatusFinished,
                                _8900_ConfirmQty = x._8900_ConfirmQty,
                                _9000_StatusFinished = x._9000_StatusFinished,
                                _9000_ConfirmQty = x._9000_ConfirmQty,

                                //InLine = (a1 == ),

                                InLine = ((a1 == null ? (x.AS_ConsumtionMatStatus == 2 ? x.PlanedQty : 0) : a1.SendToLine) + (b1 == null ? 0 : b1.RecieveBefore_Month11)) - x.FullfillQty,
                                FullfillQty = x.FullfillQty,
                                OpenQty = x.OpenQty,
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

        [HttpGet("OverView_ByDate")]
        public IActionResult OverView_ByDate(int dateType, string strtDate)
        {
            try
            {

                string[] _strtDate = strtDate.Split("/");
                DateTime EndOfDate = new DateTime(Convert.ToInt32(_strtDate[2]), Convert.ToInt32(_strtDate[1]), Convert.ToInt32(_strtDate[0]), 23, 59, 59);


                List<Int32> listStatus = new List<int>() { 1, 2, 3 };

                var pd = (from x in db.DUMPDATA_SAP_ProductionOrderHeaders
                          where x.MainOrder == true && listStatus.Contains(x.ProductionOrderStatusID)
                          select new
                          {
                              ProductionOrderID = x.ProductionOrderID,
                              ProductionOrderStatusID = x.ProductionOrderStatusID,
                              ProductionOrderStatus = x.ProductionOrderStatusText,
                              Ax_SO = x.SO,
                              Ax_WO = x.WO,
                              ProductSpecificationID = x.ProductSpecificationID,
                              Customer = db.DUMPDATA_SAP_Accounts.Where(z => z.AccountId == (db.DUMPDATA_SAP_ProductDatas.Where(y => y.ProductId == x.ProductID).Select(y => y.ProductCust).First())).Select(z => z.ShortName).First(),
                              ProductID = x.ProductID,
                              ProductText = x.ProductText,
                              EarliestEnd = x.EarliestEnd.Value,
                              strEarliesEnd = x.EarliestEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.EarliestEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.EarliestEnd.Value.Year
                                             + " " + x.EarliestEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.EarliestEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.EarliestEnd.Value.Second.ToString().PadLeft(2, '0'),
                              RequestedEnd = x.RequestedEnd.Value,
                              strRequestedEnd = x.RequestedEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.RequestedEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.RequestedEnd.Value.Year
                                             + " " + x.RequestedEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.RequestedEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.RequestedEnd.Value.Second.ToString().PadLeft(2, '0'),
                              LatestEnd = x.LatestEnd.Value,
                              strLatestEnd = x.LatestEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.LatestEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.LatestEnd.Value.Year
                                             + " " + x.LatestEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.LatestEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.LatestEnd.Value.Second.ToString().PadLeft(2, '0'),
                              ChangedOn = x.ChangedOn,
                              PlanedQty = x.PlanedQty,

                              SM_ProductionOrderID = x.ProductionOrderID_SM,
                              SM_ConsumtionMatStatus = x.SM_ConsumtionMatStatus,
                              SM_Fullfill = x.SM_Fullfill,
                              AS_ConsumtionMatStatus = x.AS_ConsumtionMatStatus,

                              OsGroup = String.Join(", ", db.DUMPDATA_SAP_Accounts.Where(z => db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(y => y.ProductionOrderID == x.ProductionOrderID).Select(y => y.AccountId).Contains(z.AccountId)).Select(z => z.ShortName)),

                              OsOderSum = db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(y => y.ProductionOrderID == x.ProductionOrderID).Sum(y => y.OderQty),

                              _5000_StatusFinished = x._5000_StatusFinished,
                              _5000_ConfirmQty = x._5000_ConfirmQty,
                              _5500_StatusFinished = x._5500_StatusFinished,
                              _5500_ConfirmQty = x._5500_ConfirmQty,
                              _7000_StatusFinished = x._7000_StatusFinished,
                              _7000_ConfirmQty = x._7000_ConfirmQty,
                              _7100_StatusFinished = x._7100_StatusFinished,
                              _7100_ConfirmQty = x._7100_ConfirmQty,
                              _7200_StatusFinished = x._7200_StatusFinished,
                              _7200_ConfirmQty = x._7200_ConfirmQty,
                              _8000_StatusFinished = x._8000_StatusFinished,
                              _8000_ConfirmQty = x._8000_ConfirmQty,
                              _8900_StatusFinished = x._8900_StatusFinished,
                              _8900_ConfirmQty = x._8900_ConfirmQty,
                              _9000_StatusFinished = x._9000_StatusFinished,
                              _9000_ConfirmQty = x._9000_ConfirmQty,

                              FullfillQty = x.FullfillQty,
                              OpenQty = x.OpenQty,
                          });

                if (dateType == 1)
                {
                    pd = pd.Where(x => x.RequestedEnd <= EndOfDate).OrderBy(x => x.RequestedEnd);
                }
                else if (dateType == 2)
                {
                    pd = pd.Where(x => x.LatestEnd <= EndOfDate).OrderBy(x => x.LatestEnd);
                }

                var q = pd.ToList();

                List<Int64> listProductionOrderID;
                List<Int64?> listSMProductionOrderID;
                listProductionOrderID = new List<Int64>(q.GroupBy(x => x.ProductionOrderID).Select(x => x.Key).ToList());
                listSMProductionOrderID = new List<Int64?>(q.Where(x => x.SM_ProductionOrderID != null).GroupBy(x => (Int64?)x.SM_ProductionOrderID).Select(x => x.Key).ToList());

                var receive = (from po_log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs

                               join rec in db.OS_Recieve_DocLines on new { po_log.PurchaseOrderId, po_log.PurchaseOrderLine } equals new { rec.PurchaseOrderId, rec.PurchaseOrderLine } into aa
                               from a1 in aa.DefaultIfEmpty()

                               join recgp in db.OS_Recieve_DocLineWeigh_GroupPrints on a1.Id equals recgp.OS_Recieve_DocLineId into bb
                               from b1 in bb.DefaultIfEmpty()

                               join pcl in db.OS_Recieve_ProcessControl_Line on a1.Id equals pcl.OS_Recieve_DocLineId into cc
                               from c1 in cc.DefaultIfEmpty()

                               join noti in db.DUMPDATA_SAP_Notification_NotReleaseds on c1.OS_Recieve_DocLine.DocId.ToString() equals noti.DocId into dd
                               from d1 in dd.DefaultIfEmpty()

                               where listProductionOrderID.Contains(po_log.ProductionOrderID) && a1.DocLineStatus != 0 && c1.OS_Recieve_ProcessControl_Header.DocStatus != 0
                               select new
                               {
                                   ProductionOrderID = po_log.ProductionOrderID,
                                   OS_Recieve_DocLineId = a1.DocId,
                                   //AdjustQty = (a1 == null ? 0 : (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0)),                                
                                   //AdjustQty = (a1 == null ? 0 : c1 == null ? (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0) : ((a1.DocLineType == 0 || a1.DocLineType == 4) && c1.OS_Recieve_ProcessControl_Header.DocStatus == 4 ? 0 : a1.DeliveredQty)),
                                   //AdjustQty = (a1 == null ? 0 : ((a1.DocLineType == 0 || a1.DocLineType == 4) && c1 == null ? a1.DeliveredQty : ((a1.DocLineType == 0 || a1.DocLineType == 4) && c1 != null && c1.OS_Recieve_ProcessControl_Header.DocStatus != 4 ? a1.DeliveredQty : 0))),
                                   AdjustQty = (a1 == null ? 0 : c1 == null ? (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0) : ((a1.DocLineType == 0 || a1.DocLineType == 4) ? (c1.OS_Recieve_ProcessControl_Header.DocStatus == 7 ? 0 : a1.DeliveredQty) : 0)),
                                   BeforeWeight = (a1 == null ? 0 : ((a1.DocLineType == 1 || a1.DocLineType == 3) && b1 == null ? a1.DeliveredQty : 0)),
                                   StockPD = (b1 == null ? 0 : ((b1.ReceiveDate == null && b1.IssueDate == null) || (b1.ReceiveDate != null && b1.IssueDate == null) && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0)),
                                   SendToLine = (b1 == null ? 0 : (b1.IssueDate != null && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0)),
                                   Noti_NotReleased = (a1.DocLineType == 0 || a1.DocLineType == 4 ? 0 : (a1 != null && a1.DocLineStatus != 4 && b1 == null ? a1.DeliveredQty : (b1 == null && c1 == null ? a1.ConfirmQty : (b1 != null && c1 == null ? b1.PageQty : (b1 != null && c1 != null && c1.OS_Recieve_ProcessControl_Header.DocStatus == 4 && d1 == null ? 0 : b1.PageQty))))),

                               }).GroupBy(l => l.ProductionOrderID)
                                .Select(cl => new
                                {
                                    ProductionOrderID = cl.Key,
                                    AdjustPoQty = cl.Sum(c => c.AdjustQty),
                                    BeforeWeight = cl.Sum(c => c.BeforeWeight),
                                    StockPD = cl.Sum(c => c.StockPD),
                                    SendToLine = cl.Sum(c => c.SendToLine),

                                    Noti_NotReleased = cl.Sum(c => c.Noti_NotReleased),
                                }).ToList();

                var po = (from po_log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs

                          join poremain in db.DUMPDATA_SAP_PurchaseOrderMonitorings on new { po_log.PurchaseOrderId, po_log.PurchaseOrderLine } equals new { poremain.PurchaseOrderId, poremain.PurchaseOrderLine } into aa
                          from a1 in aa.DefaultIfEmpty()

                          where listProductionOrderID.Contains(po_log.ProductionOrderID)
                          select new
                          {
                              ProductionOrderID = po_log.ProductionOrderID,
                              RecieveBefore_Month11 = po_log.RecieveBefore_Month11,
                              OpenQty = (a1 == null ? 0 : a1.OpenQty),
                          }).GroupBy(l => l.ProductionOrderID)
                          .Select(cl => new
                          {
                              ProductionOrderID = cl.Key,
                              RecieveBefore_Month11 = cl.Sum(c => c.RecieveBefore_Month11),
                              OpenQty = cl.Sum(c => c.OpenQty),
                          }).ToList();

                var product = db.DUMPDATA_SAP_ProductDatas.Select(x => x).ToList();

                var sendTo = db.PC_PrepareSupply_PrepareOrder_LineASs.Where(x => listProductionOrderID.Contains(x.ProductionOrderID) && x.PP_IssueStatus == false).Select(x => new { ProductionOrderID = x.ProductionOrderID, PP_ToLine = x.PP_ToLine }).ToList();

                var seq = db.PD_ProductionRequestMatSEQs.Where(x => listSMProductionOrderID.Contains(x.ProductionOrderID) && x.SeqActive == true).Select(x => x).OrderByDescending(x => x.CaldateTime).ToList();

                var data = (from x in q
                            join re in receive on x.ProductionOrderID equals re.ProductionOrderID into aa
                            from a1 in aa.DefaultIfEmpty()
                            join por in po on x.ProductionOrderID equals por.ProductionOrderID into bb
                            from b1 in bb.DefaultIfEmpty()
                            join prod in product on x.ProductID equals prod.ProductId into cc
                            from c1 in cc.DefaultIfEmpty()
                            join send in sendTo on x.ProductionOrderID equals send.ProductionOrderID into dd
                            from d1 in dd.DefaultIfEmpty()
                            select new
                            {
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderStatus = x.ProductionOrderStatus,
                                Ax_SO = x.Ax_SO,
                                Ax_WO = x.Ax_WO,
                                ProductSpecificationID = x.ProductSpecificationID,
                                Customer = x.Customer,
                                ProductID = x.ProductID,
                                ProductText = x.ProductText,
                                ProductDetail = (c1 == null ? "" : c1.ProductDetail),
                                strEarliesEnd = x.strEarliesEnd,
                                strRequestedEnd = x.strRequestedEnd,
                                strLatestEnd = x.strLatestEnd,
                                PlanedQty = x.PlanedQty,
                                SM_ProductionOrderID = x.SM_ProductionOrderID,
                                SM_Seq = seq.Where(y => y.ProductionOrderID == x.SM_ProductionOrderID).Select(y => new { SeqName = y.SeqName, CreateDate = y.CreateDate, CaldateTime = y.CaldateTime.ToString("dd/MM/yyyy"), EstimateEndDate = y.CaldateTime.AddDays(y.EstimateDays).ToString("dd/MM/yyyy") }).OrderByDescending(y => y).FirstOrDefault(),
                                SM_ConsumtionMatStatus = (x.SM_ConsumtionMatStatus == 0 ? "ไม่พบ Order" : x.SM_ConsumtionMatStatus == 1 ? "ยังไม่ครบ" : "เบิกครบ"),
                                SM_Fullfill = x.SM_Fullfill,
                                AS_ConsumtionMatStatus = (x.AS_ConsumtionMatStatus == 0 ? "ไม่พบ Order" : x.AS_ConsumtionMatStatus == 1 ? "ยังไม่ครบ" : "เบิกครบ"),
                                AS_MatReadyToSupply = seq.Where(y => y.AS_ProductionOrderID == x.ProductionOrderID && y.AS_MaterialReadyToSupply == true).Select(y => new { Remark = "PC คำนวนพร้อมจ่าย" + Environment.NewLine + y.AS_Remark }).FirstOrDefault(),
                                OsGroup = x.OsGroup,
                                OsOderSum = x.OsOderSum,
                                AdjustPoQty = (a1 == null ? 0 : a1.AdjustPoQty),
                                OsRemainSum = (b1 == null ? 0 : b1.OpenQty),
                                Noti_NotReleased = (a1 == null ? 0 : a1.Noti_NotReleased),

                                BeforeWeight = (a1 == null ? 0 : a1.BeforeWeight),
                                StockPD = (a1 == null ? 0 : a1.StockPD),
                                SendToLine = ((a1 == null ? (x.AS_ConsumtionMatStatus == 2 ? x.PlanedQty : 0) : a1.SendToLine) + (b1 == null ? 0 : b1.RecieveBefore_Month11)),
                                PpSendToLine = (d1 == null ? "" : d1.PP_ToLine),
                                _5000_StatusFinished = x._5000_StatusFinished,
                                _5000_ConfirmQty = x._5000_ConfirmQty,
                                _5500_StatusFinished = x._5500_StatusFinished,
                                _5500_ConfirmQty = x._5500_ConfirmQty,
                                _7000_StatusFinished = x._7000_StatusFinished,
                                _7000_ConfirmQty = x._7000_ConfirmQty,
                                _7100_StatusFinished = x._7100_StatusFinished,
                                _7100_ConfirmQty = x._7100_ConfirmQty,
                                _7200_StatusFinished = x._7200_StatusFinished,
                                _7200_ConfirmQty = x._7200_ConfirmQty,
                                _8000_StatusFinished = x._8000_StatusFinished,
                                _8000_ConfirmQty = x._8000_ConfirmQty,
                                _8900_StatusFinished = x._8900_StatusFinished,
                                _8900_ConfirmQty = x._8900_ConfirmQty,
                                _9000_StatusFinished = x._9000_StatusFinished,
                                _9000_ConfirmQty = x._9000_ConfirmQty,

                                InLine = ((a1 == null ? (x.AS_ConsumtionMatStatus == 2 ? x.PlanedQty : 0) : a1.SendToLine) + (b1 == null ? 0 : b1.RecieveBefore_Month11)) - x.FullfillQty,
                                FullfillQty = x.FullfillQty,
                                OpenQty = x.OpenQty,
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

        /*********************************************************************************************************/

        [HttpPost("OverView_ByLisyOrderAS")]
        public IActionResult OverView_ByLisyOrderAS(List<Int64> listOrder)
        {
            try
            {
                DateTime now = DateTime.Now;

                var pd = (from x in db.DUMPDATA_SAP_ProductionOrderHeaders
                          where x.MainOrder == true && x.ProductionOrderStatusID != 5 && listOrder.Contains(x.ProductionOrderID)
                          select new
                          {
                              ProductionOrderID = x.ProductionOrderID,
                              ProductionOrderStatusID = x.ProductionOrderStatusID,
                              ProductionOrderStatus = x.ProductionOrderStatusText,
                              Ax_SO = x.SO,
                              Ax_WO = x.WO,
                              ProductSpecificationID = x.ProductSpecificationID,
                              Customer = db.DUMPDATA_SAP_Accounts.Where(z => z.AccountId == (db.DUMPDATA_SAP_ProductDatas.Where(y => y.ProductId == x.ProductID).Select(y => y.ProductCust).First())).Select(z => z.ShortName).First(),
                              ProductID = x.ProductID,
                              ProductText = x.ProductText,
                              EarliestEnd = x.EarliestEnd.Value,
                              strEarliesEnd = x.EarliestEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.EarliestEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.EarliestEnd.Value.Year
                                              + " " + x.EarliestEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.EarliestEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.EarliestEnd.Value.Second.ToString().PadLeft(2, '0'),
                              RequestedEnd = x.RequestedEnd.Value,
                              strRequestedEnd = x.RequestedEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.RequestedEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.RequestedEnd.Value.Year
                                             + " " + x.RequestedEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.RequestedEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.RequestedEnd.Value.Second.ToString().PadLeft(2, '0'),
                              strLatestEnd = x.LatestEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.LatestEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.LatestEnd.Value.Year
                                             + " " + x.LatestEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.LatestEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.LatestEnd.Value.Second.ToString().PadLeft(2, '0'),
                              ChangedOn = x.ChangedOn,
                              PlanedQty = x.PlanedQty,

                              SM_ProductionOrderID = x.ProductionOrderID_SM,
                              SM_ConsumtionMatStatus = x.SM_ConsumtionMatStatus,
                              SM_Fullfill = x.SM_Fullfill,
                              AS_ConsumtionMatStatus = x.AS_ConsumtionMatStatus,
                              //OsGroup = String.Join(", ", db.DUMPDATA_SAP_Accounts.Where(z => z.AccountId == (db.DUMPDATA_SAP_ProductionLogOutsourcePOs
                              //                                                              .Where(y => y.ProductionOrderID == x.ProductionOrderID)
                              //                                                              .Select(y => y.AccountId).First())
                              //                                                              ).Select(z => z.ShortName).ToArray()),

                              OsGroup = String.Join(", ", db.DUMPDATA_SAP_Accounts.Where(z => db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(y => y.ProductionOrderID == x.ProductionOrderID).Select(y => y.AccountId).Contains(z.AccountId)).Select(z => z.ShortName)),

                              OsOderSum = db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(y => y.ProductionOrderID == x.ProductionOrderID).Sum(y => y.OderQty),

                              _5000_StatusFinished = x._5000_StatusFinished,
                              _5000_ConfirmQty = x._5000_ConfirmQty,
                              _5500_StatusFinished = x._5500_StatusFinished,
                              _5500_ConfirmQty = x._5500_ConfirmQty,
                              _7000_StatusFinished = x._7000_StatusFinished,
                              _7000_ConfirmQty = x._7000_ConfirmQty,
                              _7100_StatusFinished = x._7100_StatusFinished,
                              _7100_ConfirmQty = x._7100_ConfirmQty,
                              _7200_StatusFinished = x._7200_StatusFinished,
                              _7200_ConfirmQty = x._7200_ConfirmQty,
                              _8000_StatusFinished = x._8000_StatusFinished,
                              _8000_ConfirmQty = x._8000_ConfirmQty,
                              _8900_StatusFinished = x._8900_StatusFinished,
                              _8900_ConfirmQty = x._8900_ConfirmQty,
                              _9000_StatusFinished = x._9000_StatusFinished,
                              _9000_ConfirmQty = x._9000_ConfirmQty,

                              FullfillQty = x.FullfillQty,
                              OpenQty = x.OpenQty,
                          });

                var q = pd.OrderByDescending(x => x.ChangedOn).ToList();

                List<Int64> listProductionOrderID;
                List<Int64?> listSMProductionOrderID;
                listProductionOrderID = new List<Int64>(q.GroupBy(x => x.ProductionOrderID).Select(x => x.Key).ToList());
                listSMProductionOrderID = new List<Int64?>(q.Where(x => x.SM_ProductionOrderID != null).GroupBy(x => (Int64?)x.SM_ProductionOrderID).Select(x => x.Key).ToList());

                var receive = (from po_log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs

                               join rec in db.OS_Recieve_DocLines on new { po_log.PurchaseOrderId, po_log.PurchaseOrderLine } equals new { rec.PurchaseOrderId, rec.PurchaseOrderLine } into aa
                               from a1 in aa.DefaultIfEmpty()

                               join recgp in db.OS_Recieve_DocLineWeigh_GroupPrints on a1.Id equals recgp.OS_Recieve_DocLineId into bb
                               from b1 in bb.DefaultIfEmpty()

                               join pcl in db.OS_Recieve_ProcessControl_Line on a1.Id equals pcl.OS_Recieve_DocLineId into cc
                               from c1 in cc.DefaultIfEmpty()

                               join noti in db.DUMPDATA_SAP_Notification_NotReleaseds on c1.OS_Recieve_DocLine.DocId.ToString() equals noti.DocId into dd
                               from d1 in dd.DefaultIfEmpty()

                               where listProductionOrderID.Contains(po_log.ProductionOrderID) && a1.DocLineStatus != 0 && c1.OS_Recieve_ProcessControl_Header.DocStatus != 0
                               select new
                               {
                                   ProductionOrderID = po_log.ProductionOrderID,
                                   OS_Recieve_DocLineId = a1.DocId,
                                   //AdjustQty = (a1 == null ? 0 : (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0)),                                
                                   //AdjustQty = (a1 == null ? 0 : c1 == null ? (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0) : ((a1.DocLineType == 0 || a1.DocLineType == 4) && c1.OS_Recieve_ProcessControl_Header.DocStatus == 4 ? 0 : a1.DeliveredQty)),
                                   //AdjustQty = (a1 == null ? 0 : ((a1.DocLineType == 0 || a1.DocLineType == 4) && c1 == null ? a1.DeliveredQty : ((a1.DocLineType == 0 || a1.DocLineType == 4) && c1 != null && c1.OS_Recieve_ProcessControl_Header.DocStatus != 4 ? a1.DeliveredQty : 0))),
                                   AdjustQty = (a1 == null ? 0 : c1 == null ? (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0) : ((a1.DocLineType == 0 || a1.DocLineType == 4) ? (c1.OS_Recieve_ProcessControl_Header.DocStatus == 7 ? 0 : a1.DeliveredQty) : 0)),
                                   BeforeWeight = (a1 == null ? 0 : ((a1.DocLineType == 1 || a1.DocLineType == 3) && b1 == null ? a1.DeliveredQty : 0)),
                                   StockPD = (b1 == null ? 0 : ((b1.ReceiveDate == null && b1.IssueDate == null) || (b1.ReceiveDate != null && b1.IssueDate == null) && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0)),
                                   SendToLine = (b1 == null ? 0 : (b1.IssueDate != null && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0)),
                                   Noti_NotReleased = (a1.DocLineType == 0 || a1.DocLineType == 4 ? 0 : (a1 != null && a1.DocLineStatus != 4 && b1 == null ? a1.DeliveredQty : (b1 == null && c1 == null ? a1.ConfirmQty : (b1 != null && c1 == null ? b1.PageQty : (b1 != null && c1 != null && c1.OS_Recieve_ProcessControl_Header.DocStatus == 4 && d1 == null ? 0 : b1.PageQty))))),

                               }).GroupBy(l => l.ProductionOrderID)
                                .Select(cl => new
                                {
                                    ProductionOrderID = cl.Key,
                                    AdjustPoQty = cl.Sum(c => c.AdjustQty),
                                    BeforeWeight = cl.Sum(c => c.BeforeWeight),
                                    StockPD = cl.Sum(c => c.StockPD),
                                    SendToLine = cl.Sum(c => c.SendToLine),

                                    Noti_NotReleased = cl.Sum(c => c.Noti_NotReleased),
                                }).ToList();

                var po = (from po_log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs

                          join poremain in db.DUMPDATA_SAP_PurchaseOrderMonitorings on new { po_log.PurchaseOrderId, po_log.PurchaseOrderLine } equals new { poremain.PurchaseOrderId, poremain.PurchaseOrderLine } into aa
                          from a1 in aa.DefaultIfEmpty()

                          where listProductionOrderID.Contains(po_log.ProductionOrderID)
                          select new
                          {
                              ProductionOrderID = po_log.ProductionOrderID,
                              RecieveBefore_Month11 = po_log.RecieveBefore_Month11,
                              OpenQty = (a1 == null ? 0 : a1.OpenQty),
                          }).GroupBy(l => l.ProductionOrderID)
                          .Select(cl => new
                          {
                              ProductionOrderID = cl.Key,
                              RecieveBefore_Month11 = cl.Sum(c => c.RecieveBefore_Month11),
                              OpenQty = cl.Sum(c => c.OpenQty),
                          }).ToList();

                var product = db.DUMPDATA_SAP_ProductDatas.Where(x => x.ProductId == q.Select(y => y.ProductID).Select(x => x).FirstOrDefault()).ToList();

                var sendTo = db.PC_PrepareSupply_PrepareOrder_LineASs.Where(x => listProductionOrderID.Contains(x.ProductionOrderID) && x.PP_IssueStatus == false).Select(x => new { ProductionOrderID = x.ProductionOrderID, PP_ToLine = x.PP_ToLine }).ToList();

                var seq = db.PD_ProductionRequestMatSEQs.Where(x => listSMProductionOrderID.Contains(x.ProductionOrderID) && x.SeqActive == true).Select(x => x).OrderByDescending(x => x.CaldateTime).ToList();

                var data = (from x in q
                            join re in receive on x.ProductionOrderID equals re.ProductionOrderID into aa
                            from a1 in aa.DefaultIfEmpty()
                            join por in po on x.ProductionOrderID equals por.ProductionOrderID into bb
                            from b1 in bb.DefaultIfEmpty()
                            join prod in product on x.ProductID equals prod.ProductId into cc
                            from c1 in cc.DefaultIfEmpty()
                            join send in sendTo on x.ProductionOrderID equals send.ProductionOrderID into dd
                            from d1 in dd.DefaultIfEmpty()
                            select new
                            {
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderStatus = x.ProductionOrderStatus,
                                Ax_SO = x.Ax_SO,
                                Ax_WO = x.Ax_WO,
                                ProductSpecificationID = x.ProductSpecificationID,
                                Customer = x.Customer,
                                ProductID = x.ProductID,
                                ProductText = x.ProductText,
                                ProductDetail = (c1 == null ? "" : c1.ProductDetail),
                                strEarliesEnd = x.strEarliesEnd,
                                strRequestedEnd = x.strRequestedEnd,
                                strLatestEnd = x.strLatestEnd,
                                PlanedQty = x.PlanedQty,
                                SM_ProductionOrderID = x.SM_ProductionOrderID,
                                SM_Seq = seq.Where(y => y.ProductionOrderID == x.SM_ProductionOrderID).Select(y => new { SeqName = y.SeqName, CreateDate = y.CreateDate, CaldateTime = y.CaldateTime.ToString("dd/MM/yyyy"), EstimateEndDate = y.CaldateTime.AddDays(y.EstimateDays).ToString("dd/MM/yyyy") }).OrderByDescending(y => y).FirstOrDefault(),
                                SM_ConsumtionMatStatus = (x.SM_ConsumtionMatStatus == 0 ? "ไม่พบ Order" : x.SM_ConsumtionMatStatus == 1 ? "ยังไม่ครบ" : "เบิกครบ"),
                                SM_Fullfill = x.SM_Fullfill,
                                AS_ConsumtionMatStatus = (x.AS_ConsumtionMatStatus == 0 ? "ไม่พบ Order" : x.AS_ConsumtionMatStatus == 1 ? "ยังไม่ครบ" : "เบิกครบ"),
                                AS_MatReadyToSupply = seq.Where(y => y.AS_ProductionOrderID == x.ProductionOrderID && y.AS_MaterialReadyToSupply == true).Select(y => new { Remark = "PC คำนวนพร้อมจ่าย" + Environment.NewLine + y.AS_Remark }).OrderByDescending(y => y).FirstOrDefault(),
                                OsGroup = x.OsGroup,
                                OsOderSum = x.OsOderSum,
                                AdjustPoQty = (a1 == null ? 0 : a1.AdjustPoQty),
                                OsRemainSum = (b1 == null ? 0 : b1.OpenQty),
                                Noti_NotReleased = (a1 == null ? 0 : a1.Noti_NotReleased),

                                BeforeWeight = (a1 == null ? 0 : a1.BeforeWeight),
                                StockPD = (a1 == null ? 0 : a1.StockPD),
                                SendToLine = ((a1 == null ? (x.AS_ConsumtionMatStatus == 2 ? x.PlanedQty : 0) : a1.SendToLine) + (b1 == null ? 0 : b1.RecieveBefore_Month11)),
                                PpSendToLine = (d1 == null ? "" : d1.PP_ToLine),
                                _5000_StatusFinished = x._5000_StatusFinished,
                                _5000_ConfirmQty = x._5000_ConfirmQty,
                                _5500_StatusFinished = x._5500_StatusFinished,
                                _5500_ConfirmQty = x._5500_ConfirmQty,
                                _7000_StatusFinished = x._7000_StatusFinished,
                                _7000_ConfirmQty = x._7000_ConfirmQty,
                                _7100_StatusFinished = x._7100_StatusFinished,
                                _7100_ConfirmQty = x._7100_ConfirmQty,
                                _7200_StatusFinished = x._7200_StatusFinished,
                                _7200_ConfirmQty = x._7200_ConfirmQty,
                                _8000_StatusFinished = x._8000_StatusFinished,
                                _8000_ConfirmQty = x._8000_ConfirmQty,
                                _8900_StatusFinished = x._8900_StatusFinished,
                                _8900_ConfirmQty = x._8900_ConfirmQty,
                                _9000_StatusFinished = x._9000_StatusFinished,
                                _9000_ConfirmQty = x._9000_ConfirmQty,

                                //InLine = (a1 == ),

                                InLine = ((a1 == null ? (x.AS_ConsumtionMatStatus == 2 ? x.PlanedQty : 0) : a1.SendToLine) + (b1 == null ? 0 : b1.RecieveBefore_Month11)) - x.FullfillQty,
                                FullfillQty = x.FullfillQty,
                                OpenQty = x.OpenQty,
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

        [HttpGet("ProductionHeaderDetail")]
        public IActionResult ProductionHeaderDetail(string wo, string specId)
        {
            try
            {
                var q = (from x in db.DUMPDATA_SAP_ProductionOrderHeaders
                         where x.WO == (wo == null ? "" : wo) && x.ProductSpecificationID == (specId == null ? "" : specId)
                         select new
                         {
                             ProductionOrderID = x.ProductionOrderID,
                             ProductionOrderStatus = x.ProductionOrderStatusText,
                             ProductionLotID = x.ProductionLotID,
                             ProductionRequestID = x.ProductionRequestID,
                             MainOrder = x.MainOrder,
                             Ax_SO = x.SO,
                             Ax_WO = x.WO,
                             ProductSpecificationID = x.ProductSpecificationID,
                             ReleasedExecutionModelID = x.ReleasedExecutionModelID,
                             ReleasedExecutionModelVersionID = x.ReleasedExecutionModelVersionID,
                             ProductID = x.ProductID,
                             ProductText = x.ProductText,
                             ProducDetail = db.DUMPDATA_SAP_ProductDatas.Where(y => y.ProductId == x.ProductID).Select(y => new { y.ProductDetail, y.ProductWeight, y.ProductPacking, x.ProductCategoryID }).FirstOrDefault(),
                             DateDetail = new
                             {
                                 strCreateOn = x.CreateOn.Value.Day.ToString().PadLeft(2, '0') + "/" + x.CreateOn.Value.Month.ToString().PadLeft(2, '0') + "/" + x.CreateOn.Value.Year
                                                         + " " + x.CreateOn.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.CreateOn.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.CreateOn.Value.Second.ToString().PadLeft(2, '0'),
                                 strRequestedStart = x.RequestedStart.Value.Day.ToString().PadLeft(2, '0') + "/" + x.RequestedStart.Value.Month.ToString().PadLeft(2, '0') + "/" + x.RequestedStart.Value.Year
                                                         + " " + x.RequestedStart.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.RequestedStart.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.RequestedStart.Value.Second.ToString().PadLeft(2, '0'),
                                 strRequestedEnd = x.RequestedEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.RequestedEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.RequestedEnd.Value.Year
                                                         + " " + x.RequestedEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.RequestedEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.RequestedEnd.Value.Second.ToString().PadLeft(2, '0'),
                                 strEarliestStart = x.EarliestStart.Value.Day.ToString().PadLeft(2, '0') + "/" + x.EarliestStart.Value.Month.ToString().PadLeft(2, '0') + "/" + x.EarliestStart.Value.Year
                                                         + " " + x.EarliestStart.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.EarliestStart.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.EarliestStart.Value.Second.ToString().PadLeft(2, '0'),
                                 strLatestStart = x.LatestStart.Value.Day.ToString().PadLeft(2, '0') + "/" + x.LatestStart.Value.Month.ToString().PadLeft(2, '0') + "/" + x.LatestStart.Value.Year
                                                         + " " + x.LatestStart.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.LatestStart.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.LatestStart.Value.Second.ToString().PadLeft(2, '0'),
                                 strEarliestEnd = x.EarliestEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.EarliestEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.EarliestEnd.Value.Year
                                                         + " " + x.EarliestEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.EarliestEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.EarliestEnd.Value.Second.ToString().PadLeft(2, '0'),
                                 strLatestEnd = x.LatestEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.LatestEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.LatestEnd.Value.Year
                                                         + " " + x.LatestEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.LatestEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.LatestEnd.Value.Second.ToString().PadLeft(2, '0'),
                                 strChangedOn = x.ChangedOn.Day.ToString().PadLeft(2, '0') + "/" + x.ChangedOn.Month.ToString().PadLeft(2, '0') + "/" + x.ChangedOn.Year
                                                         + " " + x.ChangedOn.Hour.ToString().PadLeft(2, '0') + ":" + x.ChangedOn.Minute.ToString().PadLeft(2, '0') + ":" + x.ChangedOn.Second.ToString().PadLeft(2, '0'),
                             },
                             EarliestEnd = x.EarliestEnd.Value,
                             DumpDateTime = x.DumpDateTime,

                             PlanedQty = x.PlanedQty,
                             FullfillQty = x.FullfillQty,
                             OpenQty = x.OpenQty,
                         }).ToList().OrderBy(x => x.EarliestEnd);


                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("ProductionTaskMaterialConfirm_Sum")]
        public IActionResult ProductionTaskMaterialConfirm_Sum(string wo, string specId)
        {
            try
            {

                var pCat = fnDataSap.Static_ProductCatagory();
                foreach (var item in pCat)
                {
                    item.ProductCategoryName = item.ProductCategoryName.Replace("กลุ่มสินค้าที่เป็นวัตถุดิบ", "").Replace("กลุ่มวัตถุดิบที่", "");
                }

                var q = (from x in db.DUMPDATA_SAP_ProductionTaskMaterialConfirms
                         join y in db.DUMPDATA_SAP_MaterialDatas on x.InputProductID equals y.ProductId into yy
                         from y1 in yy.DefaultIfEmpty()
                         where (x.WO == (wo == null ? "" : wo) && x.ProductSpecificationID == (specId == null ? "" : specId)) && x.InputProductID != ""
                         select new
                         {
                             ProductionOrderID = x.ProductionOrderID,
                             MainOrder = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(y => y.ProductionOrderID == x.ProductionOrderID).Select(y => y.MainOrder).FirstOrDefault(),
                             TaskID = x.TaskID,
                             StatusText = x.StatusText,
                             OperationTypeText = x.OperationTypeText,
                             InputProductID = x.InputProductID,
                             InputProductText = x.InputProductText,
                             InputCategory = (y1 == null ? "" : y1.ProductCatId),
                             IdentifiedStockID = x.IdentifiedStockID,
                             PlannedQuantity = x.PlannedQuantity,
                             TotalConfirmedQuantity = x.TotalConfirmedQuantity,
                             OpenQuantity = x.OpenQuantity
                         }).ToList().OrderBy(x => x.MainOrder).ThenBy(x => x.TaskID).ThenBy(x => x.InputProductID);

                var mat = q.GroupBy(x => x.InputProductID).Select(x => x.Key).ToList();
                string matFilter = "";

                foreach (var item in mat)
                {
                    if (matFilter.Length > 0)
                    {
                        matFilter = matFilter + " or ";
                    }
                    matFilter = matFilter + "CMATERIAL_UUID eq '" + item + "'";
                }

                List<string> LogisticsAreaIDList = new List<string>() { "WH04-PREPARATION", "WH04-COMMON-AREA", "WH04-TEMP" };//ไม่ได้ใช้

                List<clsStockOverview> stock = fnDataSap.StockOverviewSumMaterialID("Prod", "(CIML_UUID eq 'WH02'  or CIML_UUID eq 'WH01'  )  and (" + matFilter + ")");

                #region Stock ได้ค่า null
                if (stock != null)
                {
                    stock = stock.Where(x => !LogisticsAreaIDList.Contains(x.LogisticsAreaID)).Select(x => x).ToList();
                }

                var sumStock = (stock != null ? stock.GroupBy(g => new { g.MaterialID, g.StorageLocationID }).Select(g => new { MaterialID = g.Key.MaterialID, StorageLocationID = g.Key.StorageLocationID, Onhand = g.Sum(y => y.OnHand) }) : null);
                #endregion

                var data = q.GroupBy(x => new { x.ProductionOrderID, x.MainOrder, x.InputProductID, x.InputProductText, x.InputCategory })
                            .Select(x => new
                            {
                                ProductionOrderID = x.Key.ProductionOrderID,
                                MainOrder = x.Key.MainOrder,
                                InputProductID = x.Key.InputProductID,
                                InputProductText = x.Key.InputProductText,
                                InputCategory = pCat.Where(y => y.ProductCategoryID == x.Key.InputCategory).Select(y => y.ProductCategoryName).FirstOrDefault(),
                                Supply_Planed = x.Where(y => y.OperationTypeText == "Supply").Sum(y => y.PlannedQuantity),
                                Supply_Conf = x.Where(y => y.OperationTypeText == "Supply").Sum(y => y.TotalConfirmedQuantity),
                                Supply_Open = x.Where(y => y.OperationTypeText == "Supply").Sum(y => y.OpenQuantity),
                                Mark_Planed = x.Where(y => y.OperationTypeText == "Make").Sum(y => y.PlannedQuantity),
                                Mark_Conf = x.Where(y => y.OperationTypeText == "Make").Sum(y => y.TotalConfirmedQuantity),
                                Mark_Open = x.Where(y => y.OperationTypeText == "Make").Sum(y => y.OpenQuantity),
                                WH01 = (sumStock == null ? 0 : sumStock.Where(y => y.MaterialID == x.Key.InputProductID && y.StorageLocationID == "WH01").Select(y => y.Onhand).FirstOrDefault()),
                                WH02 = (sumStock == null ? 0 : sumStock.Where(y => y.MaterialID == x.Key.InputProductID && y.StorageLocationID == "WH02").Select(y => y.Onhand).FirstOrDefault()),
                                Detail = x.GroupBy(y => y.IdentifiedStockID).Select(x => new
                                {
                                    IdentifiedStockID = x.Key,
                                    Supply_Planed = x.Where(y => y.OperationTypeText == "Supply").Sum(y => y.PlannedQuantity),
                                    Supply_Conf = x.Where(y => y.OperationTypeText == "Supply").Sum(y => y.TotalConfirmedQuantity),
                                    Supply_Open = x.Where(y => y.OperationTypeText == "Supply").Sum(y => y.OpenQuantity),
                                    Mark_Planed = x.Where(y => y.OperationTypeText == "Make").Sum(y => y.PlannedQuantity),
                                    Mark_Conf = x.Where(y => y.OperationTypeText == "Make").Sum(y => y.TotalConfirmedQuantity),
                                    Mark_Open = x.Where(y => y.OperationTypeText == "Make").Sum(y => y.OpenQuantity)
                                }).ToList()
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

        [HttpGet("ProductionTaskMaterialConfirm_Detail")]
        public IActionResult ProductionTaskMaterialConfirm_Detail(string wo, string specId)
        {
            try
            {
                var q = (from x in db.DUMPDATA_SAP_ProductionTaskMaterialConfirms
                         where (x.WO == (wo == null ? "" : wo) && x.ProductSpecificationID == (specId == null ? "" : specId)) && x.InputProductID != ""
                         select new
                         {
                             ProductionOrderID = x.ProductionOrderID,
                             MainOrder = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(y => y.ProductionOrderID == x.ProductionOrderID).Select(y => y.MainOrder).FirstOrDefault(),
                             TaskID = x.TaskID,
                             StatusText = x.StatusText,
                             OperationTypeText = x.OperationTypeText,
                             InputProductID = x.InputProductID,
                             InputProductText = x.InputProductText,
                             IdentifiedStockID = x.IdentifiedStockID,
                             PlannedQuantity = x.PlannedQuantity,
                             TotalConfirmedQuantity = x.TotalConfirmedQuantity,
                             OpenQuantity = x.OpenQuantity
                         }).ToList().OrderBy(x => x.MainOrder).ThenBy(x => x.TaskID);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("ProductionResourceReportingPoints")]
        public IActionResult ProductionResourceReportingPoints(string wo, string specId)
        {
            try
            {
                var q = (from x in db.DUMPDATA_SAP_ProductionResourceReportingPoints
                         join y in db.DUMPDATA_SAP_ProductionOrderHeaders on x.ProductionOrderID equals y.ProductionOrderID into aa
                         from a1 in aa.DefaultIfEmpty()
                         where (x.WO == (wo == null ? "" : wo) && x.ProductSpecificationID == (specId == null ? "" : specId))
                         select new
                         {
                             ProductionOrderID = x.ProductionOrderID,
                             MainOrder = (a1 == null ? false : a1.MainOrder),
                             OperationID = x.OperationID,
                             ResourceID = x.ResourceID,
                             ReportingPointID = x.ReportingPointID,
                             ResourceFinished = x.ResourceFinished,
                             ActualProcessingTime = x.ActualProcessingTime,
                             PlannedQuantity = x.PlannedQuantity,
                             TotalConfirmedYield = x.TotalConfirmedYield,
                             TotalConfirmedScrap = x.TotalConfirmedScrap,
                             OpenQuantity = x.OpenQuantity
                         }).OrderBy(x => x.MainOrder).ThenBy(x => x.ReportingPointID == "END" ? "Z" : x.ReportingPointID).ThenByDescending(x => x.OperationID).ToList();


                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("ProductionLogOutsourcePOs")]
        public IActionResult ProductionLogOutsourcePOs(Int64 orderId)
        {
            try
            {
                #region ใยรับงานบ้าน
                var receive = (from po_log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs

                               join rec in db.OS_Recieve_DocLines on new { po_log.PurchaseOrderId, po_log.PurchaseOrderLine } equals new { rec.PurchaseOrderId, rec.PurchaseOrderLine } into aa
                               from a1 in aa.DefaultIfEmpty()

                               join recgp in db.OS_Recieve_DocLineWeigh_GroupPrints on a1.Id equals recgp.OS_Recieve_DocLineId into bb
                               from b1 in bb.DefaultIfEmpty()

                               join pcl in db.OS_Recieve_ProcessControl_Line on a1.Id equals pcl.OS_Recieve_DocLineId into cc
                               from c1 in cc.DefaultIfEmpty()

                               join noti in db.DUMPDATA_SAP_Notification_NotReleaseds on c1.OS_Recieve_DocLine.DocId.ToString() equals noti.DocId into dd
                               from d1 in dd.DefaultIfEmpty()

                               where po_log.ProductionOrderID == orderId && a1.DocLineStatus != 0 && c1.OS_Recieve_ProcessControl_Header.DocStatus != 0
                               select new
                               {
                                   //ProductionOrderID = po_log.ProductionOrderID,
                                   ReffKey = (a1 == null ? 0 : a1.DocId),
                                   PurchaseOrderId = (a1 != null ? a1.PurchaseOrderId : ""),
                                   PurchaseOrderLine = (a1 != null ? a1.PurchaseOrderLine : 0),
                                   Page = (b1 != null ? b1.PageSplit.ToString() + "/" + b1.PageMax : null),
                                   ReceiveDate = (a1 != null ? a1.OS_Recieve_DocHeader.ReceiveDate : DateTime.Now),
                                   strCreateOn = (a1 != null ? (a1.OS_Recieve_DocHeader.ReceiveDate.Day.ToString().PadLeft(2, '0') + "/" + a1.OS_Recieve_DocHeader.ReceiveDate.Month.ToString().PadLeft(2, '0') + "/" + a1.OS_Recieve_DocHeader.ReceiveDate.Year
                                                                + " " + a1.OS_Recieve_DocHeader.ReceiveDate.Hour.ToString().PadLeft(2, '0') + ":" + a1.OS_Recieve_DocHeader.ReceiveDate.Minute.ToString().PadLeft(2, '0') + ":" + a1.OS_Recieve_DocHeader.ReceiveDate.Second.ToString().PadLeft(2, '0')) : ""),
                                   DocLineType = (a1 != null ? a1.DocLineType : 99),
                                   Status = (a1 != null ? (a1.DocLineType == 0 ? "งานขาด" :
                                                                        a1.DocLineType == 1 ? "ส่งงาน" :
                                                                        a1.DocLineType == 2 ? "ส่งงานเกิน" :
                                                                        a1.DocLineType == 3 ? "ส่งงาน NG" :
                                                                        a1.DocLineType == 4 ? "คืนงาน" : "") : ""),
                                   StockStatus = ((b1.ReceiveDate == null && b1.IssueDate == null) ? "จอง" :
                                             (b1.ReceiveDate != null && b1.IssueDate == null) ? "รับเข้า" : ""),
                                   //IssueStatus = (c1 != null && b1 != null ? (c1.OS_Recieve_ProcessControl_Header.DocStatus == 4 && d1 == null ? (b1.IssueDate == null ? "พร้อมจ่ายออก" : "จ่ายออกเข้า LINE") : "") : ""),
                                   IssueStatus = (c1 != null && b1 != null ? (c1.OS_Recieve_ProcessControl_Header.DocStatus == 4 && d1 == null ? (b1.IssueDate == null ? "พร้อมจ่ายออก" : "จ่ายออกเข้า LINE") : (c1.OS_Recieve_ProcessControl_Header.DocStatus == 4 && d1.Cancel == true ? "ยกเลิกโดย PC" : "")) : ""),
                                   Line = (a1 != null ? a1.SendToLine : null),

                                   AdjustQtyNotConfirm = (a1 == null ? 0 : c1 == null ? (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0) : ((a1.DocLineType == 0 || a1.DocLineType == 4) ? (c1.OS_Recieve_ProcessControl_Header.DocStatus == 7 ? 0 : a1.DeliveredQty) : 0)),

                                   Noti_NotReleased = (a1.DocLineType == 0 || a1.DocLineType == 4 ? 0 : (a1 != null && a1.DocLineStatus != 4 && b1 == null ? a1.DeliveredQty : (b1 == null && c1 == null ? a1.ConfirmQty : (b1 != null && c1 == null ? b1.PageQty : (b1 != null && c1 != null && c1.OS_Recieve_ProcessControl_Header.DocStatus == 4 && d1 == null ? 0 : b1.PageQty))))),

                                   AdjustQty = (a1 == null ? 0 : (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0)),
                                   BeforeWeight = (a1 == null ? 0 : ((a1.DocLineType == 1 || a1.DocLineType == 3) && b1 == null ? a1.DeliveredQty : 0)),
                                   StockPD = (b1 == null ? 0 : ((b1.ReceiveDate == null && b1.IssueDate == null) || (b1.ReceiveDate != null && b1.IssueDate == null) && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0)),
                                   SendToLine = (b1 == null ? 0 : (b1.IssueDate != null && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0))
                               }).OrderBy(x => x.ReceiveDate).ToList();
                #endregion
                #region OpenPo
                var OsOpenPO = (from po_log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs
                                join poremain in db.DUMPDATA_SAP_PurchaseOrderMonitorings on new { po_log.PurchaseOrderId, po_log.PurchaseOrderLine } equals new { poremain.PurchaseOrderId, poremain.PurchaseOrderLine } into aa
                                from a1 in aa.DefaultIfEmpty()
                                where po_log.ProductionOrderID == orderId
                                select new
                                {
                                    PurchaseOrderId = po_log.PurchaseOrderId,
                                    PurchaseOrderLine = po_log.PurchaseOrderLine,
                                    Status = "เปิด PO",
                                    Doc = "กลุ่ม " + (db.DUMPDATA_SAP_Accounts.Where(y => y.AccountId == po_log.AccountId).Select(y => y.ShortName).FirstOrDefault()),
                                    ReffKey = "PO Id : " + po_log.PurchaseOrderId + " : No. " + po_log.PurchaseOrderLine,
                                    strCreateOn = po_log.CreatePurchaseDate.Day.ToString().PadLeft(2, '0') + "/" + po_log.CreatePurchaseDate.Month.ToString().PadLeft(2, '0') + "/" + po_log.CreatePurchaseDate.Year
                                                                + " " + po_log.CreatePurchaseDate.Hour.ToString().PadLeft(2, '0') + ":" + po_log.CreatePurchaseDate.Minute.ToString().PadLeft(2, '0') + ":" + po_log.CreatePurchaseDate.Second.ToString().PadLeft(2, '0'),
                                    PoQty = (po_log == null ? 0 : po_log.OderQty),//ยอดเปิด PO
                                    OpenQty = (a1 != null ? a1.OpenQty : 0)//เหลือ

                                }).ToList();
                #endregion
                #region Production Order
                var header = (from x in db.DUMPDATA_SAP_ProductionOrderHeaders
                              where x.MainOrder == true && x.ProductionOrderID == orderId
                              select new
                              {
                                  ProductionOrderID = x.ProductionOrderID,
                                  Ax_SO = x.SO,
                                  Ax_WO = x.WO,
                                  ProductSpecificationID = x.ProductSpecificationID,
                                  ProductText = x.ProductText,

                                  OrderOpen = new
                                  {
                                      Status = "Order",
                                      Doc = "เปิด Production Order",
                                      ReffKey = x.ProductionOrderID.ToString() + " ( " + x.WO + " )",
                                      strCreateOn = x.CreateOn.Value.Day.ToString().PadLeft(2, '0') + "/" + x.CreateOn.Value.Month.ToString().PadLeft(2, '0') + "/" + x.CreateOn.Value.Year
                                                                              + " " + x.CreateOn.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.CreateOn.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.CreateOn.Value.Second.ToString().PadLeft(2, '0'),
                                      PlanedQty = x.PlanedQty,
                                      OpenQty = x.OpenQty,//เหลือ
                                      SendToLine = x.PlanedQty - (db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(y => y.ProductionOrderID == x.ProductionOrderID).Sum(y => y.OderQty))
                                  }
                              }).ToList();
                #endregion

                var data = (from a in header
                            select new
                            {
                                ProductionOrderID = a.ProductionOrderID,
                                Ax_SO = a.Ax_SO,
                                ProductText = a.ProductText,
                                OrderOpen = a.OrderOpen,
                                OsOpenPO = (from b in OsOpenPO
                                            select new
                                            {
                                                Status = b.Status,
                                                Doc = b.Doc,
                                                ReffKey = b.ReffKey,
                                                strCreateOn = b.strCreateOn,
                                                PoQty = b.PoQty,//ยอดเปิด PO
                                                OpenQty = b.OpenQty,//เหลือ
                                                OsRecieve = (from c in receive
                                                             where b.PurchaseOrderId == c.PurchaseOrderId && b.PurchaseOrderLine == c.PurchaseOrderLine
                                                             select new
                                                             {
                                                                 ReffKey = c.ReffKey,
                                                                 Page = c.Page,
                                                                 strCreateOn = c.strCreateOn,
                                                                 DocLineType = c.DocLineType,
                                                                 Status = c.Status,
                                                                 StockStatus = c.StockStatus,
                                                                 IssueStatus = c.IssueStatus,
                                                                 Line = c.Line,

                                                                 AdjustQtyNotConfirm = c.AdjustQtyNotConfirm * -1,
                                                                 Noti_NotReleased = c.Noti_NotReleased * -1,

                                                                 AdjustQty = c.AdjustQty,
                                                                 BeforeWeight = c.BeforeWeight,
                                                                 StockPD = c.StockPD,
                                                                 SendToLine = c.SendToLine
                                                             }).ToList()
                                            }).ToList()
                            });

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("ProductionTaskMaterialConfirm_View_SAP/{TaskID}")]
        public IActionResult ProductionTaskMaterialConfirm_View_SAP(Int64 TaskID)
        {
            try
            {
                var orderID = db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.Where(x => x.TaskID == TaskID).Select(x => x.ProductionOrderID).FirstOrDefault();
                if (orderID == 0 || orderID == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบ Task");
                }

                List<Int64> orderID_notCancel = new List<Int64>();
                orderID_notCancel.Add(orderID);

                List<DUMPDATA_SAP_ProductionTaskMaterialConfirm> ptc = fnDataSap.Get_ProductionTaskMaterialConfirm("Prod", orderID_notCancel);

                var g_type = ptc.GroupBy(x => x.OperationTypeText).Select(x => x.Key).ToList();
                var g_item = ptc.GroupBy(x => new { OperationTypeText = x.OperationTypeText, TaskID = x.TaskID, InputProductID = x.InputProductID, InputProductText = x.InputProductText, StatusText = x.StatusText, ProductionOrderID = x.ProductionOrderID, ResourceID = x.ResourceID, ResourceText = x.ResourceText })
                                .Select(x => new
                                {
                                    x.Key.ProductionOrderID,
                                    x.Key.OperationTypeText,
                                    x.Key.TaskID,
                                    x.Key.StatusText,
                                    x.Key.InputProductID,
                                    x.Key.InputProductText,
                                    x.Key.ResourceID,
                                    x.Key.ResourceText,
                                    sum_PlannedQuantity = x.Sum(y => y.PlannedQuantity),
                                    sum_TotalConfirmedQuantity = x.Sum(y => y.TotalConfirmedQuantity),
                                    sum_OpenQuantity = x.Sum(y => y.OpenQuantity)
                                }).ToList().OrderBy(x => x.TaskID);


                var q = (from x in g_type
                         select new
                         {
                             operationTypeText = x,
                             sumItem = (from y in g_item
                                        where y.OperationTypeText == x
                                        select new
                                        {
                                            productionOrderID = y.ProductionOrderID,
                                            operationTypeText = y.OperationTypeText,
                                            taskID = y.TaskID,
                                            StatusText = y.StatusText,
                                            inputProductID = y.InputProductID,
                                            inputProductText = y.InputProductText,
                                            resourceID = y.ResourceID,
                                            resourceText = y.ResourceText,
                                            sum_PlannedQuantity = y.sum_PlannedQuantity,
                                            sum_TotalConfirmedQuantity = y.sum_TotalConfirmedQuantity,
                                            sum_OpenQuantity = y.sum_OpenQuantity,
                                            matConfirm = (from z in ptc
                                                          where z.TaskID == y.TaskID && z.InputProductID == y.InputProductID
                                                          select new
                                                          {
                                                              TaskID = z.TaskID,
                                                              OperationTypeText = z.OperationTypeText,
                                                              InputProductID = z.InputProductID,
                                                              InputProductText = z.InputProductText,
                                                              IdentifiedStockID = z.IdentifiedStockID,
                                                              PlannedQuantity = z.PlannedQuantity,
                                                              TotalConfirmedQuantity = z.TotalConfirmedQuantity,
                                                              OpenQuantity = z.OpenQuantity
                                                          })
                                        }).ToList().OrderBy(y => y.taskID).ThenBy(y => y.inputProductText)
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

        [HttpPost("ProductionTaskMaterialConfirm_ListOrder")]
        public IActionResult ProductionTaskMaterialConfirm_ListOrder(int OperationType, List<Int64> listOrder)
        {
            try
            {
                var orderID = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => x.MainOrder == true && listOrder.Contains(x.ProductionOrderID)).Select(x => new { ProductText = x.ProductText, ProductionOrderID = x.ProductionOrderID, ProductionOrderID_SM = x.ProductionOrderID_SM }).ToList();
                if (orderID.Count() == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบ ProductionOrder");
                }

                List<Int64> listSM = orderID.Where(x => x.ProductionOrderID_SM != null).Select(x => (x.ProductionOrderID_SM == null ? 0 : Convert.ToInt64(x.ProductionOrderID_SM))).ToList();
                List<Int64> listAS = orderID.Select(x => x.ProductionOrderID).ToList();

                List<DUMPDATA_SAP_ProductionTaskMaterialConfirm> SM = fnDataSap.Get_ProductionTaskMaterialConfirm_ByOperationType("Prod", OperationType, listSM);
                List<DUMPDATA_SAP_ProductionTaskMaterialConfirm> AS = fnDataSap.Get_ProductionTaskMaterialConfirm_ByOperationType("Prod", OperationType, listAS);

                var data = (from x in orderID
                            select new
                            {
                                ProductText = x.ProductText,
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderID_SM = x.ProductionOrderID_SM,
                                TaskDetails = (from a in SM.Where(y => y.ProductionOrderID == x.ProductionOrderID_SM).Select(y => y).Union(AS.Where(z => z.ProductionOrderID == x.ProductionOrderID).Select(z => z))
                                               select new
                                               {
                                                   ProductionOrderID = a.ProductionOrderID, // //Production Order ID ID
                                                   TaskID = a.TaskID, // //Task ID ID
                                                   InputProductID = a.InputProductID, // //Input Product ID
                                                   InputProductText = a.InputProductText, // //Input Product Text
                                                   PlannedQuantity = a.PlannedQuantity, // //Planned Quantity
                                                   TotalConfirmedQuantity = a.TotalConfirmedQuantity, // //Total Confirmed Quantity
                                                   OpenQuantity = a.OpenQuantity // //Open Quantity                                                  
                                               })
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

        [HttpGet("ProductionTaskMaterial/{TaskID}")]
        public IActionResult ProductionTaskMaterial(Int64 TaskID)
        {
            try
            {
                var mat = db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.Where(x => x.TaskID == TaskID).Select(x => x).ToList();
                if (mat.Count() == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบ Task");
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(mat);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("TagTask_ProductionOrder/{OrderID}")]
        public IActionResult TagTask_ProductionOrder(Int64 OrderID)
        {
            try
            {
                var q = (from order in db.DUMPDATA_SAP_ProductionOrderHeaders
                         where order.ProductionOrderID == OrderID && order.MainOrder == true
                         orderby order.ProductionOrderID ascending
                         select new
                         {
                             DocId = "Production (ยอด Planed)",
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
                         }).GroupBy(g => new { g.ProductionOrderID, g.TaskID, g.ResourceID, g.ResourceText })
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

        [HttpGet("ProductionCustomer_View_Tag/{OrderID}")]
        public IActionResult ProductionCustomerTag(Int64 OrderID)
        {
            try
            {
                var q = (from x in db.PN_CustomerPackingTag_Headers
                         where x.ProdOrderId == OrderID.ToString()
                         select new
                         {
                             Id = x.Id,
                             Customer = x.Customer,
                             ProdYYYYMM = x.ProdYYYYMM,
                             ProdOrderId = x.ProdOrderId,
                             SaleOrderId = x.SaleOrderId,
                             SapProductDescription = x.SapProductDescription,
                             SapProductDetail = x.SapProductDetail,
                             ProductType = x.ProductType,
                             CustomerSeq = x.CustomerSeq,
                             Line = x.Line,
                             Shop = x.Shop,
                             UniqueRemark = x.UniqueRemark,
                             DueDate = x.DueDate,
                             LotQty = x.LotQty,
                             RequestQty = x.RequestQty,
                             UnitPack = x.UnitPack,
                             FullPack = x.FullPack,
                             Remainpack = x.Remainpack,
                             SumPack = x.SumPack,
                             Printed = x.PN_CustomerPackingTag_GroupPrints.Count()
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

        [HttpPost("ProductionCustomer_Reprint_Tag/{OrderID}")]
        public IActionResult ProductionCustomer_Reprint_Tag(Int64 OrderID)
        {
            try
            {
                var q = (from order in db.DUMPDATA_SAP_ProductionOrderHeaders
                         where order.ProductionOrderID == OrderID && order.MainOrder == true
                         select new
                         {
                             ProductionOrderID = order.ProductionOrderID,
                             Customer = db.DUMPDATA_SAP_Accounts.Where(z => z.AccountId == (db.DUMPDATA_SAP_ProductDatas.Where(y => y.ProductId == order.ProductID).Select(y => y.ProductCust).First())).Select(z => z.ShortName).First(),
                             ProductID = order.ProductID,
                             ProductText = order.ProductText,
                             ProductDetail = db.DUMPDATA_SAP_ProductDatas.Where(z => z.ProductId == order.ProductID).Select(z => z.ProductDetail).FirstOrDefault()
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

        [HttpGet("BalanceStockFG")]
        public IActionResult BalanceStockFG()
        {
            try
            {
                ////    //List<clsBalanceStockFG> stock = new List<clsBalanceStockFG>(fnDataSap.BalanceStockFG("Prod"));

                var balance = fnDataSap.BalanceStockFG("Prod");
                var demand = fnDataSap.CustomerDemand_Remain("Prod");
                var SmRemain = fnDataSap.ProductionOrderRemain_SM("Prod");

                var receive = (from po_log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs
                               join rec in db.OS_Recieve_DocLines on new { po_log.PurchaseOrderId, po_log.PurchaseOrderLine } equals new { rec.PurchaseOrderId, rec.PurchaseOrderLine } into aa
                               from a1 in aa.DefaultIfEmpty()
                               join recgp in db.OS_Recieve_DocLineWeigh_GroupPrints on a1.Id equals recgp.OS_Recieve_DocLineId into bb
                               from b1 in bb.DefaultIfEmpty()
                               join pcl in db.OS_Recieve_ProcessControl_Line on a1.Id equals pcl.OS_Recieve_DocLineId into cc
                               from c1 in cc.DefaultIfEmpty()
                               join noti in db.DUMPDATA_SAP_Notification_NotReleaseds on c1.OS_Recieve_DocLine.DocId.ToString() equals noti.DocId into dd
                               from d1 in dd.DefaultIfEmpty()
                               join prod in db.DUMPDATA_SAP_ProductionOrderHeaders on po_log.ProductionOrderID equals prod.ProductionOrderID into ee
                               from e1 in ee.DefaultIfEmpty()
                               where a1.DocLineStatus != 0 && c1.OS_Recieve_ProcessControl_Header.DocStatus != 0// && e1.ProductID == "02-01-C10001-000415-01"
                               select new
                               {
                                   ProductID = e1.ProductID,
                                   //OS_Recieve_DocLineId = a1.DocId,
                                   AdjustQty = (a1 == null ? 0 : c1 == null ? (a1.DocLineType == 0 || a1.DocLineType == 4 ? a1.DeliveredQty : 0) : ((a1.DocLineType == 0 || a1.DocLineType == 4) ? (c1.OS_Recieve_ProcessControl_Header.DocStatus == 7 ? 0 : a1.DeliveredQty) : 0)),
                                   BeforeWeight = (a1 == null ? 0 : ((a1.DocLineType == 1 || a1.DocLineType == 3) && b1 == null ? a1.DeliveredQty : 0)),
                                   StockPD = (b1 == null ? 0 : ((b1.ReceiveDate == null && b1.IssueDate == null) || (b1.ReceiveDate != null && b1.IssueDate == null) && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0)),
                                   SendToLine = (b1 == null ? 0 : (b1.IssueDate != null && b1.OS_Recieve_DocLine.DocLineStatus != 1 && b1.OS_Recieve_DocLine.DocLineStatus != 0 ? b1.PageQty : 0)),
                                   Noti_NotReleased = (a1.DocLineType == 0 || a1.DocLineType == 4 ? 0 : (a1 != null && a1.DocLineStatus != 4 && b1 == null ? a1.DeliveredQty : (b1 == null && c1 == null ? a1.ConfirmQty : (b1 != null && c1 == null ? b1.PageQty : (b1 != null && c1 != null && c1.OS_Recieve_ProcessControl_Header.DocStatus == 4 && (d1 == null || d1.Cancel == true) ? 0 : b1.PageQty))))),
                                   ////}).ToList();
                               }).GroupBy(l => l.ProductID)
                              .Select(cl => new
                              {
                                  ProductID = cl.Key,
                                  AdjustPoQty = cl.Sum(c => c.AdjustQty),
                                  BeforeWeight = cl.Sum(c => c.BeforeWeight),
                                  StockPD = cl.Sum(c => c.StockPD),
                                  SendToLine = cl.Sum(c => c.SendToLine),
                                  Noti_NotReleased = cl.Sum(c => c.Noti_NotReleased),
                              }).ToList();

                var po = (from po_log in db.DUMPDATA_SAP_ProductionLogOutsourcePOs
                          join poremain in db.DUMPDATA_SAP_PurchaseOrderMonitorings on new { po_log.PurchaseOrderId, po_log.PurchaseOrderLine } equals new { poremain.PurchaseOrderId, poremain.PurchaseOrderLine } into aa
                          from a1 in aa.DefaultIfEmpty()
                          join prod in db.DUMPDATA_SAP_ProductionOrderHeaders on po_log.ProductionOrderID equals prod.ProductionOrderID into ee
                          from e1 in ee.DefaultIfEmpty()
                              //where e1.ProductID == "02-01-C10001-000415-01"
                          select new
                          {
                              ProductID = e1.ProductID,
                              RecieveBefore_Month11 = po_log.RecieveBefore_Month11,
                              OpenQty = (a1 == null ? 0 : a1.OpenQty),
                          }).GroupBy(l => l.ProductID)
                          .Select(cl => new
                          {
                              ProductID = cl.Key,
                              RecieveBefore_Month11 = cl.Sum(c => c.RecieveBefore_Month11),
                              OpenQty = cl.Sum(c => c.OpenQty),
                          }).ToList();

                var account = db.DUMPDATA_SAP_Accounts.Select(x => x).ToList();

                var data = (from x in balance
                            join re in receive on x.ProductID equals re.ProductID into aa
                            from a1 in aa.DefaultIfEmpty()
                            join por in po on x.ProductID equals por.ProductID into bb
                            from b1 in bb.DefaultIfEmpty()
                            join acc in account on x.ProductID.Substring(6, 6) equals acc.AccountId into cc
                            from c1 in cc.DefaultIfEmpty()
                            join dem in demand on x.ProductID equals dem.ProductID into dd
                            from d1 in dd.DefaultIfEmpty()
                            join sm in SmRemain on x.ProductID.Substring(2, x.ProductID.Length - 2) equals sm.ProductID.Substring(2, sm.ProductID.Length - 2) into ee
                            from e1 in ee.DefaultIfEmpty()
                            select new
                            {
                                ProductID = x.ProductID,
                                ProductName = x.ProductName,
                                ProductCategory = x.ProductCategory,
                                Account_ShotName = (c1 == null ? null : c1.ShortName),
                                Model = x.Model,
                                DemandRemain = (d1 == null ? 0 : d1.DemandRemain),
                                OpenOrder_SM = (e1 == null ? 0 : e1.Open),
                                OpenOrder_FG = x.OpenOrder,
                                OsRemainSum = (b1 == null ? 0 : b1.OpenQty) - (a1 == null || b1.OpenQty == 0 ? 0 : a1.AdjustPoQty) - (a1 == null || b1.OpenQty == 0 ? 0 : a1.Noti_NotReleased),
                                BeforeWeight = (a1 == null ? 0 : a1.BeforeWeight),
                                StockPD = (a1 == null ? 0 : a1.StockPD),
                                // InLine = ((a1 == null ? (x.AS_ConsumtionMatStatus == 2 ? x.PlanedQty : 0) : a1.SendToLine) + (b1 == null ? 0 : b1.RecieveBefore_Month11)) - x.FullfillQty,
                                StockOnHand = x.StockOnhand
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

        [HttpGet("ProductionCalSeqView")]
        public IActionResult ProductionCalSeqView(string SeqName)
        {
            try
            {
                var data = (from x in db.PD_ProductionRequestMatSEQs
                            join y in db.DUMPDATA_SAP_ProductionOrderHeaders on x.ProductionOrderID equals y.ProductionOrderID into y2
                            from yy in y2.DefaultIfEmpty()
                            join z in db.DUMPDATA_SAP_ProductionOrderHeaders on x.ProductionOrderID equals z.ProductionOrderID_SM into z2
                            from zz in z2.DefaultIfEmpty()
                            join a in db.DUMPDATA_SAP_ProductDatas on zz.ProductID equals a.ProductId into a2
                            from aa in a2.DefaultIfEmpty()
                            where x.SeqActive == true
                            select new
                            {
                                Id = x.Id,
                                calDatetime = x.CaldateTime,
                                estDatetime = x.CaldateTime.AddDays(x.EstimateDays),
                                RequestedEnd = (yy == null ? null : yy.RequestedEnd),
                                seqActive = x.SeqActive,
                                seqName = x.SeqName,
                                SM_ProductionOrder = x.ProductionOrderID,
                                SM_Status = (yy == null ? "" : yy.ProductionOrderStatusText),
                                SM_Planed = (yy == null ? 0 : yy.PlanedQty),
                                SM_Fullfill = (yy == null ? 0 : yy.FullfillQty),
                                AS_ProductionOrder = (zz == null ? "" : zz.ProductionOrderID.ToString()),
                                AS_Planed = (zz == null ? 0 : zz.PlanedQty),
                                AS_Fullfill = (zz == null ? 0 : zz.FullfillQty),
                                ProductID = (aa == null ? "" : aa.ProductId),
                                ProductName = (aa == null ? "" : aa.ProductName),
                                ProductDetail = (aa == null ? "" : aa.ProductDetail),
                                GroupOS = (aa == null ? "" : aa.GroupOS)
                            });

                if (!string.IsNullOrEmpty(SeqName))
                {
                    data = data.Where(x => x.seqName.Contains(SeqName));
                }

                var q = data.ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("ProductionCalSeqImport")]
        public ActionResult ProductionCalSeqImport(List<PD_ProductionRequestMatSEQ> items)
        {
            try
            {
                var c = items.GroupBy(x => x.ProductionOrderID).Select(x => new { ProductionOrderID = x.Key, Count = x.Count() }).ToList();
                if (c.Where(x => x.Count > 1).Count() > 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("มี Production Order ซ้ำกันในไฟล์ Import !!!");
                }

                DateTime now = DateTime.Now;
                foreach (var item in items)
                {
                    item.CreateBy = (item.CreateBy == null ? "3605" : item.CreateBy);
                    item.CreateDate = now;

                    var editSeq = db.PD_ProductionRequestMatSEQs.Where(x => x.ProductionOrderID == item.ProductionOrderID && x.SeqActive == true).Select(x => x).ToList();
                    foreach (var itemEdit in editSeq)
                    {
                        itemEdit.SeqActive = false;
                        db.PD_ProductionRequestMatSEQs.Update(itemEdit);
                        db.SaveChanges();
                    }
                }

                db.PD_ProductionRequestMatSEQs.AddRange(items);
                db.SaveChanges();

                return StatusCode(200);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpPost("Production_MatReadyToSupplyCheck_AS")]
        public IActionResult Production_MatReadyToSupplyCheck_AS(List<PD_ProductionRequestMatSEQ> items)
        {
            try
            {
                var c = items.GroupBy(x => x.AS_ProductionOrderID).Select(x => new { AS_ProductionOrderID = x.Key, Count = x.Count() }).ToList();
                if (c.Where(x => x.Count > 1).Count() > 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("มี Production Order AS ซ้ำกันในไฟล์ Import !!!");
                }

                List<Int64> ProductionAS = c.Select(x => x.AS_ProductionOrderID).ToList();
                var seqAS = db.PD_ProductionRequestMatSEQs.Where(x => ProductionAS.Contains(x.AS_ProductionOrderID) && x.SeqActive == true).Select(x => x).ToList();

                var data = (from x in c
                            join y in seqAS on x.AS_ProductionOrderID equals y.AS_ProductionOrderID into z1
                            from z in z1.DefaultIfEmpty()
                            select new
                            {
                                Id = Convert.ToInt64(z == null ? null : z.Id),
                                Status = (z == null ? 0 : 1),
                                StatusText = (z == null ? "ไม่พบข้อมูล SEQ Production Order CP" : "Ready To Supply"),
                                AS_ProductionOrderID = x.AS_ProductionOrderID,
                                CP_ProductionOrderID = (z == null ? 0 : z.ProductionOrderID),
                                SEQ = (z == null ? "" : z.SeqName)
                            }).OrderBy(x => x.Status).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpPost("Production_MatReadyToSupplyImport_AS")]
        public ActionResult Production_MatReadyToSupplyImport_AS(List<PD_ProductionRequestMatSEQ> items)
        {
            try
            {
                var c = items.GroupBy(x => x.AS_ProductionOrderID).Select(x => new { AS_ProductionOrderID = x.Key, Count = x.Count() }).ToList();
                if (c.Where(x => x.Count > 1).Count() > 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("มี Production Order AS ซ้ำกันในไฟล์ Import !!!");
                }

                List<Int64> ProductionAS = c.Select(x => x.AS_ProductionOrderID).ToList();
                var seqAS = db.PD_ProductionRequestMatSEQs.Where(x => ProductionAS.Contains(x.AS_ProductionOrderID) && x.SeqActive == true).Select(x => x).ToList();

                foreach (var item in seqAS)
                {
                    item.AS_MaterialReadyToSupply = true;
                    item.AS_Remark = items.Where(x => x.AS_ProductionOrderID == item.AS_ProductionOrderID).Select(x => x.AS_Remark).FirstOrDefault();
                }

                db.PD_ProductionRequestMatSEQs.UpdateRange(seqAS);
                db.SaveChanges();

                return StatusCode(200);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpPut("ProductionCalSeqActiveFalse")]
        public IActionResult ProductionCalSeqActiveFalse(Int64 id)
        {
            try
            {

                var q = db.PD_ProductionRequestMatSEQs.Where(x => x.Id == id).Select(x => x).FirstOrDefault();
                q.SeqActive = false;
                q.ChangeDate = DateTime.Now;

                db.Update(q);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Change Active Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        public class clsDayWeekOfMonth
        {
            public int? Week { get; set; }
            public DateTime? Date { get; set; }
            public string DateText { get; set; }
        }

        [HttpGet("ProductionRequireDatePlan_AS")] // lasted Date
        public IActionResult ProductionRequireDatePlan_AS(bool Seq)
        {
            try
            {
                CultureInfo cul = CultureInfo.CurrentCulture;
                DateTimeFormatInfo dateTimeFormats;
                dateTimeFormats = new CultureInfo("th-TH").DateTimeFormat;

                List<clsDayWeekOfMonth> DayWeekOfMonth = new List<clsDayWeekOfMonth>();

                DateTime fDate = DateTime.Now.Date;
                for (int i = 0; i < 45; i++)
                {
                    if (i == 0)
                    {
                        clsDayWeekOfMonth dow0 = new clsDayWeekOfMonth();
                        dow0.Week = null;
                        dow0.Date = null;
                        dow0.DateText = "ตก Due";
                        DayWeekOfMonth.Add(dow0);
                    }

                    clsDayWeekOfMonth dow = new clsDayWeekOfMonth();
                    DateTime Date = fDate.AddDays(i);
                    int weekNum = cul.Calendar.GetWeekOfYear(Date, CalendarWeekRule.FirstDay, DayOfWeek.Monday);

                    dow.Week = weekNum;
                    dow.Date = Date;
                    dow.DateText = Date.ToString("dddd", dateTimeFormats);
                    DayWeekOfMonth.Add(dow);
                }

                DateTime? maxDate = DayWeekOfMonth.Max(c => c.Date);

                var OS_Open = db.DUMPDATA_SAP_PurchaseOrderMonitorings.GroupBy(x => new { x.Ext_ProductionOrder }).Select(x => new { Ext_ProductionOrder = Convert.ToInt64(x.Key.Ext_ProductionOrder), SumDelivered = x.Sum(y => y.DeliveredQty), SumOpen = x.Sum(y => y.OpenQty) }).ToList();

                var maxUpdateField = db.PD_ProductionOrderUpdateFieldDetails
                                  .Where(x => x.PD_ProductionOrderUpdateFieldHeader.Status != 0 && x.PD_ProductionOrderUpdateFieldHeader.Status != 5 && x.PD_ProductionOrderUpdateFieldHeader.Status != 6
                                              && x.ErrorStep == false && x.Complete == false)
                                  .GroupBy(g => g.ProductionOrderID).Select(x => x.Max(y => y.Id)).ToArray();

                var updateFieldNotComplete = db.PD_ProductionOrderUpdateFieldDetails.Where(x => maxUpdateField.Contains(x.Id)).Select(x => new { x.ProductionOrderID, x.LatestEnd }).ToList();

                var preData = (from x in db.PD_ProductionRequestMatSEQs
                               join y in db.DUMPDATA_SAP_ProductionOrderHeaders on x.AS_ProductionOrderID equals y.ProductionOrderID into yy1
                               from yy in yy1.DefaultIfEmpty()
                               join a in db.DUMPDATA_SAP_Accounts on (yy == null ? "" : yy.ProductID.Substring(6, 6)) equals a.AccountId into aa1
                               from aa in aa1.DefaultIfEmpty()
                               join b in db.DUMPDATA_SAP_ProductDatas on (yy == null ? "" : yy.ProductID) equals b.ProductId into bb1
                               from bb in bb1.DefaultIfEmpty()
                               where x.AS_ProductionOrderID > 0 && x.SeqActive == true
                                     && ((yy == null ? 0 : yy.ProductionOrderStatusID) != 4 || (yy == null ? 0 : yy.ProductionOrderStatusID) != 5) && (yy == null ? 0 : yy.OpenQty) > 0
                                     && (yy == null ? null : yy.LatestEnd) <= maxDate
                               select new
                               {
                                   AS_Line = (bb == null ? "" : bb.Line),
                                   AS_Account = (aa == null ? "" : aa.ShortName),
                                   OS_Group = (bb == null ? "" : bb.GroupOS),
                                   SM_SEQ = x.SeqName,
                                   SM_ProductionOrderID = x.ProductionOrderID,
                                   SM_SupplyStatusText = db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.Where(z => z.ProductionOrderID == x.ProductionOrderID && z.OperationTypeText == "Supply").Select(z => z.StatusText).FirstOrDefault(),
                                   SM_Fullfill = (yy == null ? 0 : yy.SM_Fullfill),
                                   AS_ProductionOrderID = x.AS_ProductionOrderID,
                                   AS_ProductionStatusText = (yy == null ? "" : yy.ProductionOrderStatusText),
                                   AS_ProductID = (yy == null ? "" : yy.ProductID),
                                   AS_ProductText = (yy == null ? "" : yy.ProductText),
                                   AS_RequestEnd = (DateTime?)(yy == null ? null : yy.RequestedEnd.Value.Date),
                                   AS_LatestEnd = (DateTime?)(yy == null ? null : yy.LatestEnd.Value.Date),
                                   AS_ReffKey = (yy == null ? null : (yy.ProductSpecificationID == "" ? yy.WO : yy.ProductSpecificationID)),
                                   AS_Planed = (yy == null ? 0 : yy.PlanedQty),
                                   AS_Fullfill = (yy == null ? 0 : yy.FullfillQty),
                                   AS_Open = (yy == null ? 0 : yy.OpenQty)
                               }).ToList();

                var preDataOrder = preData.GroupBy(x => x.AS_ProductionOrderID).Select(x => x.Key).ToList();

                var processPlan = db.DUMPDATA_SAP_ProductionResourceReportingPoints.Where(x => preDataOrder.Contains(x.ProductionOrderID))
                                  .Select(x => new { ProductionOrderID = x.ProductionOrderID, Plan = ((x.PlannedProcessingTime / x.PlannedQuantity) * (x.PlannedQuantity - x.TotalConfirmedYield)) })
                                  .GroupBy(x => x.ProductionOrderID).Select(y => new { ProductionOrderID = y.Key, Plan = y.Sum(z => z.Plan) }).ToList();

                var productionRemark = db.PD_ProductionOrder_Remarks.Where(x => preDataOrder.Contains(x.ProductionOrderID)).Select(x => x).OrderByDescending(x => x.CreateDate).ToList();

                var preData2 = (from x in preData
                                join y in OS_Open on x.AS_ProductionOrderID equals y.Ext_ProductionOrder into yy1
                                from yy in yy1.DefaultIfEmpty()
                                join z in processPlan on x.AS_ProductionOrderID equals z.ProductionOrderID into zz1
                                from zz in zz1.DefaultIfEmpty()
                                select new
                                {
                                    AS_Line = x.AS_Line,
                                    AS_Account = x.AS_Account,
                                    OS_Group = x.OS_Group,
                                    SM_SEQ = x.SM_SEQ,
                                    SM_SEQ_Status = (x.SM_SEQ.ToString().Replace("U-", "U").Replace("U -", "U").Replace("u-", "U").Replace("u -", "U").IndexOf("-") > 0 ? "มีรอบ" : "ไม่กำหนดรอบ"),
                                    SM_ProductionOrderID = x.SM_ProductionOrderID,
                                    SM_SupplyStatusText = x.SM_SupplyStatusText,
                                    SM_Fullfill = x.SM_Fullfill,
                                    SM_ProblemMat = productionRemark.Where(a => a.Dept == "PC" && a.ProductionOrderID == x.SM_ProductionOrderID).Select(a => a).OrderByDescending(a => a.CreateDate).ToList(),
                                    OS_Open = (yy == null ? 0 : yy.SumOpen),
                                    OS_Delivered = (yy == null ? 0 : yy.SumDelivered),
                                    AS_ProductionOrderID = x.AS_ProductionOrderID,
                                    AS_ProductionStatusText = x.AS_ProductionStatusText,
                                    AS_ProductID = x.AS_ProductID,
                                    AS_ProductText = x.AS_ProductText,
                                    AS_RequestEnd = x.AS_RequestEnd,
                                    AS_LatestEnd = updateFieldNotComplete.Any(a => a.ProductionOrderID == x.AS_ProductionOrderID) == false ? x.AS_LatestEnd : updateFieldNotComplete.Where(a => a.ProductionOrderID == x.AS_ProductionOrderID).Select(a => a.LatestEnd).FirstOrDefault(),
                                    AS_ProblemMat = productionRemark.Where(a => a.Dept == "PC" && a.ProductionOrderID == x.AS_ProductionOrderID).Select(a => a).OrderByDescending(a => a.CreateDate).ToList(),
                                    AS_ConfirmEnd = productionRemark.Where(a => a.Dept == "PD" && a.Active == true && a.ProductionOrderID == x.AS_ProductionOrderID).Select(a => a.ConfirmDate).FirstOrDefault(),
                                    AS_ReffKey = x.AS_ReffKey,
                                    AS_Planed = x.AS_Planed,
                                    AS_Fullfill = x.AS_Fullfill,
                                    AS_Open = x.AS_Open,
                                    AS_ProcessPlan = (zz == null ? 0 : (zz.Plan / 60 / 60))
                                });

                if (Seq == true)
                {
                    preData2 = preData2.Where(x => x.SM_SEQ_Status == "มีรอบ");
                }

                preData2 = preData2.ToList();

                var data = (from x in DayWeekOfMonth
                            select new
                            {
                                Week = x.Week,
                                Date = x.Date,
                                DateText = x.DateText,

                                // Supply
                                SM_SupplyNotFinished_ProcessPlan = preData2.Where(z => z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
                                SM_SupplyNotFinished_Qty = preData2.Where(z => z.SM_SupplyStatusText != "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_Open),
                                SM_SupplyNotFinished_Detail = preData2.Where(z => z.SM_SupplyStatusText != "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_LatestEnd),

                                // Line1
                                Line1_ProcessPlan = preData2.Where(z => z.AS_Line == "LINE 1" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
                                Line1_Qty = preData2.Where(z => z.AS_Line == "LINE 1" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_Open),
                                Line1_Detail = preData2.Where(z => z.AS_Line == "LINE 1" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_LatestEnd),

                                // Line2
                                Line2_ProcessPlan = preData2.Where(z => z.AS_Line == "LINE 2" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
                                Line2_Qty = preData2.Where(z => z.AS_Line == "LINE 2" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_Open),
                                Line2_Detail = preData2.Where(z => z.AS_Line == "LINE 2" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_LatestEnd),

                                // Line3
                                Line3_ProcessPlan = preData2.Where(z => z.AS_Line == "LINE 3" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
                                Line3_Qty = preData2.Where(z => z.AS_Line == "LINE 3" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_Open),
                                Line3_Detail = preData2.Where(z => z.AS_Line == "LINE 3" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_LatestEnd),

                                // Line4
                                Line4_ProcessPlan = preData2.Where(z => z.AS_Line == "LINE 4" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
                                Line4_Qty = preData2.Where(z => z.AS_Line == "LINE 4" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_Open),
                                Line4_Detail = preData2.Where(z => z.AS_Line == "LINE 4" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_LatestEnd),

                                // Line5
                                Line5_ProcessPlan = preData2.Where(z => z.AS_Line == "LINE 5" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
                                Line5_Qty = preData2.Where(z => z.AS_Line == "LINE 5" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_Open),
                                Line5_Detail = preData2.Where(z => z.AS_Line == "LINE 5" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_LatestEnd),

                                // Line6
                                Line6_ProcessPlan = preData2.Where(z => z.AS_Line == "LINE 6" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
                                Line6_Qty = preData2.Where(z => z.AS_Line == "LINE 6" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_Open),
                                Line6_Detail = preData2.Where(z => z.AS_Line == "LINE 6" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_LatestEnd),

                                // Line7
                                Line7_ProcessPlan = preData2.Where(z => z.AS_Line == "LINE 7" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
                                Line7_Qty = preData2.Where(z => z.AS_Line == "LINE 7" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_Open),
                                Line7_Detail = preData2.Where(z => z.AS_Line == "LINE 7" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_LatestEnd),

                                // Line8
                                Line8_ProcessPlan = preData2.Where(z => z.AS_Line == "LINE 8" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
                                Line8_Qty = preData2.Where(z => z.AS_Line == "LINE 8" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_Open),
                                Line8_Detail = preData2.Where(z => z.AS_Line == "LINE 8" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_LatestEnd),

                                // Unknown
                                Unknown_ProcessPlan = preData2.Where(z => (z.AS_Line == "" || z.AS_Line == null) && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
                                Unknown_Qty = preData2.Where(z => (z.AS_Line == "" || z.AS_Line == null) && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Sum(z => z.AS_Open),
                                Unknown_Detail = preData2.Where(z => (z.AS_Line == "" || z.AS_Line == null) && (x.Date == null ? z.AS_LatestEnd < fDate : z.AS_LatestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_LatestEnd)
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

        //[HttpGet("ProductionRequireDatePlan_AS")]
        //public IActionResult ProductionRequireDatePlan_AS()
        //{
        //    try
        //    {            
        //        CultureInfo cul = CultureInfo.CurrentCulture;
        //        DateTimeFormatInfo dateTimeFormats;
        //        dateTimeFormats = new CultureInfo("th-TH").DateTimeFormat;

        //        List<clsDayWeekOfMonth> DayWeekOfMonth = new List<clsDayWeekOfMonth>();

        //        DateTime fDate = DateTime.Now.Date;
        //        for (int i = 0; i < 45; i++)
        //        {
        //            if (i==0)
        //            {
        //                clsDayWeekOfMonth dow0 = new clsDayWeekOfMonth();
        //                dow0.Week = null;
        //                dow0.Date = null;
        //                dow0.DateText = "ตก Due";
        //                DayWeekOfMonth.Add(dow0);
        //            }

        //            clsDayWeekOfMonth dow = new clsDayWeekOfMonth();
        //            DateTime Date = fDate.AddDays(i);           
        //            int weekNum = cul.Calendar.GetWeekOfYear(Date, CalendarWeekRule.FirstDay,DayOfWeek.Monday);

        //            dow.Week = weekNum;
        //            dow.Date = Date;
        //            dow.DateText = Date.ToString("dddd", dateTimeFormats);
        //            DayWeekOfMonth.Add(dow);
        //        }

        //        DateTime? maxDate = DayWeekOfMonth.Max(c => c.Date);

        //        var OS_Open = db.DUMPDATA_SAP_PurchaseOrderMonitorings.GroupBy(x => new { x.Ext_ProductionOrder }).Select(x => new { Ext_ProductionOrder = Convert.ToInt64(x.Key.Ext_ProductionOrder), SumDelivered = x.Sum(y => y.DeliveredQty), SumOpen = x.Sum(y => y.OpenQty) }).ToList();

        //        var preData = (from x in db.PD_ProductionRequestMatSEQs
        //                       join y in db.DUMPDATA_SAP_ProductionOrderHeaders on x.AS_ProductionOrderID equals y.ProductionOrderID into yy1
        //                       from yy in yy1.DefaultIfEmpty()
        //                       join a in db.DUMPDATA_SAP_Accounts on (yy == null ? "" : yy.ProductID.Substring(6, 6)) equals a.AccountId into aa1
        //                       from aa in aa1.DefaultIfEmpty()
        //                       join b in db.DUMPDATA_SAP_ProductDatas on (yy == null ? "" : yy.ProductID) equals b.ProductId into bb1
        //                       from bb in bb1.DefaultIfEmpty()
        //                       where x.AS_ProductionOrderID > 0 && x.SeqActive == true
        //                             && ((yy == null ? 0 : yy.ProductionOrderStatusID) != 4 || (yy == null ? 0 : yy.ProductionOrderStatusID) != 5) && (yy == null ? 0 : yy.OpenQty) > 0
        //                             && (yy == null ? null : yy.RequestedEnd) <= maxDate
        //                       select new
        //                       {
        //                           AS_Line = (bb == null ? "" : bb.Line),
        //                           AS_Account = (aa == null ? "" : aa.ShortName),
        //                           OS_Group = (bb == null ? "" : bb.GroupOS),
        //                           SM_SEQ = x.SeqName,
        //                           SM_ProductionOrderID = x.ProductionOrderID,
        //                           SM_SupplyStatusText = db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.Where(z=>z.ProductionOrderID == x.ProductionOrderID && z.OperationTypeText == "Supply").Select(z=>z.StatusText).FirstOrDefault(),
        //                           SM_Fullfill = (yy == null ? 0 : yy.SM_Fullfill),   
        //                           AS_ProductionOrderID = x.AS_ProductionOrderID,
        //                           AS_ProductionStatusText = (yy == null ? "" : yy.ProductionOrderStatusText),
        //                           AS_ProductID = (yy == null ? "" : yy.ProductID),
        //                           AS_ProductText = (yy == null ? "" : yy.ProductText),                         
        //                           AS_RequestEnd = (DateTime?)(yy == null ? null : yy.RequestedEnd.Value.Date),
        //                           AS_ReffKey = (yy == null ? null : (yy.ProductSpecificationID == "" ? yy.WO : yy.ProductSpecificationID)),
        //                           AS_Planed = (yy == null ? 0 : yy.PlanedQty),
        //                           AS_Fullfill = (yy == null ? 0 : yy.FullfillQty),
        //                           AS_Open = (yy == null ? 0 : yy.OpenQty)
        //                       }).ToList();

        //        var preDataOrder = preData.GroupBy(x => x.AS_ProductionOrderID).Select(x => x.Key).ToList();

        //        var processPlan = db.DUMPDATA_SAP_ProductionResourceReportingPoints.Where(x => preDataOrder.Contains(x.ProductionOrderID))
        //                          .Select(x => new { ProductionOrderID = x.ProductionOrderID, Plan = ((x.PlannedProcessingTime / x.PlannedQuantity) * (x.PlannedQuantity - x.TotalConfirmedYield)) })
        //                          .GroupBy(x => x.ProductionOrderID).Select(y => new { ProductionOrderID = y.Key, Plan = y.Sum(z => z.Plan) }).ToList();

        //        var preData2 = (from x in preData
        //                        join y in OS_Open on x.AS_ProductionOrderID equals y.Ext_ProductionOrder into yy1
        //                        from yy in yy1.DefaultIfEmpty()
        //                        join z in processPlan on x.AS_ProductionOrderID equals z.ProductionOrderID into zz1
        //                        from zz in zz1.DefaultIfEmpty()
        //                        select new
        //                        {
        //                            AS_Line = x.AS_Line,
        //                            AS_Account = x.AS_Account,
        //                            OS_Group = x.OS_Group,
        //                            SM_SEQ = x.SM_SEQ,
        //                            SM_ProductionOrderID = x.SM_ProductionOrderID,
        //                            SM_SupplyStatusText = x.SM_SupplyStatusText,
        //                            SM_Fullfill = x.SM_Fullfill,
        //                            OS_Open = (yy == null ? 0 : yy.SumOpen),
        //                            OS_Delivered = (yy == null ? 0 : yy.SumDelivered),                                    
        //                            AS_ProductionOrderID = x.AS_ProductionOrderID,
        //                            AS_ProductionStatusText = x.AS_ProductionStatusText,
        //                            AS_ProductID = x.AS_ProductID,
        //                            AS_ProductText = x.AS_ProductText,
        //                            AS_RequestEnd = x.AS_RequestEnd,
        //                            AS_ReffKey = x.AS_ReffKey,
        //                            AS_Planed = x.AS_Planed,
        //                            AS_Fullfill = x.AS_Fullfill,
        //                            AS_Open = x.AS_Open,
        //                            AS_ProcessPlan = (zz == null ? 0 : (zz.Plan/60/60))
        //                        }).ToList();

        //        var data = (from x in DayWeekOfMonth
        //                    select new
        //                    {
        //                        Week = x.Week,
        //                        Date = x.Date,
        //                        DateText = x.DateText,
        //                        SM_SupplyNotFinished_ProcessPlan = preData2.Where(z => z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
        //                        SM_SupplyNotFinished_Qty = preData2.Where(z => z.SM_SupplyStatusText != "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        SM_SupplyNotFinished_Detail = preData2.Where(z => z.SM_SupplyStatusText != "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_RequestEnd),

        //                        Line1_ProcessPlan = preData2.Where(z => z.AS_Line == "LINE 1" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
        //                        Line1_Qty = preData2.Where(z => z.AS_Line == "LINE 1" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        Line1_Detail = preData2.Where(z => z.AS_Line == "LINE 1" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z=>z.AS_RequestEnd),

        //                        Line2_ProcessPlan = preData2.Where(z => z.AS_Line == "LINE 2" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
        //                        Line2_Qty = preData2.Where(z => z.AS_Line == "LINE 2" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        Line2_Detail = preData2.Where(z => z.AS_Line == "LINE 2" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_RequestEnd),

        //                        Line3_ProcessPlan = preData2.Where(z => z.AS_Line == "LINE 3" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
        //                        Line3_Qty = preData2.Where(z => z.AS_Line == "LINE 3" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        Line3_Detail = preData2.Where(z => z.AS_Line == "LINE 3" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_RequestEnd),

        //                        Line4_ProcessPlan = preData2.Where(z => z.AS_Line == "LINE 4" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
        //                        Line4_Qty = preData2.Where(z => z.AS_Line == "LINE 4" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        Line4_Detail = preData2.Where(z => z.AS_Line == "LINE 4" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_RequestEnd),

        //                        Line5_ProcessPlan = preData2.Where(z => z.AS_Line == "LINE 5" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
        //                        Line5_Qty = preData2.Where(z => z.AS_Line == "LINE 5" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        Line5_Detail = preData2.Where(z => z.AS_Line == "LINE 5" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_RequestEnd),

        //                        Line6_ProcessPlan = preData2.Where(z => z.AS_Line == "LINE 6" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
        //                        Line6_Qty =  preData2.Where(z => z.AS_Line == "LINE 6" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        Line6_Detail = preData2.Where(z => z.AS_Line == "LINE 6" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_RequestEnd),

        //                        Line7_ProcessPlan = preData2.Where(z => z.AS_Line == "LINE 7" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
        //                        Line7_Qty = preData2.Where(z => z.AS_Line == "LINE 7" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        Line7_Detail = preData2.Where(z => z.AS_Line == "LINE 7" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_RequestEnd),

        //                        Line8_ProcessPlan = preData2.Where(z => z.AS_Line == "LINE 8" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
        //                        Line8_Qty = preData2.Where(z => z.AS_Line == "LINE 8" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        Line8_Detail = preData2.Where(z => z.AS_Line == "LINE 8" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_RequestEnd),

        //                        Unknown_ProcessPlan = preData2.Where(z => (z.AS_Line == "" || z.AS_Line == null) && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_ProcessPlan),
        //                        Unknown_Qty = preData2.Where(z => (z.AS_Line == "" || z.AS_Line == null) && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        Unknown_Detail = preData2.Where(z => (z.AS_Line == "" || z.AS_Line == null) && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_RequestEnd)
        //                    }).ToList();

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex.Message);
        //    }
        //}

        //[HttpGet("ProductionRequireDatePlan_AS2")]
        //public IActionResult ProductionRequireDatePlan_AS2()
        //{
        //    try
        //    {
        //        CultureInfo cul = CultureInfo.CurrentCulture;
        //        DateTimeFormatInfo dateTimeFormats;
        //        dateTimeFormats = new CultureInfo("th-TH").DateTimeFormat;

        //        List<clsDayWeekOfMonth> DayWeekOfMonth = new List<clsDayWeekOfMonth>();

        //        DateTime fDate = DateTime.Now.Date;
        //        for (int i = 0; i < 45; i++)
        //        {
        //            if (i == 0)
        //            {
        //                clsDayWeekOfMonth dow0 = new clsDayWeekOfMonth();
        //                dow0.Week = null;
        //                dow0.Date = null;
        //                dow0.DateText = "ค้าง";
        //                DayWeekOfMonth.Add(dow0);
        //            }

        //            clsDayWeekOfMonth dow = new clsDayWeekOfMonth();
        //            DateTime Date = fDate.AddDays(i);
        //            int weekNum = cul.Calendar.GetWeekOfYear(Date, CalendarWeekRule.FirstDay, DayOfWeek.Monday);

        //            dow.Week = weekNum;
        //            dow.Date = Date;
        //            dow.DateText = Date.ToString("dddd", dateTimeFormats);
        //            DayWeekOfMonth.Add(dow);
        //        }

        //        DateTime? maxDate = DayWeekOfMonth.Max(c => c.Date);

        //        var OS_Open = db.DUMPDATA_SAP_PurchaseOrderMonitorings.GroupBy(x => new { x.Ext_ProductionOrder }).Select(x => new { Ext_ProductionOrder = Convert.ToInt64(x.Key.Ext_ProductionOrder), SumDelivered = x.Sum(y => y.DeliveredQty), SumOpen = x.Sum(y => y.OpenQty) }).ToList();

        //        var preData = (from x in db.DUMPDATA_SAP_ProductionOrderHeaders
        //                       join y in db.PD_ProductionRequestMatSEQs on x.ProductionOrderID equals y.AS_ProductionOrderID into yy1
        //                       from yy in yy1.DefaultIfEmpty()
        //                           //join z in db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.Where(z => z.OperationTypeText == "Supply")
        //                           //          .GroupBy(z => new { z.ProductionOrderID, z.StatusText }).Select(z => new { ProductionOrderID = z.Key.ProductionOrderID, StatusText = z.Key.StatusText }).ToList()
        //                           //       on (yy == null ? 0 : (yy.ProductionOrderID_SM == null ? 0 : yy.ProductionOrderID_SM)) equals z.ProductionOrderID into zz1
        //                           //from zz in zz1.DefaultIfEmpty()
        //                           //join o in OS_Open on (yy == null ? 0 : yy.ProductionOrderID) equals o.Ext_ProductionOrder into oo1
        //                           //from oo in oo1.DefaultIfEmpty()
        //                       join a in db.DUMPDATA_SAP_Accounts on x.ProductID.Substring(6, 6) equals a.AccountId into aa1
        //                       from aa in aa1.DefaultIfEmpty()
        //                       join b in db.DUMPDATA_SAP_ProductDatas on x.ProductID equals b.ProductId into bb1
        //                       from bb in bb1.DefaultIfEmpty()
        //                       where x.AS_ProductionOrderID > 0 && x.SeqActive == true
        //                             && ((yy == null ? 0 : yy.ProductionOrderStatusID) != 4 || (yy == null ? 0 : yy.ProductionOrderStatusID) != 5) && (yy == null ? 0 : yy.OpenQty) > 0
        //                             && (yy == null ? null : yy.RequestedEnd) <= maxDate
        //                       select new
        //                       {
        //                           AS_Line = (bb == null ? "" : bb.Line),
        //                           AS_Account = (aa == null ? "" : aa.ShortName),
        //                           OS_Group = (bb == null ? "" : bb.GroupOS),
        //                           SM_ProductionOrderID = x.ProductionOrderID,
        //                           SM_SupplyStatusText = db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.Where(z => z.ProductionOrderID == x.ProductionOrderID).Select(z => z.StatusText).FirstOrDefault(),
        //                           SM_Fullfill = (yy == null ? 0 : yy.SM_Fullfill),
        //                           //OS_Delivered = (oo == null ? 0 : oo.SumDelivered),/*OS_Open.Where(z => z.Ext_ProductionOrder == x.AS_ProductionOrderID).Select(z => z.SumDelivered).FirstOrDefault(),*/
        //                           //OS_Open = (oo == null ? 0 : oo.SumOpen),/*OS_Open.Where(z =>z.Ext_ProductionOrder == x.AS_ProductionOrderID).Select(z=>z.SumOpen).FirstOrDefault(),*/
        //                           AS_ProductionOrderID = x.AS_ProductionOrderID,
        //                           AS_ProductionStatusText = (yy == null ? "" : yy.ProductionOrderStatusText),
        //                           AS_ProductID = (yy == null ? "" : yy.ProductID),
        //                           AS_ProductText = (yy == null ? "" : yy.ProductText),
        //                           AS_RequestEnd = (DateTime?)(yy == null ? null : yy.RequestedEnd.Value.Date),
        //                           AS_ReffKey = (yy == null ? null : (yy.ProductSpecificationID == "" ? yy.WO : yy.ProductSpecificationID)),
        //                           AS_Planed = (yy == null ? 0 : yy.PlanedQty),
        //                           AS_Fullfill = (yy == null ? 0 : yy.FullfillQty),
        //                           AS_Open = (yy == null ? 0 : yy.OpenQty)
        //                       }).ToList();

        //        var preData2 = (from x in preData
        //                        join y in OS_Open on x.AS_ProductionOrderID equals y.Ext_ProductionOrder into yy1
        //                        from yy in yy1.DefaultIfEmpty()
        //                        select new
        //                        {
        //                            AS_Line = x.AS_Line,
        //                            AS_Account = x.AS_Account,
        //                            OS_Group = x.OS_Group,
        //                            SM_ProductionOrderID = x.SM_ProductionOrderID,
        //                            SM_SupplyStatusText = x.SM_SupplyStatusText,
        //                            SM_Fullfill = x.SM_Fullfill,
        //                            OS_Open = (yy == null ? 0 : yy.SumOpen),
        //                            OS_Delivered = (yy == null ? 0 : yy.SumDelivered),
        //                            AS_ProductionOrderID = x.AS_ProductionOrderID,
        //                            AS_ProductionStatusText = x.AS_ProductionStatusText,
        //                            AS_ProductID = x.AS_ProductID,
        //                            AS_ProductText = x.AS_ProductText,
        //                            AS_RequestEnd = x.AS_RequestEnd,
        //                            AS_ReffKey = x.AS_ReffKey,
        //                            AS_Planed = x.AS_Planed,
        //                            AS_Fullfill = x.AS_Fullfill,
        //                            AS_Open = x.AS_Open
        //                        }).ToList();

        //        var data = (from x in DayWeekOfMonth
        //                    select new
        //                    {
        //                        Week = x.Week,
        //                        Date = x.Date,
        //                        DateText = x.DateText,
        //                        SM_SupplyNotFinished_Qty = preData2.Where(z => z.SM_SupplyStatusText != "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        SM_SupplyNotFinished_Detail = preData2.Where(z => z.SM_SupplyStatusText != "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_RequestEnd),
        //                        Line1_Qty = preData2.Where(z => z.AS_Line == "LINE 1" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        Line1_Detail = preData2.Where(z => z.AS_Line == "LINE 1" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_RequestEnd),
        //                        Line2_Qty = preData2.Where(z => z.AS_Line == "LINE 2" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        Line2_Detail = preData2.Where(z => z.AS_Line == "LINE 2" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_RequestEnd),
        //                        Line3_Qty = preData2.Where(z => z.AS_Line == "LINE 3" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        Line3_Detail = preData2.Where(z => z.AS_Line == "LINE 3" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_RequestEnd),
        //                        Line4_Qty = preData2.Where(z => z.AS_Line == "LINE 4" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        Line4_Detail = preData2.Where(z => z.AS_Line == "LINE 4" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_RequestEnd),
        //                        Line5_Qty = preData2.Where(z => z.AS_Line == "LINE 5" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        Line5_Detail = preData2.Where(z => z.AS_Line == "LINE 5" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_RequestEnd),
        //                        Line6_Qty = preData2.Where(z => z.AS_Line == "LINE 6" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        Line6_Detail = preData2.Where(z => z.AS_Line == "LINE 6" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_RequestEnd),
        //                        Line7_Qty = preData2.Where(z => z.AS_Line == "LINE 7" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        Line7_Detail = preData2.Where(z => z.AS_Line == "LINE 7" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_RequestEnd),
        //                        Line8_Qty = preData2.Where(z => z.AS_Line == "LINE 8" && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        Line8_Detail = preData2.Where(z => z.AS_Line == "LINE 8" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_RequestEnd),
        //                        Unknown_Qty = preData2.Where(z => (z.AS_Line == "" || z.AS_Line == null) && z.SM_SupplyStatusText == "Finished" && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Sum(z => z.AS_Open),
        //                        Unknown_Detail = preData2.Where(z => (z.AS_Line == "" || z.AS_Line == null) && (x.Date == null ? z.AS_RequestEnd < fDate : z.AS_RequestEnd == x.Date)).Select(z => z).OrderBy(z => z.AS_RequestEnd)
        //                    }).ToList();

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex.Message);
        //    }
        //}

        #region Production Remark

        [HttpGet("ProductionRemark_ViewAll")]
        public IActionResult ProductionRemark_ViewAll(string Dept, bool ActiveOnly)
        {
            try
            {
                var data = (from x in db.PD_ProductionOrder_Remarks
                            join y in db.DUMPDATA_SAP_ProductionOrderHeaders on x.ProductionOrderID equals y.ProductionOrderID into y1
                            from yy in y1.DefaultIfEmpty()
                            where x.Dept == Dept
                            select new
                            {
                                Id = x.Id,
                                ProductionOrderID = x.ProductionOrderID,
                                ProductText = (yy == null ? "" : yy.ProductText),
                                RequestedEnd = (yy == null ? null : yy.RequestedEnd),
                                LatestEnd = (yy == null ? null : yy.LatestEnd),
                                Import = x.Import,
                                Active = x.Active,
                                HaveSeqNotShow = x.HaveSeqNotShow,
                                ConfirmDate = x.ConfirmDate,
                                Remark = x.Remark,
                                CreateDate = x.CreateDate
                            });

                if (ActiveOnly == true)
                {
                    data = data.Where(x => x.Active == true);
                }
                data.ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("ProductionRemark_ViewByOrder")]
        public IActionResult ProductionRemark_ViewByOrder(Int64 ProductionOrderID)
        {
            try
            {
                var data = (from x in db.PD_ProductionOrder_Remarks
                            where x.ProductionOrderID == ProductionOrderID
                            orderby x.CreateDate descending
                            select new
                            {
                                Id = x.Id,
                                Import = x.Import,
                                Active = x.Active,
                                HaveSeqNotShow = x.HaveSeqNotShow,
                                ConfirmDate = x.ConfirmDate,
                                Remark = x.Remark,
                                CreateDate = x.CreateDate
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

        [HttpPost("ProductionRemark_Import")]
        public IActionResult ProductionRemark_Import(string Dept, bool ClearImport, List<PD_ProductionOrder_Remark> listRemark)
        {
            try
            {
                if (listRemark.Count == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่มีรายการ Import !!");
                }

                var oldProductionRemark = db.PD_ProductionOrder_Remarks.Where(x => x.Dept == Dept && x.Active == true).Select(x => x);
                if (ClearImport == false)
                {
                    List<Int64> listProductionOrderID = new List<Int64>();
                    listProductionOrderID.AddRange(listRemark.GroupBy(x => x.ProductionOrderID).Select(x => x.Key).ToList());
                    oldProductionRemark = oldProductionRemark.Where(x => listProductionOrderID.Contains(x.ProductionOrderID));
                }

                oldProductionRemark.ToList();

                foreach (var item in oldProductionRemark)
                {
                    item.Active = false;
                }

                DateTime now = DateTime.Now;
                foreach (var item in listRemark)
                {
                    if (item.Dept != "PD" || item.Dept != "PN")
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult("ใส่แผนกไม่ตรงตามข้อกำหนด !!");
                    }

                    item.Dept = Dept;
                    item.Active = true;
                    item.CreateDate = now;
                    item.CreateBy = "3605";
                }

                db.PD_ProductionOrder_Remarks.UpdateRange(oldProductionRemark);
                db.PD_ProductionOrder_Remarks.AddRange(listRemark);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Import Seccess");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("ProductionRemark_KeyManual")]
        public IActionResult ProductionRemark_KeyManual(string Dept, PD_ProductionOrder_Remark Remark)
        {
            try
            {
                DateTime now = DateTime.Now;

                var oldProductionRemark = db.PD_ProductionOrder_Remarks.Where(x => x.Dept == Dept && x.Active == true && x.ProductionOrderID == Remark.ProductionOrderID).FirstOrDefault();

                oldProductionRemark.Active = false;

                Remark.Dept = Dept;
                Remark.Active = true;
                Remark.CreateDate = now;
                Remark.CreateBy = "3605";

                db.PD_ProductionOrder_Remarks.Update(oldProductionRemark);
                db.PD_ProductionOrder_Remarks.Add(Remark);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Import Seccess");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("ProductionRemark_Cancel")]
        public IActionResult ProductionRemark_Cancel(Int64 Id)
        {
            try
            {
                var oldProductionRemark = db.PD_ProductionOrder_Remarks.Where(x => x.Id == Id).FirstOrDefault();

                oldProductionRemark.Active = false;

                db.PD_ProductionOrder_Remarks.Update(oldProductionRemark);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Import Seccess");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        #endregion

        [HttpPost("ConfirmationWithProductionOrder")]
        public IActionResult ConfirmationWithProductionOrder(List<Int64> listProductionOrderID)
        {
            try
            {
                var gProductionOrderID = listProductionOrderID.GroupBy(x => x).Select(x => x.Key).ToList();

                var productionOrderHeader = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => gProductionOrderID.Contains(x.ProductionOrderID)).Select(x => new
                {
                    ProductionOrderID = x.ProductionOrderID,
                    OutputProductName = x.ProductText,
                    TaskSupplyID = db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.Where(y => y.ProductionOrderID == x.ProductionOrderID && y.OperationTypeText == "Supply").Select(y => y.TaskID).FirstOrDefault()
                }).ToList();
                var supplyPlaned = fnDataSap.ProductionOrderSupplyPlaned("Prod", gProductionOrderID);
                var confirmation = fnDataSap.ProductionOrderConfirmation("Prod", gProductionOrderID)
                                   .Select(x => new { x.ProductionOrderID, x.TaskID, x.OperationTypeID, x.ProductID, x.ProductName, x.LogisticArea, x.IdentifiedStockID, x.ConfirmQuantity, ManualAdd = (supplyPlaned.Where(y => y.ProductionOrderID == x.ProductionOrderID && y.ProductID == x.ProductID).Count() > 0 ? 0 : 1) });
                var shopfloorSupply = fnDataShopFloor.ProductionOrderSupplyComplete(gProductionOrderID);

                var productOfOrder = supplyPlaned.Select(x => new { x.ProductionOrderID, ReffMainProductID = x.ProductID, x.ProductID, x.ProductName, IdentifiedStockID = "#", ManualAdd = 0 })
                             .Concat(shopfloorSupply.Select(x => new { x.ProductionOrderID, ReffMainProductID = (x.ManualAdd == 1 ? (x.ReplaceProductID == null ? x.ProductID : x.ReplaceProductID) : x.ProductID), x.ProductID, x.ProductName, x.IdentifiedStockID, x.ManualAdd }))
                             .Concat(confirmation.Select(x => new
                             {
                                 x.ProductionOrderID,
                                 ReffMainProductID = (supplyPlaned.Where(y => y.ProductionOrderID == x.ProductionOrderID && y.ProductID == x.ProductID).Count() > 0 ? x.ProductID : (shopfloorSupply.Where(z => z.ProductionOrderID == x.ProductionOrderID && z.ProductID == x.ProductID && z.ManualAdd == 1).Select(z => (z == null || z.ReplaceProductID == "") ? x.ProductID : z.ReplaceProductID).FirstOrDefault())),
                                 x.ProductID,
                                 x.ProductName,
                                 x.IdentifiedStockID,
                                 x.ManualAdd
                             }))
                             .GroupBy(x => x).Select(x => new { x.Key.ProductionOrderID, x.Key.ReffMainProductID, x.Key.ProductID, x.Key.ProductName, x.Key.IdentifiedStockID, x.Key.ManualAdd }).ToList().OrderBy(x => x.ReffMainProductID).ThenBy(x => x.ManualAdd).ThenBy(x => x.IdentifiedStockID);

                var MakeViewByTaskReport = fnDataSap.ProductionOrderInputPlanedByTask("Prod", "1", gProductionOrderID).Select(x => new
                {
                    ProductionOrderID = x.ProductionOrderID,
                    TaskMakeID = x.TaskID,
                    ProductID = x.ProductID,
                    ProductName = x.ProductName,
                    IdentifiedStockID = "#",
                    ManualAdd = 0,
                    PlannedQuantity = Convert.ToDecimal(Math.Abs(x.PlanedQuantity)),
                    ConfirmQuantity = Convert.ToDecimal(0),
                    Diff = Convert.ToDecimal(x.PlanedQuantity),
                    ScarpQuantity = Convert.ToDecimal(0)
                }).Concat(confirmation.Where(x => x.OperationTypeID == "1").Select(x => new
                {
                    ProductionOrderID = x.ProductionOrderID,
                    TaskMakeID = x.TaskID,
                    ProductID = x.ProductID,
                    ProductName = x.ProductName,
                    IdentifiedStockID = x.IdentifiedStockID,
                    ManualAdd = x.ManualAdd,
                    PlannedQuantity = Convert.ToDecimal(0),
                    ConfirmQuantity = Convert.ToDecimal(Math.Abs(x.LogisticArea != "WH03-TEMP" ? x.ConfirmQuantity : 0)),
                    Diff = (Convert.ToDecimal(0) - Convert.ToDecimal(Math.Abs(x.LogisticArea != "WH03-TEMP" ? x.ConfirmQuantity : 0))),
                    ScarpQuantity = Convert.ToDecimal(x.LogisticArea == "WH03-TEMP" ? x.ConfirmQuantity : 0)
                })).OrderBy(x => x.ProductionOrderID).ThenBy(x => x.TaskMakeID).ThenBy(x => x.ProductID).ThenBy(x => x.IdentifiedStockID).ToList();

                var detailOfOrder = (from x in productOfOrder
                                     orderby x.ProductID, x.IdentifiedStockID, x.ManualAdd
                                     select new
                                     {
                                         ProductionOrderID = x.ProductionOrderID,
                                         ReffMainProductID = x.ReffMainProductID,
                                         ProductID = x.ProductID,
                                         ProductName = x.ProductName,
                                         IdentifiedStockID = x.IdentifiedStockID,
                                         ManualAdd = x.ManualAdd,
                                         PlanedSupply = (x.IdentifiedStockID == "#" ? supplyPlaned.Where(y => y.ProductionOrderID == x.ProductionOrderID && y.ProductID == x.ProductID).Sum(y => y.PlanedQuantity) : 0),
                                         ShopfloorSupply = (shopfloorSupply.Where(y => y.ProductionOrderID == x.ProductionOrderID && y.IdentifiedStockID == x.IdentifiedStockID && y.ManualAdd == x.ManualAdd).Sum(y => y.PostedQty)),
                                         ConfirmSupply = (Math.Abs(confirmation.Where(y => y.ProductionOrderID == x.ProductionOrderID && y.IdentifiedStockID == x.IdentifiedStockID && y.ManualAdd == x.ManualAdd && y.OperationTypeID == "10" && y.LogisticArea.EndsWith("PREPARATION")).Sum(y => y.ConfirmQuantity))
                                                         + (x.ManualAdd == 1 ? shopfloorSupply.Where(y => y.ProductionOrderID == x.ProductionOrderID && y.IdentifiedStockID == x.IdentifiedStockID && y.ManualAdd == 1).Sum(y => y.PostedQty) : 0)),
                                         ConfirmMake = Math.Abs(confirmation.Where(y => y.ProductionOrderID == x.ProductionOrderID && y.IdentifiedStockID == x.IdentifiedStockID && y.ManualAdd == x.ManualAdd && y.OperationTypeID == "1" && !y.LogisticArea.EndsWith("TEMP")).Sum(y => y.ConfirmQuantity)),
                                         ConfirmScarp = Math.Abs(confirmation.Where(y => y.ProductionOrderID == x.ProductionOrderID && y.IdentifiedStockID == x.IdentifiedStockID && y.ManualAdd == x.ManualAdd && y.OperationTypeID == "1" && y.LogisticArea.EndsWith("TEMP")).Sum(y => y.ConfirmQuantity))
                                     }).ToList();

                var Order = (from x in productOfOrder.GroupBy(y => y.ProductionOrderID).Select(y => new { ProductionOrderID = y.Key }).ToList()
                             select new
                             {
                                 ProductionOrderID = x.ProductionOrderID,
                                 OutputProductName = productionOrderHeader.Where(y => y.ProductionOrderID == x.ProductionOrderID).Select(y => y.OutputProductName).FirstOrDefault(),
                                 TaskSupplyID = productionOrderHeader.Where(y => y.ProductionOrderID == x.ProductionOrderID).Select(y => y.TaskSupplyID).FirstOrDefault(),
                                 TotalPlanedSupply = detailOfOrder.Where(y => y.ProductionOrderID == x.ProductionOrderID).Sum(y => y.PlanedSupply),
                                 TotalShopfloorSupply = detailOfOrder.Where(y => y.ProductionOrderID == x.ProductionOrderID).Sum(y => y.ShopfloorSupply),
                                 TotalConfirmSupply = detailOfOrder.Where(y => y.ProductionOrderID == x.ProductionOrderID).Sum(y => y.ConfirmSupply),
                                 TotalConfirmMake = detailOfOrder.Where(y => y.ProductionOrderID == x.ProductionOrderID).Sum(y => y.ConfirmMake),
                                 ReffMainProduct = (from z in productOfOrder.Where(y => y.ProductionOrderID == x.ProductionOrderID).GroupBy(y => y.ReffMainProductID)
                                                    select new
                                                    {
                                                        ReffMainProductID = z.Key,
                                                        TotalPlanedSupply = detailOfOrder.Where(a => a.ProductionOrderID == x.ProductionOrderID && a.ReffMainProductID == z.Key).Sum(a => a.PlanedSupply),
                                                        TotalShopfloorSupply = detailOfOrder.Where(a => a.ProductionOrderID == x.ProductionOrderID && a.ReffMainProductID == z.Key).Sum(a => a.ShopfloorSupply),
                                                        TotalConfirmSupply = detailOfOrder.Where(a => a.ProductionOrderID == x.ProductionOrderID && a.ReffMainProductID == z.Key).Sum(a => a.ConfirmSupply),
                                                        TotalConfirmMake = detailOfOrder.Where(a => a.ProductionOrderID == x.ProductionOrderID && a.ReffMainProductID == z.Key).Sum(a => a.ConfirmMake),
                                                        DetailOfReffMainProduct = detailOfOrder.Where(a => a.ProductionOrderID == x.ProductionOrderID && a.ReffMainProductID == z.Key).Select(a => a).ToList()
                                                    }),
                                 MakeViewByTaskReport = MakeViewByTaskReport.Where(y => y.ProductionOrderID == x.ProductionOrderID).Select(y => y).ToList()
                             }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Order);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        //[HttpPost("ConfirmationWithProductionOrderByTask")]
        //public IActionResult ConfirmationWithProductionOrderByTask(List<Int64> listProductionOrderID)
        //{
        //    try
        //    {
        //        var gProductionOrderID = listProductionOrderID.GroupBy(x => x).Select(x => x.Key).ToList();

        //        var productionOrderHeader = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => gProductionOrderID.Contains(x.ProductionOrderID)).Select(x => new { ProductionOrderID = x.ProductionOrderID, OutputProductName = x.ProductText }).ToList();
        //        var supplyPlaned = fnDataSap.ProductionOrderInputPlanedByTask("Prod","10", gProductionOrderID);
        //        var MakePlaned = fnDataSap.ProductionOrderInputPlanedByTask("Prod", "1", gProductionOrderID);
        //        var confirmation = fnDataSap.ProductionOrderConfirmation("Prod", gProductionOrderID)
        //                           .Select(x => new { x.ProductionOrderID,x.TaskID, x.OperationTypeID, x.ProductID, x.ProductName, x.LogisticArea, x.IdentifiedStockID, x.ConfirmQuantity, ManualAdd = (supplyPlaned.Where(y => y.ProductionOrderID == x.ProductionOrderID && y.ProductID == x.ProductID).Count() > 0 ? 0 : 1) });
        //        var shopfloorSupply = fnDataShopFloor.ProductionOrderSupplyComplete(gProductionOrderID);

        //        var ReffMainProduct = supplyPlaned.GroupBy(x => new { x.ProductionOrderID, x.ProductID, x.TaskID }).Select(x => new { x.Key.ProductionOrderID, x.Key.ProductID, x.Key.TaskID, PlanedSupply = x.Sum(y => y.PlanedQuantity) }).ToList();

        //        var productOfOrder = /*supplyPlaned.Where(x => x.PlanedQuantity > 0).Select(x => new { x.ProductionOrderID, x.TaskID, ReffMainProductID = x.ProductID, x.ProductID, x.ProductName, IdentifiedStockID = "#", ManualAdd = 0 })
        //                     .Concat(MakePlaned.Where(x => x.PlanedQuantity > 0).Select(x => new { x.ProductionOrderID, x.TaskID, ReffMainProductID = x.ProductID, x.ProductID, x.ProductName, IdentifiedStockID = "#", ManualAdd = 0 }))*/
        //                     MakePlaned.Where(x => x.PlanedQuantity > 0).Select(x => new { x.ProductionOrderID, x.TaskID, ReffMainProductID = x.ProductID, x.ProductID, x.ProductName, IdentifiedStockID = "#", ManualAdd = 0 })
        //                     .Concat(shopfloorSupply.Select(x => new { x.ProductionOrderID,TaskID = x.ProductionTaskID, ReffMainProductID = (x.ManualAdd == 1 ? (x.ReplaceProductID == null ? x.ProductID : x.ReplaceProductID) : x.ProductID), x.ProductID, x.ProductName, x.IdentifiedStockID, x.ManualAdd }))
        //                     .Concat(confirmation.Select(x => new
        //                     {
        //                         x.ProductionOrderID,
        //                         TaskID = x.TaskID,
        //                         ReffMainProductID = (supplyPlaned.Where(y => y.ProductionOrderID == x.ProductionOrderID && y.ProductID == x.ProductID).Count() > 0 ? x.ProductID : (shopfloorSupply.Where(z => z.ProductionOrderID == x.ProductionOrderID && z.ProductID == x.ProductID && z.ManualAdd == 1).Select(z => (z == null || z.ReplaceProductID == "") ? x.ProductID : z.ReplaceProductID).FirstOrDefault())),
        //                         x.ProductID,
        //                         x.ProductName,
        //                         x.IdentifiedStockID,
        //                         x.ManualAdd
        //                     }))
        //                     .GroupBy(x => x).Select(x => new
        //                     {
        //                         x.Key.ProductionOrderID,
        //                         x.Key.TaskID,
        //                         x.Key.ReffMainProductID,
        //                         x.Key.ProductID,
        //                         x.Key.ProductName,
        //                         x.Key.IdentifiedStockID,
        //                         x.Key.ManualAdd
        //                     }).ToList().OrderBy(x => x.ReffMainProductID).ThenBy(x => x.ManualAdd).ThenBy(x => x.IdentifiedStockID);



        //        //var detailOfOrder = (from x in productOfOrder
        //        //                     select new
        //        //                     {
        //        //                         ProductionOrderID = x.ProductionOrderID,
        //        //                         ReffMainProductID = x.ReffMainProductID,
        //        //                         ProductID = x.ProductID,
        //        //                         ProductName = x.ProductName,
        //        //                         IdentifiedStockID = x.IdentifiedStockID,
        //        //                         ManualAdd = x.ManualAdd,
        //        //                         PlanedSupply = (x.IdentifiedStockID == "#" ? supplyPlaned.Where(y => y.ProductionOrderID == x.ProductionOrderID && y.ProductID == x.ProductID).Sum(y => y.PlanedQuantity) : 0),
        //        //                         ShopfloorSupply = (shopfloorSupply.Where(y => y.ProductionOrderID == x.ProductionOrderID && y.IdentifiedStockID == x.IdentifiedStockID && y.ManualAdd == x.ManualAdd).Sum(y => y.PostedQty)),
        //        //                         ConfirmSupply = (Math.Abs(confirmation.Where(y => y.ProductionOrderID == x.ProductionOrderID && y.IdentifiedStockID == x.IdentifiedStockID && y.ManualAdd == x.ManualAdd && y.OperationTypeID == "10" && y.LogisticArea.EndsWith("COMMON-AREA")).Sum(y => y.ConfirmQuantity))
        //        //                                         + shopfloorSupply.Where(y => y.ProductionOrderID == x.ProductionOrderID && y.IdentifiedStockID == x.IdentifiedStockID && y.ManualAdd == 1).Sum(y => y.PostedQty)),
        //        //                         ConfirmMake = Math.Abs(confirmation.Where(y => y.ProductionOrderID == x.ProductionOrderID && y.IdentifiedStockID == x.IdentifiedStockID && y.ManualAdd == x.ManualAdd && y.OperationTypeID == "1" && !y.LogisticArea.EndsWith("TEMP")).Sum(y => y.ConfirmQuantity)),
        //        //                         ConfirmScarp = Math.Abs(confirmation.Where(y => y.ProductionOrderID == x.ProductionOrderID && y.IdentifiedStockID == x.IdentifiedStockID && y.ManualAdd == x.ManualAdd && y.OperationTypeID == "1" && y.LogisticArea.EndsWith("TEMP")).Sum(y => y.ConfirmQuantity))
        //        //                     }).ToList();

        //        //var Order = (from x in productOfOrder.GroupBy(y => y.ProductionOrderID).Select(y => new { ProductionOrderID = y.Key }).ToList()
        //        //             select new
        //        //             {
        //        //                 ProductionOrderID = x.ProductionOrderID,
        //        //                 OutputProductName = productionOrderHeader.Where(y => y.ProductionOrderID == x.ProductionOrderID).Select(y => y.OutputProductName).FirstOrDefault(),
        //        //                 TotalPlanedSupply = detailOfOrder.Where(y => y.ProductionOrderID == x.ProductionOrderID).Sum(y => y.PlanedSupply),
        //        //                 TotalShopfloorSupply = detailOfOrder.Where(y => y.ProductionOrderID == x.ProductionOrderID).Sum(y => y.ShopfloorSupply),
        //        //                 TotalConfirmSupply = detailOfOrder.Where(y => y.ProductionOrderID == x.ProductionOrderID).Sum(y => y.ConfirmSupply),
        //        //                 TotalConfirmMake = detailOfOrder.Where(y => y.ProductionOrderID == x.ProductionOrderID).Sum(y => y.ConfirmMake),
        //        //                 ReffMainProduct = (from z in productOfOrder.Where(y => y.ProductionOrderID == x.ProductionOrderID).GroupBy(y => y.ReffMainProductID)
        //        //                                    select new
        //        //                                    {
        //        //                                        ReffMainProductID = z.Key,
        //        //                                        TotalPlanedSupply = detailOfOrder.Where(a => a.ProductionOrderID == x.ProductionOrderID && a.ReffMainProductID == z.Key).Sum(a => a.PlanedSupply),
        //        //                                        TotalShopfloorSupply = detailOfOrder.Where(a => a.ProductionOrderID == x.ProductionOrderID && a.ReffMainProductID == z.Key).Sum(a => a.ShopfloorSupply),
        //        //                                        TotalConfirmSupply = detailOfOrder.Where(a => a.ProductionOrderID == x.ProductionOrderID && a.ReffMainProductID == z.Key).Sum(a => a.ConfirmSupply),
        //        //                                        TotalConfirmMake = detailOfOrder.Where(a => a.ProductionOrderID == x.ProductionOrderID && a.ReffMainProductID == z.Key).Sum(a => a.ConfirmMake),
        //        //                                        DetailOfReffMainProduct = detailOfOrder.Where(a => a.ProductionOrderID == x.ProductionOrderID && a.ReffMainProductID == z.Key).Select(a => a).ToList()
        //        //                                    })
        //        //             }).ToList();

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(ReffMainProduct);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex.Message);
        //    }
        //}

    }
}
