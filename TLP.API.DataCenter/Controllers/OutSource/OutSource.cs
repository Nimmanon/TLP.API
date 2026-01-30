using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.clsSapModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.OutSource
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class OutSource : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        public OutSource(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        [HttpGet("GetOutSource")]
        public IEnumerable<clsOutSource_Group> GetOutSource_Group()
        {
            var q = db.DUMPDATA_SAP_Accounts.Where(x => x.AccountId.Contains("S3")).GroupBy(x => x.ShortName)
              .Select(y => y.Key)
              .ToList();

            List<clsOutSource_Group> list_os = new List<clsOutSource_Group>();
            foreach (var item in q.Where(x => x != "").OrderBy(x => x))
            {
                clsOutSource_Group os = new clsOutSource_Group();
                os.ShotName = item;
                list_os.Add(os);
            }

            return list_os;
        }

        [HttpGet("PurchaseOrderRemain")]
        public IEnumerable<clsOutSource_PurchaseOderRemain> GetOutSource_PurchaseOrderRemainAll()
        {
            // var acc = db.DUMPDATA_SAP_Accounts.Where(x => x.ShortName == groupOS).Select(x => x.AccountId).ToList();

            List<int> _DocLineType = new List<int>() { 0, 1, 3, 4 };

            List<int> _ProcessLineStatus_recieve = new List<int>() { 1, 2, 3 };
            List<int> _ProcessLineStatus_adjust = new List<int>() { 5, 6 };

            var q = (from x in db.DUMPDATA_SAP_PurchaseOrderMonitorings
                         //where acc.Contains(x.AccountId)
                     select new clsOutSource_PurchaseOderRemain
                     {
                         ShortName = db.DUMPDATA_SAP_Accounts.Where(y => y.AccountId == x.AccountId).Select(y => y.ShortName).SingleOrDefault(),
                         AccountId = x.AccountId,
                         AccountName = db.DUMPDATA_SAP_Accounts.Where(y => y.AccountId == x.AccountId).Select(y => y.AccountName).SingleOrDefault(),
                         CreatePurchaseOderDate = x.CreatePurchaseDate,
                         PurchaseOrderID = x.PurchaseOrderId,
                         PurchaseOrderLine = x.PurchaseOrderLine,
                         ProductID = x.ItemId,
                         ProductDescription = x.ItemDescription,
                         Ext_PO = x.Ext_PO,
                         Ext_ProductionOrder = x.Ext_ProductionOrder,
                         OrderQty = Convert.ToInt32(x.OderQty),
                         DeliveredQty = Convert.ToInt32(x.DeliveredQty),
                         Remain = Convert.ToInt32(x.OpenQty),
                         LastDumpUpdate = x.LastDumpUpdate,
                         DeliveredDate = x.DeliveredDate
                     }).ToList().OrderBy(x => x.PurchaseOrderID).ThenBy(x => x.PurchaseOrderLine);

            foreach (var item in q)
            {
                int p1, p2, p3; //รอชั่งงาน,ชั่งแล้วรอส่ง,งานเกิน
                p1 = Convert.ToInt32(db.OS_Recieve_DocLines.Where(y => y.PurchaseOrderId == item.PurchaseOrderID && y.PurchaseOrderLine == item.PurchaseOrderLine && _DocLineType.Contains(y.DocLineType) && y.DocLineStatus == 1).Sum(y => y.DeliveredQty));
                p2 = Convert.ToInt32(db.OS_Recieve_DocLines.Where(y => y.PurchaseOrderId == item.PurchaseOrderID && y.PurchaseOrderLine == item.PurchaseOrderLine && _DocLineType.Contains(y.DocLineType) && y.DocLineStatus == 2).Sum(y => y.ConfirmQty));
                p3 = Convert.ToInt32(db.OS_Recieve_DocLines.Where(y => y.PurchaseOrderId == item.PurchaseOrderID && y.PurchaseOrderLine == item.PurchaseOrderLine && y.DocLineType == 2 && y.DocLineStatus == 1).Sum(y => y.DeliveredQty));

                int p4, p5; //ยอดตัด Po , ลดยอด PO   //ที่เป็น Process Control แล้ว
                p4 = Convert.ToInt32(db.OS_Recieve_ProcessControl_Line.Where(y => y.OS_Recieve_DocLine.PurchaseOrderId == item.PurchaseOrderID && y.OS_Recieve_DocLine.PurchaseOrderLine == item.PurchaseOrderLine
                                                                                  && _DocLineType.Contains(y.OS_Recieve_DocLine.DocLineType) && y.OS_Recieve_DocLine.DocLineStatus == 3
                                                                                  && (y.OS_Recieve_ProcessControl_Header.DocType == 1 || y.OS_Recieve_ProcessControl_Header.DocType == 3) && _ProcessLineStatus_recieve.Contains(y.OS_Recieve_ProcessControl_Header.DocStatus)).Sum(y => y.OS_Recieve_DocLine.ConfirmQty));

                p5 = Convert.ToInt32(db.OS_Recieve_ProcessControl_Line.Where(y => y.OS_Recieve_DocLine.PurchaseOrderId == item.PurchaseOrderID && y.OS_Recieve_DocLine.PurchaseOrderLine == item.PurchaseOrderLine
                                                                                && _DocLineType.Contains(y.OS_Recieve_DocLine.DocLineType) && y.OS_Recieve_DocLine.DocLineStatus == 3
                                                                                && y.OS_Recieve_ProcessControl_Header.DocType == 2 && _ProcessLineStatus_adjust.Contains(y.OS_Recieve_ProcessControl_Header.DocStatus)).Sum(y => y.OS_Recieve_DocLine.DeliveredQty));

                item.Wait_Negative = (p1 + p2) + (p4 + p5);
                item.Wait_Plus = p3;
                item.Wait_Finish = Convert.ToInt32(db.DUMPDATA_SAP_Notification_NotReleaseds.Where(y => y.PurchaseOrderId == item.PurchaseOrderID && y.PurchaseOrderLine == item.PurchaseOrderLine && y.Cancel == false).Sum(y => y.DeliveredQty));
                item.Wait_Remain = (Convert.ToInt32(item.Remain) - item.Wait_Negative - item.Wait_Finish);
            }

            return q;
        }

        [HttpGet("PurchaseOrderRemain/{groupOS}")]
        public IEnumerable<clsOutSource_PurchaseOderRemain> GetOutSource_PurchaseOrderRemainByOS(string groupOS)
        {
           var acc = db.DUMPDATA_SAP_Accounts.Where(x => x.ShortName == groupOS).Select(x => x.AccountId).ToList();

            List<int> _DocLineType = new List<int>(){ 0,1,3,4 };

            List<int> _ProcessLineStatus_recieve = new List<int>() { 1, 2 , 3};
            List<int> _ProcessLineStatus_adjust = new List<int>() { 5, 6 };

            var q = (from x in db.DUMPDATA_SAP_PurchaseOrderMonitorings
                     where acc.Contains(x.AccountId)
                     select new clsOutSource_PurchaseOderRemain
                     {
                         ShortName = db.DUMPDATA_SAP_Accounts.Where(y => y.AccountId == x.AccountId).Select(y => y.ShortName).SingleOrDefault(),
                         AccountId = x.AccountId,
                         AccountName = db.DUMPDATA_SAP_Accounts.Where(y => y.AccountId == x.AccountId).Select(y => y.AccountName).SingleOrDefault(),
                         CreatePurchaseOderDate = x.CreatePurchaseDate,
                         PurchaseOrderID = x.PurchaseOrderId,
                         PurchaseOrderLine = x.PurchaseOrderLine,
                         ProductID = x.ItemId,
                         ProductDescription = x.ItemDescription,
                         Ext_PO = x.Ext_PO,
                         Ext_ProductionOrder = x.Ext_ProductionOrder,
                         OrderQty = Convert.ToInt32(x.OderQty),
                         DeliveredQty = Convert.ToInt32(x.DeliveredQty),
                         Remain = Convert.ToInt32(x.OpenQty),
                         DeliveredDate = x.DeliveredDate
                     }).ToList().OrderBy(x => x.PurchaseOrderID).ThenBy(x => x.PurchaseOrderLine);

            foreach (var item in q)
            {
                int p1, p2, p3; //รอชั่งงาน,ชั่งแล้วรอส่ง,งานเกิน
                p1 = Convert.ToInt32(db.OS_Recieve_DocLines.Where(y => y.PurchaseOrderId == item.PurchaseOrderID && y.PurchaseOrderLine == item.PurchaseOrderLine && _DocLineType.Contains(y.DocLineType) && y.DocLineStatus == 1).Sum(y => y.DeliveredQty));
                p2 = Convert.ToInt32(db.OS_Recieve_DocLines.Where(y => y.PurchaseOrderId == item.PurchaseOrderID && y.PurchaseOrderLine == item.PurchaseOrderLine && _DocLineType.Contains(y.DocLineType) && y.DocLineStatus == 2).Sum(y => y.ConfirmQty));
                p3 = Convert.ToInt32(db.OS_Recieve_DocLines.Where(y => y.PurchaseOrderId == item.PurchaseOrderID && y.PurchaseOrderLine == item.PurchaseOrderLine && y.DocLineType == 2 && y.DocLineStatus == 1).Sum(y => y.DeliveredQty));

                int p4, p5; //ยอดตัด Po , ลดยอด PO   //ที่เป็น Process Control แล้ว
                p4 = Convert.ToInt32(db.OS_Recieve_ProcessControl_Line.Where(y => y.OS_Recieve_DocLine.PurchaseOrderId == item.PurchaseOrderID && y.OS_Recieve_DocLine.PurchaseOrderLine == item.PurchaseOrderLine 
                                                                                  && _DocLineType.Contains(y.OS_Recieve_DocLine.DocLineType) && y.OS_Recieve_DocLine.DocLineStatus == 3 
                                                                                  && (y.OS_Recieve_ProcessControl_Header.DocType == 1 || y.OS_Recieve_ProcessControl_Header.DocType == 3) && _ProcessLineStatus_recieve.Contains(y.OS_Recieve_ProcessControl_Header.DocStatus)).Sum(y => y.OS_Recieve_DocLine.ConfirmQty));

                p5 = Convert.ToInt32(db.OS_Recieve_ProcessControl_Line.Where(y => y.OS_Recieve_DocLine.PurchaseOrderId == item.PurchaseOrderID && y.OS_Recieve_DocLine.PurchaseOrderLine == item.PurchaseOrderLine
                                                                                && _DocLineType.Contains(y.OS_Recieve_DocLine.DocLineType) && y.OS_Recieve_DocLine.DocLineStatus == 3
                                                                                && y.OS_Recieve_ProcessControl_Header.DocType == 2 && _ProcessLineStatus_adjust.Contains(y.OS_Recieve_ProcessControl_Header.DocStatus)).Sum(y => y.OS_Recieve_DocLine.DeliveredQty));

                item.Wait_Negative = (p1 + p2) + (p4 + p5);
                item.Wait_Plus = p3;
                item.Wait_Finish = Convert.ToInt32(db.DUMPDATA_SAP_Notification_NotReleaseds.Where(y => y.PurchaseOrderId == item.PurchaseOrderID && y.PurchaseOrderLine == item.PurchaseOrderLine && y.Cancel == false).Sum(y => y.DeliveredQty));
                item.Wait_Remain = (Convert.ToInt32(item.Remain) - item.Wait_Negative - item.Wait_Finish);
            }

            return q;
        }

        class OrderList
        {
            public Int64 ProductionOrderID { get; set; }
            public string IdentifiedStocks { get; set; }
            public string ProductID { get; set; }
            public string ProductName { get; set; }
            public decimal Quantity { get; set; }
        }

        [HttpGet("GetTemplateStockOS")]
        public ActionResult GetTemplateStockOS()
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                httpClient.Timeout = TimeSpan.FromMinutes(10);

                List<clsStockOverview> stock = fnDataSap.StockOverview("Prod", "(CLOG_AREA_UUID eq 'TLP1-FG/WH03-COMMON-AREA') and (CIML_UUID eq 'WH03') and (CPROD_CAT_UUID eq 'SV-208')").ToList();

                List<OrderList> OS = new List<OrderList>();
                List<Int64> Order = new List<Int64>();
                foreach (var item in stock)
                {
                    string[] tmpOeder = item.IdentifiedStockD.ToString().Split('-');

                    OS.Add(new OrderList { ProductionOrderID = Convert.ToInt64(tmpOeder[0]), IdentifiedStocks = item.IdentifiedStockD, ProductID = item.MaterialID, ProductName = item.MaterialName, Quantity = item.OnHand });
                    Order.Add(Convert.ToInt64(tmpOeder[0]));
                }

                var rp = db.DUMPDATA_SAP_ProductionResourceReportingPoints.Where(x => Order.Contains(x.ProductionOrderID) && (x.OperationID == "5000" || x.OperationID == "5500")).Select(x => x).ToList();

                //var a = OS.Where(x => x.ProductionOrderID == 741921).ToList();

                var q = (from x in OS
                         join y in rp on x.ProductionOrderID equals y.ProductionOrderID into zz
                         from z in zz.DefaultIfEmpty()
                         where z != null
                         select new
                         {
                             ProductionOrderID = x.ProductionOrderID,
                             ProductionTaskID = (z == null ? 0 : z.TaskID),
                             OperationID = (z == null ? "" : z.OperationID),
                             ActivityID = (z == null ? "" : "ACT_1"),
                             LineItemGroupID = (z == null ? 0 : 10),
                             ProductID = (z == null ? "" : x.ProductID),
                             ProductName = (z == null ? "" : x.ProductName),
                             Quantity = (z == null ? 0 : x.Quantity),
                             UserID = "1626",
                             IdentifiedStock = (z == null ? "" : x.IdentifiedStocks),
                             UnitCode = "Z02",
                             SourceLogisticsAreaID = "WH03-COMMON-AREA",
                             TargetLogisticsAreaID = "WH03-COMMON-AREA"
                         }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

    }
}
