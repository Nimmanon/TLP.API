using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.DeliveryPlan
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class PlanRelateInvoice : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;

        public PlanRelateInvoice(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        [HttpGet("Get_CustomerInvoice_Header/{AccountId}/{fDate}")]
        public IActionResult Get_CustomerInvoice_Header(string AccountId, string fDate)
        {
            try
            {
                List<clsCustInvoice_Header> custHeader = fnDataSap.Get_CustomerInvoice_Header("Prod", AccountId, fDate, fDate);
                if (custHeader == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(null);
                }

                var q = (from x in custHeader
                         select new clsCustInvoice_Header
                         {
                             AccountID = x.AccountID,
                             AccountName = x.AccountName,
                             BillType = x.BillType,
                             InvoiceID = x.InvoiceID,
                             InvoiceDate = x.InvoiceDate,
                             DueDate = x.DueDate,
                             PaymentTerms = x.PaymentTerms,
                             AX_Reff = x.AX_Reff,
                             ShowText = x.ShowText
                         }).ToList().OrderBy(x => x.InvoiceDate).ThenBy(x => x.InvoiceID);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }


        //[HttpPost("PairInvoices_Manual")]
        //public ActionResult PairInvoices_Manual(PN_DeliveryPlanPairInvoice pairInvoices)
        //{
        //    try
        //    {
        //        DateTime now = DateTime.Now;
        //        pairInvoices.CREATE_DATE = now;
        //        pairInvoices.CREATE_USER = "System";

        //        db.AC_PhysicalInventory_Counters.Add(calCounter);
        //        db.SaveChanges();

        //        var data = new { AuditGroupGUID = q.AuditGroupGUID, Id = calCounter.Id };

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
        //    }
        //}
    }
}
