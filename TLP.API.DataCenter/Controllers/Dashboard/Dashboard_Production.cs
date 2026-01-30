using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsDashboard;
using TLP.API.DataCenter.clsDashboardModels;
using TLP.API.DataCenter.clsShopFloor;
using TLP.API.DataCenter.Controllers.CostEstimate;
using TLP.API.DataCenter.dbContext;

namespace TLP.API.DataCenter.Controllers.Dashboard
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class Dashboard_Production : ControllerBase
    {

        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        private readonly TLP.API.DataCenter.fnDataShopFloor fnDataShopFloor;
        private readonly TLP.API.DataCenter.fnDataBiosoft fnDataBiosoft;
        public Dashboard_Production(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
            this.fnDataShopFloor = new fnDataShopFloor(db);
            this.fnDataBiosoft = new fnDataBiosoft(db);
        }

        class OutputEveryHour
        {
            public string OutputDate { get; set; }
            public string Time { get; set; }
            public decimal Output { get; set; }
        }

        //[HttpGet("OutputQty/{AccountID}/{ProductCat}/{fDate}/{tDate}")]
        //public IActionResult OutputQty(string AccountID, string ProductCat, string fDate, string tDate)
        //{          
        //    try
        //    {
        //        string Filter = "";
        //        try
        //        {
        //            fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
        //            tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);
        //        }
        //        catch (Exception)
        //        {
        //            fDate = fDate.Substring(6, 4) + "-" + fDate.Substring(3, 2) + "-" + fDate.Substring(0, 2);
        //            tDate = tDate.Substring(6, 4) + "-" + tDate.Substring(3, 2) + "-" + tDate.Substring(0, 2);
        //        }

        //        Filter = " (CTA_DATE ge datetime'" + fDate + "T00:00:00' and CTA_DATE le datetime'" + tDate + "T00:00:00')";

        //        //DateTime _fDate = Convert.ToDateTime(fDate);
        //        //DateTime _tDate = Convert.ToDateTime(tDate);
        //        //var _diffDate = (_tDate - _fDate).TotalDays;

        //        //string[] listDate = null;

        //        //for (int i = 0; i <= _diffDate; i++)
        //        //{

        //        //}

        //        var output = fnDataSap.DashBoard_ProductionOutput("Prod", AccountID, ProductCat, Filter);

        //        var listDate = output.GroupBy(x => x.OutPutDate).Select(x => x.Key).ToList();

        //        //var listOutputEvery2Hour = new List<OutputEvery2Hour>();

        //        //foreach (var x in listDate)
        //        //{
        //        //    listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x , Time = "00:00:00 - 02:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 0, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 2, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x , Time = "02:00:00 - 04:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 2, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 4, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x , Time = "04:00:00 - 06:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 4, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 6, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x , Time = "06:00:00 - 08:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 6, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x , Time = "08:00:00 - 10:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 10, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x , Time = "10:00:00 - 12:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 10, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 12, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x , Time = "12:00:00 - 14:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 12, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 14, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x , Time = "14:00:00 - 16:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 14, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 16, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x , Time = "16:00:00 - 18:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 16, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 18, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x , Time = "18:00:00 - 20:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 18, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 20, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x , Time = "20:00:00 - 22:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 20, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 22, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x , Time = "22:00:00 - 23:59:59", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 22, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 23, 59, 59)).Sum(y => y.ConfirmQty) });
        //        //}

        //        var data = (from x in listDate
        //                    select new
        //                    {
        //                        OutputDate = x,
        //                        OutputQty = output.Where(y => y.OutPutDate == x).Sum(y => y.ConfirmQty),
        //                        OutputDetail = output.Where(y => y.OutPutDate == x).Select(y => y).ToList(),
        //                        //OutputEvery2Hour = listOutputEvery2Hour.Where(y => y.OutputDate == x).ToList()
        //                    }).ToList();

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex);
        //    }
        //}


        //[HttpGet("ProductionConfirmReport_ViewTime/{AccountID}/{ProductCat}/{fDate}/{tDate}")]
        //public IActionResult ProductionConfirmReport_ViewTime(string AccountID, string ProductCat, string fDate, string tDate)
        //{
        //    try
        //    {
        //        string Filter = "";
        //        try
        //        {
        //            fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
        //            tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);
        //        }
        //        catch (Exception)
        //        {
        //            fDate = fDate.Substring(6, 4) + "-" + fDate.Substring(3, 2) + "-" + fDate.Substring(0, 2);
        //            tDate = tDate.Substring(6, 4) + "-" + tDate.Substring(3, 2) + "-" + tDate.Substring(0, 2);
        //        }

        //        Filter = " (CTA_DATE ge datetime'" + fDate + "T00:00:00' and CTA_DATE le datetime'" + tDate + "T00:00:00')";

        //        System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");
        //        DateTime _fDate = Convert.ToDateTime(fDate, _cultureEngInfo);
        //        DateTime _tDate = Convert.ToDateTime(tDate, _cultureEngInfo);
        //        var _diffDate = (_tDate - _fDate).TotalDays;

        //        List<string> listDate = new List<string>();

        //        for (int i = 0; i <= _diffDate; i++)
        //        {
        //            listDate.Add(_fDate.AddDays(i).ToString("dd.MM.yyyy", _cultureEngInfo));
        //        }

        //        var output = fnDataSap.DashBoard_ProductionOutput("Prod", AccountID, ProductCat, Filter);

        //        //var listDate = output.GroupBy(x => x.OutPutDate).Select(x => x.Key).ToList();

        //        //var listOutputEvery2Hour = new List<OutputEvery2Hour>();

        //        //foreach (var x in listDate)
        //        //{
        //        //    DateTime _t0 = Convert.ToDateTime(new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 0, 0, 0), _cultureEngInfo);
        //        //    DateTime _t2 = Convert.ToDateTime(new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 2, 0, 0), _cultureEngInfo);

        //        //    listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x, Time = "00:00:00 - 02:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime, _cultureEngInfo) > _t0 && Convert.ToDateTime(y.OutPutDateTime, _cultureEngInfo) <= _t2).Sum(y => y.ConfirmQty) });//
        //        //    //listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x, Time = "02:00:00 - 04:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 2, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 4, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    //listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x, Time = "04:00:00 - 06:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 4, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 6, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    //listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x, Time = "06:00:00 - 08:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 6, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    //listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x, Time = "08:00:00 - 10:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 10, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    //listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x, Time = "10:00:00 - 12:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 10, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 12, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    //listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x, Time = "12:00:00 - 14:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 12, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 14, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    //listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x, Time = "14:00:00 - 16:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 14, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 16, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    //listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x, Time = "16:00:00 - 18:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 16, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 18, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    //listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x, Time = "18:00:00 - 20:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 18, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 20, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    //listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x, Time = "20:00:00 - 22:00:00", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 20, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 22, 0, 0)).Sum(y => y.ConfirmQty) });
        //        //    //listOutputEvery2Hour.Add(new OutputEvery2Hour { OutputDate = x, Time = "22:00:00 - 23:59:59", Output = output.Where(y => Convert.ToDateTime(y.OutPutDateTime) > new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 22, 0, 0) && Convert.ToDateTime(y.OutPutDateTime) <= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 23, 59, 59)).Sum(y => y.ConfirmQty) });
        //        //}

        //        var data = (from x in listDate
        //                    select new
        //                    {
        //                        OutputDate = x,
        //                        OutputQty = output.Where(y => y.OutPutDate == x).Sum(y => y.ConfirmQty),
        //                        OutputDetail = output.Where(y => y.OutPutDate == x).Select(y => y).ToList(),
        //                        OutputEveryHour = output.Where(y => y.OutPutDate == x).GroupBy(y => new {  Hour = y.OutPutDateTime.Substring(11,2)}).Select(y=> new { y.Key.Hour, ConfirmQty = y.Sum(z=>z.ConfirmQty)})
        //                    }).ToList();

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex);
        //    }
        //}

        [HttpGet("ProductionConfirmReport_ViewTime/{AccountID}/{ProductCat}/{fDate}/{tDate}")]
        public IActionResult ProductionConfirmReport_ViewTime(string AccountID, string ProductCat, string fDate, string tDate)
        {
            try
            {
                System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");
                string Filter = "";

                try
                {
                    fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
                    tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);
                }
                catch (Exception)
                {
                    fDate = fDate.Substring(6, 4) + "-" + fDate.Substring(3, 2) + "-" + fDate.Substring(0, 2);
                    tDate = tDate.Substring(6, 4) + "-" + tDate.Substring(3, 2) + "-" + tDate.Substring(0, 2);
                }

                DateTime _fDate = Convert.ToDateTime(fDate, _cultureEngInfo);
                DateTime _tDate = Convert.ToDateTime(tDate, _cultureEngInfo);

                var _diffDate = (_tDate - _fDate).TotalDays;

                List<string> listDate = new List<string>();

                for (int i = 0; i < _diffDate; i++)
                {
                    listDate.Add(_fDate.AddDays(i).ToString("dd.MM.yyyy", _cultureEngInfo));
                }

                Filter = " (CTA_DATE ge datetime'" + fDate + "T00:00:00' and CTA_DATE le datetime'" + tDate + "T00:00:00')";

                var output = fnDataSap.DashBoard_ProductionOutput("Prod", AccountID, ProductCat, Filter);

                var data = (from x in listDate
                            select new
                            {
                                OutputDate = x,
                                OutputQty = output.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1)).Sum(y => y.ConfirmQty),
                                OutputDetail = output.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1)).Select(y => y).ToList(),
                                OutputEveryHour = output.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1)).GroupBy(y => new { Hour = y.OutPutDateTime.Substring(11, 2) }).Select(y => new { y.Key.Hour, ConfirmQty = y.Sum(z => z.ConfirmQty) })
                            }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        //[HttpGet("ProductionConfirmReport_ViewStdTime/{AccountID}/{ProductCat}/{fDate}/{tDate}")]
        //public IActionResult ProductionConfirmReport_ViewStdTime(string AccountID, string ProductCat, string fDate, string tDate)
        //{
        //    try
        //    {
        //        System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");
        //        string Filter = "";

        //        try
        //        {
        //            fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
        //            tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);
        //        }
        //        catch (Exception)
        //        {
        //            fDate = fDate.Substring(6, 4) + "-" + fDate.Substring(3, 2) + "-" + fDate.Substring(0, 2);
        //            tDate = tDate.Substring(6, 4) + "-" + tDate.Substring(3, 2) + "-" + tDate.Substring(0, 2);
        //        }

        //        DateTime _fDate = Convert.ToDateTime(fDate, _cultureEngInfo);
        //        DateTime _tDate = Convert.ToDateTime(tDate, _cultureEngInfo);

        //        var _diffDate = (_tDate - _fDate).TotalDays;

        //        List<string> listDate = new List<string>();

        //        for (int i = 0; i < _diffDate; i++)
        //        {
        //            listDate.Add(_fDate.AddDays(i).ToString("dd.MM.yyyy", _cultureEngInfo));
        //        }

        //        Filter = " (CTA_DATE ge datetime'" + fDate + "T00:00:00' and CTA_DATE le datetime'" + tDate + "T00:00:00')";

        //        var output = fnDataSap.DashBoard_ProductionOutput("Prod", AccountID, ProductCat, Filter);

        //        var data = (from x in listDate
        //                    select new
        //                    {
        //                        OutputDate = x,
        //                        OutputQty = output.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1)).Sum(y => y.ConfirmQty),
        //                        OutputDetail = output.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1)).Select(y => y).ToList(),
        //                        OutputEveryHour = output.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1)).GroupBy(y => new { Hour = y.OutPutDateTime.Substring(11, 2) }).Select(y => new { y.Key.Hour, ConfirmQty = y.Sum(z => z.ConfirmQty) })
        //                    }).ToList();

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex);
        //    }
        //}

        [HttpGet("ProductionConfirmReport_ViewWorkTime/{ProductCat}/{fDate}/{tDate}")]
        public IActionResult ProductionConfirmReport_ViewWorkTime(string ProductCat, string fDate, string tDate)
        {
            try
            {
                System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");
                string Filter = "";

                string sql_fDate = "", sql_tDate = "";

                try
                {
                    fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
                    tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);

                    sql_fDate = fDate.Substring(8, 2) + "/" + fDate.Substring(5, 2) + "/" + fDate.Substring(0, 4);
                    sql_tDate = tDate.Substring(8, 2) + "/" + tDate.Substring(5, 2) + "/" + tDate.Substring(0, 4);
                }
                catch (Exception)
                {
                    fDate = fDate.Substring(6, 4) + "-" + fDate.Substring(3, 2) + "-" + fDate.Substring(0, 2);
                    tDate = tDate.Substring(6, 4) + "-" + tDate.Substring(3, 2) + "-" + tDate.Substring(0, 2);

                    sql_fDate = fDate.Substring(8, 2) + "/" + fDate.Substring(5, 2) + "/" + fDate.Substring(0, 4);
                    sql_tDate = tDate.Substring(8, 2) + "/" + tDate.Substring(5, 2) + "/" + tDate.Substring(0, 4);
                }

                DateTime _fDate = Convert.ToDateTime(fDate, _cultureEngInfo);
                DateTime _tDate = Convert.ToDateTime(tDate, _cultureEngInfo);

                var _diffDate = (_tDate - _fDate).TotalDays;

                List<string> listDate = new List<string>();

                for (int i = 0; i < _diffDate; i++)
                {
                    listDate.Add(_fDate.AddDays(i).ToString("dd.MM.yyyy", _cultureEngInfo));
                }

                Filter = " (CBT_DATE ge datetime'" + fDate + "T00:00:00' and CBT_DATE le datetime'" + tDate + "T00:00:00')";

                var pre = fnDataSap.DashBoard_ProductionOutputWorkTime("Prod", ProductCat, Filter);
                var employeeTime = fnDataBiosoft.GetEmployee_TimeSumByUnitRef(ProductCat, sql_fDate, sql_tDate);

                var outputGroupByConfID = (from x in pre
                                           join y in db.PN_RouteCard_ConfirmationDetails.Where(z => z.Cancel == false && z.PN_RouteCard_Header.DocStatus != 0).Select(z => new { ConfID = z.ConfID, Line = z.PN_RouteCard_Header.Production_LineAssembly }) on x.ConfID equals y.ConfID into z
                                           from zz in z.DefaultIfEmpty()
                                           select new
                                           {
                                               ConfID = x.ConfID,
                                               Line = (zz == null ? "N/A" : zz.Line),
                                               OutPutDateTime = x.OutPutDateTime,
                                               OutPutDateTime2 = x.OutPutDateTime2,
                                               ProductID = x.ProductID,
                                               ProductText = x.ProductText,
                                               ConfirmQty = x.ConfirmQty,
                                               Duration_Confirm = (x.Duration_Confirm > 0 ? (x.Duration_Confirm / 60) : 0) /*แปลง นาที เป็น ชั่วโมง*/
                                           }).GroupBy(x => new { x.ConfID, x.Line, x.OutPutDateTime, x.OutPutDateTime2, x.ProductID, x.ProductText }).Select(x => new
                                           {
                                               ConfID = x.Key.ConfID,
                                               Line = x.Key.Line,
                                               OutPutDateTime = x.Key.OutPutDateTime,
                                               OutPutDateTime2 = x.Key.OutPutDateTime2,
                                               ProductID = x.Key.ProductID,
                                               ProductText = x.Key.ProductText,
                                               ConfirmQty = x.Max(y => y.ConfirmQty),
                                               Duration_Confirm = x.Sum(y => y.Duration_Confirm)
                                           });

                var data = (from x in listDate
                            select new
                            {
                                OutputDate = x,
                                SummarizeByDate = new
                                {
                                    ConfirmQty = outputGroupByConfID.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1)).Sum(y => y.ConfirmQty),
                                    Duration_Confirm = outputGroupByConfID.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1)).Sum(y => y.Duration_Confirm),
                                    Total_Employee = employeeTime.Where(z => z.StrWorkDate == x).Sum(z => z.Total_Employee),
                                    Working_Employee = employeeTime.Where(z => z.StrWorkDate == x).Sum(z => z.Working_Employee),
                                    NormalWorkCal = employeeTime.Where(z => z.StrWorkDate == x).Sum(z => z.NormalWorkCal) /*ชั่วโมง*/,
                                    Overtime = employeeTime.Where(z => z.StrWorkDate == x).Sum(z => z.Overtime) /*ชั่วโมง*/
                                },
                                SummarizeByLine = outputGroupByConfID.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1))
                                                                     .GroupBy(y => y.Line).OrderBy(y => y.Key).Select(y =>
                                                                         new
                                                                         {
                                                                             Line = y.Key,
                                                                             ConfirmQty = y.Sum(z => z.ConfirmQty),
                                                                             Duration_Confirm = y.Sum(z => z.Duration_Confirm),
                                                                             Total_Employee = employeeTime.Where(z => z.StrWorkDate == x && z.Line == y.Key).Sum(z => z.Total_Employee),
                                                                             Working_Employee = employeeTime.Where(z => z.StrWorkDate == x && z.Line == y.Key).Sum(z => z.Working_Employee),
                                                                             NormalWorkCal = employeeTime.Where(z => z.StrWorkDate == x && z.Line == y.Key).Sum(z => z.NormalWorkCal) /*ชั่วโมง*/,
                                                                             Overtime = employeeTime.Where(z => z.StrWorkDate == x && z.Line == y.Key).Sum(z => z.Overtime) /*ชั่วโมง*/
                                                                         }),
                                OutputDetail = outputGroupByConfID.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1))
                                                  .Select(y => y).ToList(),
                                OutputEveryHour = outputGroupByConfID.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1))
                                                                     .GroupBy(y => new { Hour = y.OutPutDateTime.Substring(11, 2) }).Select(y => new { y.Key.Hour, ConfirmQty = y.Sum(z => z.ConfirmQty), Duration_Confirm = y.Sum(z => z.Duration_Confirm)/*นาที*/ })
                            }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpGet("ProductionConfirmReport_ViewWorkTime_10Days")]
        public IActionResult ProductionConfirmReport_ViewWorkTime_10Days(string ProductCat)
        {
            try
            {
                DateTime now = DateTime.Now;
                System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");
                string Filter = "";
                //string ProductCat = "SM";
                string fDate = now.AddDays(-9).ToString("dd/MM/yyyy");
                string tDate = now.ToString("dd/MM/yyyy");

                string sql_fDate = "", sql_tDate = "";

                try
                {
                    fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
                    tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);

                    sql_fDate = fDate.Substring(8, 2) + "/" + fDate.Substring(5, 2) + "/" + fDate.Substring(0, 4);
                    sql_tDate = tDate.Substring(8, 2) + "/" + tDate.Substring(5, 2) + "/" + tDate.Substring(0, 4);
                }
                catch (Exception)
                {
                    fDate = fDate.Substring(6, 4) + "-" + fDate.Substring(3, 2) + "-" + fDate.Substring(0, 2);
                    tDate = tDate.Substring(6, 4) + "-" + tDate.Substring(3, 2) + "-" + tDate.Substring(0, 2);

                    sql_fDate = fDate.Substring(8, 2) + "/" + fDate.Substring(5, 2) + "/" + fDate.Substring(0, 4);
                    sql_tDate = tDate.Substring(8, 2) + "/" + tDate.Substring(5, 2) + "/" + tDate.Substring(0, 4);
                }

                DateTime _fDate = Convert.ToDateTime(fDate, _cultureEngInfo);
                DateTime _tDate = Convert.ToDateTime(tDate, _cultureEngInfo);

                var _diffDate = (_tDate - _fDate).TotalDays;

                List<string> listDate = new List<string>();

                for (int i = 0; i <= _diffDate; i++)
                {
                    listDate.Add(_fDate.AddDays(i).ToString("dd.MM.yyyy", _cultureEngInfo));
                }

                Filter = " (CBT_DATE ge datetime'" + fDate + "T00:00:00' and CBT_DATE le datetime'" + tDate + "T00:00:00')";

                var pre = fnDataSap.DashBoard_ProductionOutputWorkTime("Prod", ProductCat, Filter);
                var employeeTime = fnDataBiosoft.GetEmployee_TimeSumByUnitRef(ProductCat, sql_fDate, sql_tDate);

                var outputGroupByConfID = (from x in pre
                                           join y in db.PN_RouteCard_ConfirmationDetails.Where(z => z.Cancel == false && z.PN_RouteCard_Header.DocStatus != 0).Select(z => new { ConfID = z.ConfID, Line = z.PN_RouteCard_Header.Production_LineAssembly }) on x.ConfID equals y.ConfID into z
                                           from zz in z.DefaultIfEmpty()
                                           select new
                                           {
                                               ConfID = x.ConfID,
                                               Line = (zz == null ? "N/A" : zz.Line),
                                               OutPutDateTime = x.OutPutDateTime,
                                               OutPutDateTime2 = x.OutPutDateTime2,
                                               ProductID = x.ProductID,
                                               ProductText = x.ProductText,
                                               ConfirmQty = x.ConfirmQty,
                                               Duration_Confirm = (x.Duration_Confirm > 0 ? (x.Duration_Confirm / 60) : 0) /*แปลง นาที เป็น ชั่วโมง*/
                                           }).GroupBy(x => new { x.ConfID, x.Line, x.OutPutDateTime, x.OutPutDateTime2, x.ProductID, x.ProductText }).Select(x => new
                                           {
                                               ConfID = x.Key.ConfID,
                                               Line = x.Key.Line,
                                               OutPutDateTime = x.Key.OutPutDateTime,
                                               OutPutDateTime2 = x.Key.OutPutDateTime2,
                                               ProductID = x.Key.ProductID,
                                               ProductText = x.Key.ProductText,
                                               ConfirmQty = x.Max(y => y.ConfirmQty),
                                               Duration_Confirm = x.Sum(y => y.Duration_Confirm)
                                           }).ToList();

                var data = (from x in listDate
                            select new
                            {
                                OutputDate = x,
                                SummarizeByDate = new
                                {
                                    ConfirmQty = outputGroupByConfID.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1)).Sum(y => y.ConfirmQty),
                                    Duration_Confirm = outputGroupByConfID.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1)).Sum(y => y.Duration_Confirm),
                                    Total_Employee = employeeTime.Where(z => z.StrWorkDate == x).Sum(z => z.Total_Employee),
                                    Working_Employee = employeeTime.Where(z => z.StrWorkDate == x).Sum(z => z.Working_Employee),
                                    NormalWorkCal = employeeTime.Where(z => z.StrWorkDate == x).Sum(z => z.NormalWorkCal) /*ชั่วโมง*/,
                                    Overtime = employeeTime.Where(z => z.StrWorkDate == x).Sum(z => z.Overtime) /*ชั่วโมง*/
                                }
                            }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpGet("ProductionConfirmReport_ViewWorkTime_10Days2")]
        public IActionResult ProductionConfirmReport_ViewWorkTime_10Days2()
        {
            try
            {
                var culture = new CultureInfo("en-US");
                DateTime tDate = DateTime.Now;
                DateTime fDate = tDate.AddDays(-9);

                var listDate = Enumerable.Range(0, (tDate - fDate).Days + 1)
                                         .Select(i => tDate.AddDays(-i).ToString("dd.MM.yyyy", culture))
                                         .ToList();

                string sql_fDate = fDate.ToString("dd/MM/yyyy", culture);
                string sql_tDate = tDate.ToString("dd/MM/yyyy", culture);

                string sap_fDate = fDate.ToString("yyyy-MM-dd", culture);
                string sap_tDate = tDate.ToString("yyyy-MM-dd", culture);

                string filter = $"(CBT_DATE ge datetime'{sap_fDate}T00:00:00' and CBT_DATE le datetime'{sap_tDate}T00:00:00')";

                var sapData = fnDataSap.DashBoard_ProductionOutputWorkTime("Prod", "SM", filter);
                var employeeTime = fnDataBiosoft.GetEmployee_TimeSumByUnitRef("SM", sql_fDate, sql_tDate);

                var outputGroupByConfID = (
                    from x in sapData
                    //join y in db.DUMPDATA_SAP_ProductData_SM on x.ProductID equals y.ProductId into z
                    //from zz in z.DefaultIfEmpty()
                    select new
                    {
                        x.ConfID,
                        Line = /*zz?.Line ??*/ "N/A",
                        x.OutPutDateTime,
                        x.OutPutDateTime2,
                        x.ProductID,
                        x.ProductText,
                        x.ConfirmQty,
                        Duration_Confirm = x.Duration_Confirm > 0 ? x.Duration_Confirm / 60 : 0
                    }).GroupBy(x => new { x.ConfID, x.Line, x.OutPutDateTime, x.OutPutDateTime2, x.ProductID, x.ProductText }).Select(x => new
                    {
                        x.Key.ConfID,
                        x.Key.Line,
                        x.Key.OutPutDateTime,
                        x.Key.OutPutDateTime2,
                        x.Key.ProductID,
                        x.Key.ProductText,
                        ConfirmQty = x.Max(x => x.ConfirmQty),
                        Duration_Confirm = x.Sum(x => x.Duration_Confirm)
                    }).ToList();

                //var data = (from x in listDate
                //            select new
                //            {
                //                OutputDate = x,
                //                SummarizeByDate = new
                //                {
                //                    ConfirmQty = outputGroupByConfID.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1)).Sum(y => y.ConfirmQty),
                //                    Duration_Confirm = outputGroupByConfID.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1)).Sum(y => y.Duration_Confirm),
                //                    LineDetail = outputGroupByConfID.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1))
                //                    .GroupBy(y => y.Line).Select(g => new
                //                    {
                //                        Line = g.Key,
                //                        ConfirmQty = g.Sum(y => y.ConfirmQty),
                //                        Duration_Confirm = g.Sum(y => y.Duration_Confirm)
                //                    }).ToList()
                //                }
                //            }).ToList();

                //var data = (from x in listDate
                //            select new
                //            {
                //                OutputDate = x,
                //                SummarizeByDate = new
                //                {
                //                    ConfirmQty = outputGroupByConfID.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1)).Sum(y => y.ConfirmQty),
                //                    Duration_Confirm = outputGroupByConfID.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1)).Sum(y => y.Duration_Confirm),
                //                    Total_Employee = employeeTime.Where(z => z.StrWorkDate == x).Sum(z => z.Total_Employee),
                //                    Working_Employee = employeeTime.Where(z => z.StrWorkDate == x).Sum(z => z.Working_Employee),
                //                    NormalWorkCal = employeeTime.Where(z => z.StrWorkDate == x).Sum(z => z.NormalWorkCal), /*ชั่วโมง*/
                //                    Overtime = employeeTime.Where(z => z.StrWorkDate == x).Sum(z => z.Overtime), /*ชั่วโมง*/
                //                    LineDetail = new { 

                //                    }

                //                }
                //            }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(null);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpGet("ProductionConfirmReport_ViewCust/{AccountID}/{ProductCat}/{fDate}/{tDate}")]
        public IActionResult ProductionConfirmReport_ViewCust(string AccountID, string ProductCat, string fDate, string tDate)
        {
            try
            {
                System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");
                string Filter = "";

                try
                {
                    fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
                    tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);
                }
                catch (Exception)
                {
                    fDate = fDate.Substring(6, 4) + "-" + fDate.Substring(3, 2) + "-" + fDate.Substring(0, 2);
                    tDate = tDate.Substring(6, 4) + "-" + tDate.Substring(3, 2) + "-" + tDate.Substring(0, 2);
                }

                DateTime _fDate = Convert.ToDateTime(fDate, _cultureEngInfo);
                DateTime _tDate = Convert.ToDateTime(tDate, _cultureEngInfo);

                var _diffDate = (_tDate - _fDate).TotalDays;

                List<string> listDate = new List<string>();

                for (int i = 0; i < _diffDate; i++)
                {
                    listDate.Add(_fDate.AddDays(i).ToString("dd.MM.yyyy", _cultureEngInfo));
                }

                Filter = " (CTA_DATE ge datetime'" + fDate + "T00:00:00' and CTA_DATE le datetime'" + tDate + "T00:00:00')";

                var output = fnDataSap.DashBoard_ProductionOutput("Prod", AccountID, ProductCat, Filter);
                var cust = db.DUMPDATA_SAP_Accounts.Select(x => x).ToList();

                var data = (from x in listDate
                            select new
                            {
                                OutputDate = x,
                                OutputQty = output.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1)).Sum(y => y.ConfirmQty),
                                OutputCustomer = output.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1))
                                                        .GroupBy(y => new { y.AccountID }).Select(y => new { Cust = (cust.Where(z => z.AccountId == y.Key.AccountID).Select(z => z.ShortName).FirstOrDefault()), ConfirmQty = y.Sum(z => z.ConfirmQty) }).ToList()

                            }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpGet("ProductionConfirmReport_ViewLine/{fDate}/{tDate}")]
        public IActionResult ProductionConfirmReport_ViewLine(string fDate, string tDate)
        {
            try
            {
                System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");
                string Filter = "";

                try
                {
                    fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
                    tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);
                }
                catch (Exception)
                {
                    fDate = fDate.Substring(6, 4) + "-" + fDate.Substring(3, 2) + "-" + fDate.Substring(0, 2);
                    tDate = tDate.Substring(6, 4) + "-" + tDate.Substring(3, 2) + "-" + tDate.Substring(0, 2);
                }

                DateTime _fDate = Convert.ToDateTime(fDate, _cultureEngInfo);
                DateTime _tDate = Convert.ToDateTime(tDate, _cultureEngInfo);

                var _diffDate = (_tDate - _fDate).TotalDays;

                List<string> listDate = new List<string>();

                for (int i = 0; i < _diffDate; i++)
                {
                    listDate.Add(_fDate.AddDays(i).ToString("dd.MM.yyyy", _cultureEngInfo));
                }

                Filter = " (CTA_DATE ge datetime'" + fDate + "T00:00:00' and CTA_DATE le datetime'" + tDate + "T00:00:00')";

                List<clsProduction_OutPut> q = new List<clsProduction_OutPut>(fnDataSap.DashBoard_ProductionOutput_FG_ByLine("Prod", Filter));

                var output = (from x in q
                              join y in db.PN_RouteCard_ConfirmationDetails.Where(z => z.Cancel == false && z.PN_RouteCard_Header.DocStatus != 0).Select(z => new { z.ConfID, Line = z.PN_RouteCard_Header.Production_LineAssembly }) on x.ConfID equals y.ConfID into aa
                              from a1 in aa.DefaultIfEmpty()
                              select new
                              {
                                  ConfID = x.ConfID,
                                  AccountID = x.AccountID,
                                  OutPutDate = x.OutPutDate,
                                  OutPutDateTime = x.OutPutDateTime,
                                  OutPutDateTime2 = x.OutPutDateTime2,
                                  ProductID = x.ProductID,
                                  ProductText = x.ProductText,
                                  ConfirmQty = x.ConfirmQty,
                                  Line = (a1 == null ? "N/A" : a1.Line)
                              }).ToList();

                var data = (from x in listDate
                            select new
                            {
                                OutputDate = x,
                                OutputQty = output.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1)).Sum(y => y.ConfirmQty),
                                OutputLine = output.Where(y => y.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && y.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1))
                                                        .GroupBy(y => new { y.Line })
                                                        .Select(y => new
                                                        {
                                                            Line = y.Key.Line.ToUpper(),
                                                            ConfirmQty = y.Sum(z => z.ConfirmQty),
                                                            OutputEveryHour = output.Where(z => z.Line == y.Key.Line
                                                                                             && z.OutPutDateTime2 >= new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0) && z.OutPutDateTime2 < new DateTime(Convert.ToInt32(x.Substring(6, 4)), Convert.ToInt32(x.Substring(3, 2)), Convert.ToInt32(x.Substring(0, 2)), 8, 0, 0).AddDays(1))
                                                                                                    .GroupBy(z => new { Hour = z.OutPutDateTime.Substring(11, 2) })
                                                                                                    .Select(z => new { z.Key.Hour, ConfirmQty = z.Sum(zz => zz.ConfirmQty) })
                                                        }).ToList()
                            }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpGet("ProductionWorkingTrans_ViewLine/{Line}")]
        public IActionResult ProductionWorkingTrans_ViewLine(string Line)
        {
            try
            {
                string _Line = "";
                switch (Line)
                {
                    case "AS-CK":
                        _Line = "ASCK";
                        break;
                    case "AS-PK":
                        _Line = "ASPK";
                        break;
                    case "AS-SP":
                        _Line = "ASSP";
                        break;
                    case "QA-AS":
                        _Line = "QAAS";
                        break;
                    case "QC":
                        _Line = "QC";
                        break;
                    default:
                        return null;
                }

                var q = fnDataShopFloor.GetProductionWorkingTrans(_Line);
                if (q == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(null);
                }

                #region Time Shift
                TimeSpan A_start = new TimeSpan(8, 0, 0);
                TimeSpan A_end = new TimeSpan(20, 0, 0);
                TimeSpan B1_start = new TimeSpan(20, 0, 0);
                TimeSpan B1_end = new TimeSpan(23, 59, 59);
                TimeSpan B2_start = new TimeSpan(0, 0, 0);
                TimeSpan B2_end = new TimeSpan(7, 59, 59);
                #endregion
                #region After Breake
                TimeSpan A_Breake1 = new TimeSpan(10, 10, 0);
                TimeSpan A_Breake2 = new TimeSpan(13, 0, 0);
                TimeSpan A_Breake3 = new TimeSpan(15, 10, 0);
                TimeSpan A_Breake4 = new TimeSpan(17, 20, 0);
                TimeSpan B_Breake1 = new TimeSpan(22, 10, 0);
                TimeSpan B_Breake2 = new TimeSpan(1, 0, 0);
                TimeSpan B_Breake3 = new TimeSpan(3, 10, 0);
                TimeSpan B_Breake4 = new TimeSpan(5, 20, 0);
                #endregion
                #region คำนวนเวลาทำงาน
                DateTime now = DateTime.Now;
                TimeSpan nowTimeOfDay = now.TimeOfDay;

                //string currentTransShift = "";
                decimal ShiftTotalSecondTime_A = 0;
                decimal ShiftTotalSecondTime_B = 0;
                decimal ShiftTotalSecondTime_B1 = 0;
                decimal ShiftTotalSecondTime_B2 = 0;

                if (nowTimeOfDay >= A_start && nowTimeOfDay <= A_end)
                {
                    //currentTransShift = "A";
                    ShiftTotalSecondTime_A = Convert.ToDecimal((nowTimeOfDay - A_start).TotalSeconds);
                    if (nowTimeOfDay > A_Breake1)
                    {
                        ShiftTotalSecondTime_A = ShiftTotalSecondTime_A - 600;
                    }
                    if (nowTimeOfDay > A_Breake2)
                    {
                        ShiftTotalSecondTime_A = ShiftTotalSecondTime_A - 3600;
                    }
                    if (nowTimeOfDay > A_Breake3)
                    {
                        ShiftTotalSecondTime_A = ShiftTotalSecondTime_A - 600;
                    }
                    if (nowTimeOfDay > A_Breake4)
                    {
                        ShiftTotalSecondTime_A = ShiftTotalSecondTime_A - 1200;
                    }
                }
                else if (nowTimeOfDay >= B1_start && nowTimeOfDay <= B1_end)
                {
                    //currentTransShift = "B";
                    //43200 = 12=ชั่วโมงงาน , 6000 = เวลา Breake กะ A
                    ShiftTotalSecondTime_A = (43200 - 6000);

                    ShiftTotalSecondTime_B1 = Convert.ToDecimal((nowTimeOfDay - B1_start).TotalSeconds);
                    if (nowTimeOfDay > B_Breake1)
                    {
                        ShiftTotalSecondTime_B1 = ShiftTotalSecondTime_B1 - 600;
                    }
                }
                else if (nowTimeOfDay >= B2_start && nowTimeOfDay <= B2_end)
                {
                    //currentTransShift = "B";
                    //43200 = 12=ชั่วโมงงาน , 6000 = เวลา Breake กะ A
                    ShiftTotalSecondTime_A = (43200 - 6000);
                    //14399 = 3=ชั่วโมงงาน , 600 = เวลา Breake กะ B1
                    ShiftTotalSecondTime_B1 = (14399 - 600);

                    ShiftTotalSecondTime_B2 = Convert.ToDecimal((nowTimeOfDay - B2_start).TotalSeconds);
                    if (nowTimeOfDay > B_Breake2)
                    {
                        ShiftTotalSecondTime_B2 = ShiftTotalSecondTime_B2 - 3600;
                    }
                    if (nowTimeOfDay > B_Breake3)
                    {
                        ShiftTotalSecondTime_B2 = ShiftTotalSecondTime_B2 - 600;
                    }
                    if (nowTimeOfDay > B_Breake4)
                    {
                        ShiftTotalSecondTime_B2 = ShiftTotalSecondTime_B2 - 1200;
                    }
                }
                else
                {
                    return null;
                }

                ShiftTotalSecondTime_B = (ShiftTotalSecondTime_B1 + ShiftTotalSecondTime_B2);
                #endregion             
                #region หา %
                var preparePercent = q.GroupBy(x => new { x.EmployeeID, x.TransShift, Inprocess = (x.EndDateTime == null ? true : false) }).Select(x => new
                {
                    EmployeeID = x.Key.EmployeeID,
                    TransShift = x.Key.TransShift,
                    //Inprocess = x.Key.Inprocess,
                    SUM_InprocessTimeSecond = Convert.ToDecimal(x.Key.Inprocess == false ? 0 : (now - x.Max(y => y.StartDateTime)).TotalSeconds),
                    SUM_TotalTimeSecond = Convert.ToDecimal(x.Key.Inprocess == false ? x.Sum(y => y.TotalTimeSecond) : 0),
                    SUM_PlannedTransConfirmQty = x.Sum(y => y.PlannedTransConfirmQty)
                }).GroupBy(x => new { x.EmployeeID, x.TransShift }).Select(x => new
                {
                    EmployeeID = x.Key.EmployeeID,
                    TransShift = x.Key.TransShift,
                    ShiftTotalSecondTime = (x.Key.TransShift == "A" ? ShiftTotalSecondTime_A : ShiftTotalSecondTime_B),
                    SUM_InprocessTimeSecond = x.Sum(x => x.SUM_InprocessTimeSecond),
                    SUM_TotalTimeSecond = x.Sum(x => x.SUM_TotalTimeSecond),
                    SUM_PlannedTransConfirmQty = x.Sum(x => x.SUM_PlannedTransConfirmQty)
                }).GroupBy(x => new { x.EmployeeID }).Select(x => new
                {
                    EmployeeID = x.Key.EmployeeID,
                    ShiftTotalSecondTime = x.Sum(x => x.ShiftTotalSecondTime),
                    SUM_InprocessTimeSecond = x.Sum(x => x.SUM_InprocessTimeSecond),
                    SUM_TotalTimeSecond = x.Sum(x => x.SUM_TotalTimeSecond),
                    SUM_PlannedTransConfirmQty = x.Sum(x => x.SUM_PlannedTransConfirmQty)
                }).ToList();
                #endregion

                var Employee = fnDataBiosoft.GetEmployee().Where(x => x.UnitRef != null && x.UnitRef.Contains(_Line)).Select(x => x).OrderBy(x => x.Code).ToList();
                var data = (from x in Employee
                            join y in preparePercent on x.Code equals y.EmployeeID into aa
                            from a1 in aa.DefaultIfEmpty()
                            select new
                            {
                                EmployeeID = x.Code,
                                UnitRef = x.UnitRef,
                                Name = x.Name,
                                Image = (x.Image == null ? "" : BinaryToImage(x.Image)),
                                Operation = q.Where(y => y.EmployeeID == x.Code && y.EndDateTime == null).Select(y => y.OperationID).DefaultIfEmpty("Free").FirstOrDefault(),
                                Percent_Availability = (a1 != null && (a1.SUM_InprocessTimeSecond + a1.SUM_TotalTimeSecond) != 0 && a1.ShiftTotalSecondTime != 0 ? ((a1.SUM_InprocessTimeSecond + a1.SUM_TotalTimeSecond) * 100) / a1.ShiftTotalSecondTime : 0),
                                Percent_Performance = (a1 != null && a1.SUM_PlannedTransConfirmQty != 0 && a1.SUM_TotalTimeSecond != 0 ? (a1.SUM_PlannedTransConfirmQty * 100) / a1.SUM_TotalTimeSecond : 0),
                                //Percent_Availability = (q.Where(y => y.EmployeeID == x.Code && y.EndDateTime != null).Count() > 0 ?
                                //                          ((q.Where(y => y.EmployeeID == x.Code && y.EndDateTime != null).Select(y => y.TotalTimeSecond).DefaultIfEmpty(0).Sum() * 100)
                                //                          / q.Where(y => y.EmployeeID == x.Code && y.EndDateTime != null).Select(y => y.TotalTimeSecond).DefaultIfEmpty(0).Sum()) : 0),
                                //Percent_Performance = (q.Where(y => y.EmployeeID == x.Code && y.EndDateTime != null).Count() > 0 ?
                                //                          ((q.Where(y => y.EmployeeID == x.Code && y.EndDateTime != null).Select(y => y.PlannedTransConfirmQty).DefaultIfEmpty(0).Sum() * 100)
                                //                          / q.Where(y => y.EmployeeID == x.Code && y.EndDateTime != null).Select(y => y.TotalTimeSecond).DefaultIfEmpty(0).Sum()) : 0),
                                TaskCurrent = q.Where(y => y.EmployeeID == x.Code && y.EndDateTime == null).Select(y => y).FirstOrDefault()
                            }).OrderBy(x => x.Operation).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpGet("ProductionShopFloorError/{fDate}/{tDate}/{type}")]
        public IActionResult ProductionShopFloorError(string fDate, string tDate, string type)
        {
            try
            {
                fDate = fDate.Substring(0, 2) + "/" + fDate.Substring(5, 2) + "/" + fDate.Substring(10, 4);
                tDate = tDate.Substring(0, 2) + "/" + tDate.Substring(5, 2) + "/" + tDate.Substring(10, 4);

                db.Database.SetCommandTimeout(180);

                var error = db.Get_ShopFloorError.FromSqlRaw("EXEC Get_Shopfloor_Error {0},{1},{2}", fDate, tDate, type).ToList();
                if (error == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(null);
                }

                System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");
                var errorDate = error.GroupBy(x => x.ErrorDate).Select(x => x.Key).ToList();
                var errorGroup = error.GroupBy(x => x.UserWorkingTransactionLogs).Select(x => x.Key).ToList();

                var data = (from x in errorDate
                            orderby x
                            select new
                            {
                                ErrorDate = x.Date.ToString("dd/MM/yyyy", _cultureEngInfo),
                                ErrorGroup = (from y in errorGroup
                                              orderby y
                                              select new
                                              {
                                                  ErrorReason = y,
                                                  ErrorCount = error.Where(z => z.ErrorDate == x && z.UserWorkingTransactionLogs == y).Count(),
                                                  ErrorDetail = error.Where(z => z.ErrorDate == x && z.UserWorkingTransactionLogs == y).Select(z => z).ToList(),
                                              })
                            }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpGet("ProductionCrimpingPlan")]
        public IActionResult ProductionCrimpingPlan()
        {
            try
            {
                DateTime planNoSpec_fDuePlan = DateTime.Today.AddDays(18).Date;
                DateTime planNoSpec_tDuePlan = DateTime.Today.AddDays(25).Date;

                DateTime planSpec_fDuePlan = DateTime.Today.Date;
                DateTime planSpec_tDuePlan = DateTime.Today.AddDays(7).Date;

                var plan = fnDataSap.DashBoard_ProductionPlanOutput("Prod");

                List<clsProduction_ReMainOrder> listReMainOrder = new List<clsProduction_ReMainOrder>();

                foreach (var item in plan.Where(x => x.SpecID == ""))
                {
                    clsProduction_ReMainOrder x = new clsProduction_ReMainOrder();

                    if (item.RequiredDate < planNoSpec_fDuePlan)
                    {
                        x.DuePlan = 0;
                    }
                    else if (item.RequiredDate >= planNoSpec_fDuePlan && item.RequiredDate <= planNoSpec_tDuePlan)
                    {
                        x.DuePlan = 1;
                    }
                    else if (item.RequiredDate > planNoSpec_tDuePlan)
                    {
                        x.DuePlan = 2;
                    }

                    x.Spec = false;
                    x.RequiredDate = item.RequiredDate;
                    x.YearMonth = item.YearMonth;
                    x.PlanedQty = Convert.ToDecimal(item.PlanedQty);
                    x.FullfillQty = Convert.ToDecimal(item.FullfillQty);
                    x.OpenQty = Convert.ToDecimal(item.OpenQty);

                    if ((x.DuePlan == 0 && x.OpenQty == 0) || (x.DuePlan == 2 && x.OpenQty == 0))
                    {
                        continue;
                    }

                    listReMainOrder.Add(x);
                }
                foreach (var item in plan.Where(x => x.SpecID != ""))
                {
                    clsProduction_ReMainOrder x = new clsProduction_ReMainOrder();

                    if (item.RequiredDate < planSpec_fDuePlan)
                    {
                        x.DuePlan = 0;
                    }
                    else if (item.RequiredDate >= planSpec_fDuePlan && item.RequiredDate <= planSpec_tDuePlan)
                    {
                        x.DuePlan = 1;
                    }
                    else if (item.RequiredDate > planSpec_tDuePlan)
                    {
                        x.DuePlan = 2;
                    }

                    x.Spec = true;
                    x.RequiredDate = item.RequiredDate;
                    x.YearMonth = item.YearMonth;
                    x.PlanedQty = Convert.ToDecimal(item.PlanedQty);
                    x.FullfillQty = Convert.ToDecimal(item.FullfillQty);
                    x.OpenQty = Convert.ToDecimal(item.OpenQty);

                    if ((x.DuePlan == 0 && x.OpenQty == 0) || (x.DuePlan == 2 && x.OpenQty == 0))
                    {
                        continue;
                    }

                    listReMainOrder.Add(x);
                }

                var data = new
                {
                    LessPlan = listReMainOrder.Where(x => x.DuePlan == 0).Sum(x => x.OpenQty),
                    InPlan_PlanedQty = listReMainOrder.Where(x => x.DuePlan == 1).Sum(x => x.PlanedQty),
                    InPlan_FullfillQty = listReMainOrder.Where(x => x.DuePlan == 1).Sum(x => x.FullfillQty),
                    GreaterPlan = listReMainOrder.Where(x => x.DuePlan == 2).Sum(x => x.OpenQty),
                    PlanDetail = listReMainOrder.GroupBy(x => new { x.Spec, x.RequiredDate, x.YearMonth, x.DuePlan })
                                               .Select(x => new
                                               {
                                                   DuePlan = x.Key.DuePlan,
                                                   Spec = x.Key.Spec,
                                                   RequiredDate = x.Key.RequiredDate,
                                                   YearMonth = x.Key.YearMonth,
                                                   PlanedQty = x.Sum(y => y.PlanedQty),
                                                   FullfillQty = x.Sum(y => y.FullfillQty),
                                                   OpenQty = x.Sum(y => y.OpenQty)
                                               }).ToList()
                };

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpGet("ProductionAssemblyPlan")]
        public IActionResult ProductionAssemblyPlan()
        {
            try
            {
                CultureInfo cul = CultureInfo.CurrentCulture;
                DateTimeFormatInfo dateTimeFormats;
                dateTimeFormats = new CultureInfo("en-EN").DateTimeFormat;

                DateTime now = DateTime.Now.Date;
                string DateText = now.ToString("dddd", dateTimeFormats);
                int weekNum = cul.Calendar.GetWeekOfYear(now, CalendarWeekRule.FirstDay, DayOfWeek.Monday) - 1;
                DateTime firstDayOfNextWeek = FirstDateOfWeek(now.Year, weekNum, CultureInfo.CurrentCulture).AddDays(8); // 7 + 1 ( 1 คือวันจันทร์ กรณี วันศุกร์ต้องส่งงานของวันจันทร์ )

                var plan = (from x in fnDataSap.DashBoard_ProductionPlanOutput_AS("Prod")
                            join y in db.PD_ProductionRequestMatSEQs.Where(y => y.SeqActive == true) on x.ProductionOrderID equals y.AS_ProductionOrderID into zz1
                            from zz in zz1.DefaultIfEmpty()
                            where zz != null
                            select new
                            {
                                SpecID = x.SpecID,
                                SEQ = (zz == null ? "" : zz.SeqName),
                                ProductionOrderID = x.ProductionOrderID,
                                RequiredDate = x.RequiredDate,
                                YearMonth = x.YearMonth,
                                PlanedQty = Convert.ToDecimal(x.PlanedQty),
                                FullfillQty = Convert.ToDecimal(x.FullfillQty),
                                OpenQty = Convert.ToDecimal(x.OpenQty)
                            }).ToList();


                List<clsProduction_ReMainOrder> listReMainOrder = new List<clsProduction_ReMainOrder>();

                foreach (var item in plan)
                {
                    clsProduction_ReMainOrder x = new clsProduction_ReMainOrder();

                    //if ((cul.Calendar.GetWeekOfYear(item.RequiredDate, CalendarWeekRule.FirstDay, DayOfWeek.Monday) < weekNum  && item.RequiredDate.Year == now.Year) || (item.RequiredDate.Year < now.Year))
                    if (item.RequiredDate < now)
                    {
                        x.DuePlan = 0;
                    }
                    //else if (cul.Calendar.GetWeekOfYear(item.RequiredDate, CalendarWeekRule.FirstDay, DayOfWeek.Monday) == weekNum && item.RequiredDate.Year == now.Year)
                    else if (item.RequiredDate >= now && item.RequiredDate <= firstDayOfNextWeek)
                    {
                        x.DuePlan = 1;
                    }
                    //else if ((cul.Calendar.GetWeekOfYear(item.RequiredDate, CalendarWeekRule.FirstDay, DayOfWeek.Monday) > weekNum && item.RequiredDate.Year == now.Year) || (item.RequiredDate.Year > now.Year))
                    else if (item.RequiredDate > firstDayOfNextWeek)
                    {
                        x.DuePlan = 2;
                    }

                    x.Spec = false;
                    x.RequiredDate = item.RequiredDate;
                    x.YearMonth = item.YearMonth;
                    x.PlanedQty = Convert.ToDecimal(item.PlanedQty);
                    x.FullfillQty = Convert.ToDecimal(item.FullfillQty);
                    x.OpenQty = Convert.ToDecimal(item.OpenQty);

                    if ((x.DuePlan == 0 && x.OpenQty == 0) || (x.DuePlan == 2 && x.OpenQty == 0))
                    {
                        continue;
                    }

                    listReMainOrder.Add(x);
                }


                foreach (var item in plan.Where(x => x.RequiredDate >= now.AddDays(1) && x.RequiredDate <= now.AddDays((DateText == "Friday" ? 3 : 1))))
                {
                    clsProduction_ReMainOrder x = new clsProduction_ReMainOrder();

                    x.DuePlan = 3;
                    x.Spec = false;
                    x.RequiredDate = item.RequiredDate;
                    x.YearMonth = item.YearMonth;
                    x.PlanedQty = Convert.ToDecimal(item.PlanedQty);
                    x.FullfillQty = Convert.ToDecimal(item.FullfillQty);
                    x.OpenQty = Convert.ToDecimal(item.OpenQty);

                    listReMainOrder.Add(x);
                }


                var data = new
                {
                    LessPlan = listReMainOrder.Where(x => x.DuePlan == 0).Sum(x => x.OpenQty),
                    InPlan_PlanedQty = listReMainOrder.Where(x => x.DuePlan == 1).Sum(x => x.PlanedQty),
                    InPlan_FullfillQty = listReMainOrder.Where(x => x.DuePlan == 1).Sum(x => x.FullfillQty),
                    GreaterPlan = listReMainOrder.Where(x => x.DuePlan == 2).Sum(x => x.OpenQty),
                    BeforeDueStock_1Day_PlanedQty = listReMainOrder.Where(x => x.DuePlan == 3).Sum(x => x.PlanedQty),
                    BeforeDueStock_1Day_FullfillQty = listReMainOrder.Where(x => x.DuePlan == 3).Sum(x => x.FullfillQty),
                    PlanDetail = listReMainOrder.GroupBy(x => new { x.Spec, x.RequiredDate, x.YearMonth, x.DuePlan })
                                               .Select(x => new
                                               {
                                                   DuePlan = x.Key.DuePlan,
                                                   Spec = x.Key.Spec,
                                                   RequiredDate = x.Key.RequiredDate,
                                                   YearMonth = x.Key.YearMonth,
                                                   PlanedQty = x.Sum(y => y.PlanedQty),
                                                   FullfillQty = x.Sum(y => y.FullfillQty),
                                                   OpenQty = x.Sum(y => y.OpenQty)
                                               }).ToList()
                };

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        public static DateTime FirstDateOfWeek(int year, int weekOfYear, System.Globalization.CultureInfo ci)
        {
            DateTime jan1 = new DateTime(year, 1, 1);
            int daysOffset = (int)ci.DateTimeFormat.FirstDayOfWeek - (int)jan1.DayOfWeek;
            DateTime firstWeekDay = jan1.AddDays(daysOffset);
            int firstWeek = ci.Calendar.GetWeekOfYear(jan1, ci.DateTimeFormat.CalendarWeekRule, ci.DateTimeFormat.FirstDayOfWeek);
            if ((firstWeek <= 1 || firstWeek >= 52) && daysOffset >= -3)
            {
                weekOfYear -= 1;
            }
            return firstWeekDay.AddDays(weekOfYear * 7);
        }

        [HttpGet("ProductionAgeing")]
        public IActionResult ProductionAgeing()
        {
            try
            {

                var productCust = (from x in db.DUMPDATA_SAP_ProductDatas
                                   join y in db.DUMPDATA_SAP_Accounts on x.ProductCust equals y.AccountId into y1
                                   from yy in y1.DefaultIfEmpty()
                                   select new
                                   {
                                       ProductID = x.ProductId,
                                       Cust = (yy == null ? "" : yy.ShortName)
                                   }).ToList();

                var Ageing = fnDataSap.DashBoard_ProductionAgeing("Prod");

                DateTime now = DateTime.Now;

                var dataAgeing = Ageing.GroupBy(x => new { x.ProductionLotID, x.ProductSpecificationID, x.WO, x.SO, x.ProductID, x.ProductText, x.ProductCat })
                                              .Select(x =>
                                              new
                                              {
                                                  ProductionLotID = x.Key.ProductionLotID,
                                                  ProductSpecificationID = x.Key.ProductSpecificationID,
                                                  WO = x.Key.WO,
                                                  SO = x.Key.SO,
                                                  Cust = productCust.Where(y => y.ProductID == x.Key.ProductID).Select(y => y.Cust).FirstOrDefault(),
                                                  ProductText = x.Key.ProductText,
                                                  ProductCat = x.Key.ProductCat.Substring(0, 2) + "-" + x.Key.ProductCat.Substring(x.Key.ProductCat.Length - 1, 1),
                                                  Preriod = x.Min(y => y.PostingDate).Year.ToString() + "." + x.Min(y => y.PostingDate).Month.ToString().PadLeft(2, '0'),
                                                  MinPostingDate = x.Min(y => y.PostingDate),
                                                  Ageing = (now - x.Min(y => y.PostingDate)).Days,
                                                  OpenQty = x.Min(y => y.OpenQty)
                                              }).ToList();

                var data = new
                {
                    //Period = dataAgeing.GroupBy(x=> new { x.Preriod, x.ProductCat}).Select(x=> new { Preriod = x.Key.Preriod , ProductCat = x.Key.ProductCat , Production = x.Count() }),
                    Period = dataAgeing.GroupBy(x => x.Preriod).OrderBy(x => x.Key).Select(x => new
                    {
                        Period = x.Key,
                        ProductCat = dataAgeing.Where(y => y.Preriod == x.Key).GroupBy(y => y.ProductCat).Select(y => new { ProductCat = y.Key, Production = y.Count() })
                    }),
                    RecommendEnd_SM = dataAgeing.Where(x => x.OpenQty == 0 && x.ProductCat.StartsWith("SM")).Count(),
                    RecommendEnd_FG = dataAgeing.Where(x => x.OpenQty == 0 && x.ProductCat.StartsWith("FG")).Count(),
                    Detail = dataAgeing.OrderByDescending(x => x.Ageing)
                };

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        //[HttpGet("ProductionConfirmMatAndTime/{fDate}/{type}")]
        //public IActionResult ProductionConfirmMatAndTime(string fDate,string type)
        //{
        //    try
        //    {
        //        #region Pre Data
        //        System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");
        //        try
        //        {
        //            fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
        //            //tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);
        //        }
        //        catch (Exception)
        //        {
        //            fDate = fDate.Substring(6, 4) + "-" + fDate.Substring(3, 2) + "-" + fDate.Substring(0, 2);
        //            //tDate = tDate.Substring(6, 4) + "-" + tDate.Substring(3, 2) + "-" + tDate.Substring(0, 2);
        //        }

        //        string category = type == "SM" ? "(CCATCP_UUID eq 'SM' or CCATCP_UUID eq 'SM-01-B' or CCATCP_UUID eq 'SM-01-N')" : "(CCATCP_UUID eq 'FG' " + ProductionConfirmMatAndTime_GetProductCat_FG() + ")";

        //        List<clsProduction_ConfirmMatAndTime> listConfirmMatAndTime = new List<clsProduction_ConfirmMatAndTime>();
        //        try
        //        {
        //            string strFilter1 = "(CBT_DATE eq datetime'" + fDate + "T00:00:00') and(COPERATION_TYPE_CODE eq '10') and " + category + "";
        //            listConfirmMatAndTime.AddRange(fnDataSap.DashBoard_ProductionConfirmMatAndTime("Prod", strFilter1, type));

        //            string strFilter2 = "(CBT_DATE eq datetime'" + fDate + "T00:00:00') and(COPERATION_TYPE_CODE eq '1') and " + category + "";
        //            listConfirmMatAndTime.AddRange(fnDataSap.DashBoard_ProductionConfirmMatAndTime("Prod", strFilter2, type));

        //            string strFilter3 = "(CBT_DATE eq datetime'" + fDate + "T00:00:00') and(COPERATION_TYPE_CODE eq '8') and " + category + "";
        //            listConfirmMatAndTime.AddRange(fnDataSap.DashBoard_ProductionConfirmMatAndTime("Prod", strFilter3, type));
        //        }
        //        catch (Exception)
        //        {
        //            Response.StatusCode = StatusCodes.Status400BadRequest;
        //            return new JsonResult(null);
        //        }

        //        #endregion

        //        var order = listConfirmMatAndTime.GroupBy(x => x.ProductionOrderID).OrderBy(x => x.Key).Select(x => new { ProductionOrderID = x.Key }).ToList();
        //        var data = new
        //        {
        //            order = order,
        //            Summarize = listConfirmMatAndTime.GroupBy(x => new { x.ProductionOrderID, x.TaskID, x.OperationKey })
        //                                             .Select(x => new
        //                                             {
        //                                                 ProductionOrderID = x.Key.ProductionOrderID,
        //                                                 TaskID = x.Key.TaskID,
        //                                                 OperationKey = x.Key.OperationKey,
        //                                                 TimePlanned = x.Max(y => y.TimePlanned),
        //                                                 TimeActual = x.Max(y => y.TimeActual),
        //                                                 ConfirmedPlanned = x.Sum(y => y.ConfirmedPlanned),
        //                                                 ConfirmedTotal = x.Sum(y => y.ConfirmedTotal)
        //                                             }).GroupBy(x => new { x.ProductionOrderID, x.OperationKey }).Select(x => new
        //                                             {
        //                                                 ProductionOrderID = x.Key.ProductionOrderID,
        //                                                 OperationKey = x.Key.OperationKey,
        //                                                 TimePlanned = x.Sum(y => y.TimePlanned),
        //                                                 TimeActual = x.Sum(y => y.TimeActual),
        //                                                 ConfirmedPlanned = x.Sum(y => y.ConfirmedPlanned),
        //                                                 ConfirmedTotal = x.Sum(y => y.ConfirmedTotal)
        //                                             }).ToList(),
        //            Detail = listConfirmMatAndTime
        //        };

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex);
        //    }
        //}

        [HttpGet("ProductionConfirmMatAndTime/{fDate}/{type}")]
        public IActionResult ProductionConfirmMatAndTime(string fDate, string type)
        {
            //try
            //{
            #region Pre Data
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");
            try
            {
                fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
                //tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);
            }
            catch (Exception)
            {
                fDate = fDate.Substring(6, 4) + "-" + fDate.Substring(3, 2) + "-" + fDate.Substring(0, 2);
                //tDate = tDate.Substring(6, 4) + "-" + tDate.Substring(3, 2) + "-" + tDate.Substring(0, 2);
            }

            string category = type == "SM" ? "(CCATCP_UUID eq 'SM' or CCATCP_UUID eq 'SM-01-B' or CCATCP_UUID eq 'SM-01-N')" : "(CCATCP_UUID eq 'FG' " + ProductionConfirmMatAndTime_GetProductCat_FG() + ")";

            List<clsProduction_ConfirmMatAndTime> listConfirmMatAndTime = new List<clsProduction_ConfirmMatAndTime>();
            try
            {
                string strFilter1 = "(CBT_DATE eq datetime'" + fDate + "T00:00:00') and(COPERATION_TYPE_CODE eq '10') and " + category + "";
                listConfirmMatAndTime.AddRange(fnDataSap.DashBoard_ProductionConfirmMatAndTime("Prod", strFilter1, type));

                string strFilter2 = "(CBT_DATE eq datetime'" + fDate + "T00:00:00') and(COPERATION_TYPE_CODE eq '1') and " + category + "";
                listConfirmMatAndTime.AddRange(fnDataSap.DashBoard_ProductionConfirmMatAndTime("Prod", strFilter2, type));

                string strFilter3 = "(CBT_DATE eq datetime'" + fDate + "T00:00:00') and(COPERATION_TYPE_CODE eq '8') and " + category + "";
                listConfirmMatAndTime.AddRange(fnDataSap.DashBoard_ProductionConfirmMatAndTime("Prod", strFilter3, type));
            }
            catch (Exception)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(null);
            }

            #endregion

            //var order = listConfirmMatAndTime.GroupBy(x => x.ProductionOrderID).OrderBy(x => x.Key).Select(x => new { ProductionOrderID = x.Key }).ToList();
            var summarize = listConfirmMatAndTime.GroupBy(x => new { x.ProductionOrderID, x.TaskID, x.OperationKey })
                                                .Select(x => new
                                                {
                                                    ProductionOrderID = x.Key.ProductionOrderID,
                                                    TaskID = x.Key.TaskID,
                                                    OperationKey = x.Key.OperationKey,
                                                    TimePlanned = x.Max(y => y.TimePlanned),
                                                    TimeActual = x.Max(y => y.TimeActual),
                                                    ConfirmedPlanned = x.Sum(y => y.ConfirmedPlanned),
                                                    ConfirmedTotal = x.Sum(y => y.ConfirmedTotal)
                                                }).GroupBy(x => new { x.ProductionOrderID, x.OperationKey }).Select(x => new
                                                {
                                                    ProductionOrderID = x.Key.ProductionOrderID,
                                                    OperationKey = x.Key.OperationKey,
                                                    TimePlanned = x.Sum(y => y.TimePlanned),
                                                    TimeActual = x.Sum(y => y.TimeActual),
                                                    ConfirmedPlanned = x.Sum(y => y.ConfirmedPlanned),
                                                    ConfirmedTotal = x.Sum(y => y.ConfirmedTotal)
                                                }).ToList();

            var order = summarize.GroupBy(x => x.ProductionOrderID).OrderBy(x => x.Key).Select(x =>
            new
            {
                ProductionOrderID = x.Key,
                DiffPercentTime = (x.Sum(y => y.TimePlanned) == 0 ? 0 : ((x.Sum(y => y.TimeActual) / x.Sum(y => y.TimePlanned)) * 100) - 100),
                DiffPercentConfirmed = (x.Sum(y => y.ConfirmedPlanned) == 0 ? 0 : ((x.Sum(y => y.ConfirmedTotal) / x.Sum(y => y.ConfirmedPlanned)) * 100) - 100),
            }).ToList();

            var data = new
            {
                order = order,
                Summarize = summarize,
                Detail = listConfirmMatAndTime
            };

            Response.StatusCode = StatusCodes.Status200OK;
            return new JsonResult(data);
            //}
            //catch (Exception ex)
            //{
            //    Response.StatusCode = StatusCodes.Status500InternalServerError;
            //    return new JsonResult(ex);
            //}
        }

        [HttpGet("ProductionConfirmMatAndTimeByOrderID/{OrderID}/{type}")]
        public IActionResult ProductionConfirmMatAndTimeByOrderID(Int64 OrderID, string type)
        {
            try
            {
                #region Pre Data
                string category = type == "SM" ? "(CCATCP_UUID eq 'SM' or CCATCP_UUID eq 'SM-01-B' or CCATCP_UUID eq 'SM-01-N')" : "(CCATCP_UUID eq 'FG' " + ProductionConfirmMatAndTime_GetProductCat_FG() + ")";

                List<clsProduction_ConfirmMatAndTime> listConfirmMatAndTime = new List<clsProduction_ConfirmMatAndTime>();
                try
                {
                    string strFilter1 = "(CREF_ID eq '" + OrderID + "') and(COPERATION_TYPE_CODE eq '10') and " + category + "";
                    listConfirmMatAndTime.AddRange(fnDataSap.DashBoard_ProductionConfirmMatAndTime("Prod", strFilter1, type));

                    string strFilter2 = "(CREF_ID eq '" + OrderID + "') and(COPERATION_TYPE_CODE eq '1') and " + category + "";
                    listConfirmMatAndTime.AddRange(fnDataSap.DashBoard_ProductionConfirmMatAndTime("Prod", strFilter2, type));

                    string strFilter3 = "(CREF_ID eq '" + OrderID + "') and(COPERATION_TYPE_CODE eq '8') and " + category + "";
                    listConfirmMatAndTime.AddRange(fnDataSap.DashBoard_ProductionConfirmMatAndTime("Prod", strFilter3, type));
                }
                catch (Exception)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult(null);
                }

                #endregion

                var order = listConfirmMatAndTime.GroupBy(x => x.ProductionOrderID).OrderBy(x => x.Key).Select(x => new { ProductionOrderID = x.Key }).ToList();
                var data = new
                {
                    order = order,
                    Summarize = listConfirmMatAndTime.GroupBy(x => new { x.ProductionOrderID, x.TaskID, x.OperationKey })
                                                     .Select(x => new
                                                     {
                                                         ProductionOrderID = x.Key.ProductionOrderID,
                                                         TaskID = x.Key.TaskID,
                                                         OperationKey = x.Key.OperationKey,
                                                         TimePlanned = x.Max(y => y.TimePlanned),
                                                         TimeActual = x.Max(y => y.TimeActual),
                                                         ConfirmedPlanned = x.Sum(y => y.ConfirmedPlanned),
                                                         ConfirmedTotal = x.Sum(y => y.ConfirmedTotal)
                                                     }).GroupBy(x => new { x.ProductionOrderID, x.OperationKey }).Select(x => new
                                                     {
                                                         ProductionOrderID = x.Key.ProductionOrderID,
                                                         OperationKey = x.Key.OperationKey,
                                                         TimePlanned = x.Sum(y => y.TimePlanned),
                                                         TimeActual = x.Sum(y => y.TimeActual),
                                                         ConfirmedPlanned = x.Sum(y => y.ConfirmedPlanned),
                                                         ConfirmedTotal = x.Sum(y => y.ConfirmedTotal)
                                                     }).ToList(),
                    Detail = listConfirmMatAndTime
                };

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        private string ProductionConfirmMatAndTime_GetProductCat_FG()
        {
            string str = "";
            foreach (var item in fnDataSap.arrProductCategory)
            {
                if (item.Substring(0, 2) != "FG") continue;

                str = str + " or CCATCP_UUID eq '" + item + "'";
            }
            return str;
        }

        protected string BinaryToImage(byte[] image)
        {
            string _image = "";

            byte[] bytes = (byte[])image;
            string base64String = Convert.ToBase64String(bytes, 0, bytes.Length);
            _image = "data:image/png;base64," + base64String;

            return _image;
        }

    }
}
