using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.CrimpingTmpStock
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class CrimpingTmpStock : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public CrimpingTmpStock(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpGet("Get_ProductionOrderByTaskID/{TaskID}")]
        public IActionResult Get_ProductionOrderByTaskID(Int64 TaskID)
        {
            try
            {
                var prodID = db.DUMPDATA_SAP_ProductionResourceReportingPoints.Where(x => x.TaskID == TaskID).Select(x => x).FirstOrDefault();

                if (prodID == null ) return null;

                var productionHeader = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => x.ProductionOrderID == prodID.ProductionOrderID).Select(x => x).ToList();

                if (productionHeader[0].MainOrder == true)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Production ID : " + prodID + " เป็น Order ประกอบ");
                }

                var locationPoint = db.PD_Crimping_TmpStock_ChangeLogs.Where(x => x.ProductionOrderID == prodID.ProductionOrderID).OrderByDescending(x=>x.ChangeDate).Select(x => x).FirstOrDefault();

                var tmpRecieve = db.PD_Crimping_TmpStocks.Where(x => x.ProductionOrderID == prodID.ProductionOrderID).GroupBy(x => x.TaskID).Select(x => new { TaskID = x.Key, MaxRevieveDate = x.Max(y => y.RevieveDate) }).ToList();

                var listLocation = db.PD_Crimping_TmpStock_Locations.Select(x => x).ToList();
               
                var reportingPoints = db.DUMPDATA_SAP_ProductionResourceReportingPoints.Where(x => x.ProductionOrderID == prodID.ProductionOrderID).Select(x => x).OrderBy(x=>x.TaskID).ToList();

                var materialConfirms = db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.Where(x => x.ProductionOrderID == prodID.ProductionOrderID).Select(x => x).ToList();

                var data = (from x in productionHeader
                            select new
                            {
                                SaveStock = (x.ProductionOrderStatusID >= 4 || x.OpenQty == 0 ? false : true),
                                ProductionOrderStatus = (x.ProductionOrderStatusID >= 4 || x.OpenQty == 0 ? "สิ้นสุดกระบวนการ" : "อยู่ในกระบวนการ"),
                                ProductionOrderID = x.ProductionOrderID,
                                KeyRef = x.WO,
                                ProductID = x.ProductID,
                                ProductName = x.ProductText,
                                OrderPlan = x.PlanedQty,
                                FullFill = x.FullfillQty,
                                OpenQty = x.OpenQty,
                                StatusOfOrder = (locationPoint == null ? null : (int?)locationPoint.StatusOfOrder),
                                Zone = (locationPoint == null ? null : locationPoint.Zone),
                                Location = (locationPoint == null ? null : locationPoint.Location),
                                TaskDetail = (from y in reportingPoints
                                              join z in tmpRecieve on y.TaskID equals z.TaskID into z1
                                              from zz in z1.DefaultIfEmpty()
                                              select new
                                              {
                                                  CurrentTask = (y.TaskID == TaskID ? true : false),
                                                  productionOrderID = x.ProductionOrderID,
                                                  TaskID = y.TaskID,
                                                  OperationID = y.OperationID,
                                                  ResourceID = y.ResourceID,
                                                  PlannedQty = y.PlannedQuantity,
                                                  TotalConfirm = y.TotalConfirmedYield,
                                                  OpenQty = y.OpenQuantity,
                                                  LastRecieve = (zz == null ? null : (DateTime?)zz.MaxRevieveDate),
                                                  MaterialConfirms = materialConfirms.Where(a => a.TaskID == y.TaskID).Select(a =>
                                                  new {
                                                      InputProductID = a.InputProductID,
                                                      InputProductText = a.InputProductText,
                                                      IdentifiedStockID = a.IdentifiedStockID,
                                                      PlannedQuantity = a.PlannedQuantity,
                                                      TotalConfirmedQuantity = a.TotalConfirmedQuantity,
                                                      OpenQuantity = a.OpenQuantity
                                                  })
                                              }).ToList(),
                                ListLocation = (locationPoint == null && x.ProductionOrderStatusID < 4 ? listLocation : null)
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


        public class clsRecieve
        {
            public RecieveLog data_RecieveLog { get; set; }
            public ChangeLog data_ChangeLog { get; set; }
        }
        public class RecieveLog
        {
            public Int64 ProductionOrderID { get; set; }
            public Int64 TaskID { get; set; }
            public string OperationID { get; set; }
            public string RevieveBy { get; set; }
        }
        public class ChangeLog
        {
            public Int64 ProductionOrderID { get; set; }
            public string Zone { get; set; }
            public string Location { get; set; }
            public Int32 StatusOfOrder { get; set; }
        }

        [HttpPost("RecieveCrimpingStock")]
        public ActionResult RecieveCrimpingStock(clsRecieve dataRecieve)
        {
            try
            {
                if (dataRecieve.data_RecieveLog == null)
                {
                    Response.StatusCode = StatusCodes.Status500InternalServerError;
                    return new JsonResult("ข้อมูลสำหรับบันทึกไม่ถูกต้อง !!!");
                }

                DateTime now = DateTime.Now;

                PD_Crimping_TmpStock RecieveLog = new PD_Crimping_TmpStock();
                RecieveLog.ProductionOrderID = dataRecieve.data_RecieveLog.ProductionOrderID;
                RecieveLog.TaskID = dataRecieve.data_RecieveLog.TaskID;
                RecieveLog.OperationID = dataRecieve.data_RecieveLog.OperationID;
                RecieveLog.RevieveDate = now;
                RecieveLog.RevieveBy = dataRecieve.data_RecieveLog.RevieveBy;
                db.PD_Crimping_TmpStocks.Add(RecieveLog);

                PD_Crimping_TmpStock_ChangeLog ChangeLog = new PD_Crimping_TmpStock_ChangeLog();
                if (dataRecieve.data_ChangeLog.ProductionOrderID != 0)
                {
                    ChangeLog.ProductionOrderID = dataRecieve.data_ChangeLog.ProductionOrderID;
                    ChangeLog.Zone = dataRecieve.data_ChangeLog.Zone;
                    ChangeLog.Location = dataRecieve.data_ChangeLog.Location;
                    ChangeLog.ChangeDate = now;
                    ChangeLog.StatusOfOrder = dataRecieve.data_ChangeLog.StatusOfOrder;
                    db.PD_Crimping_TmpStock_ChangeLogs.Add(ChangeLog);
                }

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("Get_TmpStockLocation")]
        public IActionResult Get_TmpStockLocation()
        {
            try
            {
                DateTime now = DateTime.Now;

                var data = (from x in db.PD_Crimping_TmpStock_ChangeLogs.GroupBy(x => x.ProductionOrderID).Select(x => new { ProductionOrderID = x.Key, Id = x.Max(x => x.Id) })
                            join y in db.PD_Crimping_TmpStock_ChangeLogs on new { x.ProductionOrderID, x.Id } equals new { y.ProductionOrderID, y.Id } into y1
                            from yy in y1.DefaultIfEmpty()
                            join z in db.DUMPDATA_SAP_ProductionOrderHeaders on x.ProductionOrderID equals z.ProductionOrderID into z1
                            from zz in z1.DefaultIfEmpty()
                            join a in db.PD_Crimping_TmpStocks.GroupBy(ax => ax.ProductionOrderID).Select(ax => new { ProductionOrderID = ax.Key, MinRevieveDate = ax.Min(ax => ax.RevieveDate), MaxRevieveDate = ax.Max(ax => ax.RevieveDate) }) on x.ProductionOrderID equals a.ProductionOrderID into a1
                            from aa in a1.DefaultIfEmpty()
                            where (zz.ProductionOrderStatusID <= 4 && zz.OpenQty > 0)
                            select new
                            {
                                Zone = yy.Zone,
                                Location = yy.Location,
                                ProductionOrderID = x.ProductionOrderID
                            }).ToList();


                var loc = db.PD_Crimping_TmpStock_Locations.Select(x => x).ToList();
                var locGroup = loc.GroupBy(x => x.Zone).Select(x => new 
                {
                    Zone = x.Key,
                    listLocation = loc.Where(y=>y.Zone == x.Key).Select(y=> new { Location = y.Location , CountOrder = data.Where(z=>z.Zone == x.Key && z.Location == y.Location).Count() })
                }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(locGroup);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("Get_TmpStockLocationByOrderID/{OrderID}")]
        public IActionResult Get_TmpStockLocationByOrderID(Int64 OrderID)
        {
            try
            {
                DateTime now = DateTime.Now;

                var data = (from x in db.PD_Crimping_TmpStock_ChangeLogs.GroupBy(x => x.ProductionOrderID).Select(x => new { ProductionOrderID = x.Key, Id = x.Max(x => x.Id) })
                            join y in db.PD_Crimping_TmpStock_ChangeLogs on new { x.ProductionOrderID, x.Id } equals new { y.ProductionOrderID, y.Id } into y1
                            from yy in y1.DefaultIfEmpty()
                            join z in db.DUMPDATA_SAP_ProductionOrderHeaders on x.ProductionOrderID equals z.ProductionOrderID into z1
                            from zz in z1.DefaultIfEmpty()
                            join a in db.PD_Crimping_TmpStocks.GroupBy(ax => ax.ProductionOrderID).Select(ax => new { ProductionOrderID = ax.Key, MinRevieveDate = ax.Min(ax => ax.RevieveDate), MaxRevieveDate = ax.Max(ax => ax.RevieveDate) }) on x.ProductionOrderID equals a.ProductionOrderID into a1
                            from aa in a1.DefaultIfEmpty()
                            where /*(zz.ProductionOrderStatusID <= 4 && zz.OpenQty > 0) && */zz.ProductionOrderID == OrderID
                            select new
                            {
                                ProductionOrderStatusID = zz.ProductionOrderStatusID,
                                OpenQty = zz.OpenQty,
                                Zone = yy.Zone,
                                Location = yy.Location,
                                ProductionOrderID = x.ProductionOrderID
                            }).FirstOrDefault();

                if (data == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบ Order นี้ !!!");
                }

                if (data.ProductionOrderStatusID > 4 || data.OpenQty == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Order นี้สิ้นสุดกระบวนการ !!!");
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("Get_TmpStock/{Zone}/{Location}")]
        public IActionResult Get_TmpStock(string Zone , string Location)
        {
            DateTime now = DateTime.Now;

            try
            {
                var data = (from x in db.PD_Crimping_TmpStock_ChangeLogs.GroupBy(x=>x.ProductionOrderID).Select(x=>new { ProductionOrderID = x.Key , Id = x.Max(x=>x.Id)})
                            join y in db.PD_Crimping_TmpStock_ChangeLogs on new { x.ProductionOrderID  , x.Id } equals new { y.ProductionOrderID  , y.Id  } into y1
                            from yy in y1.DefaultIfEmpty()
                            join z in db.DUMPDATA_SAP_ProductionOrderHeaders on  x.ProductionOrderID equals z.ProductionOrderID into z1
                            from zz in z1.DefaultIfEmpty()
                            join a in db.PD_Crimping_TmpStocks.GroupBy(ax => ax.ProductionOrderID).Select(ax => new { ProductionOrderID = ax.Key, MinRevieveDate = ax.Min(ax => ax.RevieveDate), MaxRevieveDate = ax.Max(ax => ax.RevieveDate) }) on x.ProductionOrderID equals a.ProductionOrderID into a1
                            from aa in a1.DefaultIfEmpty()
                            where yy.Zone == Zone && yy.Location == Location && ( zz.ProductionOrderStatusID <= 4 && zz.OpenQty > 0 )
                            select new
                            {
                                ProductionOrderID = x.ProductionOrderID,
                                ProductName = (zz == null ? null : zz.ProductText),
                                PlanedQty = (zz == null ? null : (decimal?)zz.PlanedQty),
                                OpenQty = (zz == null ? null : (decimal?)zz.OpenQty),
                                StockAgeing = (now - (aa == null ? now : aa.MinRevieveDate)).TotalDays,
                                MinRevieveDate = (aa == null ? null : (DateTime?)aa.MinRevieveDate),
                                MaxRevieveDate = (aa == null ? null : (DateTime?)aa.MaxRevieveDate),
                                StatusOfOrderName = (yy == null ? null : (yy.StatusOfOrder == 1 ? "รอจับชุด" : yy.StatusOfOrder == 2 ? "รอ Tube" : yy.StatusOfOrder == 3 ? "ติด สายไฟ" : yy.StatusOfOrder == 4 ? "ติด Terminal" : "") )  // 1 = รอจับชุด  , 2 = รอ Tube , 3 = ติด สายไฟ , 4 = ติด Terminal
                            }).ToList().OrderByDescending(x=>x.StockAgeing);


                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("Get_ProductionOrderDetailByOrderID/{OrderID}")]
        public IActionResult Get_ProductionOrderDetailByOrderID(Int64 OrderID)
        {
            try
            {
                var reportingPoints = db.DUMPDATA_SAP_ProductionResourceReportingPoints.Where(x => x.ProductionOrderID == OrderID).Select(x => x).OrderBy(x => x.TaskID).ToList();
                if (reportingPoints == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return null;
                }

                var tmpRecieve = db.PD_Crimping_TmpStocks.Where(x => x.ProductionOrderID == OrderID).GroupBy(x => x.TaskID).Select(x => new { TaskID = x.Key, MaxRevieveDate = x.Max(y => y.RevieveDate) }).ToList();

                var materialConfirms = db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.Where(x => x.ProductionOrderID == OrderID).Select(x => x).ToList();

                var data = (from x in reportingPoints
                            join y in tmpRecieve on x.TaskID equals y.TaskID into y1
                            from yy in y1.DefaultIfEmpty()
                            select new
                            {
                                TaskID = x.TaskID,
                                OperationID = x.OperationID,
                                ResourceID = x.ResourceID,
                                PlannedQty = x.PlannedQuantity,
                                TotalConfirm = x.TotalConfirmedYield,
                                OpenQty = x.OpenQuantity,
                                LastRecieve = (yy == null ? null : (DateTime?)yy.MaxRevieveDate),
                                MaterialConfirms = materialConfirms.Where(z=>z.TaskID == x.TaskID).Select(z=> 
                                new { 
                                        InputProductID = z.InputProductID, 
                                        InputProductText=z.InputProductText, 
                                        IdentifiedStockID=z.IdentifiedStockID, 
                                        PlannedQuantity= z.PlannedQuantity, 
                                        TotalConfirmedQuantity = z.TotalConfirmedQuantity, 
                                        OpenQuantity=z.OpenQuantity 
                                })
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

    }
}
