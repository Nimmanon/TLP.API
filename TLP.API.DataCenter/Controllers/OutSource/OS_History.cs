using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.OutSource
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class OS_History : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public OS_History(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpGet("GetOs_RecieveHistory/{GroupId}/{fDate}/{tDate}")]
        public IActionResult GetOs_RecieveHistory(string GroupId,string fDate,string tDate)
        {
            string[] strfDate = fDate.Split("%2F");
            string[] strtDate = tDate.Split("%2F");

            DateTime _fDate = new DateTime(Convert.ToInt32(strfDate[2]), Convert.ToInt32(strfDate[1]), Convert.ToInt32(strfDate[0]), 0, 0, 0);
            DateTime _tDate = new DateTime(Convert.ToInt32(strtDate[2]), Convert.ToInt32(strtDate[1]), Convert.ToInt32(strtDate[0]), 23, 59, 59);
            //DateTime _fDate = new DateTime().AddDays(Convert.ToInt32(strfDate[0])).AddMonths(Convert.ToInt32(strfDate[1])).AddYears(Convert.ToInt32(strfDate[2]));
            //DateTime _tDate = new DateTime().AddDays(Convert.ToInt32(strtDate[0])).AddMonths(Convert.ToInt32(strtDate[1])).AddYears(Convert.ToInt32(strtDate[2]))
            //                      .AddHours(23).AddMinutes(59).AddSeconds(59);
            try
            {
                var emp = db.Get_Employee.FromSqlRaw("EXEC Get_Biosoft_Employee").ToList();

                var q = (from x in db.OS_Recieve_DocLines
                         where x.OS_Recieve_DocHeader.ReceiveDate >= _fDate && x.OS_Recieve_DocHeader.ReceiveDate <= _tDate
                         select new 
                         {
                             Id = x.Id,
                             DocId = x.DocId,
                             OS_Recieve_DocHeaderId = x.OS_Recieve_DocHeaderId,
                             PurchaseOrderId = x.PurchaseOrderId,
                             PurchaseOrderLine = x.PurchaseOrderLine,
                             Ext_ProductionOrder = x.Ext_ProductionOrder,
                             ItemId = x.ItemId,
                             ItemDescription = x.ItemDescription,
                             ItemForCustomer = x.ItemForCustomer,
                             DeliveredQty = x.DeliveredQty,
                             WeighedQty = x.WeighedQty,
                             ConfirmQty = x.ConfirmQty,
                             SendToLine = x.SendToLine,
                             DocLineType = x.DocLineType,
                             DocLineStatus = x.DocLineStatus,
                             AccountId = x.AccountId,
                             OS_Recieve_DocHeader = x.OS_Recieve_DocHeader,
                             OS_Recieve_DocLineWeighs = x.OS_Recieve_DocLineWeighs,
                             OS_Recieve_DocLineWeigh_GroupPrints = x.OS_Recieve_DocLineWeigh_GroupPrints,
                             OS_Recieve_DocLine_DocStatusChanges = x.OS_Recieve_DocLine_DocStatusChanges
                         });
                if (GroupId.ToUpper() != "ALL")
                {
                    q = q.Where(x => x.OS_Recieve_DocHeader.ShortName == GroupId);
                }
                q.ToList();

                foreach (var recieves in q)
                {
                    foreach (var weighs in recieves.OS_Recieve_DocLineWeighs)
                    {
                        weighs.WeighedBy = emp.Where(z => z.Code == weighs.WeighedBy).Select(z => z.Name).DefaultIfEmpty("").FirstOrDefault();
                    }                    
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }     
          
        }
    }
}
