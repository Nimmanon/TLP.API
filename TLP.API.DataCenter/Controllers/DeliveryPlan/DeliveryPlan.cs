using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.DeliveryPlan
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class DeliveryPlan : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public DeliveryPlan(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpGet("Overview/{fDate}")]
        public ActionResult GetDeliveryPlan(string fDate)
        {
            try
            {
                string[] _fdateStr = fDate.Replace("%2F", "/").Split("/");

                DateTime _fDate = new DateTime(Convert.ToInt32(_fdateStr[2]), Convert.ToInt32(_fdateStr[1]), Convert.ToInt32(_fdateStr[0]));

                var q = (from x in db.PN_DeliveryPlans
                         join y in db.DUMPDATA_SAP_Accounts on x.CUST equals y.AccountId into aa
                         from a1 in aa.DefaultIfEmpty()
                         where x.DLVDATE == _fDate 
                         select new
                         {
                             accountID = x.CUST,
                             cust = (a1 != null ? a1.ShortName : ""),
                             dlvdate = x.DLVDATE,
                             period = x.PERIOD,
                             request = x.REQUEST,
                             calQty = (from cal  in x.PN_DeliveryPlanPairInvoices
                                       where cal.PN_DeliveryPlanID == x.ID && cal.PN_DeliveryPlanCalID != null
                                       select new { INVOICEQTY = cal.INVOICEQTY }).Sum(cal => cal.INVOICEQTY),
                             invQty = (from cal in x.PN_DeliveryPlanPairInvoices
                                       where cal.PN_DeliveryPlanID == x.ID && cal.PN_DeliveryPlanCalID == null
                                       select new { INVOICEQTY = cal.INVOICEQTY }).Sum(cal => cal.INVOICEQTY),
                             tagQty = (from cal in x.PN_DeliveryPlanPairTags
                                       where cal.PN_DeliveryPlanID == x.ID && cal.PN_DeliveryPlanCalID == null
                                       select new { PACKQTY = cal.PACKQTY }).Sum(cal => cal.PACKQTY)
                         }).ToList();

                var sumPeriod = q.GroupBy(x => new { x.accountID, x.cust, x.dlvdate })
                                 .Select(x=> new 
                                 {
                                     accountID = x.Key.accountID,
                                     cust = x.Key.cust,
                                     dlvdate = x.Key.dlvdate,
                                     request1 = x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "1").Sum(y => y.request),
                                     remain1 = (x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "1").Sum(y => y.request) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "1").Sum(y => y.calQty)),
                                     balance_inv1 = (x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "1").Sum(y => y.request) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "1").Sum(y => y.calQty) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "1").Sum(y => y.invQty)),
                                     balance_tag1 = (x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "1").Sum(y => y.request) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "1").Sum(y => y.calQty) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "1").Sum(y => y.tagQty)),

                                     request2 = x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "2").Sum(y => y.request),
                                     remain2 = (x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "2").Sum(y => y.request) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "2").Sum(y => y.calQty)),
                                     balance_inv2 = (x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "2").Sum(y => y.request) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "2").Sum(y => y.calQty) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "2").Sum(y => y.invQty)),
                                     balance_tag2 = (x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "2").Sum(y => y.request) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "2").Sum(y => y.calQty) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "2").Sum(y => y.tagQty)),

                                     request3 = x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "3").Sum(y => y.request),
                                     remain3 = (x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "3").Sum(y => y.request) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "3").Sum(y => y.calQty)),
                                     balance_inv3 = (x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "3").Sum(y => y.request) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "3").Sum(y => y.calQty) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "3").Sum(y => y.invQty)),
                                     balance_tag3 = (x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "3").Sum(y => y.request) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "3").Sum(y => y.calQty) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "3").Sum(y => y.tagQty)),

                                     request4 = x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "4").Sum(y => y.request),
                                     remain4 = (x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "4").Sum(y => y.request) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "4").Sum(y => y.calQty)),
                                     balance_inv4 = (x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "4").Sum(y => y.request) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "4").Sum(y => y.calQty) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "4").Sum(y => y.invQty)),
                                     balance_tag4 = (x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "4").Sum(y => y.request) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "4").Sum(y => y.calQty) - x.Where(y => y.dlvdate == x.Key.dlvdate && y.period == "4").Sum(y => y.tagQty))
                                 }).ToList();

                return new JsonResult(sumPeriod);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("ForCust/{fDate}/{accountID}/{period}")]
        public ActionResult GetDeliveryPlanForCust(string fDate, string accountID, string period)
        {
            try
            {
                string[] _fdateStr = fDate.Replace("%2F", "/").Split("/");

                DateTime _fDate = new DateTime(Convert.ToInt32(_fdateStr[2]), Convert.ToInt32(_fdateStr[1]), Convert.ToInt32(_fdateStr[0]));

                var q = (from x in db.PN_DeliveryPlans
                         where x.DLVDATE == _fDate && x.CUST == accountID && x.PERIOD == period
                         select new
                         {                           
                             line = x.LINE,
                             request = x.REQUEST,
                             remain = (x.REQUEST - (x.CUST == "C10001" ? (from cal in x.PN_DeliveryPlanPairInvoices
                                                                          where cal.PN_DeliveryPlanID == x.ID && cal.PN_DeliveryPlanCalID != null
                                                                          select new { INVOICEQTY = cal.INVOICEQTY }).Sum(cal => cal.INVOICEQTY) :
                                                                        (from cal in x.PN_DeliveryPlanPairTags
                                                                         where cal.PN_DeliveryPlanID == x.ID && cal.PN_DeliveryPlanCalID == null
                                                                         select new { PACKQTY = cal.PACKQTY }).Sum(cal => cal.PACKQTY)))
                         }).ToList();

                var data = q.GroupBy(g => g.line)
                           .Select(g => new
                           {
                               line = g.Key,
                               request = g.Sum(x => x.request),
                               remain = g.Sum(x => x.remain)
                           }).ToList();

                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("ForLine/{fDate}/{accountID}/{period}/{line}")]
        public ActionResult GetDeliveryPlanForLine(string fDate,string accountID, string period, string line)
        {
            try
            {
                string[] _fdateStr = fDate.Replace("%2F", "/").Split("/");

                DateTime _fDate = new DateTime(Convert.ToInt32(_fdateStr[2]), Convert.ToInt32(_fdateStr[1]), Convert.ToInt32(_fdateStr[0]));

                var q = (from x in db.PN_DeliveryPlans
                         join y in db.DUMPDATA_SAP_ProductDatas on x.ITEMID equals y.ProductId into aa
                         from a1 in aa.DefaultIfEmpty()
                         where x.DLVDATE == _fDate && x.CUST == accountID && x.PERIOD == period && x.LINE == line
                         select new
                         {
                            id = x.ID,
                            cust =x.CUST,
                            line = x.LINE,
                            seq = x.SEQ,
                            po = x.PO,
                            product = x.ITEMID,
                            productname = (a1 != null ? a1.ProductName : ""),
                            request = x.REQUEST,
                            remain = (x.REQUEST - (x.CUST == "C10001" ? (from cal in x.PN_DeliveryPlanPairInvoices
                                                                         where cal.PN_DeliveryPlanID == x.ID && cal.PN_DeliveryPlanCalID != null
                                                                         select new { INVOICEQTY = cal.INVOICEQTY }).Sum(cal => cal.INVOICEQTY) :
                                                                        (from cal in x.PN_DeliveryPlanPairTags
                                                                         where cal.PN_DeliveryPlanID == x.ID && cal.PN_DeliveryPlanCalID == null
                                                                         select new { PACKQTY = cal.PACKQTY }).Sum(cal => cal.PACKQTY))),
                             wait_inv = (from cal in x.PN_DeliveryPlanPairInvoices
                                         where cal.PN_DeliveryPlanID == x.ID && cal.PN_DeliveryPlanCalID == null
                                         select new { INVOICEQTY = cal.INVOICEQTY }).Sum(cal => cal.INVOICEQTY),
                             wait_tag = (from cal in x.PN_DeliveryPlanPairTags
                                         where cal.PN_DeliveryPlanID == x.ID && cal.PN_DeliveryPlanCalID == null
                                         select new { PACKQTY = cal.PACKQTY }).Sum(cal => cal.PACKQTY),
                             inv_detail = (from z in db.PN_DeliveryPlanPairInvoices
                                           where z.PN_DeliveryPlanID == x.ID
                                           select new
                                           {
                                               id = z.ID,
                                               invreff = z.INVOICEREFF,
                                               invqty = z.INVOICEQTY,
                                               calreff = z.PN_DeliveryPlanCalID,
                                               createby = z.CREATE_USER,
                                               createdate = z.CREATE_DATE
                                           }).ToList()
                         }).ToList();

                //var lineGroup = q.GroupBy(x => x.line)
                //                 .Select(x => 
                //                            new {
                //                                    line = x.Key,
                //                                    detail = (from y in q
                //                                              where y.line == x.Key
                //                                              select new 
                //                                              {
                //                                                  id = y.id,
                //                                                  line = y.line,
                //                                                  seq = y.seq,
                //                                                  po = y.po,
                //                                                  product = y.product,
                //                                                  request = y.request,
                //                                                  remain = y.remain,
                //                                                  wait_inv = y.wait_inv,
                //                                                  wait_tag = y.wait_tag,
                //                                                  inv_detail = (from z in db.PN_DeliveryPlanPairInvoices
                //                                                                where z.PN_DeliveryPlanID == y.id
                //                                                                select new
                //                                                                {
                //                                                                    id = z.ID,
                //                                                                    invreff = z.INVOICEREFF,
                //                                                                    invqty = z.INVOICEQTY,
                //                                                                    calreff = z.PN_DeliveryPlanCalID,
                //                                                                    createby = z.CREATE_USER,
                //                                                                    createdate = z.CREATE_DATE
                //                                                                })
                //                                              })                                         
                //                                }).ToList();

                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("ShiftTo")]
        public ActionResult ShiftTo(PN_DeliveryPlan plan)
        {
            try
            {
                DateTime now = DateTime.Now;

                var chk = (from x in db.PN_DeliveryPlans
                         where x.ID == plan.ID
                         select new
                         {
                             id = x.ID,
                             request = x.REQUEST,
                             wait_inv = (from cal in x.PN_DeliveryPlanPairInvoices
                                         where cal.PN_DeliveryPlanID == x.ID && cal.PN_DeliveryPlanCalID == null
                                         select new { INVOICEQTY = cal.INVOICEQTY }).Sum(cal => cal.INVOICEQTY),
                             wait_tag = (from cal in x.PN_DeliveryPlanPairTags
                                         where cal.PN_DeliveryPlanID == x.ID && cal.PN_DeliveryPlanCalID == null
                                         select new { PACKQTY = cal.PACKQTY }).Sum(cal => cal.PACKQTY)
                         }).FirstOrDefault();

                if (plan.REQUEST > chk.request)
                {
                    Response.StatusCode = StatusCodes.Status500InternalServerError;
                    return new JsonResult("error" + Environment.NewLine + "ยอดเปลี่ยนเกินรายการเดิม !!!");
                }
                else if (chk.wait_inv != 0 || chk.wait_tag != 0)
                {
                    Response.StatusCode = StatusCodes.Status500InternalServerError;
                    return new JsonResult("error" + Environment.NewLine + "เกิด Transection ในระบบไม่สามารถเลื่อนการส่งได้ !!!");
                }
                else
                {
                    // Update Statement
                    var update = (from x in db.PN_DeliveryPlans
                                  where x.ID == plan.ID
                                  select x).FirstOrDefault();
                    if (update != null)
                    {
                        update.REQUEST = (update.REQUEST - plan.REQUEST);
                    }
                    plan.ID = 0;
                    plan.CREATE_USER = "System";
                    plan.CREATE_DATE = now;
                    plan.SPLIT_ID = update.ID;
                    plan.SPLIT_STATUS = true;
                    plan.SPLIT_REMARK = "เลื่อนมาจากวันที่ : " + String.Format("{0:dd/MM/yyyy}", update.DLVDATE) + ", รอบ : " + (update.PERIOD == "1" ? "เช้า" : update.PERIOD == "2" ? "บ่าย" : update.PERIOD == "3" ? "เย็น" : update.PERIOD == "4" ? "ดึก" : "");
                    db.PN_DeliveryPlans.Add(plan);

                    db.SaveChanges();

                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult("Success");
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
          
        }
    }
}
