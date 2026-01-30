using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;


namespace TLP.API.DataCenter.Controllers.DoorScannerLock
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class UserLog : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public UserLog(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpGet()]
        public IEnumerable<EXT_DoorScannerLock_UseLog> GetScannerLock_UseLog(string fDate, string tDate, string empId)
        {
            //fDate = fDate.Substring(0, 2) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(10, 4);
            //tDate = tDate.Substring(0, 2) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(10, 4);
            TimeSpan _fTime = new TimeSpan(0,8,0,0,0);
            TimeSpan _tTime = new TimeSpan(0,32, 0, 0, 0);

            DateTime _fDate = new DateTime(Convert.ToInt32(fDate.Substring(6, 4)), Convert.ToInt32(fDate.Substring(3, 2)), Convert.ToInt32(fDate.Substring(0, 2))).Add(_fTime);
            DateTime _tDate = new DateTime(Convert.ToInt32(tDate.Substring(6, 4)), Convert.ToInt32(tDate.Substring(3, 2)), Convert.ToInt32(tDate.Substring(0, 2))).Add(_tTime);

            var q = (from x in db.EXT_DoorScannerLock_UseLogs
                     where x.UseLogDatetime >= _fDate && x.UseLogDatetime <= _tDate
                     select new EXT_DoorScannerLock_UseLog
                     {
                         Id = x.Id,
                         EXT_DoorScannerLock_LocationId = x.EXT_DoorScannerLock_LocationId,
                         EXT_DoorScannerLock_Location = x.EXT_DoorScannerLock_Location,
                         EmpId = x.EmpId,
                         IOMD = x.IOMD,
                         UseLogDatetime = x.UseLogDatetime
                     });

            if (empId != null)
            {
                q = q.Where(x => x.EmpId == empId);
            }
            q.ToList();

            return q;
        }

        [HttpPost()]
        public ActionResult CreateScannerLock_UseLog(List<EXT_DoorScannerLock_UseLog> ListItem)
        {
            try
            {
                DateTime now = DateTime.Now;
                foreach (var item in ListItem)
                {
                    item.KeyUnique = (item.UseLogDatetime.Ticks + item.EXT_DoorScannerLock_LocationId + Convert.ToInt64(item.EmpId) + (Convert.ToInt64(item.IOMD) != 3605 ? Convert.ToInt64(item.IOMD) : Convert.ToInt64(item.IOMD) * -1));
                    item.CalSummarize = false;
                    item.ImportDate = now;
                    db.EXT_DoorScannerLock_UseLogs.Add(item);
                }

                db.SaveChanges();

                return StatusCode(200);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpPost("fxCal_ScanDoorLock_Summarize")]
        public ActionResult CalScannerLock_Summarize()
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                httpClient.Timeout = TimeSpan.FromMinutes(30);

                db.Database.SetCommandTimeout(18000000);

                db.Database.ExecuteSqlRaw("EXEC fxCal_ScanDoorLock_Summarize");
                return StatusCode(200);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }
    }
}
