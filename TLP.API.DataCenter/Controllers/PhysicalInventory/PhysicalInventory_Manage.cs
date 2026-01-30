using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.PhysicalInventory
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class PhysicalInventory_Manage : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        public PhysicalInventory_Manage(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        [HttpGet("ManageData")]
        public ActionResult ManageData()
        {
            try
            {
                var q = (from x in db.AC_PhysicalInventory_Periods
                         where x.Status == 4 || x.Status == 5 || x.Status == 6
                         select new
                         {
                             Id = x.Id,
                             AuditGroupGUID = x.AuditGroupGUID,
                             PeriodYear = x.PeriodYear,
                             PeriodMonth = x.PeriodMonth,
                             AuditGroupName = x.AuditGroupName,
                             Status = x.Status,
                             StatusName = (x.Status == 4 ? "Started" : x.Status == 5 ? "Breake" : x.Status == 6 ? "Fished" : ""),
                             ImportDate = x.ImportDate,
                             ChangeDate = x.ChangeDate,
                             Count_TaskDetail = x.AC_PhysicalInventory_TaskDetails.Count
                         }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut("ChangeStatus/{Id}/{Status}")]
        public ActionResult ChangeStatus(Int64 Id,int Status)
        {
            try
            {
                AC_PhysicalInventory_Period chkStatus = new AC_PhysicalInventory_Period();

                if (Status == 4)
                {
                    chkStatus = db.AC_PhysicalInventory_Periods.Where(x => x.Id == Id && x.Status == 5).Select(x => x).FirstOrDefault();
                }
                else if (Status == 5)
                {
                    chkStatus = db.AC_PhysicalInventory_Periods.Where(x => x.Id == Id && x.Status == 4).Select(x => x).FirstOrDefault();
                }
                else if (Status == 6)
                {
                    chkStatus = db.AC_PhysicalInventory_Periods.Where(x => x.Id == Id && (x.Status == 4 || x.Status == 5)).Select(x => x).FirstOrDefault();
                }
                else 
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Status ไม่ถูกต้อง !!!");
                }

                if (chkStatus == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบรายการที่ต้องการ !!!");
                }

                chkStatus.Status = Status;
                chkStatus.ChangeDate = DateTime.Now;

                db.Update(chkStatus);
                db.SaveChanges();

                return StatusCode(200);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpPut("Period_Cancel/{Id}")]
        public ActionResult Period_Cancel(Int64 Id)
        {
            try
            {
                var cancel = db.AC_PhysicalInventory_Periods.Where(x => x.Id == Id && (x.Status == 4 || x.Status == 5)).Select(x => x).FirstOrDefault();
                if (cancel == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบรายการที่ต้องการลบ !!!");
                }

                cancel.Status = 0;
                cancel.ChangeDate = DateTime.Now;

                db.Update(cancel);
                db.SaveChanges();

                return StatusCode(200);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpGet("ViewDataForImport/{Id}")]
        public ActionResult DataForImport(Int64 Id)
        {
            try
            {
                var pCat = fnDataSap.Static_ProductCatagory();
                var pUnit = fnDataSap.Static_Unit();

                var q = (from x in db.AC_PhysicalInventory_Periods
                         where x.Id == Id && (x.Status == 4 || x.Status == 5 || x.Status == 6)
                         select new
                         {
                             AuditGroupGUID = x.AuditGroupGUID,
                             PeriodYear = x.PeriodYear,
                             PeriodMonth = x.PeriodMonth,
                             AuditGroupName = x.AuditGroupName,
                             Status = x.Status,
                             StatusName = (x.Status == 4 ? "Started" : x.Status == 5 ? "Breake" : x.Status == 6 ? "Fished" : ""),
                             AC_PhysicalInventory_TaskDetails = (from y in x.AC_PhysicalInventory_TaskDetails                                                                 
                                                                 select new
                                                                 {
                                                                     Id = y.Id,
                                                                     TaskID = y.TaskID,
                                                                     ResponsibleEmployeeID = y.ResponsibleEmployeeID,
                                                                     ItemID = y.ItemID,
                                                                     LogisticsAreaID = y.LogisticsAreaID,
                                                                     ProductCategoryID = y.ProductCategoryID,                                                          
                                                                     StdPacking = y.StdPacking,
                                                                     ProductID = y.ProductID,
                                                                     ProductDescription = y.ProductDescription,
                                                                     CountedQuantity = y.AC_PhysicalInventory_Counters.Sum(yy => yy.CountedQuantity),
                                                                     UnitCode = y.UnitCode,
                                                                     IdentifiedStockID = y.IdentifiedStockID,
                                                                     AddData = y.AddData
                                                                 })
                         }).ToList();

                var data = (from x in q
                            select new
                            {
                                AuditGroupGUID = x.AuditGroupGUID,
                                PeriodYear = x.PeriodYear,
                                PeriodMonth = x.PeriodMonth,
                                AuditGroupName = x.AuditGroupName,
                                Status = x.Status,
                                StatusName = x.StatusName,
                                AC_PhysicalInventory_TaskDetails = (from y in x.AC_PhysicalInventory_TaskDetails
                                                                    join z in pCat on y.ProductCategoryID equals z.ProductCategoryID into aa
                                                                    from a1 in aa.DefaultIfEmpty()
                                                                    join xy in pUnit on y.UnitCode equals xy.UnitID into xyz
                                                                    from xy1 in xyz.DefaultIfEmpty()
                                                                    select new
                                                                    {
                                                                        Id = y.Id,
                                                                        /*****************************************/
                                                                        TaskID = y.TaskID,
                                                                        ResponsibleEmployeeID = y.ResponsibleEmployeeID,
                                                                        ItemID = y.ItemID,
                                                                        LogisticsAreaID = y.LogisticsAreaID,
                                                                        ProductCategoryID = y.ProductCategoryID,
                                                                        ProductCategoryName = (a1 == null ? "" : a1.ProductCategoryName),
                                                                        StdPacking = y.StdPacking,
                                                                        ProductID = y.ProductID,
                                                                        ProductDescription = y.ProductDescription,
                                                                        CountedQuantity = y.CountedQuantity,
                                                                        UnitCode = (xy1 == null ? "" : xy1.UnitName),
                                                                        IdentifiedStockID = y.IdentifiedStockID,
                                                                        AddData = y.AddData
                                                                    }).OrderBy(y => y.TaskID).ThenBy(y => y.ItemID)
                            }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("ViewLocationRelate/{Id}")]
        public ActionResult ViewLocationRelate(Int64 Id)
        {
            try
            {
                var q = db.AC_PhysicalInventory_RelateLocations.Where(x => x.AC_PhysicalInventory_PeriodId == Id).Select(x => x).ToList().OrderBy(x=>x.LogisticsAreaID);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut("LocationRelate_InUse/{Id}")]
        public ActionResult LocationRelate_InUse(Int64 Id)
        {
            try
            {
                var location = db.AC_PhysicalInventory_RelateLocations.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
                if (location == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบรายการที่ต้องการลบ !!!");
                }

                location.InUse = (location.InUse == true ? false : true);

                db.Update(location);
                db.SaveChanges();

                return StatusCode(200);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpGet("ExportForImportSAP/{Id}")]
        public ActionResult ExportForImportSAP(Int64 Id)
        {
            try
            {
                var q = (from y in db.AC_PhysicalInventory_TaskDetails
                         where y.AC_PhysicalInventory_Period.Id == Id && y.AC_PhysicalInventory_Period.Status == 6 && y.AddData == false
                         select new
                         {
                             TaskID = y.TaskID,
                             ResponsibleEmployeeID = y.ResponsibleEmployeeID,
                             ItemID = y.ItemID,
                             LogisticsAreaID = y.LogisticsAreaID,
                             ProductID = y.ProductID,
                             ProductDescription = y.ProductDescription,
                             ZeroQuantityIndicator = (y.AC_PhysicalInventory_Counters.Sum(z => z.CountedQuantity) == 0 ? true : false),
                             CountedQuantity = y.AC_PhysicalInventory_Counters.Sum(z => z.CountedQuantity),
                             UnitCode = y.UnitCode,
                             LogisticsUnitID = y.LogisticsUnitID,
                             LogisticsUnitQuantity = y.LogisticsUnitQuantity,
                             IdentifiedStockID = y.IdentifiedStockID,
                             RestrictedQuantityIndicator = y.RestrictedQuantityIndicator,
                             InspectionQuantityIndicator = y.InspectionQuantityIndicator,
                             SerialID = y.SerialID,
                             SerialNumberDeleteIndicator = y.SerialNumberDeleteIndicator
                         }).ToList().OrderBy(y => y.TaskID).ThenBy(y => y.ItemID);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        class idenError
        {
            public bool Pass { get; set; }
            public string Msg { get; set; }
        }

        [HttpPost("Generate_IdentifiedStock/{Guid}/{Id}")]
        public ActionResult Generate_IdentifiedStock(Guid Guid, Int64 Id)
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                httpClient.Timeout = TimeSpan.FromMinutes(10);

                var q = db.AC_PhysicalInventory_TaskDetails.Where(x => x.AC_PhysicalInventory_Period.AuditGroupGUID == Guid && x.AC_PhysicalInventory_Period.Id == Id && x.AddData == true).ToList();
                string msg = "";

                List<idenError> listError = new List<idenError>();

                if (q.Count > 0)
                {
                    foreach (var item in q)
                    {
                        idenError error = new idenError();

                        clsIdentifiedStock iden = new clsIdentifiedStock();
                        iden = fnDataSap.Get_First_IdentifiedStock("Prod", item.IdentifiedStockID);

                        if (iden.IdentifiedStockId == null && iden.ErrorMessage == "Identified Not Found")
                        {
                            iden = new clsIdentifiedStock();
                            iden = fnDataSap.Post_Create_IdentifiedStock("ProdService", item.ProductID, item.IdentifiedStockID);

                            if (iden.IdentifiedStockId == null)
                            {
                                error.Pass = false;
                                error.Msg = "Id : " + item.Id + " , LogisticsAreaID : " + item.LogisticsAreaID + " , ProductID : " + item.ProductID + " , IdentifiedStock : " + item.IdentifiedStockID + " [ " + iden.ErrorMessage + " ]";
                            }
                            else
                            {
                                error.Pass = true;
                                error.Msg = "Id : " + item.Id + " , LogisticsAreaID : " + item.LogisticsAreaID + " , ProductDesc : " + item.ProductDescription + " , IdentifiedStock : " + item.IdentifiedStockID + " [ " + iden.IdentifiedStockStatus + " ]";
                            }
                        }
                        else
                        {
                            if (item.ProductID != iden.ProductId)
                            {                                 
                                error.Pass = false;
                                error.Msg = "Id : " + item.Id + " , LogisticsAreaID : " + item.LogisticsAreaID + " , ProductID : " + item.ProductID + " , IdentifiedStock : " + item.IdentifiedStockID + " [ " + "มี Identified นี้แล้วถูกใช้โดย " + iden.ProductId + " ]";
                            }
                            else
                            {
                                error.Pass = true;
                                error.Msg = "Id : " + item.Id + " , LogisticsAreaID : " + item.LogisticsAreaID + " , ProductDesc : " + item.ProductDescription + " , IdentifiedStock : " + item.IdentifiedStockID + " [ " + "มี Identified นี้แล้ว" + " ]";
                                //msg = msg + (msg.Length > 0 ? Environment.NewLine : "") + "Id : " + item.Id + " , LogisticsAreaID : " + item.LogisticsAreaID + " , ProductDesc : " + item.ProductDescription + " , IdentifiedStock : " + item.IdentifiedStockID + " [ " + "มี Identified นี้แล้ว" + " ]";
                            }
                        }
                        listError.Add(error);
                    }                  
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(listError);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpGet("ExportForImportSAP_Add/{Id}")]
        public ActionResult ExportForImportSAP_Add(Int64 Id)
        {
            try
            {
                Int32 i = 0;
                var q = (from y in db.AC_PhysicalInventory_TaskDetails
                         where y.AC_PhysicalInventory_Period.Id == Id && y.AC_PhysicalInventory_Period.Status == 6 && y.AddData == true
                         select new
                         {
                             TaskID = y.TaskID,
                             ResponsibleEmployeeID = y.ResponsibleEmployeeID,
                             ItemID = y.ItemID,
                             LogisticsAreaID = y.LogisticsAreaID,
                             ProductID = y.ProductID,
                             ProductDescription = y.ProductDescription,
                             ZeroQuantityIndicator = (y.AC_PhysicalInventory_Counters.Sum(z => z.CountedQuantity) == 0 ? true : false),
                             CountedQuantity = y.AC_PhysicalInventory_Counters.Sum(z => z.CountedQuantity),
                             UnitCode = y.UnitCode,
                             LogisticsUnitID = y.LogisticsUnitID,
                             LogisticsUnitQuantity = y.LogisticsUnitQuantity,
                             IdentifiedStockID = y.IdentifiedStockID,
                             RestrictedQuantityIndicator = y.RestrictedQuantityIndicator,
                             InspectionQuantityIndicator = y.InspectionQuantityIndicator,
                             SerialID = y.SerialID,
                             SerialNumberDeleteIndicator = y.SerialNumberDeleteIndicator
                         }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }
    }
}
