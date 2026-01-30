using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsUranusModels;
using TLP.API.DataCenter.dbContext;

namespace TLP.API.DataCenter
{
    public class fnData_UranusServer
    {
        private readonly dbDataCenter_Context db;
        public fnData_UranusServer(dbDataCenter_Context db)
        {
            this.db = db;
        }

        public List<clsMachineMasterData> GetMachine()
        {
            try
            {
                var q = db.Get_MachineMasterData.FromSqlRaw("EXEC Get_Machine").ToList();

                return q;
            }
            catch (Exception ex)
            {
                return null;
            }

        }
    }
}
