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
    public class Dashboard_Costing : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;

        public Dashboard_Costing(dbDataCenter_Context db)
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
        class InvoiceAccount
        {
            public string CalendarYearMonth { get; set; }
            public string Account { get; set; }
            public decimal SumNetAmount { get; set; }
            public decimal SumCost { get; set; }
        }
        class GlAccount
        {
            public string GL_AccountID { get; set; }
        }
        List<GlAccount> DirectLaborGL = new List<GlAccount>()//งบค่าแรงงานทางตรง
        {
            new GlAccount{ GL_AccountID = "51020201" }, // ค่าจ้างทำของ
            new GlAccount{ GL_AccountID = "51021101" }, // ค่าแรงงาน-CP
            //new GlAccount{ GL_AccountID = "51021102" }, // ค่าล่วงเวลา-CP
            new GlAccount{ GL_AccountID = "51021103" }, // ค่าเบี้ยขยัน-CP
            new GlAccount{ GL_AccountID = "51021104" }, // ค่ากะ- CP
            new GlAccount{ GL_AccountID = "51021105" }, // ค่าเทคนิค/ครองชีพ-CP
            new GlAccount{ GL_AccountID = "51021106" }, // ค่าอาหาร-CP
            new GlAccount{ GL_AccountID = "51021107" }, // ค่าเบี้ยเลี้ยง/พาหนะ/ตำแหน่ง/อื่นๆ-CP
            new GlAccount{ GL_AccountID = "51021108" }, // ค่าโบนัส-CP
            new GlAccount{ GL_AccountID = "51021120" }, // เงินสมทบประกันสังคม-CP
            new GlAccount{ GL_AccountID = "51021301" }, // ค่าแรงงาน-#ASSEMBLY
            //new GlAccount{ GL_AccountID = "51021302" }, // ค่าล่วงเวลา-#ASSEMBLY
            new GlAccount{ GL_AccountID = "51021303" }, // ค่าเบี้ยขยัน-#ASSEMBLY
            new GlAccount{ GL_AccountID = "51021305" }, // ค่าเทคนิค+ครองชีพ-#ASSEMBLY
            new GlAccount{ GL_AccountID = "51021306" }, // ค่าอาหาร-#ASSEMBLY
            new GlAccount{ GL_AccountID = "51021307" }, // ค่าเบี้ยเลี้ยง+พาหนะ+ตำแหน่ง+อื่นๆ-#ASSEMBLY
            new GlAccount{ GL_AccountID = "51021308" }, // ค่าโบนัส-#ASSEMBLY
            new GlAccount{ GL_AccountID = "51021320" }, // เงินสมทบประกันสังคม-#ASSEMBLY
            new GlAccount{ GL_AccountID = "51021401" }, // ค่าแรงงาน-#QA วัตถุดิบรับเข้าและกระบวนฯ
            //new GlAccount{ GL_AccountID = "51021402" }, // ค่าล่วงเวลา-#QA วัตถุดิบรับเข้าและกระบวนฯ
            new GlAccount{ GL_AccountID = "51021404" }, // ค่ากะ#QA วัตถุดิบรับเข้าและกระบวนฯ
            new GlAccount{ GL_AccountID = "51021405" }, // ค่าเทคนิค+ครองชีพ-#QA วัตถุดิบรับเข้าและกระบวนฯ
            new GlAccount{ GL_AccountID = "51021406" }, // ค่าอาหาร-#QA วัตถุดิบรับเข้าและกระบวนฯ
            new GlAccount{ GL_AccountID = "51021407" }, // ค่าเบี้ยเลี้ยง/พาหนะ/ตำแหน่ง/อื่นๆ-#QA วัตถุดิบรับเ
            new GlAccount{ GL_AccountID = "51021409" }, // ค่าโบนัส-#QA วัตถุดิบรับเข้าและกระบวนฯ
            new GlAccount{ GL_AccountID = "51021410" }, // เงินประกันสังคม-#QA วัตถุดิบรับเข้าและกระบวนฯ
            new GlAccount{ GL_AccountID = "51021501" }, // ค่าแรงงาน-#QA ผลิตภัณฑ์สำเร็จรูป
            //new GlAccount{ GL_AccountID = "51021502" }, // ค่าล่วงเวลา-#QA ผลิตภัณฑ์สำเร็จรูป
            new GlAccount{ GL_AccountID = "51021504" }, // ค่ากะ-#QA ผลิตภัณฑ์สำเร็จรูป
            new GlAccount{ GL_AccountID = "51021505" }, // ค่าเทคนิค+ครองชีพ-#QA ผลิตภัณฑ์สำเร็จรูป
            new GlAccount{ GL_AccountID = "51021506" }, // ค่าอาหาร-#QA ผลิตภัณฑ์สำเร็จรูป
            new GlAccount{ GL_AccountID = "51021507" }, // ค่าเบี้ยเลี้ยง/พาหนะ/ตำแหน่ง/อื่นๆ-#QA ผลิตภัณฑ์สำเ
            new GlAccount{ GL_AccountID = "51021509" }, // ค่าโบนัส-#QA ผลิตภัณฑ์สำเร็จรูป
        };//งบค่าแรงงานทางตรง
        List<GlAccount> OverheadCostGL = new List<GlAccount>()//งบค่าโสหุ้ย
        {
            new GlAccount{ GL_AccountID = "51025101" }, //ค่าเงินเดือน-บริหารร.ง. 
            new GlAccount{ GL_AccountID = "51025102" }, //ค่าล่วงเวลา-บริหารร.ง. 
            new GlAccount{ GL_AccountID = "51025104" }, //ค่าเทคนิค+ครองชีพ+อาหาร-บริหารร.ง. 
            new GlAccount{ GL_AccountID = "51025105" }, //ค่าพาหนะ+ตำแหน่ง+อื่นๆ-บริหารร.ง. 
            new GlAccount{ GL_AccountID = "51025106" }, //ค่าโบนัส-บริหารร.ง. 
            new GlAccount{ GL_AccountID = "51025120" }, //เงินสมทบประกันสังคม-บริหารร.ง. 
            new GlAccount{ GL_AccountID = "51025201" }, //ค่าที่ปรึกษา-ส่วนงานผลิต(SB) 
            new GlAccount{ GL_AccountID = "51030101" }, //ค่าน้ำประปา-โรงงาน-60% 
            new GlAccount{ GL_AccountID = "51030102" }, //ค่าไฟฟ้า-โรงงาน-50% 
            new GlAccount{ GL_AccountID = "51030104" }, //ค่าซ่อมบำรุง-เครื่องจักร 
            new GlAccount{ GL_AccountID = "51030105" }, //ค่าซ่อมบำรุง-โรงงาน 
            new GlAccount{ GL_AccountID = "51030106" }, //ค่าเสียหายจากการผลิต 
            new GlAccount{ GL_AccountID = "51030108" }, //ผลประโยชน์พน้กงานเกษียณอายุ-โรงงาน 
            new GlAccount{ GL_AccountID = "51030201" }, //ค่าวัสดุอุปกรณ์-โรงงาน 
            new GlAccount{ GL_AccountID = "51030202" }, //ค่าอะไหล่-เครื่องจักร(Spare part) 
            new GlAccount{ GL_AccountID = "51030203" }, //ค่าวัสดุสิ้นเปลือง-โรงงาน 
            new GlAccount{ GL_AccountID = "51031201" }, //ค่าเสื่อมราคา-อาคาร 1(รง.50%) 
            new GlAccount{ GL_AccountID = "51031202" }, //ค่าเสื่อมราคา-อาคารรง.2 
            new GlAccount{ GL_AccountID = "51031203" }, //ค่าเสื่อมราคา-อาคารรง.3(3ชั้น) 
            new GlAccount{ GL_AccountID = "51031301" }, //ค่าเสื่อมราคา-ส่วนปปอาคาร1,2(40%) 
            new GlAccount{ GL_AccountID = "51031302" }, //ค่าเสื่อมราคา-ส่วนปรับปรุงอาคาร-3 
            new GlAccount{ GL_AccountID = "51031601" }, //ค่าเสื่อมราคา-เครื่องมืออุปกรณ์โรงงาน 
            new GlAccount{ GL_AccountID = "51031701" }, //ค่าเสื่อมราคา-เครื่องจักร 
            new GlAccount{ GL_AccountID = "51032102" }, //ค่ารถรับส่งพนักงาน-80% 
            new GlAccount{ GL_AccountID = "51032103" }, //ค่าเครื่องแบบพนักงาน-60% 
            new GlAccount{ GL_AccountID = "51032104" }, //ค่าตรวจสุขภาพ-60% 
            new GlAccount{ GL_AccountID = "51033101" }, //ค่าใช้จ่ายเบ็ดเตล็ด-โรงงาน 
            new GlAccount{ GL_AccountID = "51033102" }, //ค่าบริการอื่น-โรงงาน 
            new GlAccount{ GL_AccountID = "51033103" }, //Calibration Fee 
           };//งบค่าโสหุ้ย
        List<GlAccount> ExpensesGL = new List<GlAccount>()//ค่าใช้จ่ายขายและบริหาร
        {
            new GlAccount{ GL_AccountID = "53060101" }, //ค่าเงินเดือน-สำนักงาน
            new GlAccount{ GL_AccountID = "53060102" }, //ค่าล่วงเวลา-สำนักงาน
            new GlAccount{ GL_AccountID = "53060104" }, //ค่าเทคนิค+ครองชีพ+อาหาร-สำนักงาน
            new GlAccount{ GL_AccountID = "53060105" }, //ค่าพาหนะ+ตำแหน่ง+อื่นๆ-สำนักงาน
            new GlAccount{ GL_AccountID = "53060106" }, //ค่าโบนัส-สำนักงาน
            new GlAccount{ GL_AccountID = "53060120" }, //เงินสมทบประกันสังคม-สำนักงาน
            new GlAccount{ GL_AccountID = "53080101" }, //อาหารกลางวัน
            new GlAccount{ GL_AccountID = "53080102" }, //รถรับส่งพนักงาน-20%
            new GlAccount{ GL_AccountID = "53080103" }, //ค่าเครื่องแบบพนักงาน-40%
            new GlAccount{ GL_AccountID = "53080104" }, //ค่าสวัสดิการรักษาพยาบาล-40%
            new GlAccount{ GL_AccountID = "53080105" }, //ค่าน้ำดื่ม
            new GlAccount{ GL_AccountID = "53080106" }, //ค่ายาสามัญประจำบ้าน
            new GlAccount{ GL_AccountID = "53080108" }, //ค่าฝึกอบรมสัมมนา
            new GlAccount{ GL_AccountID = "53080109" }, //ผลประโยชน์พนักงาน-เงินเกษียณ(สำนักงาน)
            new GlAccount{ GL_AccountID = "53090101" }, //เงินสมทบ กองทุนทดแทนประกันสังคม
            new GlAccount{ GL_AccountID = "53090102" }, //เงินสมทบ กองทุนส่งเสริมพัฒนาชีวิตคนพิการ
            new GlAccount{ GL_AccountID = "53100101" }, //ค่าสอบบัญชี
            new GlAccount{ GL_AccountID = "53100102" }, //ค่าทำบัญชี
            new GlAccount{ GL_AccountID = "53100103" }, //ค่าตรวจสอบระบบISO
            new GlAccount{ GL_AccountID = "53100106" }, //ค่าที่ปรึกษาแรงงาน/กฏหมาย
            new GlAccount{ GL_AccountID = "53110101" }, //ค่าวัสดุอุปกรณ์-เครื่องเขียน
            new GlAccount{ GL_AccountID = "53110102" }, //ค่าวัสดุอุปกรณ์-สำนักงาน
            new GlAccount{ GL_AccountID = "53110103" }, //ค่าวัสดุอุปกรณ์-คอมพิวเตอร์
            new GlAccount{ GL_AccountID = "53110104" }, //ค่าแบบฟอร์มเอกสาร
            new GlAccount{ GL_AccountID = "53110105" }, //ค่าหมึกเครื่องพิมพ์
            new GlAccount{ GL_AccountID = "53110106" }, //ค่าใช้จ่าย-ถ่ายเอกสาร
            new GlAccount{ GL_AccountID = "53110107" }, //ค่าเช่าเครื่องถ่ายเอกสาร-FUJI-XEROX
            new GlAccount{ GL_AccountID = "53110108" }, //ค่าวัสดุสิ้นเปลือง-สำนักงาน
            new GlAccount{ GL_AccountID = "53120101" }, //ค่าบำบัดน้ำเสีย
            new GlAccount{ GL_AccountID = "53120102" }, //ค่าเก็บขยะ
            new GlAccount{ GL_AccountID = "53120103" }, //ค่าบำรุงพื้นที่
            new GlAccount{ GL_AccountID = "53120104" }, //ค่าพนักงานรักษา-ความสะอาด
            new GlAccount{ GL_AccountID = "53120105" }, //ค่าพนักงานรักษา-ความปลอดภัย
            new GlAccount{ GL_AccountID = "53120106" }, //ค่าบำรุงดูแลสวน
            new GlAccount{ GL_AccountID = "53120107" }, //ค่าใช้จ่ายป้องกันไวรัสโควิด-19
            new GlAccount{ GL_AccountID = "53130101" }, //ค่าดอกเบี้ยจ่าย-O/D
            new GlAccount{ GL_AccountID = "53130104" }, //ค่าดอกเบี้ยเช่าซื้อรถ-ตัดจ่าย
            new GlAccount{ GL_AccountID = "53130105" }, //ค่าดอกเบี้ยจ่าย-L/C-T/R
            new GlAccount{ GL_AccountID = "53130202" }, //ค่าดอกเบี้ยเงินกู้-ไทยพาณิชย์
            new GlAccount{ GL_AccountID = "53130203" }, //ค่าใช้จ่ายธนาคาร
            new GlAccount{ GL_AccountID = "53140103" }, //ค่าตอบแทนกรรมการบริหาร
            new GlAccount{ GL_AccountID = "53140104" }, //ค่าเบี้ยประชุมกรรมการ
            new GlAccount{ GL_AccountID = "53140105" }, //ค่าที่ปรึกษาระบบบริหาร(BA-HR)
            new GlAccount{ GL_AccountID = "53140110" }, //ค่าบริจาคการกุศล
            new GlAccount{ GL_AccountID = "53150101" }, //ค่าเบี้ยปรับเงินเพิ่ม
            new GlAccount{ GL_AccountID = "53150105" }, //ค่าใช้จ่ายอื่น ๆ
            new GlAccount{ GL_AccountID = "54010101" }, //ภาษีเงินได้นิติบุคคล
            new GlAccount{ GL_AccountID = "52010101" }, //ค่าน้ำมันรถยนต์-จัดส่ง แยกบันทึกตามทะเบียนร
            new GlAccount{ GL_AccountID = "52010201" }, //ค่าทางด่วน-จัดส่ง
            new GlAccount{ GL_AccountID = "52010302" }, //ค่าเช่ารถ-บ.ธารินทร์จัดส่งสินค้า-(1%)
            new GlAccount{ GL_AccountID = "52020101" }, //ค่านายหน้า
            new GlAccount{ GL_AccountID = "52020501" }, //ค่ารับรอง
            new GlAccount{ GL_AccountID = "52030101" }, //เงินเดือน-ฝ่ายขาย
            new GlAccount{ GL_AccountID = "52030102" }, //ค่าล่วงเวลา-ฝ่ายขาย
            new GlAccount{ GL_AccountID = "52030103" }, //เบี้ยเลี้ยง-ฝ่ายขาย
            new GlAccount{ GL_AccountID = "52030104" }, //ค่าโบนัส-ฝ่ายขาย
            new GlAccount{ GL_AccountID = "52030105" }, //ค่าเทคนิค+ค่าครองชีพ+อาหาร-ฝ่ายขาย
            new GlAccount{ GL_AccountID = "52030106" }, //ค่าพาหนะ+ค่าตำแหน่ง+ค่าอื่นๆ-ฝ่ายขาย
            new GlAccount{ GL_AccountID = "52030120" }, //เงินสมทบประกันสังคม-ฝ่ายขาย
            new GlAccount{ GL_AccountID = "52030201" }, //ผลประโยชน์พนักงานเกษียณอายุ-ฝ่ายขาย
            new GlAccount{ GL_AccountID = "52030202" }, //ค่าที่ปรึกษา-ส่วนงานขาย(JP)
            new GlAccount{ GL_AccountID = "52050101" }, //ค่าบริการดึงข้อมูลจากกรมศุลฯ
            new GlAccount{ GL_AccountID = "52050102" }, //ค่าธรรมเนียมกรมศุลกากร
            new GlAccount{ GL_AccountID = "52050103" }, //ค่าบริการนำส่งออก
           };//ค่าใช้จ่ายขายและบริหาร

        [HttpGet("SalesCostReport/{year}")]
        public IActionResult SalesCostReport(string year)
        {
            try
            {
                string Filter1 = "",Filter2 = "",Filter3 = "";

                Filter1 = " (CDOC_YEAR%20eq%20%27" + year + "%27)";
                Filter2 = " CFISCYEAR eq " + year;
                Filter3 = "(CGLACCT eq '51010101') and (CFISCYEAR eq " + year + ")";

                List<clsInvoiceReport> Invoice = new List<clsInvoiceReport>(fnDataSap.DashBoard_InvoiceReort("Prod", Filter1));

                var _Plan = fnDataSap.DashBoard_PlanBudget("Prod", Filter2);
                var _Cost = fnDataSap.DashBoard_GL("Prod", Filter3);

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

                    item.Year = year;
                    item.Month = i.ToString().PadLeft(2, '0');
                    item.CalendarYearMonth = i.ToString().PadLeft(2, '0') + "." + year;
                    item.CalendarYearMonth_Text = date.ToString("MMMM");
                    listyyyyMonth.Add(item);
                }

                var acc = db.DUMPDATA_SAP_Accounts.Select(x => x).Where(x=> x.AccountId.StartsWith("C")).ToList();

                var InvoiceAccountDetail = (from x in listyyyyMonth
                                            select new
                                            {
                                                CalendarYearMonth = x.CalendarYearMonth,
                                                SumInvoiceByAccount  = (from y in acc
                                                                        select new InvoiceAccount
                                                                        {
                                                                            CalendarYearMonth = x.CalendarYearMonth,
                                                                            Account = (y.ShortName == "" ? y.AccountId : y.ShortName),
                                                                            SumNetAmount = Invoice.Where(z=>z.CalendarYearMonth == x.CalendarYearMonth && z.AccountID == y.AccountId).Sum(z=>z.NetAmount),
                                                                            SumCost = _Cost.Where(z => z.CalendarYearMonth == x.CalendarYearMonth && z.AccountId == y.AccountId).Sum(z => z.BalanceCost)
                                                                        })
                                            }).ToList();

                List<InvoiceAccount> listInvoiceAccount = new List<InvoiceAccount>();
                foreach (var item in InvoiceAccountDetail)
                {
                    listInvoiceAccount.AddRange(item.SumInvoiceByAccount);
                }

                var data = new
                {
                    InvoicePeriod = (from x in listyyyyMonth
                                     orderby x.CalendarYearMonth
                                     select new
                                     {
                                         CalendarYearMonth_Text = x.CalendarYearMonth_Text,
                                         PlanBudget = Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount),
                                         SumNetAmount = Invoice.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.NetAmount),
                                         SumCleared = Invoice.Where(y => y.CalendarYearMonth == x.CalendarYearMonth && y.AR_StatusID == 2).Sum(y => y.NetAmount),
                                         SumCost = _Cost.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.BalanceCost),
                                         PeriodDetail = listInvoiceAccount.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).OrderByDescending(y=>y.SumNetAmount).Select(y => y)
                                     }),
                    CustInvoice = listInvoiceAccount.GroupBy(y => new { y.Account })
                                                    .OrderByDescending(y => y.Sum(z => z.SumNetAmount))
                                                    .Select(y => new { Account = y.Key.Account, SumNetAmount = y.Sum(z => z.SumNetAmount), SumCost = y.Sum(z => z.SumCost) }),
                    InvoiceVsPlan = new
                    {
                        PlanBudget = Plan.Sum(y => y.PlanAmount),
                        SumNetAmount = Invoice.Sum(y => y.NetAmount),
                        SumCleared = Invoice.Where(y => y.AR_StatusID == 2).Sum(y => y.NetAmount),
                        SumCost = _Cost.Sum(y => y.BalanceCost)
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

        [HttpGet("BudgetSalesCostReport/{year}")]
        public IActionResult BudgetSalesCostReport(string year)
        {
            try
            {
                string Filter1 = "", Filter2 = "", Filter3 = "";

                Filter1 = " (CDOC_YEAR%20eq%20%27" + year + "%27)";
                Filter2 = " CFISCYEAR eq " + year;
                Filter3 = " CFISCYEAR eq " + year;

                List<clsInvoiceReport> Invoice = new List<clsInvoiceReport>(fnDataSap.DashBoard_InvoiceReort("Prod", Filter1));

                var _Plan = fnDataSap.DashBoard_PlanBudget("Prod", Filter2);
                var _Cost = fnDataSap.DashBoard_GL("Prod", Filter3);

                List<clsPlanBudget> Plan = new List<clsPlanBudget>();
                if (_Plan != null)
                {
                    _Plan = new List<clsPlanBudget>(_Plan);
                }

                List<yyyyMonth> listyyyyMonth = new List<yyyyMonth>();
                for (int i = 1; i <= 12; i++)
                {
                    yyyyMonth item = new yyyyMonth();
                    DateTime date = new DateTime(Convert.ToInt32(year), i, 1);

                    item.Year = year;
                    item.Month = i.ToString().PadLeft(2, '0');
                    item.CalendarYearMonth = i.ToString().PadLeft(2, '0') + "." + year;
                    item.CalendarYearMonth_Text = date.ToString("MMMM");
                    listyyyyMonth.Add(item);
                }

                #region BudgetPeriod
                var BudgetPeriod = (from x in listyyyyMonth
                                    select new
                                    {
                                        CalendarYearMonth = x.CalendarYearMonth,
                                        BudgetCost = _Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount),
                                        MaterialCost = (_Plan.Where(y=>y.CalendarYearMonth == x.CalendarYearMonth).Sum(y=>y.PlanAmount) * Convert.ToDecimal(0.64)),
                                        DirectLaborCost = (_Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount) * Convert.ToDecimal(0.065)),
                                        OutsourceCost = (_Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount) * Convert.ToDecimal(0.049)),
                                        OverheadCost = (_Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount) * Convert.ToDecimal(0.046)),
                                        TotalCost = ((_Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount) * Convert.ToDecimal(0.64))
                                                   + (_Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount) * Convert.ToDecimal(0.065))
                                                   + (_Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount) * Convert.ToDecimal(0.049))
                                                   + (_Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount) * Convert.ToDecimal(0.046))),
                                        GrossProfit = (_Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount))
                                                        - ((_Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount) * Convert.ToDecimal(0.64))
                                                            + (_Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount) * Convert.ToDecimal(0.065))
                                                            + (_Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount) * Convert.ToDecimal(0.049))
                                                            + (_Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount) * Convert.ToDecimal(0.046))),
                                        ExpensesCost = (_Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount) * Convert.ToDecimal(0.09)),
                                        NetProfit = (_Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount))
                                                        - ((_Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount) * Convert.ToDecimal(0.64))
                                                            + (_Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount) * Convert.ToDecimal(0.065))
                                                            + (_Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount) * Convert.ToDecimal(0.049))
                                                            + (_Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount) * Convert.ToDecimal(0.046)))
                                                      - (_Plan.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.PlanAmount) * Convert.ToDecimal(0.09))
                                    }).ToList();
                #endregion

                List<string> listExpensesGL = new List<string>();
                ExpensesGL.ForEach(x => listExpensesGL.Add(x.GL_AccountID));

                #region ActualPeriod
                var ActualPeriod = (from x in listyyyyMonth
                                    select new
                                    {
                                        CalendarYearMonth = x.CalendarYearMonth,
                                        ActualAmount = Invoice.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.NetAmount),
                                        TotalCost = _Cost.Where(y=>y.GL_AccountID == "51010101" && y.CalendarYearMonth == x.CalendarYearMonth).Sum(y=>y.BalanceCost),
                                        GrossProfit = Invoice.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.NetAmount) 
                                                      - _Cost.Where(y => y.GL_AccountID == "51010101" && y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.BalanceCost),
                                        ExpensesCost = _Cost.Where(y => listExpensesGL.Contains(y.GL_AccountID) && y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.BalanceCost),
                                        //ExpensesDetail = _Cost.Where(y => listExpensesGL.Contains(y.GL_AccountID) && y.CalendarYearMonth == x.CalendarYearMonth)
                                        //                      .GroupBy(y=>new {y.GL_AccountID,y.GL_AccountText })
                                        //                      .Select(y=>new { GL_AccountID = y.Key.GL_AccountID, GL_AccountText = y.Key.GL_AccountText.Trim() , SumBalanceCost = y.Sum(z=>z.BalanceCost) }).ToList(),
                                        NetProfit = (Invoice.Where(y => y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.NetAmount)
                                                      - _Cost.Where(y => y.GL_AccountID == "51010101" && y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.BalanceCost))
                                                    - _Cost.Where(y => listExpensesGL.Contains(y.GL_AccountID) && y.CalendarYearMonth == x.CalendarYearMonth).Sum(y => y.BalanceCost)
                                    }).ToList();
                #endregion
                var data = new
                {
                    BudgetPeriod = BudgetPeriod,
                    ActualPeriod = ActualPeriod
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
