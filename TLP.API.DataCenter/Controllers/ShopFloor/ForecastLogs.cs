using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;

namespace TLP.API.DataCenter.Controllers.ShopFloor
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class ForecastLogs : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public ForecastLogs(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpGet("GetShopFloorForecastLogs/{product}")]
        public IActionResult GetShopFloorForecastLogs(string product)
        {
            try
            {
                if (string.IsNullOrEmpty(product) || product.Length < 5)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult("ไมได้ใส่ Product หรือ ใส่ไม่ครบ 5 ตัวอักษร");
                }

                db.Database.SetCommandTimeout(180);
                var Forecast = db.shopfloor_Logs_Forcast.FromSqlRaw("EXEC Get_ShopFloor_Logs_Forecast {0}", product).ToList();

                if (Forecast == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบข้อมูล Forcast !!!");
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Forecast);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }
    }
}
