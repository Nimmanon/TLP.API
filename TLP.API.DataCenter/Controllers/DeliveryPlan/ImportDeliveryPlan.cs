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
    public class ImportDeliveryPlan : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public ImportDeliveryPlan(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpPost("Check")]
        public ActionResult checkPlan(List<PN_DeliveryPlan> list)
        {
            try
            {
                var q = (from x in list
                         join y in db.DUMPDATA_SAP_Accounts on x.CUST equals y.AccountId into aa
                         from a1 in aa.DefaultIfEmpty()
                         join z in db.DUMPDATA_SAP_ProductDatas on x.ITEMID equals z.ProductId into bb
                         from b1 in bb.DefaultIfEmpty()
                         select new
                         {
                             CUST = x.CUST,
                             CHK_SHOTNAME = (a1 != null ? a1.ShortName : ""),
                             DLVDATE = x.DLVDATE,
                             PERIOD = x.PERIOD,
                             LINE = x.LINE,
                             SEQ = x.SEQ,
                             PO = x.PO,
                             ITEMID = x.ITEMID,
                             CHK_ITEMID = (b1 != null ? b1.ProductName : ""),
                             REQUEST = x.REQUEST,
                             REMARK = x.REMARK
                         }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpPost("Import")]
        public ActionResult ImportPlan(List<PN_DeliveryPlan> list)
        {
            try
            {
                DateTime now = DateTime.Now;

                list.ForEach(m => { m.CREATE_USER = "System"; m.CREATE_DATE = now; m.SPLIT_STATUS = false; });

                db.PN_DeliveryPlans.AddRange(list);
                db.SaveChanges();

                return StatusCode(200);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        //[HttpGet("GetDeliveryPlan/{fDate}/{CustShotName}")]
        //public ActionResult GetDeliveryPlan(string fDate, string CustShotName)
        //{
        //    try
        //    {
        //        string[] _fdateStr = fDate.Replace("%2F", "/").Split("/");

        //        DateTime _fDate = new DateTime(Convert.ToInt32(_fdateStr[2]), Convert.ToInt32(_fdateStr[1]), Convert.ToInt32(_fdateStr[0]));

        //        var q = db.PN_DeliveryPlans.Where(x => x.DLVDATE == _fDate && x.CUST == CustShotName).Select(x => x).ToList();

        //        return new JsonResult(q);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex.Message);
        //    }
        //}

        //[HttpDelete("DeleteMultipleRecord")]
        //public ActionResult DeleteMultipleRecord(List<PN_DeliveryPlan> list)
        //{
        //    try
        //    {
        //        db.PN_DeliveryPlans.RemoveRange(list);
        //        db.SaveChanges();

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult("Delete Success");
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex.Message);
        //    }

        //}
    }
}
