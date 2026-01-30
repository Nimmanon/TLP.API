using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.OutSource
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class OS_ProductRelate : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public OS_ProductRelate(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpGet("GetProductOS")]
        public IActionResult GetProductOS()
        {
            try
            {
                var q = (from x in db.DUMPDATA_SAP_ProductData_OS                                            
                         select new
                         {                             
                             ProductId = x.ProductId,
                             Cust = x.ProductCust,
                             ProductName = x.ProductName                           
                         }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("ProductRelateLine_GetByGroup/{shotName}")]
        public IActionResult ProductRelateLine_GetAll(string shotName)
        {
            try
            {
                var q = (from x in db.OS_ProductRelateLines
                         join y in db.DUMPDATA_SAP_ProductData_OS on x.ProductId equals y.ProductId into gj
                         from z in gj.DefaultIfEmpty()
                         where x.ShortName == shotName
                         select new
                         {
                             Id = x.Id,
                             ShotName = x.ShortName,
                             ProductId = x.ProductId,
                             ProductName = (z !=null ? z.ProductName : ""),
                             Line = x.SendToLine
                         }).ToList();
                     
                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("CreateOs_ProductRelateLine")]
        public IActionResult CreateOs_ProductRelateLine(OS_ProductRelateLine addNew)
        {
            try
            {
                var find = db.OS_ProductRelateLines.Where(x => x.ProductId == addNew.ProductId && x.ShortName == addNew.ShortName && x.SendToLine == x.SendToLine).FirstOrDefault();

                if (find ==null)
                {
                    db.OS_ProductRelateLines.Add(addNew);
                    db.SaveChanges();

                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult("Success");
                }
                else
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("รายการนี้มีอยู่แล้ว !!!");
                }               
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpDelete("{Id}")]
        public ActionResult DeleteOs_ProductRelateLine(Int64 Id)
        {
            try
            {
                var item = new OS_ProductRelateLine { Id = Id };
                db.Remove(item);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Delete");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut()]
        public ActionResult UpdateOs_ProductRelateLine(OS_ProductRelateLine update)
        {
            try
            {
                db.Update(update);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Update");

            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }
    }
}
