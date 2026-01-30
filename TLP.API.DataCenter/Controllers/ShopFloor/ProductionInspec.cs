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
    public class ProductionInspec : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataShopFloor fnDataShopFloor;
        public ProductionInspec(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataShopFloor = new fnDataShopFloor(db);
        }

        [HttpGet("GetInspecByOrder/{OrderID}")]
        public IActionResult GetInspecByOrder(string OrderID)
        {
            try
            {
                var spec = db.Get_ProductionInspec.FromSqlRaw("EXEC Get_Shopfloor_ProductionInspec {0}", OrderID).ToList();

                if (spec == null )
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบข้อมูลการลง Spec !!!");
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(spec);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("GetProductionSupplyReplace/{fDate}/{tDate}")]
        public IActionResult GetProductionSupplyReplace(string fDate, string tDate)
        {
            try
            {
                fDate = fDate.Substring(0, 2) + "/" + fDate.Substring(5, 2) + "/" + fDate.Substring(10, 4);
                tDate = tDate.Substring(0, 2) + "/" + tDate.Substring(5, 2) + "/" + tDate.Substring(10, 4);

                var supplyReplace = fnDataShopFloor.GetProductionSupplyReplace(fDate, tDate);

                if (supplyReplace == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบข้อมูลการลง Replace !!!");
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(supplyReplace);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }
    }
}
