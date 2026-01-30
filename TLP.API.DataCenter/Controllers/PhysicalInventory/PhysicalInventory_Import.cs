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
    public class PhysicalInventory_Import : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public PhysicalInventory_Import(dbDataCenter_Context db)
        {
            this.db = db;

        }

        [HttpPost("ImportPeriod")]
        public ActionResult ImportPeriod(List<AC_PhysicalInventory_Period> list)
        {
            try
            {
                //DateTime now = DateTime.Now;
                //list.ForEach(x => { x.AuditGroupGUID = Guid.NewGuid(); x.Status = 1; x.ImportDate = now; });

                list[0].AuditGroupGUID = Guid.NewGuid();
                list[0].Status = 1;
                list[0].ImportDate = DateTime.Now;

                foreach (var item in list[0].AC_PhysicalInventory_TaskDetails)
                {
                    item.AddData = false;
                }
                foreach (var item in list[0].AC_PhysicalInventory_RelateLocations)
                {
                    item.InUse = true;
                }

                db.AC_PhysicalInventory_Periods.AddRange(list);
                db.SaveChanges();

                return StatusCode(200);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpGet("ImportPeriod_Data")]
        public ActionResult ImportPeriod_Data()
        {
            try
            {
                var q = (from x in db.AC_PhysicalInventory_Periods
                         where x.Status == 1 || x.Status == 2
                         select new
                         {
                             Id = x.Id,
                             PeriodYear = x.PeriodYear,
                             PeriodMonth = x.PeriodMonth,
                             AuditGroupName = x.AuditGroupName,
                             Status = x.Status,
                             StatusName = (x.Status == 1 ? "Uploaded" : x.Status == 2 ? "Preparaion" : ""),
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

        [HttpDelete("ImportPeriod_Delete/{Id}")]
        public ActionResult ImportPeriod_Delete(Int64 Id)
        {
            try
            {
                var delete = db.AC_PhysicalInventory_Periods.Where(x => x.Id == Id && (x.Status == 1 || x.Status == 2)).Select(x => x).FirstOrDefault();
                if (delete == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบรายการที่ต้องการลบ !!!");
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

        [HttpPut("ImportPeriod_Start/{Id}")]
        public ActionResult ImportPeriod_Start(Int64 Id)
        {
            try
            {
                var chkStart = db.AC_PhysicalInventory_Periods.Where(x => x.Id == Id && (x.Status == 1 || x.Status == 2)).Select(x => x).FirstOrDefault();
                if (chkStart == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบรายการที่ต้องการ !!!");
                }

                chkStart.Status = 4;
                chkStart.ChangeDate = DateTime.Now;

                db.Update(chkStart);
                db.SaveChanges();

                return StatusCode(200);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        //[HttpPut("ImportPeriod_ChkPrepare")]
        //public ActionResult ImportPeriod_ChkPrepare(Int64 Id)
        //{
        //    try
        //    {
        //        var chkPrepare = db.AC_PhysicalInventory_Periods.Where(x => x.Id == Id && (x.Status == 1 || x.Status == 2)).Select(x => x).FirstOrDefault();
        //        if (chkPrepare == null)
        //        {
        //            Response.StatusCode = StatusCodes.Status400BadRequest;
        //            return new JsonResult("ไม่พบรายการที่ต้องการลบ !!!");
        //        }

        //        if (chkPrepare.Status == 1)
        //        {
        //            chkPrepare.Status = 2;
        //        }
        //        else if (chkPrepare.Status == 2)
        //        {
        //            chkPrepare.Status = 1;
        //        }

        //        chkPrepare.ChangeDate = DateTime.Now;

        //        db.Update(chkPrepare);
        //        db.SaveChanges();

        //        return StatusCode(200);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
        //    }
        //}

        //[HttpPost("ImportPeriod_DataFnPrepare")]
        //public ActionResult ImportPeriod_DataFnPrepare()
        //{
        //    try
        //    {
        //        DateTime now = DateTime.Now;

        //        list.ForEach(x => { x.AuditGroupGUID = Guid.NewGuid(); x.Status = 1; x.ImportDate = now; });

        //        db.AC_PhysicalInventory_Periods.AddRange(list);
        //        db.SaveChanges();

        //        return StatusCode(200);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
        //    }
        //}
    }
}
