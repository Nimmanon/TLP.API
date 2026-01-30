using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;

namespace TLP.API.DataCenter.Controllers.RouteCard
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class TransferConfirm : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        public TransferConfirm(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        [HttpGet("RouteCardHeader_GetAll/{fDate}/{tDate}")]
        public IActionResult GetRouteCardHeader(String fDate, string tDate)
        {
            try
            {
                List<int> status = new List<int>() { 1, 2, 3, 4, 5 };
                List<int> statusInProcess = new List<int>() { 1, 2, 3, 4 };

                string[] strfDate = fDate.Split("%2F");
                string[] strtDate = tDate.Split("%2F");

                DateTime _fDate = new DateTime(Convert.ToInt32(strfDate[2]), Convert.ToInt32(strfDate[1]), Convert.ToInt32(strfDate[0]), 0, 0, 0);
                DateTime _tDate = new DateTime(Convert.ToInt32(strtDate[2]), Convert.ToInt32(strtDate[1]), Convert.ToInt32(strtDate[0]), 23, 59, 59);

                var emp = db.Get_Employee.FromSqlRaw("EXEC Get_Biosoft_Employee").ToList();

                var tmp = (from x in db.PN_RouteCard_Headers
                           where (status.Contains(x.DocStatus) && x.CreateDate >= _fDate && x.CreateDate <= _tDate) || statusInProcess.Contains(x.DocStatus)
                           select new
                           {
                               Id = x.Id,
                               RouteCard = x.RouteCardID,
                               Production_LineAssembly = x.Production_LineAssembly,
                               EmpCode = x.CreateBy,
                               //CreateBy = "", //emp.Where(y => y.Code == x.CreateBy).Select(y=>y.Name).DefaultIfEmpty("").FirstOrDefault(),
                               CreateDate = x.CreateDate,
                               DocStatus = x.DocStatus,
                               DocStatusName = (x.DocStatus == 0 ? "Cancel" :
                                            x.DocStatus == 1 ? "Production Create" :
                                            x.DocStatus == 2 ? "Send To WH" :
                                            x.DocStatus == 3 ? "Error ขั้นตอนนำเข้าข้อมูล" :
                                            x.DocStatus == 4 ? "กำลังนำเข้าข้อมูล Confirm Transfer" :
                                            x.DocStatus == 5 ? "Transfer สำเร็จ" : ""),
                               Total_ActiveLine = x.PN_RouteCard_ConfirmationDetails.Where(x => x.Cancel == false).Count(),
                               Total_CancelLine = x.PN_RouteCard_ConfirmationDetails.Where(x => x.Cancel == true).Count()
                           }).ToList();

                var q = (from x in tmp
                         select new
                         {
                             Id = x.Id,
                             RouteCard = x.RouteCard,
                             Production_LineAssembly = x.Production_LineAssembly,
                             //EmpCode = x.CreateBy,
                             CreateBy = emp.Where(y => y.Code == x.EmpCode).Select(y => y.Name).DefaultIfEmpty("").FirstOrDefault(),
                             CreateDate = x.CreateDate,
                             DocStatus = x.DocStatus,
                             DocStatusName = x.DocStatusName,
                             Total_ActiveLine = x.Total_ActiveLine,
                             Total_CancelLine = x.Total_CancelLine
                         }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Backward_RouteCard/{Id}")]
        public IActionResult Backward_RouteCard(Int64 Id)
        {
            try
            {
                DateTime now = DateTime.Now;
                List<Int64> ListConfirmationID = new List<Int64>();

                var routeCard = db.PN_RouteCard_Headers.Where(x => x.Id == Id && (x.DocStatus == 2 || x.DocStatus == 3)).FirstOrDefault();
                if (routeCard == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult("Not Update");
                }

                routeCard.DocStatus = 1;
                routeCard.ErrorMessage = null;

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Seccess");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Queue_RouteCard/{Id}")]
        public IActionResult Queue_RouteCard(Int64 Id)
        {
            try
            {
                DateTime now = DateTime.Now;
                List<Int64> ListConfirmationID = new List<Int64>();

                if (db.PN_RouteCard_Headers.Where(x => x.DocStatus == 4).Count() == 0)
                {
                    var routeCard = db.PN_RouteCard_Headers.Where(x => x.Id == Id && (x.DocStatus == 2 || x.DocStatus == 3)).FirstOrDefault();
                    if (routeCard == null)
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult("Not Update");
                    }

                    routeCard.DocStatus = 4;
                    routeCard.ErrorMessage = null;

                    db.SaveChanges();

                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult("Seccess");
                }
                else
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Not Update");
                }
                
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("RouteCard_Generate/{Id}")]
        public IActionResult RouteCard_Generate(Int64 Id)
        {
            var find = db.PN_RouteCard_Headers.Where(x => x.Id == Id && x.DocStatus == 4).Select(x => x).FirstOrDefault();
            if (find == null)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult("Not Found RouteCard Is Ready");
            }

            DateTime now = DateTime.Now;
            DateTime nowUTC = now.AddHours(-7);

            string TransferDate = nowUTC.Year.ToString() + "-" + nowUTC.Month.ToString().PadLeft(2, '0') + "-" + nowUTC.Day.ToString().PadLeft(2, '0')
                                  + "T" + nowUTC.Hour.ToString().PadLeft(2, '0') + ":" + nowUTC.Minute.ToString().PadLeft(2, '0') + ":" + nowUTC.Second.ToString().PadLeft(2, '0');

            var a = db.DUMPDATA_SAP_Accounts.Select(x => x).ToList();

            var b = (from x in db.PN_RouteCard_ConfirmationDetails
                     join y in db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s on x.ConfID equals y.ConfID into y2
                     from z in y2.DefaultIfEmpty()
                     where x.PN_RouteCard_HeaderId == Id && x.PN_RouteCard_Header.DocStatus == 4 && x.Cancel == false && z.ReversalStatusID != 4 
                     select new
                     {
                         Id = x.Id,
                         PN_RouteCard_HeaderId = x.PN_RouteCard_HeaderId,
                         ConfID = x.ConfID,
                         ProductID = z.ProductID,
                         ProductText = z.ProductText,
                         CustID = "",
                         IdentifiedStockID = z.IdentifiedStockID,
                         ConfirmedQty = (z.ConfirmedQty - (x.SampleConfirmedQty == null ? 0 : x.SampleConfirmedQty)),
                         SampleConfirmedQty = (x.SampleConfirmedQty == null ? 0 : x.SampleConfirmedQty),
                         Cancel = x.Cancel
                     }).ToList();

            var q = (from x in b
                     select new
                     {
                         Id = x.Id,
                         PN_RouteCard_HeaderId = x.PN_RouteCard_HeaderId,
                         ConfID = x.ConfID,
                         ProductID = x.ProductID,
                         ProductText = x.ProductText,
                         CustID = a.Where(y => y.AccountId == x.ProductID.Substring(6, 6)).Select(y => y.ShortName).DefaultIfEmpty("").FirstOrDefault(),
                         IdentifiedStockID = x.IdentifiedStockID,
                         ConfirmedQty = x.ConfirmedQty,
                         SampleConfirmedQty = (x.SampleConfirmedQty == null ? 0 : x.SampleConfirmedQty),
                         Cancel = x.Cancel
                     }).ToList();

            if (q != null)
            {
                try
                {
                    if (q == null)
                    {
                        Response.StatusCode = StatusCodes.Status204NoContent;
                        return new JsonResult("Not Found Notification Is Ready");
                    }

                    string strXmlHeader = "";
                    string strXmlDetail = "";
                    int detailLineNum = 10;
                    int senderTechnicalID = 1001;

                    foreach (var item in q.Where(x=>x.ConfirmedQty > 0))//Find Identified Stock And Create
                    {
                        string loopXmlDetail = "";

                        loopXmlDetail = "                  <InventoryChangeItemGoodsMovement>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <ObjectNodeSenderTechnicalID>" + senderTechnicalID + "</ObjectNodeSenderTechnicalID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <ExternalItemID>" + item.ConfID + "</ExternalItemID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <MaterialInternalID>" + item.ProductID + "</MaterialInternalID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <OwnerPartyInternalID>TLP1</OwnerPartyInternalID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <InventoryRestrictedUseIndicator>false</InventoryRestrictedUseIndicator>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <InventoryStockStatusCode></InventoryStockStatusCode>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <IdentifiedStockID>" + item.IdentifiedStockID + "</IdentifiedStockID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <SourceLogisticsAreaID>WH06-COMMON-AREA</SourceLogisticsAreaID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <TargetLogisticsAreaID>" + item.CustID + "</TargetLogisticsAreaID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <InventoryItemChangeQuantity>\r\n";
                        loopXmlDetail = loopXmlDetail + "                           <Quantity unitCode=\"Z02\">" + Convert.ToInt32(item.ConfirmedQty).ToString().Replace(".00", "").Replace(",","") + "</Quantity>\r\n";
                        loopXmlDetail = loopXmlDetail + "                           <QuantityTypeCode>Z02</QuantityTypeCode>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       </InventoryItemChangeQuantity>\r\n";
                        loopXmlDetail = loopXmlDetail + "                  </InventoryChangeItemGoodsMovement>\r\n";
                        strXmlDetail = strXmlDetail + loopXmlDetail;

                        detailLineNum = detailLineNum + 10;
                        senderTechnicalID++;
                    }
                    foreach (var item in q.Where(x =>  x.SampleConfirmedQty > 0 ))//Sample
                    {
                        string loopXmlDetail = "";

                        loopXmlDetail = "                  <InventoryChangeItemGoodsMovement>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <ObjectNodeSenderTechnicalID>" + senderTechnicalID + "</ObjectNodeSenderTechnicalID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <ExternalItemID>" + item.ConfID + "</ExternalItemID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <MaterialInternalID>" + item.ProductID + "</MaterialInternalID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <OwnerPartyInternalID>TLP1</OwnerPartyInternalID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <InventoryRestrictedUseIndicator>false</InventoryRestrictedUseIndicator>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <InventoryStockStatusCode></InventoryStockStatusCode>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <IdentifiedStockID>" + item.IdentifiedStockID + "</IdentifiedStockID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <SourceLogisticsAreaID>WH06-COMMON-AREA</SourceLogisticsAreaID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <TargetLogisticsAreaID>WH05-COMMON-AREA</TargetLogisticsAreaID>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       <InventoryItemChangeQuantity>\r\n";
                        loopXmlDetail = loopXmlDetail + "                           <Quantity unitCode=\"Z02\">" + Convert.ToInt32(item.SampleConfirmedQty).ToString().Replace(".00", "").Replace(",", "") + "</Quantity>\r\n";
                        loopXmlDetail = loopXmlDetail + "                           <QuantityTypeCode>Z02</QuantityTypeCode>\r\n";
                        loopXmlDetail = loopXmlDetail + "                       </InventoryItemChangeQuantity>\r\n";
                        loopXmlDetail = loopXmlDetail + "                  </InventoryChangeItemGoodsMovement>\r\n";
                        strXmlDetail = strXmlDetail + loopXmlDetail;

                        detailLineNum = detailLineNum + 10;
                        senderTechnicalID++;
                    }

                    strXmlHeader = "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:glob=\"http://sap.com/xi/SAPGlobal20/Global\" xmlns:a3y=\"http://sap.com/xi/AP/CustomerExtension/BYD/A3YVU\">\r\n";
                    strXmlHeader = strXmlHeader + "    <soapenv:Header/>\r\n";
                    strXmlHeader = strXmlHeader + "    <soapenv:Body>\r\n";
                    strXmlHeader = strXmlHeader + "        <glob:GoodsAndActivityConfirmationGoodsMovement>\r\n";
                    strXmlHeader = strXmlHeader + "            <GoodsAndActivityConfirmation>\r\n";
                    strXmlHeader = strXmlHeader + "                <ExternalID>" + find.RouteCardID + "</ExternalID>\r\n";
                    strXmlHeader = strXmlHeader + "                <SiteID>TLP1-FG</SiteID>\r\n";
                    strXmlHeader = strXmlHeader + "                <TransactionDateTime timeZoneCode=\"UTC\">" + TransferDate + ".1234567Z</TransactionDateTime>\r\n";
                    //strXmlHeader = strXmlHeader + "                <TransactionDateTime timeZoneCode=\"UTC\">2021-06-22T14:55:06.1234567Z</TransactionDateTime>\r\n";
                    strXmlHeader = strXmlHeader + strXmlDetail;
                    strXmlHeader = strXmlHeader + "           </GoodsAndActivityConfirmation>\r\n";
                    strXmlHeader = strXmlHeader + "        </glob:GoodsAndActivityConfirmationGoodsMovement>\r\n";
                    strXmlHeader = strXmlHeader + "    </soapenv:Body>\r\n";
                    strXmlHeader = strXmlHeader + "</soapenv:Envelope>";

                    string tran = fnDataSap.Post_Create_Transfer("ProdService", strXmlHeader);
                    int startindex = tran.IndexOf("<GACID>");
                    int Endindex = tran.IndexOf("</GACID>");                

                    if (startindex == -1)
                    {
                        var routeCard = db.PN_RouteCard_Headers.Where(x => x.Id == Id && x.DocStatus == 4).FirstOrDefault();
                        if (routeCard == null)
                        {
                            Response.StatusCode = StatusCodes.Status400BadRequest;
                            return new JsonResult("Not Update");
                        }

                        routeCard.DocStatus = 3;
                        routeCard.ErrorMessage = tran;

                        db.SaveChanges();

                        Response.StatusCode = StatusCodes.Status500InternalServerError;
                        return new JsonResult(tran);
                    }
                    else
                    {
                        Int64 conTransferID = Convert.ToInt64(tran.Substring(startindex + 7, Endindex - startindex - 7));

                        var routeCard = db.PN_RouteCard_Headers.Where(x => x.Id == Id && x.DocStatus == 4).FirstOrDefault();
                        if (routeCard == null)
                        {
                            Response.StatusCode = StatusCodes.Status400BadRequest;
                            return new JsonResult("Not Update");
                        }

                        routeCard.DocStatus = 5;
                        routeCard.SAP_TransferConfirmationID = conTransferID;
                        routeCard.SAP_TransferConfirmationDate = now;
                        routeCard.ErrorMessage = null;

                        db.SaveChanges();

                        Response.StatusCode = StatusCodes.Status200OK;
                        return new JsonResult(conTransferID);
                    }              
              
                }
                catch (Exception ex)
                { 
                    Response.StatusCode = StatusCodes.Status500InternalServerError;
                    return new JsonResult(ex);
                }
            }
            else
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult("Not Found RouteCard");
            }

        }
    }
}
