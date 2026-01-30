using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.DoorScannerLock
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class Location : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public Location(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpGet()]
        public IEnumerable<EXT_DoorScannerLock_Location> ScannerLock_Location()
        {
            var q = (from x in db.EXT_DoorScannerLock_Locations
                     where x.Status == true
                     select new EXT_DoorScannerLock_Location
                     {
                         Id = x.Id,
                         LocationName = x.LocationName
                     }).ToList();

            return q;
        }

    }
}
