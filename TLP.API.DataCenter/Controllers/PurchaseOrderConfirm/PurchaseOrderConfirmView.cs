using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.PurchaseOrderConfirm
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class PurchaseOrderConfirmView : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly fnDataSap fnDataSap;

        public PurchaseOrderConfirmView(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        class PurchaseOrder
        {
            public string PurchaseOrderID { get; set; }
            public int PurchaseOrderItem { get; set; }
        }

        [HttpGet("SupplierForPoRemain")]
        public IActionResult SupplierForPoRemain()
        {
            try
            {
                var Supplier = db.DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RMs
                    .GroupBy(x => new { SupplierID = x.SupplierID, SupplierName = x.SupplierName })
                    .Select(x => new { SupplierID = x.Key.SupplierID, SupplierName = x.Key.SupplierName })
                    .OrderBy(x => x.SupplierID).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Supplier);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("PoRemainMonth/{MMyyyy}/{supplierID}")]
        public IActionResult PoRemainMonth(string MMyyyy,string supplierID)
        {
            try
            {
                List<string> yyyyMMList = MMyyyy.Split('-').ToList();
                //List<DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RM> po = fnDataSap.PurchaseOrderRemain_RM("Prod");

                var po = db.DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RMs.Where(x => x.SupplierID == supplierID).ToList();
                var acc = db.DUMPDATA_SAP_Accounts.ToList();

                DateTime CurrentMonth = new DateTime(Convert.ToInt32(yyyyMMList[1]), Convert.ToInt32(yyyyMMList[0]), 1);
                DateTime NextMonth = CurrentMonth.AddMonths(1);

                List<PurchaseOrder> listPurchaseOrder = new List<PurchaseOrder>();
                listPurchaseOrder = po.GroupBy(x => new { x.PurchaseOrderID, x.PurchaseOrderItem }).Select(x => new PurchaseOrder { PurchaseOrderID = x.Key.PurchaseOrderID, PurchaseOrderItem = Convert.ToInt32(x.Key.PurchaseOrderItem) }).ToList();

                var Confirm = (from xx in db.PC_PurchaseOrder_ConfirmDeliverys.AsEnumerable()
                               join yy in listPurchaseOrder.AsEnumerable() on new { xx.PurchaseOrderID,xx.PurchaseOrderItem } equals new { yy.PurchaseOrderID,yy.PurchaseOrderItem }
                               where /*xx.ConfirmDate >= CurrentMonth &&*/ xx.RemainQty > 0 && xx.Active == true 
                               select new
                               {
                                   PurchaseOrderID = xx.PurchaseOrderID,
                                   PurchaseOrderItem = xx.PurchaseOrderItem,
                                   ConfirmDate = xx.ConfirmDate,
                                   RemainQty = xx.RemainQty,
                                   ConfirmTime = xx.ConfirmTime,
                                   Remark = xx.Remark
                               }).ToList();

                var data = new {
                    yyyyMM = yyyyMMList[1] + yyyyMMList[0],
                    Purchaseorder = (from x in po
                                     join y in acc on x.SupplierID equals y.AccountId into g1
                                     from z in g1.DefaultIfEmpty()
                                     orderby x.PurchaseOrderID ascending
                                     select new
                                     {
                                         ShotName = (z == null ? "" : z.ShortName),
                                         SupplierID = x.SupplierID,
                                         SupplierName = x.SupplierName,
                                         PurchaseOrderCreationDate = string.Format("{0:dd-MM-yyyy}", x.PurchaseOrderCreateDate),
                                         PurchaseOrderDueDate = x.PurchaseOrderDueDate,
                                         PurchaseOrderID = x.PurchaseOrderID,
                                         PurchaseOrderItem = x.PurchaseOrderItem,
                                         ProductName = x.ProductName,
                                         CategoryName = x.CategoryName,
                                         Ordered = x.OrderPlan,
                                         Delivred = x.OrderDelivered,
                                         Remain = x.OrderRemain,
                                         BeforeMonthRemain = (from xx in Confirm
                                                            where xx.ConfirmDate < CurrentMonth && xx.PurchaseOrderID == x.PurchaseOrderID && xx.PurchaseOrderItem == Convert.ToInt32(x.PurchaseOrderItem)//  && xx.Active == true
                                                            select new
                                                            {
                                                                RemainQty = xx.RemainQty
                                                            }).Sum(xx => xx.RemainQty),
                                         Confirm = (from xx in Confirm
                                                    where xx.ConfirmDate.Year == Convert.ToInt32(yyyyMMList[1]) && xx.ConfirmDate.Month == Convert.ToInt32(yyyyMMList[0])
                                                          && xx.PurchaseOrderID == x.PurchaseOrderID && xx.PurchaseOrderItem == Convert.ToInt32(x.PurchaseOrderItem) // && xx.Active == true
                                                    orderby xx.ConfirmDate
                                                    select new
                                                    {
                                                        ConfirmDate = xx.ConfirmDate,
                                                        Qty = xx.RemainQty,
                                                        Time = xx.ConfirmTime,
                                                        Remark = xx.Remark
                                                    }),
                                         NextMonthRemain = (from xx in Confirm
                                                            where xx.ConfirmDate >= NextMonth && xx.PurchaseOrderID == x.PurchaseOrderID && xx.PurchaseOrderItem == Convert.ToInt32(x.PurchaseOrderItem)//  && xx.Active == true
                                                            select new
                                                            {
                                                                RemainQty = xx.RemainQty
                                                            }).Sum(xx=>xx.RemainQty)                            
                                  })
                };

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("ConfirmViewRemain")]
        public IActionResult ConfirmViewRemain()
        {
            try
            {
                var po = db.DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RMs.ToList();
                var acc = db.DUMPDATA_SAP_Accounts.ToList();

                List<PurchaseOrder> listPurchaseOrder = new List<PurchaseOrder>();
                listPurchaseOrder = po.GroupBy(x => new { x.PurchaseOrderID, x.PurchaseOrderItem }).Select(x => new PurchaseOrder { PurchaseOrderID = x.Key.PurchaseOrderID, PurchaseOrderItem = Convert.ToInt32(x.Key.PurchaseOrderItem) }).ToList();

                var Confirm = (from xx in db.PC_PurchaseOrder_ConfirmDeliverys.AsEnumerable()
                               join yy in po.AsEnumerable() on new { xx.PurchaseOrderID, xx.PurchaseOrderItem } equals new { yy.PurchaseOrderID, yy.PurchaseOrderItem }
                               where xx.RemainQty > 0 && xx.Active == true
                               select new
                               {
                                   PurchaseOrderID = xx.PurchaseOrderID,
                                   PurchaseOrderItem = xx.PurchaseOrderItem,
                                   ConfirmDate = xx.ConfirmDate,
                                   RemainQty = xx.RemainQty,
                                   ConfirmTime = xx.ConfirmTime,
                                   Remark = xx.Remark
                               }).ToList();

                var data = (from x in Confirm
                            join y in po on new { x.PurchaseOrderID, x.PurchaseOrderItem } equals new { y.PurchaseOrderID, y.PurchaseOrderItem } into g1
                            from yy in g1.DefaultIfEmpty()
                            join z in acc on yy.SupplierID equals z.AccountId into g2
                            from zz in g2.DefaultIfEmpty()
                            select new
                            {
                                ShotName = (zz == null ? "" : zz.ShortName),
                                SupplierID = (zz == null ? "" : zz.AccountId),
                                SupplierName = (zz == null ? "" : zz.AccountName),
                                PurchaseOrderCreationDate = (yy == null ? "" : string.Format("{0:dd-MM-yyyy}", yy.PurchaseOrderCreateDate)),
                                PurchaseOrderDueDate = (yy == null ? "" : string.Format("{0:dd-MM-yyyy}", yy.PurchaseOrderDueDate)),
                                PurchaseOrderID = x.PurchaseOrderID,
                                PurchaseOrderItem = x.PurchaseOrderItem,
                                ProductName = (yy == null ? "" : yy.ProductName),
                                CategoryName = (yy == null ? "" : yy.CategoryName),
                                Ordered = (yy == null ? 0 : yy.OrderPlan),
                                Delivred = (yy == null ? 0 : yy.OrderDelivered),
                                Remain = (yy == null ? 0 : yy.OrderRemain),
                                ConfirmDate = x.ConfirmDate,
                                ConfirmRemainQty = x.RemainQty,
                                ConfirmTime = x.ConfirmTime,
                                Remark = x.Remark
                            }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("ConfirmViewHistory")]
        public IActionResult ConfirmViewHistory(string SupplierName , string ProductName)
        {
            try
            {             
                var prehistory = db.PC_PurchaseOrder_ConfirmDeliverys.Select(x=>x);

                if (!string.IsNullOrEmpty(SupplierName) || !string.IsNullOrEmpty(ProductName))
                {
                    if (!string.IsNullOrEmpty(SupplierName))
                    {
                        prehistory = prehistory.Where(x => x.SupplierName.Contains(SupplierName));
                    }
                    if (!string.IsNullOrEmpty(ProductName))
                    {
                        prehistory = prehistory.Where(x => x.ProductName.Contains(ProductName));
                    }
                }
                else
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("เลือกข้อมูลที่ต้องการค้นหา !!");
                }
              
                var history = prehistory.ToList();

                if (history.Count == 0)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(null);
                }

                var emp = db.Get_Employee.FromSqlRaw("EXEC Get_Biosoft_Employee").ToList();
                var acc = db.DUMPDATA_SAP_Accounts.ToList();

                var data = (from x in history
                            join y in acc on x.SupplierID equals y.AccountId into g1
                            from xx in g1.DefaultIfEmpty()
                            select new
                            {
                                ShotName = (xx == null ? "" : xx.ShortName),
                                SupplierID = (xx == null ? "" : xx.AccountId),
                                SupplierName = (xx == null ? "" : xx.AccountName),                              
                                PurchaseOrderID = x.PurchaseOrderID,
                                PurchaseOrderItem = x.PurchaseOrderItem,
                                ProductID = x.ProductID,
                                ProductName = x.ProductName,
                                ConfirmDate = x.ConfirmDate,
                                ConfirmTime = x.ConfirmTime,
                                ConfirmQty = x.ConfirmQty,
                                BalanceQty = x.BalanceQty,
                                RemainQty = x.RemainQty,
                                Status = (x.Status == 0 ? "Cancel Confirm" :
                                          x.Status == 1 ? "Confirm" :
                                          x.Status == 2 ? "Change Confirm" :
                                          x.Status == 3 ? "Balance Fullfill" :
                                          x.Status == 4 ? "Auto Cancel" : ""),
                                BalanceInboundText = x.BalanceInboundText,                                
                                Remark = x.Remark,
                                CreateBy = emp.Where(z=>z.Code == x.CreateBy).Select(z=>z.Name).FirstOrDefault(),
                                CreateDateTime = x.CreateDateTime,
                                ChangeBy = emp.Where(z => z.Code == x.ChangeBy).Select(z => z.Name).FirstOrDefault(),
                                ChangeDateTime = x.ChangeDateTime,
                            });

                var q = data.ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

    }
}
