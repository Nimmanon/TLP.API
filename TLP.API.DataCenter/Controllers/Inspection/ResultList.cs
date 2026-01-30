using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.Inspection
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class ResultList : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public ResultList(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpDelete("{Id}")]
        public ActionResult DeleteMeasuring_ResultList(Int64 Id)
        {
            try
            {
                var item = new QA_InspecMeasuring_ResultList { Id = Id };
                db.Remove(item);
                db.SaveChanges();

                return StatusCode(200);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }
    }
}
