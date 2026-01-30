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
    public class Tool : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public Tool(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpGet()]
        public IEnumerable<QA_InspecMeasuring_Tool> GetMeasuring_Tool()
        {
            var q = (from x in db.QA_InspecMeasuring_Tools
                     select new QA_InspecMeasuring_Tool
                     {
                         Id = x.Id,
                         MeasuringToolId = x.MeasuringToolId,
                         MeasuringToolName = x.MeasuringToolName,
                         Active = x.Active,
                         QA_InspecMeasuring_ResultTypeId = x.QA_InspecMeasuring_ResultTypeId,
                         QA_InspecMeasuring_ResultType = x.QA_InspecMeasuring_ResultType
                     }).ToList();

            return q;
        }

        [HttpPost()]
        public IEnumerable<QA_InspecMeasuring_Tool> CreateMeasuring_Tool(QA_InspecMeasuring_Tool item)
        {
            try
            {
                db.QA_InspecMeasuring_Tools.Add(item);
                db.SaveChanges();

                Int64 id = item.Id;

                var q = (from x in db.QA_InspecMeasuring_Tools
                         where x.Id == id
                         select new QA_InspecMeasuring_Tool
                         {
                             Id = x.Id,
                             MeasuringToolId = x.MeasuringToolId,
                             MeasuringToolName = x.MeasuringToolName,
                             Active = x.Active,
                             QA_InspecMeasuring_ResultTypeId = x.QA_InspecMeasuring_ResultTypeId,
                             QA_InspecMeasuring_ResultType = x.QA_InspecMeasuring_ResultType
                         }).ToList();

                return q;
            }
            catch (Exception ex)
            {
                var error = new QA_InspecMeasuring_Tool { Id = 0, MeasuringToolName = ex.Message };
                List<QA_InspecMeasuring_Tool> error_show = new List<QA_InspecMeasuring_Tool>();
                error_show.Add(error);
                return error_show.ToList();
            }
        }

        [HttpPut()]
        public IEnumerable<QA_InspecMeasuring_Tool> UpdateMeasuring_Tool(QA_InspecMeasuring_Tool item)
        {
            try
            {
                db.Update(item);
                db.SaveChanges();

                Int64 id = item.Id;

                var q = (from x in db.QA_InspecMeasuring_Tools
                         where x.Id == id
                         select new QA_InspecMeasuring_Tool
                         {
                             Id = x.Id,
                             MeasuringToolId = x.MeasuringToolId,
                             MeasuringToolName = x.MeasuringToolName,
                             Active = x.Active,
                             QA_InspecMeasuring_ResultTypeId = x.QA_InspecMeasuring_ResultTypeId,
                             QA_InspecMeasuring_ResultType = x.QA_InspecMeasuring_ResultType
                         }).ToList();

                return q;
            }
            catch (Exception ex)
            {
                var error = new QA_InspecMeasuring_Tool { Id = 0, MeasuringToolName = ex.Message };
                List<QA_InspecMeasuring_Tool> error_show = new List<QA_InspecMeasuring_Tool>();
                error_show.Add(error);
                return error_show.ToList();
            }

        }
    }
}
