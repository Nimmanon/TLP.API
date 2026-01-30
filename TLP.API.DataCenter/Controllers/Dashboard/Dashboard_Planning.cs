using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsDashboardModels;
using TLP.API.DataCenter.dbContext;

namespace TLP.API.DataCenter.Controllers.Dashboard
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class Dashboard_Planning : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;

        public Dashboard_Planning(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        class yyyyMonth
        {
            public string Year { get; set; }
            public string Month { get; set; }
            public string CalendarYearMonth { get; set; }
            public string CalendarYearMonth_Text { get; set; }
        }
        class yyyyMonth_AxSumInvoice
        {
            public string Year { get; set; }
            public string Month { get; set; }
            public decimal SumNetAmount { get; set; }
        }        

        [HttpGet("InvoiceReport/{year}")]
        public IActionResult InvoiceReport(string year)
        {
            try
            {           
                
                string Filter1 = "";
                string Filter2 = "";

                Filter1 = " (CDOC_YEAR%20eq%20%27"+year+"%27)";
                Filter2 = " CFISCYEAR eq " + year;

                List<clsInvoiceReport> Invoice = new List<clsInvoiceReport>(fnDataSap.DashBoard_InvoiceReort("Prod", Filter1));

                var _Plan = fnDataSap.DashBoard_PlanBudget("Prod", Filter2);
                List<clsPlanBudget> Plan = new List<clsPlanBudget>();
                if (_Plan != null)
                {
                    Plan = new List<clsPlanBudget>(_Plan);
                }             

                List<yyyyMonth> listyyyyMonth = new List<yyyyMonth>();
                for (int i = 1; i <= 12; i++)
                {
                    yyyyMonth item = new yyyyMonth();
                    DateTime date = new DateTime(Convert.ToInt32(year), i, 1);

                    item.Year =  year;
                    item.Month = i.ToString().PadLeft(2, '0');
                    item.CalendarYearMonth = i.ToString().PadLeft(2, '0') + "." + year;
                    item.CalendarYearMonth_Text = date.ToString("MMMM");
                    listyyyyMonth.Add(item);
                }

                #region Static AxSumInvoice
                List<yyyyMonth_AxSumInvoice> listyyyyMonth_AxSumInvoice = new List<yyyyMonth_AxSumInvoice>();
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2018", Month = "01", SumNetAmount = Convert.ToDecimal(44944789.99) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2018", Month = "02", SumNetAmount = Convert.ToDecimal(66065422.17) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2018", Month = "03", SumNetAmount = Convert.ToDecimal(72667533.81) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2018", Month = "04", SumNetAmount = Convert.ToDecimal(59008868.74) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2018", Month = "05", SumNetAmount = Convert.ToDecimal(61532890.14) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2018", Month = "06", SumNetAmount = Convert.ToDecimal(60895660.22) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2018", Month = "07", SumNetAmount = Convert.ToDecimal(56130625.28) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2018", Month = "08", SumNetAmount = Convert.ToDecimal(60366112.13) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2018", Month = "09", SumNetAmount = Convert.ToDecimal(61750498.32) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2018", Month = "10", SumNetAmount = Convert.ToDecimal(60516500.33) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2018", Month = "11", SumNetAmount = Convert.ToDecimal(66725371.46) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2018", Month = "12", SumNetAmount = Convert.ToDecimal(60718663.62) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2019", Month = "01", SumNetAmount = Convert.ToDecimal(64617844.14) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2019", Month = "02", SumNetAmount = Convert.ToDecimal(71307638.63) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2019", Month = "03", SumNetAmount = Convert.ToDecimal(79319915.09) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2019", Month = "04", SumNetAmount = Convert.ToDecimal(79722646.27) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2019", Month = "05", SumNetAmount = Convert.ToDecimal(85350697.08) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2019", Month = "06", SumNetAmount = Convert.ToDecimal(78781330.44) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2019", Month = "07", SumNetAmount = Convert.ToDecimal(64545799.95) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2019", Month = "08", SumNetAmount = Convert.ToDecimal(59118130.89) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2019", Month = "09", SumNetAmount = Convert.ToDecimal(69295302.81) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2019", Month = "10", SumNetAmount = Convert.ToDecimal(64523928.25) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2019", Month = "11", SumNetAmount = Convert.ToDecimal(73688953.85) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2019", Month = "12", SumNetAmount = Convert.ToDecimal(61709215.06) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2020", Month = "01", SumNetAmount = Convert.ToDecimal(81108654.57) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2020", Month = "02", SumNetAmount = Convert.ToDecimal(77281789.61) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2020", Month = "03", SumNetAmount = Convert.ToDecimal(86458789.70) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2020", Month = "04", SumNetAmount = Convert.ToDecimal(53353182.59) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2020", Month = "05", SumNetAmount = Convert.ToDecimal(34092260.66) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2020", Month = "06", SumNetAmount = Convert.ToDecimal(35388223.16) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2020", Month = "07", SumNetAmount = Convert.ToDecimal(53251372.53) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2020", Month = "08", SumNetAmount = Convert.ToDecimal(58071735.29) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2020", Month = "09", SumNetAmount = Convert.ToDecimal(84167629.85) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2020", Month = "10", SumNetAmount = Convert.ToDecimal(80747039.98) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2020", Month = "11", SumNetAmount = Convert.ToDecimal(83753645.66) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2020", Month = "12", SumNetAmount = Convert.ToDecimal(76894911.71) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2021", Month = "01", SumNetAmount = Convert.ToDecimal(91110585.81) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2021", Month = "02", SumNetAmount = Convert.ToDecimal(88217153.70) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2021", Month = "03", SumNetAmount = Convert.ToDecimal(110358206.72) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2021", Month = "04", SumNetAmount = Convert.ToDecimal(84910201.90) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2021", Month = "05", SumNetAmount = Convert.ToDecimal(84361839.19) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2021", Month = "06", SumNetAmount = Convert.ToDecimal(79289706.61) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2021", Month = "07", SumNetAmount = Convert.ToDecimal(79628849.78) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2021", Month = "08", SumNetAmount = Convert.ToDecimal(54167626.56) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2021", Month = "09", SumNetAmount = Convert.ToDecimal(92512846.85) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2021", Month = "10", SumNetAmount = Convert.ToDecimal(87919487.63) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2021", Month = "11", SumNetAmount = Convert.ToDecimal(85689891.81) });
                listyyyyMonth_AxSumInvoice.Add(new yyyyMonth_AxSumInvoice { Year = "2021", Month = "12", SumNetAmount = Convert.ToDecimal(86012263.73) });
                #endregion

                var acc = db.DUMPDATA_SAP_Accounts.Select(x => x).ToList();

                var data = new {    
                                    InvoicePeriod = (from x in listyyyyMonth
                                                     orderby x.CalendarYearMonth
                                                     select new
                                                     {
                                                         CalendarYearMonth_Text = x.CalendarYearMonth_Text,
                                                         SumNetAmount = Invoice.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.NetAmount),
                                                         SumCleared = Invoice.Where(y=>y.CalendarYearMonth == x.CalendarYearMonth && y.AR_StatusID == 2).Sum(y=>y.NetAmount),
                                                         PlanBudget = Plan.Where(y=>y.CalendarYearMonth == x.CalendarYearMonth).Sum(y=>y.PlanAmount),
                                                         SumNetAmountLog = listyyyyMonth_AxSumInvoice.Where(y => y.Month == x.Month && Convert.ToInt32(y.Year) < Convert.ToInt32(x.Year)).Select(y=>new { _year = y.Year , SumNetAmount = y.SumNetAmount }),
                                                         PeriodDetail = Invoice.Where(y => y.CalendarYearMonth == x.CalendarYearMonth)
                                                                               .GroupBy(y=>new { y.AccountID })
                                                                               .OrderByDescending(y => y.Sum(z => z.NetAmount))
                                                                               .Select(y=> new { Account = acc.Where(z=>z.AccountId == y.Key.AccountID).Select(z=> (z.ShortName == "" ? z.AccountId : z.ShortName)).FirstOrDefault(), SumNetAmount = y.Sum(z=>z.NetAmount)}),
                                                     }),
                                    CustInvoice = Invoice.GroupBy(y => new { y.AccountID })
                                                         .OrderByDescending(y => y.Sum(z => z.NetAmount))
                                                         .Select(y => new { Account = acc.Where(z => z.AccountId == y.Key.AccountID).Select(z => (z.ShortName == "" ? z.AccountId : z.ShortName)).FirstOrDefault(), SumNetAmount = y.Sum(z => z.NetAmount) }),
                                    InvoiceVsPlan = new {
                                                            PlanBudget = Plan.Sum(y => y.PlanAmount),
                                                            SumNetAmount = Invoice.Sum(y=>y.NetAmount),
                                                            SumCleared = Invoice.Where(y => y.AR_StatusID == 2).Sum(y => y.NetAmount)
                                                        }
                                   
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

        [HttpGet("SalesOrderAgeing")]
        public IActionResult SalesOrderAgeing()
        {
            try
            {
                System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");
           
                var so = fnDataSap.DashBoard_SalesOrderAgeing("Prod");

                var ShotName = db.DUMPDATA_SAP_Accounts.Select(x => new { AccountID = x.AccountId, ShotName = x.ShortName }).ToList();

                var data = new
                {
                    SummarizeRang = so.GroupBy(x => new { x.AccountID, x.AccountText, x.AgeingRang }).Select(x => new
                    {
                        ShotName = ShotName.Where(y => y.AccountID == x.Key.AccountID).Select(y => y.ShotName).FirstOrDefault(),
                        AccountID = x.Key.AccountID,
                        AccountText = x.Key.AccountText,
                        AgeingRang = x.Key.AgeingRang,
                        DiffRemain = x.Sum(y => y.DiffRemain),
                        DiffRemainNetValue = x.Sum(y => y.DiffRemainNetValue)
                    }),
                    Detail = so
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

    }
}
