using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.Inspection
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class TemplateTopic : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public TemplateTopic(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpDelete("{Id}")]
        public ActionResult DeleteTemplate_Topic(Int64 Id)
        {
            try
            {
                var item = new QA_InspecTemplate_Topic { Id = Id };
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
