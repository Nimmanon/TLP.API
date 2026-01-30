using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.PhysicalInventory
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class PhysicalInventory_AddData : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        public PhysicalInventory_AddData(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        [HttpGet("GetMaterialData_ForTask/{Guid}/{ProductCategory}/{ProductType}")]
        public ActionResult GetMaterialData_ForTask(Guid Guid, string ProductCategory, string ProductType)
        {
            try
            {
                var q = db.AC_PhysicalInventory_Periods.Where(x => x.AuditGroupGUID == Guid).Select(x => x).FirstOrDefault();
                if (q.Status != 4)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Status Period ไม่พร้อมไช้งาน");
                }

                var taskId = db.AC_PhysicalInventory_TaskDetails.Where(x => x.AC_PhysicalInventory_PeriodId == q.Id).Select(x => x.TaskID).FirstOrDefault();

                var mat = (from x in db.DUMPDATA_SAP_MaterialDatas
                           where x.ProductCatId == (ProductCategory + "-" + ProductType)
                           select new AC_PhysicalInventory_TaskDetail
                           {
                               AC_PhysicalInventory_PeriodId = q.Id,
                               TaskID = taskId,
                               ResponsibleEmployeeID = "",
                               ProductCategoryID = x.ProductCatId,
                               StdPacking = 0,
                               ProductID = x.ProductId,
                               ProductDescription = x.ProductName,
                               ZeroQuantityIndicator = false,
                               CountedQuantity = 0,
                               UnitCode = x.UnitCode,
                               LogisticsUnitID = "",
                               LogisticsUnitQuantity = 0,
                               RestrictedQuantityIndicator = false,
                               InspectionQuantityIndicator = false,
                               SerialID = "",
                               SerialNumberDeleteIndicator = false,
                               AddData = true
                           }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(mat);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("GetLocationRelate/{Guid}")]
        public ActionResult GetLocationRelate(Guid Guid)
        {
            try
            {
                var q = db.AC_PhysicalInventory_RelateLocations.Where(x => x.AC_PhysicalInventory_Period.AuditGroupGUID == Guid && x.InUse == true).Select(x => new { LogisticsAreaID = x.LogisticsAreaID }).ToList().OrderBy(x => x.LogisticsAreaID);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("AddNew_Task")]
        public ActionResult AddNew_Task(AC_PhysicalInventory_TaskDetail Add)
        {
            try
            {
                var chkStatus = db.AC_PhysicalInventory_Periods.Where(x => x.Id == Add.AC_PhysicalInventory_PeriodId).Select(x => new { AuditGroupGUID = x.AuditGroupGUID , Status = x.Status }).FirstOrDefault();

                if (chkStatus.Status != 4)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Status Period ไม่พร้อมไช้งาน");
                }

                if (Add.AC_PhysicalInventory_Counters.Count != 1)
                {
                    Response.StatusCode = StatusCodes.Status404NotFound;
                    return new JsonResult("ไม่มีค่าจำนวนนับ !");
                }
                else
                {
                    foreach (var item in Add.AC_PhysicalInventory_Counters)
                    {
                        if (item.CountedQuantity == 0)
                        {
                            Response.StatusCode = StatusCodes.Status404NotFound;
                            return new JsonResult("ต่าจำนวนนับต้องไม่เท่ากับ 0 !");
                        }                       
                    }
                }
                if (Add.LogisticsAreaID == null || Add.LogisticsAreaID =="")
                {
                    Response.StatusCode = StatusCodes.Status404NotFound;
                    return new JsonResult("ไม่ได้ระบุ LogisticsAreaID !");
                }
                else
                {
                    var chk = db.AC_PhysicalInventory_RelateLocations.Where(x => x.AC_PhysicalInventory_PeriodId == Add.AC_PhysicalInventory_PeriodId && x.LogisticsAreaID == Add.LogisticsAreaID && x.InUse == true).FirstOrDefault();
                    if (chk == null)
                    {
                        Response.StatusCode = StatusCodes.Status404NotFound;
                        return new JsonResult("ไม่ได้พบ LogisticsAreaID ที่เลือก ! : " + Add.LogisticsAreaID);
                    }
                }

                DateTime now = DateTime.Now;               

                var newItemID = db.AC_PhysicalInventory_TaskDetails.Where(x => x.TaskID == Add.TaskID).Max(x => x.ItemID) + 1;      

                Add.ItemID = newItemID;
                Add.AddData = true;
                foreach (var item in Add.AC_PhysicalInventory_Counters)
                {
                    item.CountedDate = now;
                }               

                db.AC_PhysicalInventory_TaskDetails.AddRange(Add);
                db.SaveChanges();
                
                var newIdetifiedStockID = now.Year.ToString().PadLeft(4, '0') + now.Month.ToString().PadLeft(2, '0') + now.Day.ToString().PadLeft(2, '0') + "-PI-" + Add.Id;

                Add.IdentifiedStockID = newIdetifiedStockID;

                db.Update(Add);
                db.SaveChanges();

                if (Add.AC_PhysicalInventory_Counters.Count > 0)
                {
                    Guid AuditGroupGUID = chkStatus.AuditGroupGUID; ;
                    Int64 Id = 0;

                    foreach (var item in Add.AC_PhysicalInventory_Counters)
                    {
                        Response.StatusCode = StatusCodes.Status200OK;                        
                        Id = item.Id;
                    }

                    var data = new { AuditGroupGUID = AuditGroupGUID, Id = Id };
                    return new JsonResult(data);
                }
                else
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(null);
                }              
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpDelete("Delete_AddNew/{Guid}/{Id}")]
        public ActionResult Delete_AddNew(Guid Guid, Int64 Id)
        {
            try
            {            
                var delete = db.AC_PhysicalInventory_TaskDetails.Where(x => x.Id == Id && x.AC_PhysicalInventory_Period.AuditGroupGUID == Guid && x.AddData == true ).Select(x => x).FirstOrDefault();
                if (delete == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบรายการที่ต้องการลบ !!!");
                }
                else
                {
                    var chkStatus = db.AC_PhysicalInventory_Periods.Where(x => x.Id == delete.AC_PhysicalInventory_PeriodId).Select(x => x.Status).FirstOrDefault();

                    if (chkStatus != 4)
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult("Status Period ไม่พร้อมไช้งาน");
                    }
                }

                db.Remove(delete);
                db.SaveChanges();

                return StatusCode(200);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

    }
}
