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
    public class CheckErrorProgram : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public CheckErrorProgram(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpGet("GetErrorShopFloor/{fDate}/{tDate}/{type}")]
        public IActionResult GetErrorShopFloor(string fDate, string tDate, string type)
        {
            try
            {
                fDate = fDate.Substring(0, 2) + "/" + fDate.Substring(5, 2) + "/" + fDate.Substring(10, 4);
                tDate = tDate.Substring(0, 2) + "/" + tDate.Substring(5, 2) + "/" + tDate.Substring(10, 4);

                var error = db.Get_ShopFloorError.FromSqlRaw("EXEC Get_Shopfloor_Error {0},{1},{2}", fDate, tDate, type).ToList();

                if (error == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบข้อมูลการลง Spec !!!");
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(error);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }
    }
}
