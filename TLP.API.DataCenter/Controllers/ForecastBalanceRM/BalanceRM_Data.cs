using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.ForecastBalanceRM
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class BalanceRM_Data : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        public BalanceRM_Data(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        /* Step 1 */
        [HttpPost("Create_Doc_BalanceMatHeader")]
        public IActionResult Create_Doc_BalanceMatHeader()
        {
            try
            {
                DateTime now = DateTime.Now;

                var tmp = db.PC_BalanceMat_Headers.Select(x => x).ToList();

                if (tmp.Where(x=>x.CreateDate.Date == now.Date).Count() > 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Balance Today Is Ready !!");
                }
                if (tmp.Count >= 10)
                {
                    Int64 Id = tmp.Min(x => x.Id);
                    var header = new PC_BalanceMat_Header { Id = Id };
                    db.Entry(header).State = EntityState.Deleted;
                    db.SaveChanges();
                }

                PC_BalanceMat_Header BalanceMatHeader = new PC_BalanceMat_Header();
              
                BalanceMatHeader.Name = "Balance Material : " + now.Date.ToString("dd/MM/yyyy");
                BalanceMatHeader.CreateDate = now;
                BalanceMatHeader.LastChangeDate = now;
                BalanceMatHeader.DumpForecast = 1;
                BalanceMatHeader.DumpSupply = 1;
                BalanceMatHeader.DumpPurchaseMonitor = 1;
                BalanceMatHeader.DumpStockOnhand = 1;
                BalanceMatHeader.DumpQuantityConversions = 1;
                BalanceMatHeader.BalanceForecast = true;
                BalanceMatHeader.BalancePurchaseDelivery = false;

                db.PC_BalanceMat_Headers.Add(BalanceMatHeader);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(BalanceMatHeader.Id);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        /* Step 2 */
        [HttpPost("Dump_Forecast")]
        public ActionResult Dump_Forecast(Int64 HeaderId)
        {
            try
            {
                UpdateHeaderStatus(HeaderId, 2, 2);

                #region Clear Data
                if (db.PC_BalanceMat_Forecasts.Where(x => x.PC_BalanceMat_HeaderId == HeaderId).Count() > 0)
                {
                    var removeList = db.PC_BalanceMat_Forecasts.Where(x => x.PC_BalanceMat_HeaderId == HeaderId);
                    db.PC_BalanceMat_Forecasts.RemoveRange(removeList);
                    db.SaveChanges();
                }
                #endregion

                var forecast = (from x in fnDataSap.MatForecastDemand("Prod")
                                select new PC_BalanceMat_Forecast
                                {
                                    PC_BalanceMat_HeaderId = HeaderId,
                                    ProductId = x.ProductId,
                                    PlanDate = x.PlanDate,
                                    EstDate = new DateTime(x.PlanDate.Year, x.PlanDate.Month, 1),
                                    PeriodWeek = StrPeriodWeek(new DateTime(x.PlanDate.Year, x.PlanDate.Month, 1)),
                                    UnitId = x.UnitId,
                                    UnConfirmQuantity = x.Quantity
                                });

                db.PC_BalanceMat_Forecasts.AddRange(forecast.OrderBy(x => x.ProductId).ThenBy(x => x.PeriodWeek));
                db.SaveChanges();

                UpdateHeaderStatus(HeaderId, 2, 3);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                UpdateHeaderStatus(HeaderId, 2, 0);

                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        /* Step 3 */
        [HttpPost("Dump_Supply")]
        public ActionResult Dump_Supply(Int64 HeaderId)
        {
            try
            {
                UpdateHeaderStatus(HeaderId, 3, 2);

                #region Clear Data
                if (db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId).Count() > 0)
                {
                    var removeList = db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId);
                    db.PC_BalanceMat_Supplys.RemoveRange(removeList);
                    db.SaveChanges();
                }
                #endregion

                DateTime now = DateTime.Now;

                var prod = fnDataSap.ProductionOrderHeaderLatestEnd("Prod").Select(x => new { x.ProductionOrderId, Type = x.ProductId.Substring(0, 2), x.LatestEndDate, KeyRef = (x.SpecId != "" ? x.SpecId : (x.Wo != "" ? x.Wo : "#")) }).ToList();

                var prod2 = prod.GroupBy(x => x.KeyRef).Where(x => x.Count() == 2).Select(x => new
                {
                    KeyRef = x.Key,
                    SM = prod.Where(y => y.KeyRef == x.Key && y.Type == "03").Count(),
                    FG = prod.Where(y => y.KeyRef == x.Key && y.Type == "02").Count(),
                    LatestEndDate = prod.Where(y => y.KeyRef == x.Key && y.Type == "02").Select(y => y.LatestEndDate).FirstOrDefault()
                }).Where(z => z.SM == 1 && z.FG == 1).Select(z => new { KeyRef = z.KeyRef, LatestEndDate = z.LatestEndDate }).ToList();

                var prod3 = (from x in prod
                             join y in prod2 on x.KeyRef equals y.KeyRef into z1
                             from z in z1.DefaultIfEmpty()
                             orderby (z == null ? x.KeyRef : z.KeyRef)
                             select new
                             {
                                 ProductionOrderId = x.ProductionOrderId,
                                 Type = x.Type,
                                 KeyRef = (z == null ? x.KeyRef : z.KeyRef),
                                 LatestEndDate = (z == null ? x.LatestEndDate : z.LatestEndDate)
                             }).ToList();

                var supply = fnDataSap.ProductionSupply("Prod").Select(x => new
                {
                    ProductionOrderId = x.ProductionOrderId,
                    KeyRef = prod.Where(y => y.ProductionOrderId == x.ProductionOrderId).Select(y => y.KeyRef).FirstOrDefault() ?? "",
                    ProductId = x.ProductId,
                    PlanQuantity = x.PlanQuantity,
                    FullfillQuantity = x.FullfillQuantity,
                    OpenQuantity = x.OpenQuantity,
                    UnitId = x.UnitId
                }).ToList();

                var MatSupply = (from x in supply
                                 join y in prod3 on x.ProductionOrderId equals y.ProductionOrderId into z1
                                 from z in z1.DefaultIfEmpty()
                                 select new PC_BalanceMat_Supply
                                 {
                                     PC_BalanceMat_HeaderId = HeaderId,
                                     ProductionOrderId = x.ProductionOrderId,
                                     ReffKey = x.KeyRef,
                                     ProductId = x.ProductId,
                                     LatestEnd = (z == null ? now : z.LatestEndDate),
                                     EstDate = (z == null ? now : z.LatestEndDate).AddDays(z == null ? -30 : (z.Type == "03" ? -30 : -20)),
                                     PeriodWeek = StrPeriodWeek((z == null ? now : z.LatestEndDate).AddDays(z == null ? -30 : (z.Type == "03" ? -30 : -20))),
                                     UnitId = x.UnitId,
                                     PlannedQuantity = x.PlanQuantity,
                                     FulfilledQuantity = x.FullfillQuantity,
                                     OpenQuantity = x.OpenQuantity,
                                 }).ToList();

                db.PC_BalanceMat_Supplys.AddRange(MatSupply.OrderBy(x => x.PeriodWeek).ThenBy(x => x.ReffKey).ThenBy(x => x.ProductionOrderId));
                db.SaveChanges();

                UpdateHeaderStatus(HeaderId, 3, 3);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                UpdateHeaderStatus(HeaderId, 3, 0);

                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        /* Step 4 */
        [HttpPost("Dump_QuantityConversions")]
        public ActionResult Dump_QuantityConversions(Int64 HeaderId)
        {
            try
            {
                UpdateHeaderStatus(HeaderId, 4, 2);

                #region Clear Data
                if (db.PC_BalanceMat_QuantityConversions.Where(x => x.PC_BalanceMat_HeaderId == HeaderId).Count() > 0)
                {
                    var removeList = db.PC_BalanceMat_QuantityConversions.Where(x => x.PC_BalanceMat_HeaderId == HeaderId);
                    db.PC_BalanceMat_QuantityConversions.RemoveRange(removeList);
                    db.SaveChanges();
                }
                #endregion

                var Conver = (from x in fnDataSap.MaterialQuantityConversions("Prod")
                              select new PC_BalanceMat_QuantityConversion
                              {
                                  PC_BalanceMat_HeaderId = HeaderId,
                                  ProductId = x.ProductId,
                                  QuantityQuantity = Convert.ToDecimal(x.QuantityQuantity),
                                  QuantityUnitId = x.QuantityUnitId,
                                  CorrespondingQuantity = Convert.ToDecimal(x.CorrespondingQuantity),
                                  CorrespondingUnitId = x.CorrespondingUnitId
                              });
                db.PC_BalanceMat_QuantityConversions.AddRange(Conver);
                db.SaveChanges();

                UpdateHeaderStatus(HeaderId, 4, 3);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                UpdateHeaderStatus(HeaderId, 4, 0);

                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        /* Step 5 */
        [HttpPost("Dump_PurchaseMonitor")]
        public ActionResult Dump_PurchaseMonitor(Int64 HeaderId)
        {
            try
            {
                UpdateHeaderStatus(HeaderId, 5, 2);

                #region Clear Data
                if (db.PC_BalanceMat_PurchaseMonitors.Where(x => x.PC_BalanceMat_HeaderId == HeaderId).Count() > 0)
                {
                    var removeList = db.PC_BalanceMat_PurchaseMonitors.Where(x => x.PC_BalanceMat_HeaderId == HeaderId);
                    db.PC_BalanceMat_PurchaseMonitors.RemoveRange(removeList);
                    db.SaveChanges();
                }
                #endregion

                var baseUnit = db.DUMPDATA_SAP_MaterialDatas.Select(x => new { x.ProductId, x.UnitCode }).ToList();
                var conv = db.PC_BalanceMat_QuantityConversions.Where(x => x.PC_BalanceMat_HeaderId == HeaderId).Select(x => x).ToList();

                var purchase = (from x in fnDataSap.PurchaseOrderLineStatusNotFinishRM("Prod")
                                join y in baseUnit on x.ProductId equals y.ProductId into z1
                                from z in z1.DefaultIfEmpty()
                                where x.RemainQuantity > 0
                                select new PC_BalanceMat_PurchaseMonitor
                                {
                                    PC_BalanceMat_HeaderId = HeaderId,
                                    SupplierId = x.Supplier,
                                    PurchaseOrderCreateDate = x.CreateDate,
                                    DeliveryDate = x.DeliveryDate,
                                    PeriodWeek = StrPeriodWeek(x.DeliveryDate),
                                    PurchaseOrderId = x.PurchaseOrderId,
                                    PurchaseOrderItemId = x.PurchaseOrderItemId,
                                    ProductId = x.ProductId,
                                    UnitId = (z == null ? x.UnitId : z.UnitCode),
                                    NetPrice = 0,//x.NetPrice,
                                    OrderedQuantity = (z == null ? x.OrderedQuantity :
                                                                 (z.UnitCode == x.UnitId ? 1 : conv.Where(a => a.ProductId == x.ProductId && a.QuantityUnitId == x.UnitId && a.CorrespondingUnitId == z.UnitCode).Select(a => a.CorrespondingQuantity).FirstOrDefault()) * x.OrderedQuantity),
                                    DeliveredQuantity = (z == null ? x.DeliveredQuantity :
                                                                 (z.UnitCode == x.UnitId ? 1 : conv.Where(a => a.ProductId == x.ProductId && a.QuantityUnitId == x.UnitId && a.CorrespondingUnitId == z.UnitCode).Select(a => a.CorrespondingQuantity).FirstOrDefault()) * x.DeliveredQuantity),
                                    RemainQuantity = (z == null ? x.RemainQuantity :
                                                                 (z.UnitCode == x.UnitId ? 1 : conv.Where(a => a.ProductId == x.ProductId && a.QuantityUnitId == x.UnitId && a.CorrespondingUnitId == z.UnitCode).Select(a => a.CorrespondingQuantity).FirstOrDefault()) * x.RemainQuantity)
                                });
                var data = purchase.Count();
                db.PC_BalanceMat_PurchaseMonitors.AddRange(purchase);
                db.SaveChanges();

                UpdateHeaderStatus(HeaderId, 5, 3);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                UpdateHeaderStatus(HeaderId, 5, 0);

                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        /* Step 6 */
        [HttpPost("Dump_StockOnhand")]
        public ActionResult Dump_StockOnhand(Int64 HeaderId)
        {
            try
            {
                UpdateHeaderStatus(HeaderId, 6, 2);

                #region Clear Data
                if (db.PC_BalanceMat_StockOnhands.Where(x => x.PC_BalanceMat_HeaderId == HeaderId).Count() > 0)
                {
                    var removeList = db.PC_BalanceMat_StockOnhands.Where(x => x.PC_BalanceMat_HeaderId == HeaderId);
                    db.PC_BalanceMat_StockOnhands.RemoveRange(removeList);
                    db.SaveChanges();
                }
                #endregion

                var prepareStock = fnDataSap.StockOverviewByLocation("Prod").ToList();

                //var pd = fnDataSap.StockOverviewByLocation("Prod", "PD").ToList();
                //var pc = fnDataSap.StockOverviewByLocation("Prod", "PC").ToList();
                //var tf = fnDataSap.StockOverviewByLocation("Prod", "TF").ToList();

                //var pd = prepareStock.Where(x => x.StorageLocationID == "WH03" || x.StorageLocationID == "WH04").Select(x => x).ToList();
                //var pc = prepareStock.Where(x => x.StorageLocationID == "WH01" || x.StorageLocationID == "WH02").Select(x => x).ToList();
                //var tf = prepareStock.Where(x => x.StorageLocationID == "WH03" || x.StorageLocationID == "WH04").Select(x => x).ToList();

                //var stock = (from x in pd.Concat(pc).Concat(tf)
                //                select new PC_BalanceMat_StockOnhand
                //                {
                //                    PC_BalanceMat_HeaderId = HeaderId,
                //                    ProductId = x.MaterialID,
                //                    StorageLocation = x.StorageLocationID,
                //                    UnitId = x.OnHand_Uom,
                //                    OnhandQuantity = x.OnHand,
                //                });

                //string[] location = { "WH03", "WH04", "WH01", "WH02", "" };

                var stock = (from x in prepareStock//.Where(x => location.Contains(x.StorageLocationID))
                             select new PC_BalanceMat_StockOnhand
                             {
                                 PC_BalanceMat_HeaderId = HeaderId,
                                 ProductId = x.MaterialID,
                                 StorageLocation = x.StorageLocationID,
                                 UnitId = x.OnHand_Uom,
                                 OnhandQuantity = x.OnHand,
                             });
                db.PC_BalanceMat_StockOnhands.AddRange(stock);
                db.SaveChanges();

                UpdateHeaderStatus(HeaderId, 6, 3);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                UpdateHeaderStatus(HeaderId, 6, 0);

                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpPost("Import_PurchaseItemConfirm")]
        public ActionResult Import_PurchaseItemConfirm(Int64 HeaderId, List<PC_BalanceMat_Confirm> items)
        {
            try
            {
                if (items.Count == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่มีข้อมูล Import !!!");
                }

                DateTime now = DateTime.Now;

                string error = "";

                List<PC_BalanceMat_Confirm> tmpData = new List<PC_BalanceMat_Confirm>();

                foreach (var item in items)
                {
                    var po = db.PC_BalanceMat_PurchaseMonitors.Where(y => y.PC_BalanceMat_HeaderId == HeaderId && y.PurchaseOrderId == item.PurchaseOrderId && y.PurchaseOrderItemId == item.PurchaseOrderItemId && y.ProductId == item.ProductId && y.UnitId == item.UnitId).Select(y => y).FirstOrDefault();
                    var confirm = db.PC_BalanceMat_Confirms.Where(y => y.PC_BalanceMat_HeaderId == HeaderId && y.PurchaseOrderId == item.PurchaseOrderId && y.PurchaseOrderItemId == item.PurchaseOrderItemId && y.ProductId == item.ProductId && y.UnitId == item.UnitId).Sum(y => y.ConfirmQuantity);

                    if (item.DeliveryDate < now.Date)
                    {
                        error = error + Environment.NewLine + "PurchaseOrderId : " + item.PurchaseOrderId + " , PurchaseOrderItemId : " + item.PurchaseOrderItemId + " , UnitId : " + item.UnitId + " , วันที่น้อยกว่าวันปัจจุบัน !!!";
                        continue;
                    }
                    if (po == null)
                    {
                        error = error + Environment.NewLine + "PurchaseOrderId : " + item.PurchaseOrderId + " , PurchaseOrderItemId : " + item.PurchaseOrderItemId + " , UnitId : " + item.UnitId + " , ไม่พบข้อมูล Purchase !!!";
                        continue;
                    }
                    if (item.UnitId != po.UnitId)
                    {
                        error = error + Environment.NewLine + "PurchaseOrderId : " + item.PurchaseOrderId + " , PurchaseOrderItemId : " + item.PurchaseOrderItemId + " , หน่วย UnitId ไม่ตรงกัน !!!";
                        continue;
                    }
                    if ((item.ConfirmQuantity + 
                         tmpData.Where(y => y.PC_BalanceMat_HeaderId == HeaderId && y.PurchaseOrderId == item.PurchaseOrderId && y.PurchaseOrderItemId == item.PurchaseOrderItemId && y.ProductId == item.ProductId && y.UnitId == item.UnitId).Sum(y=>y.ConfirmQuantity)
                         + confirm) > po.RemainQuantity)
                    {
                        error = error + Environment.NewLine + "PurchaseOrderId : " + item.PurchaseOrderId + " , PurchaseOrderItemId : " + item.PurchaseOrderItemId + " , UnitId : " + item.UnitId + " , ยอด Confirm เกินยอดคงเหลือใน PO";
                        continue;
                    }

                    item.PeriodWeek = StrPeriodWeek(item.DeliveryDate);
                    item.CreateDate = now;
                    tmpData.Add(item);
                }

                if (error.Length > 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult(error);
                }

                //if (db.PC_BalanceMat_Confirms.Where(x => x.PC_BalanceMat_HeaderId == HeaderId).Count() > 0)
                //{
                //    var removeList = db.PC_BalanceMat_Confirms.Where(x => x.PC_BalanceMat_HeaderId == HeaderId);
                //    db.PC_BalanceMat_Confirms.RemoveRange(removeList);
                //    db.SaveChanges();
                //}

                db.PC_BalanceMat_Confirms.AddRange(tmpData);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpPost("Create_PurchaseItemConfirm")]
        public ActionResult Create_PurchaseItemConfirm(Int64 HeaderId, PC_BalanceMat_Confirm item)
        {
            try
            {
                string error = "";

                var po = db.PC_BalanceMat_PurchaseMonitors.Where(y => y.PC_BalanceMat_HeaderId == HeaderId && y.PurchaseOrderId == item.PurchaseOrderId && y.PurchaseOrderItemId == item.PurchaseOrderItemId && y.ProductId == item.ProductId && y.UnitId == item.UnitId).Select(y => y).FirstOrDefault();
                var confirm = db.PC_BalanceMat_Confirms.Where(y => y.PC_BalanceMat_HeaderId == HeaderId && y.PurchaseOrderId == item.PurchaseOrderId && y.PurchaseOrderItemId == item.PurchaseOrderItemId && y.ProductId == item.ProductId && y.UnitId == item.UnitId).Sum(y => y.ConfirmQuantity);

                if (po == null)
                {
                    error = error + Environment.NewLine + "PurchaseOrderId : " + item.PurchaseOrderId + " , PurchaseOrderItemId : " + item.PurchaseOrderItemId + " , UnitId : " + item.UnitId + " , ไม่พบข้อมูล Purchase !!!";
                }
                if (item.UnitId != po.UnitId)
                {
                    error = error + Environment.NewLine + "PurchaseOrderId : " + item.PurchaseOrderId + " , PurchaseOrderItemId : " + item.PurchaseOrderItemId + " , หน่วย UnitId ไม่ตรงกัน !!!";
                }
                if ((item.ConfirmQuantity + 
                     db.PC_BalanceMat_Confirms.Where(y => y.PC_BalanceMat_HeaderId == HeaderId && y.PurchaseOrderId == item.PurchaseOrderId && y.PurchaseOrderItemId == item.PurchaseOrderItemId && y.ProductId == item.ProductId && y.UnitId == item.UnitId).Sum(y => y.ConfirmQuantity)
                     + confirm) > po.RemainQuantity)
                {
                    error = error + Environment.NewLine + "PurchaseOrderId : " + item.PurchaseOrderId + " , PurchaseOrderItemId : " + item.PurchaseOrderItemId + " , UnitId : " + item.UnitId + " , ยอด Confirm เกินยอดคงเหลือใน PO";
                }

                if (error.Length > 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult(error);
                }

                item.PeriodWeek = StrPeriodWeek(item.DeliveryDate);
                item.CreateDate = DateTime.Now;

                db.PC_BalanceMat_Confirms.Add(item);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpDelete("Deleate_PurchaseItemConfirm")]
        public ActionResult Deleate_PurchaseItemConfirm(Int64 Id)
        {
            try
            {
                var confirm = new PC_BalanceMat_Confirm { Id = Id };
                db.Entry(confirm).State = EntityState.Deleted;
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        private bool UpdateHeaderStatus(Int64 HeaderId , int Step , int Status)
        {
            try
            {
                var header = db.PC_BalanceMat_Headers.Where(x => x.Id == HeaderId).Select(x => x).FirstOrDefault();

                switch (Step)
                {
                    case 2:
                        header.DumpForecast = Status;
                        break;
                    case 3:
                        header.DumpSupply = Status;
                        break;
                    case 4:
                        header.DumpQuantityConversions = Status;
                        break;
                    case 5:
                        header.DumpPurchaseMonitor = Status;
                        break;
                    case 6:
                        header.DumpStockOnhand = Status;
                        break;
                    default:
                        return false;
                }

                db.PC_BalanceMat_Headers.Update(header);
                db.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private string StrPeriodWeek(DateTime date)
        {
            string PeriodWeek = date.Year
                                + "M" + date.ToString("MM")
                                + "-W" + System.Globalization.ISOWeek.GetWeekOfYear(date).ToString().PadLeft(2, '0');
            return PeriodWeek;
        }

        class clsSortWeek
        {
            public string PeriodWeek { get; set; }
            public DateTime DateOfPeriod { get; set; }
            public int Sort { get; set; }
        }

        private List<clsSortWeek> ListStrPeriodWeek112Days(DateTime date)
        {
            List<clsSortWeek> listStr = new List<clsSortWeek>();

            //DateTime now = DateTime.Now.Date;

            for (int i = 0; i < 112; i++)
            {
                clsSortWeek sw = new clsSortWeek();

                DateTime DateOfPeriod = date.AddDays(i);

                sw.PeriodWeek = StrPeriodWeek(DateOfPeriod);
                sw.DateOfPeriod = DateOfPeriod;

                listStr.Add(sw);
            }

            return listStr;
        }
    }
}
