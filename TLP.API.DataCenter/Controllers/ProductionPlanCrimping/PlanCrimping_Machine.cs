using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsUranusModels;
using TLP.API.DataCenter.dbContext;

namespace TLP.API.DataCenter.Controllers.ProductionPlanCrimping
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class PlanCrimping_Machine : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnData_UranusServer fnData_UranusServer;
        public PlanCrimping_Machine(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnData_UranusServer = new fnData_UranusServer(db);
        }

        [HttpGet("GetMachine")]
        public ActionResult GetMachine()
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                httpClient.Timeout = TimeSpan.FromMinutes(10);

                List<clsMachineMasterData> mac = fnData_UranusServer.GetMachine().ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(mac);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("GetMachine/{macType}")]
        public ActionResult GetMachine(string macType)
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                httpClient.Timeout = TimeSpan.FromMinutes(10);

                List<clsMachineMasterData> mac = fnData_UranusServer.GetMachine().Where(x=>x.MacType == macType).ToList();
                if (mac == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(null);
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(mac);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
