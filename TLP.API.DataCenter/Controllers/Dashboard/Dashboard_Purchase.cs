using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;

namespace TLP.API.DataCenter.Controllers.Dashboard
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class Dashboard_Purchase : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        public Dashboard_Purchase(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        [HttpGet("PurchaseOrderAgeing/{fDate}/{type}")]
        public IActionResult PurchaseOrderAgeing(string fDate, string type)
        {
            try
            {
                System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");
                try
                {
                    fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
                    //tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);
                }
                catch (Exception)
                {
                    fDate = fDate.Substring(6, 4) + "-" + fDate.Substring(3, 2) + "-" + fDate.Substring(0, 2);
                    //tDate = tDate.Substring(6, 4) + "-" + tDate.Substring(3, 2) + "-" + tDate.Substring(0, 2);
                }

                string category = (type == "OS" ? " (CPRD_CATEGORY eq 'SV-208')" : " (CPRD_CATEGORY eq 'RM' " + ProductionConfirmMatAndTime_GetProductCat_RM() + ")");

                string strFilter = "(CITM_LFCYCLE_ST eq '6' or CITM_LFCYCLE_ST eq '9') and (CCREATION_DATE ge datetime'" + fDate + "T00:00:00') and " + category + "";

                var po = fnDataSap.DashBoard_PurchaseOrderAgeing("Prod", strFilter, type);

                var ShotName = db.DUMPDATA_SAP_Accounts.Where(x => x.AccountId.Contains("S3")).Select(x => new { AccountID = x.AccountId, ShotName = x.ShortName }).ToList();

                var data = new
                {
                    SummarizeRang = po.GroupBy(x => new { x.SupplierID, x.SupplierText, x.AgeingRang }).Select(x => new 
                    { 
                        ShotName = ShotName.Where(y=>y.AccountID == x.Key.SupplierID).Select(y=>y.ShotName).FirstOrDefault(),
                        SupplierID = x.Key.SupplierID, 
                        SupplierText = x.Key.SupplierText , 
                        AgeingRang = x.Key.AgeingRang , 
                        DiffRemain = x.Sum(y=>y.DiffRemain)                    
                    }),
                    Detail = po
                };

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        private string ProductionConfirmMatAndTime_GetProductCat_RM()
        {
            string str = "";
            foreach (var item in fnDataSap.arrProductCategory)
            {
                if (item.Substring(0, 2) != "RM") continue;

                str = str + " or CPRD_CATEGORY eq '" + item + "'";
            }
            return str;
        }

    }
}
