using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;

namespace TLP.API.DataCenter.Controllers.ForecastBalanceRM
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class BalanceRM_View : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        public BalanceRM_View(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        [HttpGet("BalanceMatHeader")]
        public IActionResult BalanceMatHeader()
        {
            try
            {
                var header = db.PC_BalanceMat_Headers.Select(x => x).OrderByDescending(x => x.Id).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(header);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        class clsStockOnhand
        {
            public string ProductId { get; set; }
            public string UnitId { get; set; }
            public string Location { get; set; }
            public decimal OnhandQuantity { get; set; }
        }
        class clsData
        {
            public string ProductId { get; set; }
            public string PeriodWeek { get; set; } = string.Empty;
            public string UnitId { get; set; }
            public decimal Quantity { get; set; }
        }

        class clsBalanceMatDetail
        {
            public int SortBalance { get; set; }
            public string BalanceName { get; set; }
            public decimal BalanceQuantity { get; set; }
        }
        class clsBalanceMat
        {
            public string ProductId { get; set; }
            public string ProductName { get; set; }
            public string UnitId { get; set; }
            public string UnitName { get; set; }
            public decimal StockPC { get; set; }
            public decimal StockPD { get; set; }
            public List<clsBalanceMatDetail> listBalanceMatDetail { get; set; }
            public decimal ForecastUnconsumed { get; set; }
            public decimal PurchaseOrderRemain { get; set; }
            public decimal PurchaseOrderBalance { get; set; }

            public decimal Packing { get; set; }
            public decimal MOQ_Minimum { get; set; }
            public decimal LeadTime { get; set; }
        }

        ////Split
        //[HttpGet("BalanceMatSplitProductType_V1")] //รวมยอด Sum Future Week
        //public IActionResult BalanceMatSplitProductType_V1(Int64 HeaderId, bool BalanceForecast)
        //{
        //    try
        //    {
        //        #region allProduct
        //        var masterProduct = db.DUMPDATA_SAP_MaterialDatas.Where(x => x.ProductId.StartsWith("01-")).Select(x => new
        //        {
        //            ProductId = x.ProductId,
        //            ProductName = x.ProductName,
        //            LeadTime = x.RM_PlannedDeliveryDuration,
        //            Packing = x.RM_ProductPacking,
        //            MOQ_Minimum = x.RM_MinimumLotSizeQuantity
        //        }).ToList();
        //        var concatProduct = db.PC_BalanceMat_Forecasts.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.UnConfirmQuantity != 0).Select(x => new { x.ProductId, x.UnitId })
        //                         .Concat(db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.OpenQuantity != 0).Select(x => new { x.ProductId, x.UnitId }))
        //                         .Concat(db.PC_BalanceMat_PurchaseMonitors.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.RemainQuantity != 0).Select(x => new { x.ProductId, x.UnitId }))
        //                         .Concat(db.PC_BalanceMat_StockOnhands.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.OnhandQuantity != 0).Select(x => new { x.ProductId, x.UnitId }))
        //                         .Concat(db.PC_BalanceMat_Confirms.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ConfirmQuantity != 0).Select(x => new { x.ProductId, x.UnitId }))
        //                         .GroupBy(x => new { x.ProductId, x.UnitId }).Select(x => new { ProductId = x.Key.ProductId, UnitId = x.Key.UnitId }).OrderBy(x => x.ProductId).ToList();

        //        var allProduct = (from x in concatProduct
        //                          join y in masterProduct on x.ProductId equals y.ProductId into z1
        //                          from z in z1.DefaultIfEmpty()
        //                          select new
        //                          {
        //                              ProductId = x.ProductId,
        //                              ProductName = (z == null ? "" : z.ProductName),
        //                              UnitId = x.UnitId,
        //                              LeadTime = z.LeadTime,
        //                              Packing = z.Packing,
        //                              MOQ_Minimum = z.MOQ_Minimum
        //                          }).ToList();
        //        #endregion
        //        #region period
        //        var listPeriodWeek112Days = ListStrPeriodWeek112Days(db.PC_BalanceMat_Headers.Where(y => y.Id == HeaderId).Select(y => y.CreateDate).FirstOrDefault()).GroupBy(x => x.PeriodWeek).Select(x => new { PeriodWeek = x.Key }).OrderBy(x => x.PeriodWeek).ToList();
        //        var minPeriodWeek112Days = listPeriodWeek112Days.Select(x => Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", ""))).OrderBy(x => x).FirstOrDefault();
        //        var maxPeriodWeek112Days = listPeriodWeek112Days.Select(x => Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", ""))).OrderByDescending(x => x).FirstOrDefault();
        //        #endregion

        //        #region prepareData
        //        var tmpStockOnhands = db.PC_BalanceMat_StockOnhands.Where(x => x.PC_BalanceMat_HeaderId == HeaderId)
        //                              .GroupBy(x => new { x.ProductId, x.UnitId, Location = (x.StorageLocation == "WH01" || x.StorageLocation == "WH02" ? "PC" : "PD") })
        //                              .Select(x => new { x.Key.ProductId, x.Key.UnitId, x.Key.Location, OnhandQuantity = x.Sum(y => y.OnhandQuantity) }).ToList();
        //        var tmpForecasts = db.PC_BalanceMat_Forecasts.Where(x => x.PC_BalanceMat_HeaderId == HeaderId)
        //                           .GroupBy(x => new { x.ProductId, x.PeriodWeek, x.UnitId })
        //                           .Select(x => new { x.Key.ProductId, FindPeriodWeek = Convert.ToInt32(x.Key.PeriodWeek.Replace("M", "").Replace("-W", "")), x.Key.PeriodWeek, x.Key.UnitId, UnConfirmQuantity = x.Sum(y => y.UnConfirmQuantity) }).ToList();
        //        var tmpSupplys = db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId)
        //                         .GroupBy(x => new { x.ProductId, x.PeriodWeek, x.UnitId })
        //                         .Select(x => new { x.Key.ProductId, FindPeriodWeek = Convert.ToInt32(x.Key.PeriodWeek.Replace("M", "").Replace("-W", "")), x.Key.PeriodWeek, x.Key.UnitId, OpenQuantity = x.Sum(y => y.OpenQuantity) }).ToList();
        //        var tmpPurchaseMonitors = db.PC_BalanceMat_PurchaseMonitors.Where(x => x.PC_BalanceMat_HeaderId == HeaderId)
        //                                  .GroupBy(x => new { x.ProductId, x.PeriodWeek, x.UnitId })
        //                                  .Select(x => new { x.Key.ProductId, FindPeriodWeek = Convert.ToInt32(x.Key.PeriodWeek.Replace("M", "").Replace("-W", "")), x.Key.PeriodWeek, x.Key.UnitId, RemainQuantity = x.Sum(y => y.RemainQuantity) }).ToList();
        //        var tmpConfirms = db.PC_BalanceMat_Confirms.Where(x => x.PC_BalanceMat_HeaderId == HeaderId)
        //                          .GroupBy(x => new { x.ProductId, x.PeriodWeek, x.UnitId })
        //                          .Select(x => new { x.Key.ProductId, FindPeriodWeek = Convert.ToInt32(x.Key.PeriodWeek.Replace("M", "").Replace("-W", "")), x.Key.PeriodWeek, x.Key.UnitId, ConfirmQuantity = x.Sum(y => y.ConfirmQuantity) }).ToList();
        //        #endregion

        //        var unit = fnDataSap.Static_Unit();

        //        List<clsBalanceMat> listBalanceMat = new List<clsBalanceMat>();

        //        foreach (var item in allProduct.OrderBy(x => x.ProductId))
        //        {
        //            clsBalanceMat bl = new clsBalanceMat();
        //            bl.listBalanceMatDetail = new List<clsBalanceMatDetail>();

        //            bl.ProductId = item.ProductId;
        //            bl.ProductName = item.ProductName;
        //            bl.UnitId = item.UnitId;
        //            bl.UnitName = unit.Where(x => x.UnitID == item.UnitId).Select(x => x.UnitName).FirstOrDefault();
        //            bl.StockPC = tmpStockOnhands.Where(x => x.ProductId == item.ProductId && x.UnitId == item.UnitId && x.Location == "PC").Select(x => x.OnhandQuantity).FirstOrDefault();
        //            bl.StockPD = tmpStockOnhands.Where(x => x.ProductId == item.ProductId && x.UnitId == item.UnitId && x.Location == "PD").Select(x => x.OnhandQuantity).FirstOrDefault();

        //            #region Past Week
        //            clsBalanceMatDetail bld_PassWeek = new clsBalanceMatDetail();
        //            bld_PassWeek.SortBalance = 1;
        //            bld_PassWeek.BalanceName = "Past Week";
        //            bld_PassWeek.BalanceQuantity = ((bl.StockPC + bl.StockPD) - (tmpSupplys.Where(x => x.FindPeriodWeek < minPeriodWeek112Days && x.ProductId == item.ProductId && x.UnitId == item.UnitId)).Sum(x => x.OpenQuantity));
        //            bl.listBalanceMatDetail.Add(bld_PassWeek);
        //            #endregion

        //            int i = 1;
        //            foreach (var period in listPeriodWeek112Days.OrderBy(x => x.PeriodWeek))
        //            {
        //                i = i + 1;
        //                clsBalanceMatDetail bld = new clsBalanceMatDetail();
        //                bld.SortBalance = i;
        //                bld.BalanceName = period.PeriodWeek;
        //                bld.BalanceQuantity = ((bl.listBalanceMatDetail.OrderByDescending(x => x.SortBalance).Select(x => x.BalanceQuantity).FirstOrDefault() + tmpConfirms.Where(x => x.PeriodWeek == period.PeriodWeek && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.ConfirmQuantity))
        //                                               + ((tmpSupplys.Where(x => x.PeriodWeek == period.PeriodWeek && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.OpenQuantity)
        //                                                 + (BalanceForecast == false ? 0 : tmpForecasts.Where(x => x.PeriodWeek == period.PeriodWeek && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => Math.Abs(x.UnConfirmQuantity)))) * -1));
        //                bl.listBalanceMatDetail.Add(bld);
        //            }

        //            #region Future Week
        //            clsBalanceMatDetail bld_FutureWeek = new clsBalanceMatDetail();
        //            bld_FutureWeek.SortBalance = (bl.listBalanceMatDetail.Max(x => x.SortBalance) + 1);
        //            bld_FutureWeek.BalanceName = "Future Week";
        //            bld_FutureWeek.BalanceQuantity = ((bl.listBalanceMatDetail.OrderByDescending(x => x.SortBalance).Select(x => x.BalanceQuantity).FirstOrDefault() + tmpConfirms.Where(x => x.FindPeriodWeek > maxPeriodWeek112Days && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.ConfirmQuantity))
        //                                               + ((tmpSupplys.Where(x => x.FindPeriodWeek > maxPeriodWeek112Days && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.OpenQuantity)
        //                                                 + (BalanceForecast == false ? 0 : tmpForecasts.Where(x => x.FindPeriodWeek > maxPeriodWeek112Days && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => Math.Abs(x.UnConfirmQuantity)))) * -1));
        //            bl.listBalanceMatDetail.Add(bld_FutureWeek);
        //            #endregion

        //            bl.ForecastUnconsumed = (BalanceForecast == false ? tmpForecasts.Where(x => x.FindPeriodWeek >= minPeriodWeek112Days && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.UnConfirmQuantity) : 0);
        //            bl.PurchaseOrderRemain = (tmpPurchaseMonitors.Where(x => x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.RemainQuantity) - tmpConfirms.Where(x => x.FindPeriodWeek >= minPeriodWeek112Days && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.ConfirmQuantity));
        //            bl.PurchaseOrderBalance = (bl.PurchaseOrderRemain + bl.listBalanceMatDetail.OrderByDescending(x => x.SortBalance).Select(x => x.BalanceQuantity).FirstOrDefault());
        //            bl.Packing = item.Packing;
        //            bl.MOQ_Minimum = item.MOQ_Minimum;
        //            bl.LeadTime = item.LeadTime;

        //            listBalanceMat.Add(bl);
        //        }

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(listBalanceMat);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status400BadRequest;
        //        return new JsonResult(ex.Message);
        //    }
        //}              
        [HttpGet("BalanceMatSplitProductType_V2")] // กระจาย Future Week เป็นรายเดือน
        public IActionResult BalanceMatSplitProductType_V2Dict(Int64 HeaderId, bool BalanceForecast)
        {
            try
            {
                DateTime now = DateTime.Now;
                #region allProduct
                var masterProduct = db.DUMPDATA_SAP_MaterialDatas.Where(x => x.ProductId.StartsWith("01-")).Select(x => new
                {
                    ProductId = x.ProductId,
                    ProductName = x.ProductName,
                    LeadTime = x.RM_PlannedDeliveryDuration,
                    Packing = x.RM_ProductPacking,
                    MOQ_Minimum = x.RM_MinimumLotSizeQuantity
                }).ToList();

                var concatProduct = db.PC_BalanceMat_Forecasts.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.UnConfirmQuantity != 0).Select(x => new { x.ProductId, x.UnitId, LastDate = x.EstDate })
                                 .Concat(db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.OpenQuantity != 0).Select(x => new { x.ProductId, x.UnitId, LastDate = x.EstDate }))
                                 .Concat(db.PC_BalanceMat_PurchaseMonitors.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.RemainQuantity != 0).Select(x => new { x.ProductId, x.UnitId, LastDate = x.PC_BalanceMat_Header.CreateDate/*LastDate = x.DeliveryDate */}))
                                 .Concat(db.PC_BalanceMat_StockOnhands.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.OnhandQuantity != 0).Select(x => new { x.ProductId, x.UnitId, LastDate = x.PC_BalanceMat_Header.CreateDate }))
                                 .Concat(db.PC_BalanceMat_Confirms.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ConfirmQuantity != 0).Select(x => new { x.ProductId, x.UnitId, LastDate = x.DeliveryDate }))
                                 .GroupBy(x => new { x.ProductId, x.UnitId }).Select(x => new { ProductId = x.Key.ProductId, UnitId = x.Key.UnitId, LastDate = x.Max(y => y.LastDate) }).OrderBy(x => x.ProductId).ToList();

                var allProduct = (from x in concatProduct
                                  join y in masterProduct on x.ProductId equals y.ProductId into z1
                                  from z in z1.DefaultIfEmpty()
                                  select new
                                  {
                                      ProductId = x.ProductId,
                                      ProductName = (z == null ? "" : z.ProductName),
                                      UnitId = x.UnitId,
                                      LeadTime = (z == null ? 0 : z.LeadTime),
                                      Packing = (z == null ? 0 : z.Packing),
                                      MOQ_Minimum = (z == null ? 0 : z.MOQ_Minimum)
                                  }).ToList();
                #endregion
                #region Prepare Data Before Loop
                var listPeriodWeek112Days = ListStrPeriodWeek112Days(db.PC_BalanceMat_Headers.Where(y => y.Id == HeaderId).Select(y => y.CreateDate).FirstOrDefault()).GroupBy(x => x.PeriodWeek).Select(x => new { PeriodWeek = x.Key }).OrderBy(x => x.PeriodWeek).ToList();
                var firstWW112Days = listPeriodWeek112Days.Min(x => Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")));
                var lastWW112Days = listPeriodWeek112Days.Max(x => Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")));
                var listPeriodFutureMonth = ListStrFutureWeekViewMonth(db.PC_BalanceMat_Headers.Where(y => y.Id == HeaderId).Select(y => y.CreateDate).FirstOrDefault(), concatProduct.Max(y => y.LastDate)).GroupBy(x => x.PeriodWeek).Select(x => new { PeriodWeek = x.Key }).OrderBy(x => x.PeriodWeek).ToList();

                DateTime today = DateTime.Now;
                var day = today.Day;
                var month = today.Month;
                var year = today.Year;
                DateTime day1 = new DateTime(year, month, 1);
                var week1 = new { PeriodWeek = StrPeriodWeek(day1) };

                var minEditHalf = firstWW112Days;
                if (day >= 1 && day <= 15)
                {
                    var filteredList = listPeriodWeek112Days.Where(item => item.PeriodWeek.StartsWith(year + "M" + month.ToString("D2"))).ToList();
                    listPeriodWeek112Days.Insert(filteredList.Count, week1);
                    minEditHalf = (firstWW112Days / 100) * 100;
                }

                //Prepare Static
                var unit = fnDataSap.Static_Unit();
                List<clsBalanceMat> listBalanceMat = new List<clsBalanceMat>();

                //Prepare Stock Onhand Data
                Dictionary<string, clsStockOnhand> dict_StockOnhands = db.PC_BalanceMat_StockOnhands.Where(x => x.PC_BalanceMat_HeaderId == HeaderId).AsEnumerable()
                                                                       .GroupBy(x => new { x.ProductId, x.UnitId, Location = (x.StorageLocation == "WH01" || x.StorageLocation == "WH02" || x.StorageLocation == "" ? "PC" : "PD") })
                                                                       .ToDictionary(x => (x.Key.ProductId + x.Key.UnitId + x.Key.Location), x => new clsStockOnhand
                                                                       {
                                                                           ProductId = x.Key.ProductId,
                                                                           UnitId = x.Key.UnitId,
                                                                           Location = x.Key.Location,
                                                                           OnhandQuantity = x.Sum(y => y.OnhandQuantity)
                                                                       });

                Dictionary<string, clsData> dict_PurchaseMonitors = db.PC_BalanceMat_PurchaseMonitors.Where(x => x.PC_BalanceMat_HeaderId == HeaderId).AsEnumerable()
                                                                      .GroupBy(x => new { x.ProductId, x.UnitId })
                                                                      .ToDictionary(x => (x.Key.ProductId + x.Key.UnitId), x => new clsData
                                                                      {
                                                                          ProductId = x.Key.ProductId,
                                                                          UnitId = x.Key.UnitId,
                                                                          Quantity = x.Sum(y => y.RemainQuantity)
                                                                      });
                // Past Week
                Dictionary<string, clsData> dictPW_Supplys = db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) < firstWW112Days).AsEnumerable()
                                                            .GroupBy(x => new { x.ProductId, x.UnitId })
                                                            .ToDictionary(x => (x.Key.ProductId + x.Key.UnitId), x => new clsData
                                                            {
                                                                ProductId = x.Key.ProductId,
                                                                UnitId = x.Key.UnitId,
                                                                Quantity = x.Sum(y => y.OpenQuantity)
                                                            });
                #endregion
                #region Prepare Data By Week
                //In Scope Week
                Dictionary<string, clsData> dictWW_Forecasts = db.PC_BalanceMat_Forecasts.Where(x => x.PC_BalanceMat_HeaderId == HeaderId
                                                                                                     && (Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) >= minEditHalf && Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) <= lastWW112Days)).AsEnumerable()
                                                              .GroupBy(x => new { x.ProductId, x.PeriodWeek, x.UnitId })
                                                              .ToDictionary(x => (x.Key.ProductId + x.Key.PeriodWeek + x.Key.UnitId), x => new clsData
                                                              {
                                                                  ProductId = x.Key.ProductId,
                                                                  PeriodWeek = x.Key.PeriodWeek,
                                                                  UnitId = x.Key.UnitId,
                                                                  Quantity = Math.Abs(x.Sum(y => y.UnConfirmQuantity))
                                                              });

                Dictionary<string, clsData> dictWW_Supplys = db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId
                                                                                                 && (Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) >= firstWW112Days && Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) <= lastWW112Days)).AsEnumerable()
                                                            .GroupBy(x => new { x.ProductId, x.PeriodWeek, x.UnitId })
                                                            .ToDictionary(x => (x.Key.ProductId + x.Key.PeriodWeek + x.Key.UnitId), x => new clsData
                                                            {
                                                                ProductId = x.Key.ProductId,
                                                                PeriodWeek = x.Key.PeriodWeek,
                                                                UnitId = x.Key.UnitId,
                                                                Quantity = x.Sum(y => y.OpenQuantity)
                                                            });

                Dictionary<string, clsData> dictWW_Confirms = db.PC_BalanceMat_Confirms.Where(x => x.PC_BalanceMat_HeaderId == HeaderId
                                                                                                   && (Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) >= minEditHalf && Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) <= lastWW112Days)).AsEnumerable()
                                                                      .GroupBy(x => new { x.ProductId, x.PeriodWeek, x.UnitId })
                                                                      .ToDictionary(x => (x.Key.ProductId + x.Key.PeriodWeek + x.Key.UnitId), x => new clsData
                                                                      {
                                                                          ProductId = x.Key.ProductId,
                                                                          PeriodWeek = x.Key.PeriodWeek,
                                                                          UnitId = x.Key.UnitId,
                                                                          Quantity = x.Sum(y => y.ConfirmQuantity)
                                                                      });
                #endregion
                #region Prepare Data By Month              
                Dictionary<string, clsData> dictMM_Forecasts = db.PC_BalanceMat_Forecasts.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) > lastWW112Days).AsEnumerable()
                                                              .GroupBy(x => new { x.ProductId, PeriodWeek = (x.PeriodWeek.Substring(0, 7) + "-XXX"), x.UnitId })
                                                              .ToDictionary(x => (x.Key.ProductId + x.Key.PeriodWeek + x.Key.UnitId), x => new clsData
                                                              {
                                                                  ProductId = x.Key.ProductId,
                                                                  PeriodWeek = x.Key.PeriodWeek,
                                                                  UnitId = x.Key.UnitId,
                                                                  Quantity = Math.Abs(x.Sum(y => y.UnConfirmQuantity))
                                                              });

                Dictionary<string, clsData> dictMM_Supplys = db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) > lastWW112Days).AsEnumerable()
                                                            .GroupBy(x => new { x.ProductId, PeriodWeek = (x.PeriodWeek.Substring(0, 7) + "-XXX"), x.UnitId })
                                                            .ToDictionary(x => (x.Key.ProductId + x.Key.PeriodWeek + x.Key.UnitId), x => new clsData
                                                            {
                                                                ProductId = x.Key.ProductId,
                                                                PeriodWeek = x.Key.PeriodWeek,
                                                                UnitId = x.Key.UnitId,
                                                                Quantity = x.Sum(y => y.OpenQuantity)
                                                            });

                Dictionary<string, clsData> dictMM_Confirms = db.PC_BalanceMat_Confirms.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) > lastWW112Days).AsEnumerable()
                                                              .GroupBy(x => new { x.ProductId, PeriodWeek = (x.PeriodWeek.Substring(0, 7) + "-XXX"), x.UnitId })
                                                              .ToDictionary(x => (x.Key.ProductId + x.Key.PeriodWeek + x.Key.UnitId), x => new clsData
                                                              {
                                                                  ProductId = x.Key.ProductId,
                                                                  PeriodWeek = x.Key.PeriodWeek,
                                                                  UnitId = x.Key.UnitId,
                                                                  Quantity = x.Sum(y => y.ConfirmQuantity)
                                                              });
                #endregion

                //var fn0 = (DateTime.Now - now).TotalSeconds; //check 1

                foreach (var item in allProduct.OrderBy(x => x.ProductId))
                {
                    DateTime nowLoop = DateTime.Now;
                    clsBalanceMat bl = new clsBalanceMat();
                    bl.listBalanceMatDetail = new List<clsBalanceMatDetail>();

                    decimal sumForecastsOfitem = 0, sumConfirmsOfitem = 0;

                    bl.ProductId = item.ProductId;
                    bl.ProductName = item.ProductName;
                    bl.UnitId = item.UnitId;
                    bl.UnitName = unit.Where(x => x.UnitID == item.UnitId).Select(x => x.UnitName).FirstOrDefault();
                    bl.StockPC = dict_StockOnhands.Where(x => x.Key == (item.ProductId + item.UnitId + "PC")).Select(x => x.Value.OnhandQuantity).FirstOrDefault(); //dict
                    bl.StockPD = dict_StockOnhands.Where(x => x.Key == (item.ProductId + item.UnitId + "PD")).Select(x => x.Value.OnhandQuantity).FirstOrDefault(); //dict

                    #region Past Week
                    clsBalanceMatDetail bld_PassWeek = new clsBalanceMatDetail();
                    bld_PassWeek.SortBalance = 1;
                    bld_PassWeek.BalanceName = "Past Week";
                    bld_PassWeek.BalanceQuantity = ((bl.StockPC + bl.StockPD) - dictPW_Supplys.Where(x => x.Key == (item.ProductId + item.UnitId)).Select(x => x.Value.Quantity).FirstOrDefault());
                    bl.listBalanceMatDetail.Add(bld_PassWeek);
                    #endregion

                    #region Loop In Scope Week
                    DateTime fn1Loop = DateTime.Now;
                    int i = 1;
                    //foreach (var period in listPeriodWeek112Days.OrderBy(x => x.PeriodWeek))
                    foreach (var period in listPeriodWeek112Days)
                    {
                        i = i + 1;

                        var key = (item.ProductId + period.PeriodWeek + item.UnitId);

                        decimal sumForecastsOfLoop = dictWW_Forecasts.Where(x => x.Key == key).Select(x => x.Value.Quantity).FirstOrDefault(),
                                sumConfirmsOfLoop = dictWW_Confirms.Where(x => x.Key == key).Select(x => x.Value.Quantity).FirstOrDefault();

                        sumForecastsOfitem = sumForecastsOfitem + sumForecastsOfLoop;
                        sumConfirmsOfitem = sumConfirmsOfitem + sumConfirmsOfLoop;

                        clsBalanceMatDetail bld = new clsBalanceMatDetail();
                        bld.SortBalance = i;
                        bld.BalanceName = period.PeriodWeek;

                        if (day >= 1 && day <= 15 && bld.BalanceName == week1.PeriodWeek && i != 2)
                        {
                            bld.BalanceName = bld.BalanceName.Substring(0, bld.BalanceName.Length - 3) + "XXX";
                        }

                        // Balance = (( Balance Week ที่ผ่านมาล่าสุด + Confirm Week ปัจจุบัน ) + ((Supplys Week ปัจจุบัน + Forecasts Week ปัจจุบัน) * -1)) 
                        // Forecasts Week ปัจจุบัน อยู่ใน If เช็คเงื่อนไข BalanceForecast = ? ถ้า True ให้เอา Forecast ไปคำนวน ถ้า False คำนวน 0
                        bld.BalanceQuantity = (bl.listBalanceMatDetail.OrderByDescending(x => x.SortBalance).Select(x => x.BalanceQuantity).FirstOrDefault() //Balance Week ที่ผ่านมาล่าสุด
                                           + sumConfirmsOfLoop) //Confirm Week ปัจจุบัน
                                           + ((dictWW_Supplys.Where(x => x.Key == key).Select(x => x.Value.Quantity).FirstOrDefault() //Supplys Week ปัจจุบัน
                                               + (BalanceForecast == false ? 0 : sumForecastsOfLoop)) //Forecasts Week ปัจจุบัน
                                             * -1);

                        bl.listBalanceMatDetail.Add(bld);

                        //Remove Item In Dict 
                        dictWW_Forecasts.Remove(key);
                        dictWW_Confirms.Remove(key);
                        dictWW_Supplys.Remove(key);

                    }
                    //var fn1 = (DateTime.Now - fn1Loop).TotalSeconds; //check 2
                    #endregion

                    #region Loop Month
                    //แยก Future Week เป็นรายเดือน
                    DateTime fn2Loop = DateTime.Now;
                    foreach (var period in listPeriodFutureMonth.OrderBy(x => x.PeriodWeek))
                    {
                        i = i + 1;

                        var key = (item.ProductId + period.PeriodWeek + item.UnitId);

                        decimal sumForecastsOfLoop = dictMM_Forecasts.Where(x => x.Key == key).Select(x => x.Value.Quantity).FirstOrDefault(),
                                sumConfirmsOfLoop = dictMM_Confirms.Where(x => x.Key == key).Select(x => x.Value.Quantity).FirstOrDefault();

                        sumForecastsOfitem = sumForecastsOfitem + sumForecastsOfLoop;
                        sumConfirmsOfitem = sumConfirmsOfitem + sumConfirmsOfLoop;

                        clsBalanceMatDetail bld = new clsBalanceMatDetail();
                        bld.SortBalance = i;
                        bld.BalanceName = period.PeriodWeek;

                        // Balance = (( Balance Week ที่ผ่านมาล่าสุด + Confirm Week ปัจจุบัน ) + ((Supplys Week ปัจจุบัน + Forecasts Week ปัจจุบัน) * -1)) 
                        // Forecasts Week ปัจจุบัน อยู่ใน If เช็คเงื่อนไข BalanceForecast = ? ถ้า True ให้เอา Forecast ไปคำนวน ถ้า False คำนวน 0
                        bld.BalanceQuantity = (bl.listBalanceMatDetail.OrderByDescending(x => x.SortBalance).Select(x => x.BalanceQuantity).FirstOrDefault() //Balance Week ที่ผ่านมาล่าสุด
                                               + sumConfirmsOfLoop) //Confirm Week ปัจจุบัน
                                               + ((dictMM_Supplys.Where(x => x.Key == key).Select(x => x.Value.Quantity).FirstOrDefault() //Supplys Week ปัจจุบัน
                                                   + (BalanceForecast == false ? 0 : sumForecastsOfLoop)) //Forecasts Week ปัจจุบัน
                                                 * -1);

                        bl.listBalanceMatDetail.Add(bld);

                        //Remove Item In Dict 
                        dictMM_Forecasts.Remove(key);
                        dictMM_Confirms.Remove(key);
                        dictMM_Supplys.Remove(key);
                    }
                    //var fn2 = (DateTime.Now - fn2Loop).TotalSeconds; //check 3
                    #endregion

                    bl.ForecastUnconsumed = (BalanceForecast == false ? sumForecastsOfitem : 0);
                    bl.PurchaseOrderRemain = (dict_PurchaseMonitors.Where(x => x.Key == (item.ProductId + item.UnitId)).Sum(x => x.Value.Quantity) - sumConfirmsOfitem);
                    bl.PurchaseOrderBalance = (bl.PurchaseOrderRemain + bl.listBalanceMatDetail.OrderByDescending(x => x.SortBalance).Select(x => x.BalanceQuantity).FirstOrDefault());
                    bl.Packing = item.Packing;
                    bl.MOQ_Minimum = item.MOQ_Minimum;
                    bl.LeadTime = item.LeadTime;

                    listBalanceMat.Add(bl);

                    //Console.WriteLine($"{ bl.ProductId } :fn0 {fn0} :fn1 {fn1} :fn2 {fn2} :End {(DateTime.Now - nowLoop).TotalSeconds}");
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(listBalanceMat);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        ////Sum
        //[HttpGet("BalanceMatSumProductType_V1")] //รวมยอด Sum Future Week
        //public IActionResult BalanceMatSumProductType_V1(Int64 HeaderId, bool BalanceForecast)
        //{
        //    try
        //    {
        //        #region allProduct
        //        var masterProduct = db.DUMPDATA_SAP_MaterialDatas.Where(x => x.ProductId.StartsWith("01-")).Select(x => new 
        //        { 
        //            ProductId = x.ProductId.Substring(0, 19), 
        //            ProductName = x.ProductName.Substring(0, x.ProductName.Length - 2),
        //            LeadTime = x.RM_PlannedDeliveryDuration,
        //            Packing = x.RM_ProductPacking,
        //            MOQ_Minimum = x.RM_MinimumLotSizeQuantity
        //        }).ToList();

        //        var groupProduct = (from x in masterProduct
        //                            group x by x.ProductId into g
        //                            select g.First());

        //        var concatProduct = db.PC_BalanceMat_Forecasts.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.UnConfirmQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId })
        //                         .Concat(db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.OpenQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId }))
        //                         .Concat(db.PC_BalanceMat_PurchaseMonitors.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.RemainQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId }))
        //                         .Concat(db.PC_BalanceMat_StockOnhands.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.OnhandQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId }))
        //                         .Concat(db.PC_BalanceMat_Confirms.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ConfirmQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId }))
        //                         .GroupBy(x => new { x.ProductId, x.UnitId }).Select(x => new { ProductId = x.Key.ProductId, UnitId = x.Key.UnitId }).OrderBy(x => x.ProductId).ToList();

        //        var allProduct = (from x in concatProduct
        //                          join y in groupProduct on x.ProductId equals y.ProductId into z1
        //                          from z in z1.DefaultIfEmpty()
        //                          select new
        //                          {
        //                              ProductId = x.ProductId,
        //                              ProductName = (z == null ? "" : z.ProductName),
        //                              UnitId = x.UnitId,
        //                              LeadTime = z.LeadTime,
        //                              Packing = z.Packing,
        //                              MOQ_Minimum = z.MOQ_Minimum
        //                          }).ToList();
        //        #endregion
        //        #region period
        //        var listPeriodWeek112Days = ListStrPeriodWeek112Days(db.PC_BalanceMat_Headers.Where(y => y.Id == HeaderId).Select(y => y.CreateDate).FirstOrDefault()).GroupBy(x => x.PeriodWeek).Select(x => new { PeriodWeek = x.Key }).OrderBy(x => x.PeriodWeek).ToList();
        //        var minPeriodWeek112Days = listPeriodWeek112Days.Select(x => Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", ""))).OrderBy(x => x).FirstOrDefault();
        //        var maxPeriodWeek112Days = listPeriodWeek112Days.Select(x => Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", ""))).OrderByDescending(x => x).FirstOrDefault();
        //        #endregion

        //        #region prepareData
        //        var tmpStockOnhands = db.PC_BalanceMat_StockOnhands.Where(x => x.PC_BalanceMat_HeaderId == HeaderId)
        //                              .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId, Location = (x.StorageLocation == "WH01" || x.StorageLocation == "WH02" ? "PC" : "PD") })
        //                              .Select(x => new { x.Key.ProductId, x.Key.UnitId, x.Key.Location, OnhandQuantity = x.Sum(y => y.OnhandQuantity) }).ToList();
        //        var tmpForecasts = db.PC_BalanceMat_Forecasts.Where(x => x.PC_BalanceMat_HeaderId == HeaderId)
        //                           .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), x.PeriodWeek, x.UnitId })
        //                           .Select(x => new { x.Key.ProductId, FindPeriodWeek = Convert.ToInt32(x.Key.PeriodWeek.Replace("M", "").Replace("-W", "")), x.Key.PeriodWeek, x.Key.UnitId, UnConfirmQuantity = x.Sum(y => y.UnConfirmQuantity) }).ToList();
        //        var tmpSupplys = db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId)
        //                         .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), x.PeriodWeek, x.UnitId })
        //                         .Select(x => new { x.Key.ProductId, FindPeriodWeek = Convert.ToInt32(x.Key.PeriodWeek.Replace("M", "").Replace("-W", "")), x.Key.PeriodWeek, x.Key.UnitId, OpenQuantity = x.Sum(y => y.OpenQuantity) }).ToList();
        //        var tmpPurchaseMonitors = db.PC_BalanceMat_PurchaseMonitors.Where(x => x.PC_BalanceMat_HeaderId == HeaderId)
        //                                  .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), x.PeriodWeek, x.UnitId })
        //                                  .Select(x => new { x.Key.ProductId, FindPeriodWeek = Convert.ToInt32(x.Key.PeriodWeek.Replace("M", "").Replace("-W", "")), x.Key.PeriodWeek, x.Key.UnitId, RemainQuantity = x.Sum(y => y.RemainQuantity) }).ToList();
        //        var tmpConfirms = db.PC_BalanceMat_Confirms.Where(x => x.PC_BalanceMat_HeaderId == HeaderId)
        //                          .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), x.PeriodWeek, x.UnitId })
        //                          .Select(x => new { x.Key.ProductId, FindPeriodWeek = Convert.ToInt32(x.Key.PeriodWeek.Replace("M", "").Replace("-W", "")), x.Key.PeriodWeek, x.Key.UnitId, ConfirmQuantity = x.Sum(y => y.ConfirmQuantity) }).ToList();
        //        #endregion

        //        var unit = fnDataSap.Static_Unit();

        //        List<clsBalanceMat> listBalanceMat = new List<clsBalanceMat>();

        //        foreach (var item in allProduct//.Where(x=> x.ProductId == "01-03-000037-000312"
        //                                       //|| x.ProductId == "01-01-000094-000001-02" 
        //                                       //|| x.ProductId == "01-01-000094-000002-02" 
        //                                       //|| x.ProductId == "01-01-000094-000003-02" 
        //                                       //|| x.ProductId == "01-01-000094-000004-02" 
        //                                       //|| x.ProductId == "01-01-000094-000005-02" 
        //                                       //|| x.ProductId == "01-01-000094-000006-02" 
        //                                       //|| x.ProductId == "01-01-000094-000007-02" 
        //                                       //|| x.ProductId == "01-01-000094-000008-02" 
        //                                       //|| x.ProductId == "01-01-000094-000009-02" 
        //                                       //|| x.ProductId == "01-01-000094-000010-02"
        //                                       //)
        //                                       .OrderBy(x => x.ProductId))
        //        {
        //            clsBalanceMat bl = new clsBalanceMat();
        //            bl.listBalanceMatDetail = new List<clsBalanceMatDetail>();

        //            bl.ProductId = item.ProductId;
        //            bl.ProductName = item.ProductName;
        //            bl.UnitId = item.UnitId;
        //            bl.UnitName = unit.Where(x => x.UnitID == item.UnitId).Select(x => x.UnitName).FirstOrDefault();
        //            bl.StockPC = tmpStockOnhands.Where(x => x.ProductId == item.ProductId && x.UnitId == item.UnitId && x.Location == "PC").Select(x => x.OnhandQuantity).FirstOrDefault();
        //            bl.StockPD = tmpStockOnhands.Where(x => x.ProductId == item.ProductId && x.UnitId == item.UnitId && x.Location == "PD").Select(x => x.OnhandQuantity).FirstOrDefault();

        //            #region Past Week
        //            clsBalanceMatDetail bld_PassWeek = new clsBalanceMatDetail();
        //            bld_PassWeek.SortBalance = 1;
        //            bld_PassWeek.BalanceName = "Past Week";
        //            bld_PassWeek.BalanceQuantity = ((bl.StockPC + bl.StockPD) - (tmpSupplys.Where(x => x.FindPeriodWeek < minPeriodWeek112Days && x.ProductId == item.ProductId && x.UnitId == item.UnitId)).Sum(x => x.OpenQuantity));
        //            bl.listBalanceMatDetail.Add(bld_PassWeek);
        //            #endregion

        //            int i = 1;
        //            foreach (var period in listPeriodWeek112Days.OrderBy(x => x.PeriodWeek))
        //            {
        //                i = i + 1;
        //                clsBalanceMatDetail bld = new clsBalanceMatDetail();
        //                bld.SortBalance = i;
        //                bld.BalanceName = period.PeriodWeek;
        //                bld.BalanceQuantity = ((bl.listBalanceMatDetail.OrderByDescending(x => x.SortBalance).Select(x => x.BalanceQuantity).FirstOrDefault() + tmpConfirms.Where(x => x.PeriodWeek == period.PeriodWeek && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.ConfirmQuantity))
        //                                               + ((tmpSupplys.Where(x => x.PeriodWeek == period.PeriodWeek && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.OpenQuantity)
        //                                                 + (BalanceForecast == false ? 0 : tmpForecasts.Where(x => x.PeriodWeek == period.PeriodWeek && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => Math.Abs(x.UnConfirmQuantity)))) * -1));
        //                bl.listBalanceMatDetail.Add(bld);
        //            }

        //            #region Future Week
        //            clsBalanceMatDetail bld_FutureWeek = new clsBalanceMatDetail();
        //            bld_FutureWeek.SortBalance = (bl.listBalanceMatDetail.Max(x => x.SortBalance) + 1);
        //            bld_FutureWeek.BalanceName = "Future Week";
        //            bld_FutureWeek.BalanceQuantity = ((bl.listBalanceMatDetail.OrderByDescending(x => x.SortBalance).Select(x => x.BalanceQuantity).FirstOrDefault() + tmpConfirms.Where(x => x.FindPeriodWeek > maxPeriodWeek112Days && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.ConfirmQuantity))
        //                                               + ((tmpSupplys.Where(x => x.FindPeriodWeek > maxPeriodWeek112Days && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.OpenQuantity)
        //                                                 + (BalanceForecast == false ? 0 : tmpForecasts.Where(x => x.FindPeriodWeek > maxPeriodWeek112Days && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => Math.Abs(x.UnConfirmQuantity)))) * -1));
        //            bl.listBalanceMatDetail.Add(bld_FutureWeek);
        //            #endregion

        //            bl.ForecastUnconsumed = (BalanceForecast == false ? tmpForecasts.Where(x => x.FindPeriodWeek >= minPeriodWeek112Days && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.UnConfirmQuantity) : 0);
        //            bl.PurchaseOrderRemain = (tmpPurchaseMonitors.Where(x => x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.RemainQuantity) - tmpConfirms.Where(x => x.FindPeriodWeek >= minPeriodWeek112Days && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.ConfirmQuantity));
        //            bl.PurchaseOrderBalance = (bl.PurchaseOrderRemain + bl.listBalanceMatDetail.OrderByDescending(x => x.SortBalance).Select(x => x.BalanceQuantity).FirstOrDefault());
        //            bl.Packing = item.Packing;
        //            bl.MOQ_Minimum = item.MOQ_Minimum;
        //            bl.LeadTime = item.LeadTime;

        //            listBalanceMat.Add(bl);
        //        }

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(listBalanceMat);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status400BadRequest;
        //        return new JsonResult(ex.Message);
        //    }
        //}

        //Sum
        [HttpGet("BalanceMatSumProductType_V2")] //รวมยอด Sum Future Week
        public IActionResult BalanceMatSumProductType_V2Dict(Int64 HeaderId, bool BalanceForecast)
        {
            DateTime now = DateTime.Now;
            #region allProduct
            //var masterProduct = db.DUMPDATA_SAP_MaterialDatas.Where(x => x.ProductId.StartsWith("01-")).Select(x => new
            //{
            //    ProductId = x.ProductId.Substring(0, 19),
            //    ProductName = x.ProductName.Substring(0,(x.ProductName.Length -2)),
            //    LeadTime = x.RM_PlannedDeliveryDuration,
            //    Packing = x.RM_ProductPacking,
            //    MOQ_Minimum = x.RM_MinimumLotSizeQuantity
            //}).ToList();

            var masterProduct = db.DUMPDATA_SAP_MaterialDatas.Where(x => x.ProductId.StartsWith("01-")).Select(x => new
            {
                ProductId = x.ProductId.Substring(0, 19),
                ProductName = x.ProductName,
                LeadTime = x.RM_PlannedDeliveryDuration,
                Packing = x.RM_ProductPacking,
                MOQ_Minimum = x.RM_MinimumLotSizeQuantity
            }).AsEnumerable()
              .GroupBy(p => p.ProductId)
              .Select(g => g.First())
              .ToList();

            var concatProduct = db.PC_BalanceMat_Forecasts.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.UnConfirmQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId, LastDate = x.EstDate })
                             .Concat(db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.OpenQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId, LastDate = x.EstDate }))
                             .Concat(db.PC_BalanceMat_PurchaseMonitors.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.RemainQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId, LastDate = x.PC_BalanceMat_Header.CreateDate/*LastDate = x.DeliveryDate */}))
                             .Concat(db.PC_BalanceMat_StockOnhands.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.OnhandQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId, LastDate = x.PC_BalanceMat_Header.CreateDate }))
                             .Concat(db.PC_BalanceMat_Confirms.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ConfirmQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId, LastDate = x.DeliveryDate }))
                             .GroupBy(x => new { x.ProductId, x.UnitId }).Select(x => new { ProductId = x.Key.ProductId, UnitId = x.Key.UnitId, LastDate = x.Max(y => y.LastDate) }).OrderBy(x => x.ProductId).ToList();

            var allProduct = (from x in concatProduct
                              join y in masterProduct on x.ProductId equals y.ProductId into z1
                              from z in z1.DefaultIfEmpty()
                              select new
                              {
                                  ProductId = x.ProductId,
                                  ProductName = (z == null ? "" : z.ProductName),
                                  UnitId = x.UnitId,
                                  LeadTime = (z == null ? 0 : z.LeadTime),
                                  Packing = (z == null ? 0 : z.Packing),
                                  MOQ_Minimum = (z == null ? 0 : z.MOQ_Minimum)
                              }).ToList();
            #endregion
            #region Prepare Data Before Loop
            var listPeriodWeek112Days = ListStrPeriodWeek112Days(db.PC_BalanceMat_Headers.Where(y => y.Id == HeaderId).Select(y => y.CreateDate).FirstOrDefault()).GroupBy(x => x.PeriodWeek).Select(x => new { PeriodWeek = x.Key }).OrderBy(x => x.PeriodWeek).ToList();
            var firstWW112Days = listPeriodWeek112Days.Min(x => Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")));
            var lastWW112Days = listPeriodWeek112Days.Max(x => Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")));
            var listPeriodFutureMonth = ListStrFutureWeekViewMonth(db.PC_BalanceMat_Headers.Where(y => y.Id == HeaderId).Select(y => y.CreateDate).FirstOrDefault(), concatProduct.Max(y => y.LastDate)).GroupBy(x => x.PeriodWeek).Select(x => new { PeriodWeek = x.Key }).OrderBy(x => x.PeriodWeek).ToList();

            DateTime today = DateTime.Now;
            var day = today.Day;
            var month = today.Month;
            var year = today.Year;
            DateTime day1 = new DateTime(year, month, 1);
            var week1 = new { PeriodWeek = StrPeriodWeek(day1) };

            var minEditHalf = firstWW112Days;
            if (day >= 1 && day <= 15)
            {
                var filteredList = listPeriodWeek112Days.Where(item => item.PeriodWeek.StartsWith(year + "M" + month.ToString("D2"))).ToList();
                listPeriodWeek112Days.Insert(filteredList.Count, week1);
                minEditHalf = (firstWW112Days / 100) * 100;
            }

            //Prepare Static
            var unit = fnDataSap.Static_Unit();
            List<clsBalanceMat> listBalanceMat = new List<clsBalanceMat>();

            //Prepare Stock Onhand Data
            Dictionary<string, clsStockOnhand> dict_StockOnhands = db.PC_BalanceMat_StockOnhands.Where(x => x.PC_BalanceMat_HeaderId == HeaderId).AsEnumerable()
                                                                   .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId, Location = (x.StorageLocation == "WH01" || x.StorageLocation == "WH02" || x.StorageLocation == "" ? "PC" : "PD") })
                                                                   .ToDictionary(x => (x.Key.ProductId + x.Key.UnitId + x.Key.Location), x => new clsStockOnhand
                                                                   {
                                                                       ProductId = x.Key.ProductId,
                                                                       UnitId = x.Key.UnitId,
                                                                       Location = x.Key.Location,
                                                                       OnhandQuantity = x.Sum(y => y.OnhandQuantity)
                                                                   });

            Dictionary<string, clsData> dict_PurchaseMonitors = db.PC_BalanceMat_PurchaseMonitors.Where(x => x.PC_BalanceMat_HeaderId == HeaderId).AsEnumerable()
                                                                  .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId })
                                                                  .ToDictionary(x => (x.Key.ProductId + x.Key.UnitId), x => new clsData
                                                                  {
                                                                      ProductId = x.Key.ProductId,
                                                                      UnitId = x.Key.UnitId,
                                                                      Quantity = x.Sum(y => y.RemainQuantity)
                                                                  });
            // Past Week
            Dictionary<string, clsData> dictPW_Supplys = db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) < firstWW112Days).AsEnumerable()
                                                        .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId })
                                                        .ToDictionary(x => (x.Key.ProductId + x.Key.UnitId), x => new clsData
                                                        {
                                                            ProductId = x.Key.ProductId,
                                                            UnitId = x.Key.UnitId,
                                                            Quantity = x.Sum(y => y.OpenQuantity)
                                                        });
            #endregion
            #region Prepare Data By Week
            //In Scope Week
            Dictionary<string, clsData> dictWW_Forecasts = db.PC_BalanceMat_Forecasts.Where(x => x.PC_BalanceMat_HeaderId == HeaderId
                                                                                                 && (Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) >= minEditHalf && Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) <= lastWW112Days)).AsEnumerable()
                                                          .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), x.PeriodWeek, x.UnitId })
                                                          .ToDictionary(x => (x.Key.ProductId + x.Key.PeriodWeek + x.Key.UnitId), x => new clsData
                                                          {
                                                              ProductId = x.Key.ProductId,
                                                              PeriodWeek = x.Key.PeriodWeek,
                                                              UnitId = x.Key.UnitId,
                                                              Quantity = Math.Abs(x.Sum(y => y.UnConfirmQuantity))
                                                          });

            Dictionary<string, clsData> dictWW_Supplys = db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId
                                                                                             && (Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) >= firstWW112Days && Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) <= lastWW112Days)).AsEnumerable()
                                                        .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), x.PeriodWeek, x.UnitId })
                                                        .ToDictionary(x => (x.Key.ProductId + x.Key.PeriodWeek + x.Key.UnitId), x => new clsData
                                                        {
                                                            ProductId = x.Key.ProductId,
                                                            PeriodWeek = x.Key.PeriodWeek,
                                                            UnitId = x.Key.UnitId,
                                                            Quantity = x.Sum(y => y.OpenQuantity)
                                                        });

            Dictionary<string, clsData> dictWW_Confirms = db.PC_BalanceMat_Confirms.Where(x => x.PC_BalanceMat_HeaderId == HeaderId
                                                                                               && (Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) >= minEditHalf && Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) <= lastWW112Days)).AsEnumerable()
                                                                  .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), x.PeriodWeek, x.UnitId })
                                                                  .ToDictionary(x => (x.Key.ProductId + x.Key.PeriodWeek + x.Key.UnitId), x => new clsData
                                                                  {
                                                                      ProductId = x.Key.ProductId,
                                                                      PeriodWeek = x.Key.PeriodWeek,
                                                                      UnitId = x.Key.UnitId,
                                                                      Quantity = x.Sum(y => y.ConfirmQuantity)
                                                                  });
            #endregion
            #region Prepare Data By Month              
            Dictionary<string, clsData> dictMM_Forecasts = db.PC_BalanceMat_Forecasts.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) > lastWW112Days).AsEnumerable()
                                                          .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), PeriodWeek = (x.PeriodWeek.Substring(0, 7) + "-XXX"), x.UnitId })
                                                          .ToDictionary(x => (x.Key.ProductId + x.Key.PeriodWeek + x.Key.UnitId), x => new clsData
                                                          {
                                                              ProductId = x.Key.ProductId,
                                                              PeriodWeek = x.Key.PeriodWeek,
                                                              UnitId = x.Key.UnitId,
                                                              Quantity = Math.Abs(x.Sum(y => y.UnConfirmQuantity))
                                                          });

            Dictionary<string, clsData> dictMM_Supplys = db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) > lastWW112Days).AsEnumerable()
                                                        .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), PeriodWeek = (x.PeriodWeek.Substring(0, 7) + "-XXX"), x.UnitId })
                                                        .ToDictionary(x => (x.Key.ProductId + x.Key.PeriodWeek + x.Key.UnitId), x => new clsData
                                                        {
                                                            ProductId = x.Key.ProductId,
                                                            PeriodWeek = x.Key.PeriodWeek,
                                                            UnitId = x.Key.UnitId,
                                                            Quantity = x.Sum(y => y.OpenQuantity)
                                                        });

            Dictionary<string, clsData> dictMM_Confirms = db.PC_BalanceMat_Confirms.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) > lastWW112Days).AsEnumerable()
                                                          .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), PeriodWeek = (x.PeriodWeek.Substring(0, 7) + "-XXX"), x.UnitId })
                                                          .ToDictionary(x => (x.Key.ProductId + x.Key.PeriodWeek + x.Key.UnitId), x => new clsData
                                                          {
                                                              ProductId = x.Key.ProductId,
                                                              PeriodWeek = x.Key.PeriodWeek,
                                                              UnitId = x.Key.UnitId,
                                                              Quantity = x.Sum(y => y.ConfirmQuantity)
                                                          });
            #endregion

            //var fn0 = (DateTime.Now - now).TotalSeconds; //check 1

            foreach (var item in allProduct.OrderBy(x => x.ProductId))
            {
                DateTime nowLoop = DateTime.Now;
                clsBalanceMat bl = new clsBalanceMat();
                bl.listBalanceMatDetail = new List<clsBalanceMatDetail>();

                decimal sumForecastsOfitem = 0, sumConfirmsOfitem = 0;

                bl.ProductId = item.ProductId;
                bl.ProductName = item.ProductName;
                bl.UnitId = item.UnitId;
                bl.UnitName = unit.Where(x => x.UnitID == item.UnitId).Select(x => x.UnitName).FirstOrDefault();
                bl.StockPC = dict_StockOnhands.Where(x => x.Key == (item.ProductId + item.UnitId + "PC")).Select(x => x.Value.OnhandQuantity).FirstOrDefault(); //dict
                bl.StockPD = dict_StockOnhands.Where(x => x.Key == (item.ProductId + item.UnitId + "PD")).Select(x => x.Value.OnhandQuantity).FirstOrDefault(); //dict

                #region Past Week
                clsBalanceMatDetail bld_PassWeek = new clsBalanceMatDetail();
                bld_PassWeek.SortBalance = 1;
                bld_PassWeek.BalanceName = "Past Week";
                bld_PassWeek.BalanceQuantity = ((bl.StockPC + bl.StockPD) - dictPW_Supplys.Where(x => x.Key == (item.ProductId + item.UnitId)).Select(x => x.Value.Quantity).FirstOrDefault());
                bl.listBalanceMatDetail.Add(bld_PassWeek);
                #endregion

                #region Loop In Scope Week
                DateTime fn1Loop = DateTime.Now;
                int i = 1;

                //foreach (var period in listPeriodWeek112Days.OrderBy(x => x.PeriodWeek))
                foreach (var period in listPeriodWeek112Days)
                {
                    i = i + 1;

                    var key = (item.ProductId + period.PeriodWeek + item.UnitId);

                    decimal sumForecastsOfLoop = dictWW_Forecasts.Where(x => x.Key == key).Select(x => x.Value.Quantity).FirstOrDefault(),
                            sumConfirmsOfLoop = dictWW_Confirms.Where(x => x.Key == key).Select(x => x.Value.Quantity).FirstOrDefault();

                    sumForecastsOfitem = sumForecastsOfitem + sumForecastsOfLoop;
                    sumConfirmsOfitem = sumConfirmsOfitem + sumConfirmsOfLoop;

                    clsBalanceMatDetail bld = new clsBalanceMatDetail();
                    bld.SortBalance = i;
                    bld.BalanceName = period.PeriodWeek;

                    if (day >= 1 && day <= 15 && bld.BalanceName == week1.PeriodWeek && i != 2)
                    {
                        bld.BalanceName = bld.BalanceName.Substring(0, bld.BalanceName.Length - 3) + "XXX";
                    }

                    // Balance = (( Balance Week ที่ผ่านมาล่าสุด + Confirm Week ปัจจุบัน ) + ((Supplys Week ปัจจุบัน + Forecasts Week ปัจจุบัน) * -1)) 
                    // Forecasts Week ปัจจุบัน อยู่ใน If เช็คเงื่อนไข BalanceForecast = ? ถ้า True ให้เอา Forecast ไปคำนวน ถ้า False คำนวน 0
                    bld.BalanceQuantity = (bl.listBalanceMatDetail.OrderByDescending(x => x.SortBalance).Select(x => x.BalanceQuantity).FirstOrDefault() //Balance Week ที่ผ่านมาล่าสุด
                                           + sumConfirmsOfLoop) //Confirm Week ปัจจุบัน
                                           + ((dictWW_Supplys.Where(x => x.Key == key).Select(x => x.Value.Quantity).FirstOrDefault() //Supplys Week ปัจจุบัน
                                               + (BalanceForecast == false ? 0 : sumForecastsOfLoop)) //Forecasts Week ปัจจุบัน
                                             * -1);

                    bl.listBalanceMatDetail.Add(bld);

                    //Remove Item In Dict 
                    dictWW_Forecasts.Remove(key);
                    dictWW_Confirms.Remove(key);
                    dictWW_Supplys.Remove(key);

                }
                //var fn1 = (DateTime.Now - fn1Loop).TotalSeconds; //check 2
                #endregion

                #region Loop Month
                //แยก Future Week เป็นรายเดือน
                DateTime fn2Loop = DateTime.Now;
                foreach (var period in listPeriodFutureMonth.OrderBy(x => x.PeriodWeek))
                {
                    i = i + 1;

                    var key = (item.ProductId + period.PeriodWeek + item.UnitId);

                    decimal sumForecastsOfLoop = dictMM_Forecasts.Where(x => x.Key == key).Select(x => x.Value.Quantity).FirstOrDefault(),
                            sumConfirmsOfLoop = dictMM_Confirms.Where(x => x.Key == key).Select(x => x.Value.Quantity).FirstOrDefault();

                    sumForecastsOfitem = sumForecastsOfitem + sumForecastsOfLoop;
                    sumConfirmsOfitem = sumConfirmsOfitem + sumConfirmsOfLoop;

                    clsBalanceMatDetail bld = new clsBalanceMatDetail();
                    bld.SortBalance = i;
                    bld.BalanceName = period.PeriodWeek;

                    // Balance = (( Balance Week ที่ผ่านมาล่าสุด + Confirm Week ปัจจุบัน ) + ((Supplys Week ปัจจุบัน + Forecasts Week ปัจจุบัน) * -1)) 
                    // Forecasts Week ปัจจุบัน อยู่ใน If เช็คเงื่อนไข BalanceForecast = ? ถ้า True ให้เอา Forecast ไปคำนวน ถ้า False คำนวน 0
                    bld.BalanceQuantity = (bl.listBalanceMatDetail.OrderByDescending(x => x.SortBalance).Select(x => x.BalanceQuantity).FirstOrDefault() //Balance Week ที่ผ่านมาล่าสุด
                                           + sumConfirmsOfLoop) //Confirm Week ปัจจุบัน
                                           + ((dictMM_Supplys.Where(x => x.Key == key).Select(x => x.Value.Quantity).FirstOrDefault() //Supplys Week ปัจจุบัน
                                               + (BalanceForecast == false ? 0 : sumForecastsOfLoop)) //Forecasts Week ปัจจุบัน
                                             * -1);

                    bl.listBalanceMatDetail.Add(bld);

                    //Remove Item In Dict 
                    dictMM_Forecasts.Remove(key);
                    dictMM_Confirms.Remove(key);
                    dictMM_Supplys.Remove(key);
                }
                //var fn2 = (DateTime.Now - fn2Loop).TotalSeconds; //check 3
                #endregion

                bl.ForecastUnconsumed = (BalanceForecast == false ? sumForecastsOfitem : 0);
                bl.PurchaseOrderRemain = (dict_PurchaseMonitors.Where(x => x.Key == (item.ProductId + item.UnitId)).Sum(x => x.Value.Quantity) - sumConfirmsOfitem);
                bl.PurchaseOrderBalance = (bl.PurchaseOrderRemain + bl.listBalanceMatDetail.OrderByDescending(x => x.SortBalance).Select(x => x.BalanceQuantity).FirstOrDefault());
                bl.Packing = item.Packing;
                bl.MOQ_Minimum = item.MOQ_Minimum;
                bl.LeadTime = item.LeadTime;

                listBalanceMat.Add(bl);

                //Console.WriteLine($"{ bl.ProductId } :fn0 {fn0} :fn1 {fn1} :fn2 {fn2} :End {(DateTime.Now - nowLoop).TotalSeconds}");
            }

            Response.StatusCode = StatusCodes.Status200OK;
            return new JsonResult(listBalanceMat);
        }

        ////Sum
        //[HttpGet("BalanceMatSumProductType_V2")] // กระจาย Future Week เป็นรายเดือน
        //public IActionResult BalanceMatSumProductType_V2(Int64 HeaderId, bool BalanceForecast)
        //{
        //    try
        //    {
        //        #region allProduct
        //        var masterProduct = db.DUMPDATA_SAP_MaterialDatas.Where(x => x.ProductId.StartsWith("01-")).Select(x => new
        //        {
        //            ProductId = x.ProductId.Substring(0, 19),
        //            ProductName = x.ProductName.Substring(0, x.ProductName.Length - 2),
        //            LeadTime = x.RM_PlannedDeliveryDuration,
        //            Packing = x.RM_ProductPacking,
        //            MOQ_Minimum = x.RM_MinimumLotSizeQuantity
        //        }).ToList();

        //        var groupProduct = (from x in masterProduct
        //                            group x by x.ProductId into g
        //                            select g.First());

        //        var concatProduct = db.PC_BalanceMat_Forecasts.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.UnConfirmQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId, LastDate = x.EstDate })
        //                         .Concat(db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.OpenQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId, LastDate = x.EstDate }))
        //                         .Concat(db.PC_BalanceMat_PurchaseMonitors.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.RemainQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId, LastDate = x.DeliveryDate }))
        //                         .Concat(db.PC_BalanceMat_StockOnhands.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.OnhandQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId, LastDate = x.PC_BalanceMat_Header.CreateDate }))
        //                         .Concat(db.PC_BalanceMat_Confirms.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ConfirmQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId, LastDate = x.DeliveryDate }))
        //                         .GroupBy(x => new { x.ProductId, x.UnitId }).Select(x => new { ProductId = x.Key.ProductId, UnitId = x.Key.UnitId, LastDate = x.Max(y => y.LastDate) }).OrderBy(x => x.ProductId).ToList();           

        //        var allProduct = (from x in concatProduct
        //                          join y in groupProduct on x.ProductId equals y.ProductId into z1
        //                          from z in z1.DefaultIfEmpty()
        //                          select new
        //                          {
        //                              ProductId = x.ProductId,
        //                              ProductName = (z == null ? "" : z.ProductName),
        //                              UnitId = x.UnitId,
        //                              LeadTime = z.LeadTime,
        //                              Packing = z.Packing,
        //                              MOQ_Minimum = z.MOQ_Minimum
        //                          }).ToList();
        //        #endregion
        //        #region period
        //        var listPeriodWeek112Days = ListStrPeriodWeek112Days(db.PC_BalanceMat_Headers.Where(y => y.Id == HeaderId).Select(y => y.CreateDate).FirstOrDefault()).GroupBy(x => x.PeriodWeek).Select(x => new { PeriodWeek = x.Key }).OrderBy(x => x.PeriodWeek).ToList();
        //        var minPeriodWeek112Days = listPeriodWeek112Days.Select(x => Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", ""))).OrderBy(x => x).FirstOrDefault();
        //        var maxPeriodWeek112Days = listPeriodWeek112Days.Select(x => Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", ""))).OrderByDescending(x => x).FirstOrDefault();

        //        var listPeriodFutureMonth = ListStrFutureWeekViewMonth(db.PC_BalanceMat_Headers.Where(y => y.Id == HeaderId).Select(y => y.CreateDate).FirstOrDefault(), concatProduct.Max(y => y.LastDate)).GroupBy(x => x.PeriodWeek).Select(x => new { PeriodWeek = x.Key }).OrderBy(x => x.PeriodWeek).ToList();
        //        #endregion

        //        #region prepareData
        //        var tmpStockOnhands = db.PC_BalanceMat_StockOnhands.Where(x => x.PC_BalanceMat_HeaderId == HeaderId)
        //                              .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId, Location = (x.StorageLocation == "WH01" || x.StorageLocation == "WH02" ? "PC" : "PD") })
        //                              .Select(x => new { x.Key.ProductId, x.Key.UnitId, x.Key.Location, OnhandQuantity = x.Sum(y => y.OnhandQuantity) }).ToList();
        //        var tmpForecasts = db.PC_BalanceMat_Forecasts.Where(x => x.PC_BalanceMat_HeaderId == HeaderId)
        //                           .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), x.PeriodWeek, x.UnitId })
        //                           .Select(x => new { x.Key.ProductId, FindPeriodWeek = Convert.ToInt32(x.Key.PeriodWeek.Replace("M", "").Replace("-W", "")), x.Key.PeriodWeek, x.Key.UnitId, UnConfirmQuantity = x.Sum(y => y.UnConfirmQuantity) }).ToList();
        //        var tmpSupplys = db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId)
        //                         .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), x.PeriodWeek, x.UnitId })
        //                         .Select(x => new { x.Key.ProductId, FindPeriodWeek = Convert.ToInt32(x.Key.PeriodWeek.Replace("M", "").Replace("-W", "")), x.Key.PeriodWeek, x.Key.UnitId, OpenQuantity = x.Sum(y => y.OpenQuantity) }).ToList();
        //        var tmpPurchaseMonitors = db.PC_BalanceMat_PurchaseMonitors.Where(x => x.PC_BalanceMat_HeaderId == HeaderId)
        //                                  .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), x.PeriodWeek, x.UnitId })
        //                                  .Select(x => new { x.Key.ProductId, FindPeriodWeek = Convert.ToInt32(x.Key.PeriodWeek.Replace("M", "").Replace("-W", "")), x.Key.PeriodWeek, x.Key.UnitId, RemainQuantity = x.Sum(y => y.RemainQuantity) }).ToList();
        //        var tmpConfirms = db.PC_BalanceMat_Confirms.Where(x => x.PC_BalanceMat_HeaderId == HeaderId)
        //                          .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), x.PeriodWeek, x.UnitId })
        //                          .Select(x => new { x.Key.ProductId, FindPeriodWeek = Convert.ToInt32(x.Key.PeriodWeek.Replace("M", "").Replace("-W", "")), x.Key.PeriodWeek, x.Key.UnitId, ConfirmQuantity = x.Sum(y => y.ConfirmQuantity) }).ToList();
        //        #endregion

        //        var unit = fnDataSap.Static_Unit();

        //        List<clsBalanceMat> listBalanceMat = new List<clsBalanceMat>();

        //        foreach (var item in allProduct//.Where(x=> x.ProductId == "01-03-000037-000312"
        //                                       //|| x.ProductId == "01-01-000094-000001-02" 
        //                                       //|| x.ProductId == "01-01-000094-000002-02" 
        //                                       //|| x.ProductId == "01-01-000094-000003-02" 
        //                                       //|| x.ProductId == "01-01-000094-000004-02" 
        //                                       //|| x.ProductId == "01-01-000094-000005-02" 
        //                                       //|| x.ProductId == "01-01-000094-000006-02" 
        //                                       //|| x.ProductId == "01-01-000094-000007-02" 
        //                                       //|| x.ProductId == "01-01-000094-000008-02" 
        //                                       //|| x.ProductId == "01-01-000094-000009-02" 
        //                                       //|| x.ProductId == "01-01-000094-000010-02"
        //                                       //)
        //                                       .OrderBy(x => x.ProductId))
        //        {
        //            clsBalanceMat bl = new clsBalanceMat();
        //            bl.listBalanceMatDetail = new List<clsBalanceMatDetail>();

        //            bl.ProductId = item.ProductId;
        //            bl.ProductName = item.ProductName;
        //            bl.UnitId = item.UnitId;
        //            bl.UnitName = unit.Where(x => x.UnitID == item.UnitId).Select(x => x.UnitName).FirstOrDefault();
        //            bl.StockPC = tmpStockOnhands.Where(x => x.ProductId == item.ProductId && x.UnitId == item.UnitId && x.Location == "PC").Select(x => x.OnhandQuantity).FirstOrDefault();
        //            bl.StockPD = tmpStockOnhands.Where(x => x.ProductId == item.ProductId && x.UnitId == item.UnitId && x.Location == "PD").Select(x => x.OnhandQuantity).FirstOrDefault();

        //            #region Past Week
        //            clsBalanceMatDetail bld_PassWeek = new clsBalanceMatDetail();
        //            bld_PassWeek.SortBalance = 1;
        //            bld_PassWeek.BalanceName = "Past Week";
        //            bld_PassWeek.BalanceQuantity = ((bl.StockPC + bl.StockPD) - (tmpSupplys.Where(x => x.FindPeriodWeek < minPeriodWeek112Days && x.ProductId == item.ProductId && x.UnitId == item.UnitId)).Sum(x => x.OpenQuantity));
        //            bl.listBalanceMatDetail.Add(bld_PassWeek);
        //            #endregion

        //            int i = 1;
        //            foreach (var period in listPeriodWeek112Days.OrderBy(x => x.PeriodWeek))
        //            {
        //                i = i + 1;
        //                clsBalanceMatDetail bld = new clsBalanceMatDetail();
        //                bld.SortBalance = i;
        //                bld.BalanceName = period.PeriodWeek;
        //                bld.BalanceQuantity = ((bl.listBalanceMatDetail.OrderByDescending(x => x.SortBalance).Select(x => x.BalanceQuantity).FirstOrDefault() + tmpConfirms.Where(x => x.PeriodWeek == period.PeriodWeek && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.ConfirmQuantity))
        //                                               + ((tmpSupplys.Where(x => x.PeriodWeek == period.PeriodWeek && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.OpenQuantity)
        //                                                 + (BalanceForecast == false ? 0 : tmpForecasts.Where(x => x.PeriodWeek == period.PeriodWeek && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => Math.Abs(x.UnConfirmQuantity)))) * -1));
        //                bl.listBalanceMatDetail.Add(bld);
        //            }

        //            #region New Function 20230623 
        //            // แยก Future Week เป็นรายเดือน
        //            foreach (var period in listPeriodFutureMonth.OrderBy(x => x.PeriodWeek))
        //            {
        //                i = i + 1;
        //                clsBalanceMatDetail bld = new clsBalanceMatDetail();
        //                bld.SortBalance = i;
        //                bld.BalanceName = period.PeriodWeek;
        //                bld.BalanceQuantity = ((bl.listBalanceMatDetail.OrderByDescending(x => x.SortBalance).Select(x => x.BalanceQuantity).FirstOrDefault() //ยอดยกมาล่าสุด
        //                                        + tmpConfirms.Where(x => !listPeriodWeek112Days.Select(y => y.PeriodWeek).ToArray().Contains(x.PeriodWeek) && x.PeriodWeek.Substring(0, 7) == period.PeriodWeek.Substring(0, 7) && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.ConfirmQuantity)) //บวกยอด Confirm PO ในรอบ Period
        //                                               + ((tmpSupplys.Where(x => !listPeriodWeek112Days.Select(y => y.PeriodWeek).ToArray().Contains(x.PeriodWeek) && x.PeriodWeek.Substring(0, 7) == period.PeriodWeek.Substring(0, 7) && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.OpenQuantity)
        //                                                 + (BalanceForecast == false ? 0 : tmpForecasts.Where(x => !listPeriodWeek112Days.Select(y => y.PeriodWeek).ToArray().Contains(x.PeriodWeek) && x.PeriodWeek.Substring(0, 7) == period.PeriodWeek.Substring(0, 7) && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => Math.Abs(x.UnConfirmQuantity)))) * -1));
        //                bl.listBalanceMatDetail.Add(bld);
        //            }
        //            #endregion

        //            //#region Future Week
        //            //clsBalanceMatDetail bld_FutureWeek = new clsBalanceMatDetail();
        //            //bld_FutureWeek.SortBalance = (bl.listBalanceMatDetail.Max(x => x.SortBalance) + 1);
        //            //bld_FutureWeek.BalanceName = "Future Week";
        //            //bld_FutureWeek.BalanceQuantity = ((bl.listBalanceMatDetail.OrderByDescending(x => x.SortBalance).Select(x => x.BalanceQuantity).FirstOrDefault() + tmpConfirms.Where(x => x.FindPeriodWeek > maxPeriodWeek112Days && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.ConfirmQuantity))
        //            //                                   + ((tmpSupplys.Where(x => x.FindPeriodWeek > maxPeriodWeek112Days && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.OpenQuantity)
        //            //                                     + (BalanceForecast == false ? 0 : tmpForecasts.Where(x => x.FindPeriodWeek > maxPeriodWeek112Days && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => Math.Abs(x.UnConfirmQuantity)))) * -1));
        //            //bl.listBalanceMatDetail.Add(bld_FutureWeek);
        //            //#endregion

        //            bl.ForecastUnconsumed = (BalanceForecast == false ? tmpForecasts.Where(x => x.FindPeriodWeek >= minPeriodWeek112Days && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.UnConfirmQuantity) : 0);
        //            bl.PurchaseOrderRemain = (tmpPurchaseMonitors.Where(x => x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.RemainQuantity) - tmpConfirms.Where(x => x.FindPeriodWeek >= minPeriodWeek112Days && x.ProductId == item.ProductId && x.UnitId == item.UnitId).Sum(x => x.ConfirmQuantity));
        //            bl.PurchaseOrderBalance = (bl.PurchaseOrderRemain + bl.listBalanceMatDetail.OrderByDescending(x => x.SortBalance).Select(x => x.BalanceQuantity).FirstOrDefault());
        //            bl.Packing = item.Packing;
        //            bl.MOQ_Minimum = item.MOQ_Minimum;
        //            bl.LeadTime = item.LeadTime;

        //            listBalanceMat.Add(bl);
        //        }

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(listBalanceMat);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status400BadRequest;
        //        return new JsonResult(ex.Message);
        //    }
        //}

        class clsBalanceMatTransaction
        {
            public int SortNumber { get; set; }
            public string DocType { get; set; }
            public int FindPeriodWeek { get; set; }
            public string PeriodWeek { get; set; }
            public string KeyReference { get; set; }
            public string DocId { get; set; }
            public string ProductName { get; set; }
            public DateTime? ActionDate { get; set; }
            public DateTime? EstDate { get; set; }
            public string UnitId { get; set; }
            public string UnitName { get; set; }
            public decimal BroughtForward { get; set; }
            public decimal In { get; set; }
            public decimal Out { get; set; }
            public decimal Balance { get; set; }
        }

        [HttpGet("BalanceMatSplitProductType_ByProductId")]
        public IActionResult BalanceMatSplitProductType_ByProductId(Int64 HeaderId, string ProductId, string UnitId)
        {
            try
            {
                #region allProduct
                var masterProduct = db.DUMPDATA_SAP_MaterialDatas.Where(x => x.ProductId == ProductId).Select(x => new { ProductId = x.ProductId, ProductName = x.ProductName, UnitId = x.UnitCode }).ToList();
                var concatProduct = db.PC_BalanceMat_Forecasts.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ProductId == ProductId && x.UnConfirmQuantity != 0).Select(x => new { x.ProductId, x.UnitId })
                                 .Concat(db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ProductId == ProductId && x.OpenQuantity != 0).Select(x => new { x.ProductId, x.UnitId }))
                                 .Concat(db.PC_BalanceMat_PurchaseMonitors.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ProductId == ProductId && x.RemainQuantity != 0).Select(x => new { x.ProductId, x.UnitId }))
                                 .Concat(db.PC_BalanceMat_StockOnhands.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ProductId == ProductId && x.OnhandQuantity != 0).Select(x => new { x.ProductId, x.UnitId }))
                                 .Concat(db.PC_BalanceMat_Confirms.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ProductId == ProductId && x.ConfirmQuantity != 0).Select(x => new { x.ProductId, x.UnitId }))
                                 .GroupBy(x => new { x.ProductId, x.UnitId }).Select(x => new { ProductId = x.Key.ProductId, UnitId = x.Key.UnitId }).OrderBy(x => x.ProductId).ToList();

                var allProduct = (from x in concatProduct
                                  join y in masterProduct on x.ProductId equals y.ProductId into z1
                                  from z in z1.DefaultIfEmpty()
                                  where x.UnitId == UnitId
                                  select new
                                  {
                                      ProductId = x.ProductId,
                                      ProductName = (z == null ? "" : z.ProductName),
                                      UnitId = x.UnitId
                                  }).ToList();
                #endregion

                #region period
                var listPeriodWeek112Days = ListStrPeriodWeek112Days(db.PC_BalanceMat_Headers.Where(y => y.Id == HeaderId).Select(y => y.CreateDate).FirstOrDefault()).GroupBy(x => x.PeriodWeek).Select(x => new { PeriodWeek = x.Key }).OrderBy(x => x.PeriodWeek).ToList();
                var minPeriodWeek112Days = listPeriodWeek112Days.Select(x => Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", ""))).OrderBy(x => x).FirstOrDefault();
                var maxPeriodWeek112Days = listPeriodWeek112Days.Select(x => Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", ""))).OrderByDescending(x => x).FirstOrDefault();
                #endregion

                #region prepareData
                List<clsBalanceMatTransaction> listBalanceMatTransaction = new List<clsBalanceMatTransaction>();

                var tmpStockOnhands = db.PC_BalanceMat_StockOnhands.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ProductId == ProductId && x.UnitId == UnitId)
                                      .GroupBy(x => new { x.ProductId, x.UnitId, Location = (x.StorageLocation == "WH01" || x.StorageLocation == "WH02" || x.StorageLocation == "" ? "PC" : "PD") })
                                      .Select(x => new clsBalanceMatTransaction
                                      {
                                          DocType = "Stock",
                                          FindPeriodWeek = 0,
                                          PeriodWeek = "Current",
                                          KeyReference = x.Key.Location,
                                          DocId = "",
                                          ProductName = "",
                                          ActionDate = null,
                                          EstDate = null,
                                          UnitId = x.Key.UnitId,
                                          BroughtForward = 0,
                                          In = x.Sum(y => y.OnhandQuantity),
                                          Out = 0,
                                          Balance = 0
                                      }).ToList();

                DateTime today = DateTime.Now;
                var day = today.Day;
                var month = today.Month;
                var year = today.Year;
                DateTime day1 = new DateTime(year, month, 1);
                var week1 = StrPeriodWeek(day1);
                var minEditHalf = minPeriodWeek112Days;
                if (day >= 1 && day <= 15)
                {
                    minEditHalf = (minPeriodWeek112Days / 100) * 100;
                }

                var tmpForecasts = db.PC_BalanceMat_Forecasts.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ProductId == ProductId && x.UnitId == UnitId && Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) >= minEditHalf)
                                .Select(x => new clsBalanceMatTransaction
                                {
                                    DocType = "Forecasts",
                                    FindPeriodWeek = Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")),
                                    PeriodWeek = x.PeriodWeek,
                                    KeyReference = "",
                                    DocId = "",
                                    ProductName = "",
                                    ActionDate = x.PlanDate,
                                    EstDate = x.EstDate,
                                    UnitId = x.UnitId,
                                    BroughtForward = 0,
                                    In = 0,
                                    Out = Math.Abs(x.UnConfirmQuantity),
                                    Balance = 0
                                }).ToList();

                var tmpSupplys = db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ProductId == ProductId && x.UnitId == UnitId)
                                .Select(x => new clsBalanceMatTransaction
                                {
                                    DocType = "Supplys",
                                    FindPeriodWeek = Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")),
                                    PeriodWeek = x.PeriodWeek,
                                    KeyReference = x.ReffKey,
                                    DocId = x.ProductionOrderId.ToString(),
                                    ProductName = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(y => y.ProductionOrderID == x.ProductionOrderId).Select(y => y.ProductText).FirstOrDefault(),
                                    ActionDate = x.LatestEnd,
                                    EstDate = x.EstDate,
                                    UnitId = x.UnitId,
                                    BroughtForward = 0,
                                    In = 0,
                                    Out = x.OpenQuantity,
                                    Balance = 0
                                }).ToList();

                var tmpConfirms = db.PC_BalanceMat_Confirms.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ProductId == ProductId && x.UnitId == UnitId && Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) >= minEditHalf)
                                .Select(x => new clsBalanceMatTransaction
                                {
                                    DocType = "Confirms",
                                    FindPeriodWeek = Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")),
                                    PeriodWeek = x.PeriodWeek,
                                    KeyReference = "",
                                    DocId = x.PurchaseOrderId + "-" + x.PurchaseOrderItemId,
                                    ProductName = "",
                                    ActionDate = x.DeliveryDate,
                                    EstDate = x.DeliveryDate,
                                    UnitId = x.UnitId,
                                    BroughtForward = 0,
                                    In = x.ConfirmQuantity,
                                    Out = 0,
                                    Balance = 0
                                }).ToList();

                listBalanceMatTransaction.AddRange(tmpStockOnhands);
                listBalanceMatTransaction.AddRange(tmpForecasts.Concat(tmpSupplys).Concat(tmpConfirms));

                var unit = fnDataSap.Static_Unit();

                int i = 0;
                decimal BroughtForward = 0;

                var listBalanceMatTransactionOrderBy = listBalanceMatTransaction.OrderBy(x => x.FindPeriodWeek).ThenBy(x => x.EstDate).ThenBy(x => x.KeyReference).ThenBy(x => x.DocId).ToList();

                if (day >= 1 && day <= 15)
                {
                    var linkIndex = listBalanceMatTransactionOrderBy.Select((item, index) => new { item, index })
                        .Where(x => x.item.DocType == "Forecasts" && x.item.PeriodWeek == week1)
                        .Select(x => x.index).ToList();

                    var count = listBalanceMatTransactionOrderBy.Count(item => item.FindPeriodWeek >= minEditHalf && item.FindPeriodWeek <= (minEditHalf + 99));

                    foreach (var index in linkIndex.OrderByDescending(i => i))
                    {
                        var rowToMove = listBalanceMatTransactionOrderBy[index];
                        listBalanceMatTransactionOrderBy.RemoveAt(index);
                        listBalanceMatTransactionOrderBy.Insert(count + index - linkIndex.Count, rowToMove);
                    }
                }

                foreach (var item in listBalanceMatTransactionOrderBy)
                {
                    i = i + 1;
                    item.SortNumber = i;
                    item.UnitName = unit.Where(x => x.UnitID == item.UnitId).Select(x => x.UnitName).FirstOrDefault();
                    item.BroughtForward = BroughtForward;
                    item.Balance = item.BroughtForward + item.In - item.Out;

                    BroughtForward = item.Balance;
                }

                #endregion

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(listBalanceMatTransaction.OrderBy(x => x.SortNumber));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("BalanceMatSumProductType_ByProductId")]
        public IActionResult BalanceMatSumProductType_ByProductId(Int64 HeaderId, string ProductId, string UnitId)
        {
            try
            {
                #region allProduct
                var masterProduct = db.DUMPDATA_SAP_MaterialDatas.Where(x => x.ProductId.StartsWith("01-") && x.ProductId.Substring(0, 19) == ProductId).Select(x => new { ProductId = x.ProductId.Substring(0, 19), ProductName = x.ProductName.Substring(0, x.ProductName.Length - 2), UnitId = x.UnitCode }).ToList();

                var groupProduct = (from x in masterProduct
                                    group x by x.ProductId into g
                                    select g.First());

                var concatProduct = db.PC_BalanceMat_Forecasts.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ProductId.Substring(0, 19) == ProductId && x.UnConfirmQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId })
                                 .Concat(db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ProductId.Substring(0, 19) == ProductId && x.OpenQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId }))
                                 .Concat(db.PC_BalanceMat_PurchaseMonitors.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ProductId.Substring(0, 19) == ProductId && x.RemainQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId }))
                                 .Concat(db.PC_BalanceMat_StockOnhands.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ProductId.Substring(0, 19) == ProductId && x.OnhandQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId }))
                                 .Concat(db.PC_BalanceMat_Confirms.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ProductId.Substring(0, 19) == ProductId && x.ConfirmQuantity != 0).Select(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId }))
                                 .GroupBy(x => new { x.ProductId, x.UnitId }).Select(x => new { ProductId = x.Key.ProductId, UnitId = x.Key.UnitId }).OrderBy(x => x.ProductId).ToList();

                var allProduct = (from x in concatProduct
                                  join y in groupProduct on x.ProductId equals y.ProductId into z1
                                  from z in z1.DefaultIfEmpty()
                                  where x.UnitId == UnitId
                                  select new
                                  {
                                      ProductId = x.ProductId,
                                      ProductName = (z == null ? "" : z.ProductName),
                                      UnitId = x.UnitId
                                  }).ToList();
                #endregion
                #region period
                var listPeriodWeek112Days = ListStrPeriodWeek112Days(db.PC_BalanceMat_Headers.Where(y => y.Id == HeaderId).Select(y => y.CreateDate).FirstOrDefault()).GroupBy(x => x.PeriodWeek).Select(x => new { PeriodWeek = x.Key }).OrderBy(x => x.PeriodWeek).ToList();
                var minPeriodWeek112Days = listPeriodWeek112Days.Select(x => Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", ""))).OrderBy(x => x).FirstOrDefault();
                var maxPeriodWeek112Days = listPeriodWeek112Days.Select(x => Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", ""))).OrderByDescending(x => x).FirstOrDefault();
                #endregion

                #region prepareData
                List<clsBalanceMatTransaction> listBalanceMatTransaction = new List<clsBalanceMatTransaction>();

                var tmpStockOnhands = db.PC_BalanceMat_StockOnhands.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ProductId.Substring(0, 19) == ProductId && x.UnitId == UnitId)
                                      .GroupBy(x => new { ProductId = x.ProductId.Substring(0, 19), x.UnitId, Location = (x.StorageLocation == "WH01" || x.StorageLocation == "WH02" || x.StorageLocation == "" ? "PC" : "PD") })
                                      .Select(x => new clsBalanceMatTransaction
                                      {
                                          DocType = "Stock",
                                          FindPeriodWeek = 0,
                                          PeriodWeek = "Current",
                                          KeyReference = x.Key.Location,
                                          DocId = "",
                                          ProductName = "",
                                          ActionDate = null,
                                          EstDate = null,
                                          UnitId = x.Key.UnitId,
                                          BroughtForward = 0,
                                          In = x.Sum(y => y.OnhandQuantity),
                                          Out = 0,
                                          Balance = 0
                                      }).ToList();

                DateTime today = DateTime.Now;
                var day = today.Day;
                var month = today.Month;
                var year = today.Year;
                DateTime day1 = new DateTime(year, month, 1);
                var week1 = StrPeriodWeek(day1);
                var minEditHalf = minPeriodWeek112Days;
                if (day >= 1 && day <= 15)
                {
                    minEditHalf = (minPeriodWeek112Days / 100) * 100;
                }

                var tmpForecasts = db.PC_BalanceMat_Forecasts.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ProductId.Substring(0, 19) == ProductId && x.UnitId == UnitId && Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) >= minEditHalf)
                                .Select(x => new clsBalanceMatTransaction
                                {
                                    DocType = "Forecasts",
                                    FindPeriodWeek = Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")),
                                    PeriodWeek = x.PeriodWeek,
                                    KeyReference = "",
                                    DocId = "",
                                    ProductName = "",
                                    ActionDate = x.PlanDate,
                                    EstDate = x.EstDate,
                                    UnitId = x.UnitId,
                                    BroughtForward = 0,
                                    In = 0,
                                    Out = Math.Abs(x.UnConfirmQuantity),
                                    Balance = 0
                                }).ToList();

                var tmpSupplys = db.PC_BalanceMat_Supplys.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ProductId.Substring(0, 19) == ProductId && x.UnitId == UnitId)
                                .Select(x => new clsBalanceMatTransaction
                                {
                                    DocType = "Supplys",
                                    FindPeriodWeek = Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")),
                                    PeriodWeek = x.PeriodWeek,
                                    KeyReference = x.ReffKey,
                                    DocId = x.ProductionOrderId.ToString(),
                                    ProductName = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(y => y.ProductionOrderID == x.ProductionOrderId).Select(y => y.ProductText).FirstOrDefault(),
                                    ActionDate = x.LatestEnd,
                                    EstDate = x.EstDate,
                                    UnitId = x.UnitId,
                                    BroughtForward = 0,
                                    In = 0,
                                    Out = x.OpenQuantity,
                                    Balance = 0
                                }).ToList();

                var tmpConfirms = db.PC_BalanceMat_Confirms.Where(x => x.PC_BalanceMat_HeaderId == HeaderId && x.ProductId.Substring(0, 19) == ProductId && x.UnitId == UnitId && Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")) >= minEditHalf)
                                .Select(x => new clsBalanceMatTransaction
                                {
                                    DocType = "Confirms",
                                    FindPeriodWeek = Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", "")),
                                    PeriodWeek = x.PeriodWeek,
                                    KeyReference = "",
                                    DocId = x.PurchaseOrderId + "-" + x.PurchaseOrderItemId,
                                    ProductName = "",
                                    ActionDate = x.DeliveryDate,
                                    EstDate = x.DeliveryDate,
                                    UnitId = x.UnitId,
                                    BroughtForward = 0,
                                    In = x.ConfirmQuantity,
                                    Out = 0,
                                    Balance = 0
                                }).ToList();

                listBalanceMatTransaction.AddRange(tmpStockOnhands);
                listBalanceMatTransaction.AddRange(tmpForecasts.Concat(tmpSupplys).Concat(tmpConfirms));

                var unit = fnDataSap.Static_Unit();

                int i = 0;
                decimal BroughtForward = 0;

                var listBalanceMatTransactionOrderBy = listBalanceMatTransaction.OrderBy(x => x.FindPeriodWeek).ThenBy(x => x.EstDate).ThenBy(x => x.KeyReference).ThenBy(x => x.DocId).ToList();

                if (day >= 1 && day <= 15)
                {
                    var linkIndex = listBalanceMatTransactionOrderBy.Select((item, index) => new { item, index })
                        .Where(x => x.item.DocType == "Forecasts" && x.item.PeriodWeek == week1)
                        .Select(x => x.index).ToList();

                    var count = listBalanceMatTransactionOrderBy.Count(item => item.FindPeriodWeek >= minEditHalf && item.FindPeriodWeek <= (minEditHalf + 99));

                    foreach (var index in linkIndex.OrderByDescending(i => i))
                    {
                        var rowToMove = listBalanceMatTransactionOrderBy[index];
                        listBalanceMatTransactionOrderBy.RemoveAt(index);
                        listBalanceMatTransactionOrderBy.Insert(count + index - linkIndex.Count, rowToMove);
                    }
                }

                foreach (var item in listBalanceMatTransactionOrderBy)
                {
                    i = i + 1;
                    item.SortNumber = i;
                    item.UnitName = unit.Where(x => x.UnitID == item.UnitId).Select(x => x.UnitName).FirstOrDefault();
                    item.BroughtForward = BroughtForward;
                    item.Balance = item.BroughtForward + item.In - item.Out;

                    BroughtForward = item.Balance;
                }

                #endregion

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(listBalanceMatTransaction.OrderBy(x => x.SortNumber));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        private string StrPeriodWeek(DateTime date)
        {
            // มันนับวันจันทร์เป็นหลัก
            //int isoYear = System.Globalization.ISOWeek.GetYear(date);
            //int isoWeek = System.Globalization.ISOWeek.GetWeekOfYear(date);

            //DateTime startOfWeek = System.Globalization.ISOWeek.ToDateTime(isoYear, isoWeek, DayOfWeek.Monday);

            //DateTime endOfWeek = startOfWeek.AddDays(6);

            //string y = endOfWeek.Year.ToString();
            //string m = endOfWeek.Month.ToString().PadLeft(2, '0');
            //string w = isoWeek.ToString().PadLeft(2, '0');

            // มันนับวันอาทิตย์เป็นหลัก
            //CultureInfo culture = CultureInfo.InvariantCulture;

            //Calendar calendar = culture.Calendar;
            //CalendarWeekRule rule = culture.DateTimeFormat.CalendarWeekRule;
            //DayOfWeek firstDayOfWeek = culture.DateTimeFormat.FirstDayOfWeek;

            //string y = date.Year.ToString();
            //string m = date.Month.ToString().PadLeft(2, '0');
            //string w = calendar.GetWeekOfYear(date, rule, firstDayOfWeek).ToString().PadLeft(2, '0');

            //return y + "M" + m + "-W" + w;

            // โค้ดใหม่
            int isoWeek = System.Globalization.ISOWeek.GetWeekOfYear(date);
            int week;

            if (date.Month == 1 && isoWeek >= 52)
            {
                week = 0;
            }
            else if (date.Month == 12 && isoWeek == 1)
            {
                week = 53;
            }
            else
            {
                week = isoWeek;
            }

            string PeriodWeek = date.Year
                + "M" + date.ToString("MM")
                + "-W" + week.ToString().PadLeft(2, '0');

            return PeriodWeek;

            //string PeriodWeek = date.Year
            //                    + "M" + date.ToString("MM")
            //                    + "-W" + System.Globalization.ISOWeek.GetWeekOfYear(date).ToString().PadLeft(2, '0');
            //return PeriodWeek;
        }

        private string StrPeriodMonth(DateTime date)
        {
            string PeriodWeek = date.Year
                                + "M" + date.ToString("MM") + "-XXX";
            return PeriodWeek;
        }

        class clsSortWeek
        {
            public string PeriodWeek { get; set; }
            public DateTime DateOfPeriod { get; set; }
            //public int Sort { get; set; }
        }

        private List<clsSortWeek> ListStrPeriodWeek112Days(DateTime date)
        {
            List<clsSortWeek> listStr = new List<clsSortWeek>();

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
        private List<clsSortWeek> ListStrFutureWeekViewMonth(DateTime now, DateTime last)
        {
            List<clsSortWeek> listStr = new List<clsSortWeek>();

            DateTime dateNow = now.Date;
            dateNow = dateNow.AddDays(112);

            DateTime lastNow = last.Date;

            while (dateNow <= lastNow)
            {
                clsSortWeek sw = new clsSortWeek();

                sw.PeriodWeek = StrPeriodMonth(dateNow);
                sw.DateOfPeriod = dateNow;

                listStr.Add(sw);

                dateNow = dateNow.AddDays(1);
            }

            return listStr;
        }

        [HttpGet("BalanceMat_Forecast")]
        public IActionResult BalanceMat_Forecast(Int64 HeaderId)
        {
            try
            {
                //var unit = fnDataSap.Static_Unit();
                var forecast = (from x in db.PC_BalanceMat_Forecasts
                                join y in db.DUMPDATA_SAP_MaterialDatas on x.ProductId equals y.ProductId into z1
                                from z in z1.DefaultIfEmpty()
                                where x.PC_BalanceMat_HeaderId == HeaderId //&& x.ProductId == "01-01-000024-000003-02"
                                orderby x.ProductId, x.PeriodWeek
                                select new
                                {
                                    ProductId = x.ProductId,
                                    ProductName = (z == null ? "" : z.ProductName),
                                    PlanDate = x.PlanDate,
                                    EstDate = x.EstDate,
                                    PeriodWeek = x.PeriodWeek,
                                    UnitId = x.UnitId,
                                    //UnitName = fnDataSap.Static_Unit().Where(y=>y.UnitID == x.UnitId).Select(y=>y.UnitName).FirstOrDefault(),
                                    UnConfirmQuantity = x.UnConfirmQuantity
                                }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(forecast);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("BalanceMat_Supply")]
        public IActionResult BalanceMat_Supply(Int64 HeaderId)
        {
            try
            {
                //var unit = fnDataSap.Static_Unit();
                var supply = (from x in db.PC_BalanceMat_Supplys
                              join y in db.DUMPDATA_SAP_MaterialDatas on x.ProductId equals y.ProductId into y1
                              from yy in y1.DefaultIfEmpty()
                              join z in db.DUMPDATA_SAP_ProductionOrderHeaders on x.ProductionOrderId equals z.ProductionOrderID into z1
                              from zz in z1.DefaultIfEmpty()
                              where x.PC_BalanceMat_HeaderId == HeaderId
                              orderby x.PeriodWeek, x.ProductionOrderId
                              select new
                              {
                                  ProductionOrderId = x.ProductionOrderId,
                                  CustId = (zz == null ? "" : zz.ProductID.Substring(6, 6)),
                                  ReffKey = x.ReffKey,
                                  ProductId = x.ProductId,
                                  ProductName = (yy == null ? "" : yy.ProductName),
                                  LatestEnd = x.LatestEnd,
                                  EstDate = x.EstDate,
                                  PeriodWeek = x.PeriodWeek,
                                  UnitId = x.UnitId,
                                  //UnitName = unit.Where(y => y.UnitID == x.UnitId).Select(y => y.UnitName).FirstOrDefault(),
                                  PlannedQuantity = x.PlannedQuantity,
                                  FulfilledQuantity = x.FulfilledQuantity,
                                  OpenQuantity = x.OpenQuantity
                              }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(supply);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("BalanceMat_PurchaseOrderConfirm")]
        public IActionResult BalanceMat_PurchaseOrderConfirm(Int64 HeaderId)
        {
            try
            {
                #region period
                var listPeriodWeek112Days = ListStrPeriodWeek112Days(db.PC_BalanceMat_Headers.Where(y => y.Id == HeaderId).Select(y => y.CreateDate).FirstOrDefault()).GroupBy(x => x.PeriodWeek).Select(x => new { PeriodWeek = x.Key }).OrderBy(x => x.PeriodWeek).ToList();
                var minPeriodWeek112Days = listPeriodWeek112Days.Select(x => Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", ""))).OrderBy(x => x).FirstOrDefault();
                var maxPeriodWeek112Days = listPeriodWeek112Days.Select(x => Convert.ToInt32(x.PeriodWeek.Replace("M", "").Replace("-W", ""))).OrderByDescending(x => x).FirstOrDefault();
                #endregion

                //var unit = fnDataSap.Static_Unit();
                var supply = (from x in db.PC_BalanceMat_PurchaseMonitors
                              join y in db.DUMPDATA_SAP_MaterialDatas on x.ProductId equals y.ProductId into z1
                              from z in z1.DefaultIfEmpty()
                              join a in db.DUMPDATA_SAP_Accounts on x.SupplierId equals a.AccountId into b1
                              from b in b1.DefaultIfEmpty()
                              where x.PC_BalanceMat_HeaderId == HeaderId
                              orderby x.ProductId, x.PeriodWeek
                              select new
                              {
                                  SupplierId = x.SupplierId,
                                  SupplierName = (b == null ? "" : b.AccountName),
                                  PurchaseOrderId = x.PurchaseOrderId,
                                  PurchaseorderItemId = x.PurchaseOrderItemId,
                                  PurchaseOrderCreateDate = x.PurchaseOrderCreateDate,
                                  DeliveryDate = x.DeliveryDate,
                                  ProductId = x.ProductId,
                                  ProductName = (z == null ? "" : z.ProductName),
                                  PeriodWeek = x.PeriodWeek,
                                  UnitId = x.UnitId,
                                  //UnitName = unit.Where(y => y.UnitID == x.UnitId).Select(y => y.UnitName).FirstOrDefault(),
                                  OrderedQuantity = x.OrderedQuantity,
                                  DeliveredQuantity = x.DeliveredQuantity,
                                  RemainQuantity = x.RemainQuantity,
                                  ConfirmQuantity = db.PC_BalanceMat_Confirms.Where(c => c.PC_BalanceMat_HeaderId == HeaderId && c.ProductId == x.ProductId
                                                                                      && c.PurchaseOrderId == x.PurchaseOrderId && c.PurchaseOrderItemId == x.PurchaseOrderItemId
                                                                                      && Convert.ToInt32(c.PeriodWeek.Replace("M", "").Replace("-W", "")) >= minPeriodWeek112Days).Sum(c => c.ConfirmQuantity),
                                  BalanceQuantity = (x.RemainQuantity - db.PC_BalanceMat_Confirms.Where(c => c.PC_BalanceMat_HeaderId == HeaderId && c.ProductId == x.ProductId
                                                                                      && c.PurchaseOrderId == x.PurchaseOrderId && c.PurchaseOrderItemId == x.PurchaseOrderItemId
                                                                                      && Convert.ToInt32(c.PeriodWeek.Replace("M", "").Replace("-W", "")) >= minPeriodWeek112Days).Sum(c => c.ConfirmQuantity)),
                                  ConfirmDetail = (from c in db.PC_BalanceMat_Confirms
                                                   where c.PC_BalanceMat_HeaderId == HeaderId && c.ProductId == x.ProductId
                                                      && c.PurchaseOrderId == x.PurchaseOrderId && c.PurchaseOrderItemId == x.PurchaseOrderItemId
                                                      && Convert.ToInt32(c.PeriodWeek.Replace("M", "").Replace("-W", "")) >= minPeriodWeek112Days
                                                   select new
                                                   {
                                                       Id = c.Id,
                                                       ConfirmDate = c.DeliveryDate,
                                                       PeriodWeek = c.PeriodWeek,
                                                       DeliveryDate = c.DeliveryDate,
                                                       ConfirmQuantity = c.ConfirmQuantity,
                                                       CreateDate = c.CreateDate
                                                   }).ToList()
                              }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(supply);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("BalanceMat_Confirms")]
        public IActionResult BalanceMat_Confirms(Int64 HeaderId)
        {
            try
            {
                //var unit = fnDataSap.Static_Unit();
                var forecast = (from x in db.PC_BalanceMat_Confirms
                                join y in db.DUMPDATA_SAP_MaterialDatas on x.ProductId equals y.ProductId into z1
                                from z in z1.DefaultIfEmpty()
                                where x.PC_BalanceMat_HeaderId == HeaderId
                                orderby x.ProductId, x.PeriodWeek
                                select new
                                {
                                    Id = x.Id,
                                    ProductId = x.ProductId,
                                    ProductName = (z == null ? "" : z.ProductName),
                                    PurchaseOrderId = x.PurchaseOrderId,
                                    PurchaseorderItemId = x.PurchaseOrderItemId,
                                    ConfirmDate = x.DeliveryDate,
                                    PeriodWeek = x.PeriodWeek,
                                    UnitId = x.UnitId,
                                    //UnitName = unit.Where(y => y.UnitID == x.UnitId).Select(y => y.UnitName).FirstOrDefault(),
                                    ConfirmQuantity = x.ConfirmQuantity
                                }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(forecast);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }
    }
}
