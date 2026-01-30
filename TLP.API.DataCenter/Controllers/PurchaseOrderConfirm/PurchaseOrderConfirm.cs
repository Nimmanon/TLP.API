using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.PurchaseOrderConfirm
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class PurchaseOrderConfirm : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly fnDataSap fnDataSap;

        public PurchaseOrderConfirm(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        [HttpPost("InputConfirm")]
        public ActionResult InputConfirm(string ConfirmDate, string PurchaseOrderID, int PurchaseOrderLineItem, decimal ConfirmQty, string EmpID)
        {
            try
            {
                string[] strfDate = ConfirmDate.Split("/");
                DateTime _ConfirmDate = new DateTime(Convert.ToInt32(strfDate[2]), Convert.ToInt32(strfDate[1]), Convert.ToInt32(strfDate[0]), 0, 0, 0);

                var po = db.DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RMs.Where(x => x.PurchaseOrderID == PurchaseOrderID && x.PurchaseOrderItem == PurchaseOrderLineItem).Select(x => x).FirstOrDefault();

                var lastConfirm = db.PC_PurchaseOrder_ConfirmDeliverys
                                    .Where(x => x.ConfirmDate == _ConfirmDate && x.PurchaseOrderID == PurchaseOrderID && x.PurchaseOrderItem == PurchaseOrderLineItem && x.Active == true)
                                    .Select(x => x).OrderByDescending(x=>x.Id)
                                    .FirstOrDefault();

                PC_PurchaseOrder_ConfirmDelivery conf = new PC_PurchaseOrder_ConfirmDelivery();

                if (lastConfirm != null)
                {
                    lastConfirm.Active = false;
                    lastConfirm.ChangeBy = EmpID;
                    lastConfirm.ChangeDateTime = DateTime.Now;
                    lastConfirm.Status = 2;

                    if (ConfirmQty > 0)
                    {
                        conf.Status = 2;
                    }
                    else
                    {
                        conf.Status = 0;
                        conf.Active = false;
                    }
                }
                else
                {
                    conf.Status = 1;
                }

                conf.PurchaseOrderID = PurchaseOrderID;
                conf.PurchaseOrderItem = PurchaseOrderLineItem;
                conf.ConfirmDate = _ConfirmDate;
                conf.ConfirmTime = new TimeSpan();
                conf.ConfirmQty = ConfirmQty;
                conf.BalanceQty = 0;
                conf.RemainQty = ConfirmQty;
                conf.Active = true;  
                conf.CreateBy = EmpID;
                conf.CreateDateTime = DateTime.Now;
                conf.SupplierID = po.SupplierID;
                conf.SupplierName = po.SupplierName;
                conf.ProductID = po.ProductID;
                conf.ProductName = po.ProductName;

                db.PC_PurchaseOrder_ConfirmDeliverys.Add(conf);
                db.SaveChanges();

                string message = "PurchaseOrderID : " + conf.PurchaseOrderID + Environment.NewLine
                               + "PurchaseOrderItem : " + conf.PurchaseOrderItem + Environment.NewLine
                               + "ConfirmDate : " + conf.ConfirmDate.ToShortDateString() + Environment.NewLine
                               + "ConfirmQty : " + conf.ConfirmQty;

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(message);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut("EditConfirm")]
        public ActionResult EditConfirm(string ConfirmDate, string PurchaseOrderID, int PurchaseOrderLineItem, TimeSpan ConfirmTime, string Remark, string EmpID)
        {
            try
            {
                string[] strfDate = ConfirmDate.Split("/");
                DateTime _ConfirmDate = new DateTime(Convert.ToInt32(strfDate[2]), Convert.ToInt32(strfDate[1]), Convert.ToInt32(strfDate[0]), 0, 0, 0);

                var lastConfirm = db.PC_PurchaseOrder_ConfirmDeliverys
                                    .Where(x => x.ConfirmDate == _ConfirmDate && x.PurchaseOrderID == PurchaseOrderID && x.PurchaseOrderItem == PurchaseOrderLineItem && x.Active == true)
                                    .Select(x => x).OrderByDescending(x => x.Id)
                                    .FirstOrDefault();
                         
                if (lastConfirm != null)
                {
                    lastConfirm.ConfirmTime = ConfirmTime;
                    lastConfirm.Remark = Remark;
                    lastConfirm.ChangeBy = EmpID;
                    lastConfirm.ChangeDateTime = DateTime.Now;               
                }
                else
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่มียอด Confirm");
                }
                             
                db.SaveChanges();

                string message = "PurchaseOrderID : " + lastConfirm.PurchaseOrderID + Environment.NewLine
                               + "PurchaseOrderItem : " + lastConfirm.PurchaseOrderItem + Environment.NewLine
                               + "ConfirmDate : " + lastConfirm.ConfirmDate.ToShortDateString() + Environment.NewLine
                               + "ConfirmTime : " + lastConfirm.ConfirmTime.ToString() + Environment.NewLine
                               + "Remark : " + lastConfirm.Remark;

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(message);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }



    }
}
