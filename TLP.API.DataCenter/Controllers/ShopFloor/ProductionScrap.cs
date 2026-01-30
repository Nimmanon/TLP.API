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
    public class ProductionScrap : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public ProductionScrap(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpGet("GetShopFloorProductionScrap/{fDate}/{tDate}")]
        public IActionResult GetShopFloorProductionScrap(string fDate, string tDate, string product)
        {
            try
            {
                fDate = fDate.Substring(0, 2) + "/" + fDate.Substring(5, 2) + "/" + fDate.Substring(10, 4);
                tDate = tDate.Substring(0, 2) + "/" + tDate.Substring(5, 2) + "/" + tDate.Substring(10, 4);

                var Scrap = db.Get_Shopfloor_Production_Scrap.FromSqlRaw("EXEC Get_ShopFloor_Production_Scrap {0},{1},{2}", fDate, tDate, (product == null ? "" : product)).ToList();

                if (Scrap == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบข้อมูลการลง Scrap !!!");
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Scrap);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }
    }
}
