using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;


namespace TLP.API.DataCenter.Controllers.DoorScannerLock
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class Report : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public Report(dbDataCenter_Context db)
        {
            this.db = db;
            db.Database.SetCommandTimeout(6000);
        }

        [HttpGet("GetScanWorkingTime_ByDate/{fDate}/{tDate}/{empid}")]
        public IEnumerable<clsScanDoorLock_ByDateAndEmpid> GetScanWorkingTime_ByDate(string fDate, string tDate,string empid)
        {
            try
            {
                fDate = fDate.Substring(0, 2) + "/" + fDate.Substring(5, 2) + "/" + fDate.Substring(10, 4);
                tDate = tDate.Substring(0, 2) + "/" + tDate.Substring(5, 2) + "/" + tDate.Substring(10, 4);

                var q = db.Get_ScanDoorLock_ByDateAndEmpid.FromSqlRaw("EXEC Get_ScanDoorLock_ByDateAndEmpid {0},{1},{2}", fDate, tDate, empid).ToList();

                return q;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        [HttpGet("GetScanDoorLock_Summarize/{fDate}/{tDate}/{dept}/{per}")]
        public IEnumerable<clsScanDoorLock_Summarize> Get_ScanDoorLock_Summarize(string fDate, string tDate, string dept,int per)
        {
            try
            {
                
                HttpClient httpClient = new HttpClient();
                httpClient.Timeout = TimeSpan.FromMinutes(10);
                

                fDate = fDate.Substring(0, 2) + "/" + fDate.Substring(5, 2) + "/" + fDate.Substring(10, 4);
                tDate = tDate.Substring(0, 2) + "/" + tDate.Substring(5, 2) + "/" + tDate.Substring(10, 4);

                var q = db.Get_ScanDoorLock_Summarize.FromSqlRaw("EXEC Get_ScanDoorLock_Summarize {0},{1},{2},{3}", fDate, tDate, dept, per).ToList();

                return q;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
    }
}
