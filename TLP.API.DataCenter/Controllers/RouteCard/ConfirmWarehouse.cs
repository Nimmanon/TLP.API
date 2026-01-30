using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.RouteCard
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class ConfirmWarehouse : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;

        public ConfirmWarehouse(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        [HttpGet("ConfirmWarehouse_GetAll")]
        public IActionResult GetConfirmWarehouse()
        {
            try
            {
                var a = db.DUMPDATA_SAP_Accounts.Select(x => x).ToList();

                var b = db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s
                        .Where(x => x.RouteCardID == null && !(x.ConfTypeID == 1 && x.ReversalStatusID == 4 ) && !(x.ConfTypeID == 2 && x.ReversalStatusID == 1) && x.ConfirmedQty > 0)
                        .Select(x => x).ToList();

                var q = (from x in b
                         select new
                         {
                             ConfID = x.ConfID,
                             ConfTypeID = x.ConfTypeID,
                             ConfTypeText = x.ConfTypeText,
                             ReversalStatusID = x.ReversalStatusID,
                             ReversalStatusText = x.ReversalStatusText,
                             ReversedConfirmationID = x.ReversedConfirmationID,
                             CreatedOn = x.CreatedOn,
                             ActualExecutionOnDate = x.ActualExecutionOnDate,
                             SapProductionOrder = x.SapProductionOrder,
                             AxOrderNo = x.AxOrderNo,
                             TaskID = x.TaskID,
                             ProductID = x.ProductID,
                             ProductText = x.ProductText,
                             ProductCategoryID = x.ProductCategoryID,
                             ProductCategoryText = x.ProductCategoryText,
                             CustID = a.Where(y => y.AccountId == x.ProductID.Substring(6, 6)).Select(y => y.ShortName).DefaultIfEmpty("").FirstOrDefault(),
                             LogisticsAreaID = x.LogisticsAreaID,
                             IdentifiedStockID = x.IdentifiedStockID,
                             ConfirmedScrapQty = x.ConfirmedScrapQty,
                             ConfirmedQty = x.ConfirmedQty,
                             IncreasingQty = x.IncreasingQty,
                             DecreasingQty = x.DecreasingQty,
                             EffectiveQty = x.EffectiveQty,
                             RouteCardID = x.RouteCardID,
                             DoubleCheck = db.PN_RouteCard_ConfirmationDetails.Where(y=>y.ConfID == x.ConfID && y.Cancel == false).Count()//เช็ครายการถูกเลือกไปแล้ว
                         }).Where(x=>x.DoubleCheck == 0).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("ConfirmWarehouse_History_GetAll/{AccountId}/{fDate}/{tDate}")]
        public IActionResult ConfirmWarehouse_History_GetAll(String AccountId, String fDate, string tDate)
        {
            try
            {

                string[] strfDate = fDate.Split("%2F");
                string[] strtDate = tDate.Split("%2F");

                DateTime _fDate = new DateTime(Convert.ToInt32(strfDate[2]), Convert.ToInt32(strfDate[1]), Convert.ToInt32(strfDate[0]), 0, 0, 0);
                DateTime _tDate = new DateTime(Convert.ToInt32(strtDate[2]), Convert.ToInt32(strtDate[1]), Convert.ToInt32(strtDate[0]), 23, 59, 59);

                var a = db.DUMPDATA_SAP_Accounts.Select(x => x).ToList();

                //var b = db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s
                //        .Where(x => x.RouteCardID == null && !(x.ConfTypeID == 1 && x.ReversalStatusID == 4) && !(x.ConfTypeID == 2 && x.ReversalStatusID == 1) && x.ConfirmedQty > 0)
                //        .Select(x => x).ToList();

                var b = (from x in db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s
                         join y in db.PN_RouteCard_Headers on x.RouteCardID equals y.RouteCardID into aa
                         from a1 in aa.DefaultIfEmpty()
                         where !(x.ConfTypeID == 1 && x.ReversalStatusID == 4) && !(x.ConfTypeID == 2 && x.ReversalStatusID == 1) && x.ConfirmedQty > 0 && (x.ActualExecutionOnDate >= _fDate && x.ActualExecutionOnDate <= _tDate) && x.ProductID.Substring(6,6) == AccountId
                         select new
                         {
                             ConfID = x.ConfID,
                             ConfTypeID = x.ConfTypeID,
                             ConfTypeText = x.ConfTypeText,
                             ReversalStatusID = x.ReversalStatusID,
                             ReversalStatusText = x.ReversalStatusText,
                             ReversedConfirmationID = x.ReversedConfirmationID,
                             CreatedOn = x.CreatedOn,
                             ActualExecutionOnDate = x.ActualExecutionOnDate,
                             SapProductionOrder = x.SapProductionOrder,
                             AxOrderNo = x.AxOrderNo,
                             TaskID = x.TaskID,
                             ProductID = x.ProductID,
                             ProductText = x.ProductText,
                             ProductCategoryID = x.ProductCategoryID,
                             ProductCategoryText = x.ProductCategoryText,
                             LogisticsAreaID = x.LogisticsAreaID,
                             IdentifiedStockID = x.IdentifiedStockID,
                             ConfirmedScrapQty = x.ConfirmedScrapQty,
                             ConfirmedQty = x.ConfirmedQty,
                             IncreasingQty = x.IncreasingQty,
                             DecreasingQty = x.DecreasingQty,
                             EffectiveQty = x.EffectiveQty,
                             RouteCardID = x.RouteCardID,
                             DocStatus = (a1 == null ? 0 : a1.DocStatus),
                             DocStatusName = (a1 == null ? "" :
                                              a1.DocStatus == 0 ? "รอสร้างเอกสาร" :
                                              a1.DocStatus == 1 ? "Production Create" :
                                              a1.DocStatus == 2 ? "Send To WH" :
                                              a1.DocStatus == 3 ? "Error ขั้นตอนนำเข้าข้อมูล" :
                                              a1.DocStatus == 4 ? "กำลังนำเข้าข้อมูล Confirm Transfer" :
                                              a1.DocStatus == 5 ? "Transfer สำเร็จ" : ""),
                             RouteCardCreateDate = (a1 == null ? (DateTime?)null : a1.CreateDate),
                             RouteCardTransferDate = (a1 == null ? null : a1.SAP_TransferConfirmationDate),
                             TransferID = (a1 == null ? null : a1.SAP_TransferConfirmationID)
                         }).ToList();

                

                var q = (from x in b
                         select new
                         {
                             ConfID = x.ConfID,
                             ConfTypeID = x.ConfTypeID,
                             ConfTypeText = x.ConfTypeText,
                             ReversalStatusID = x.ReversalStatusID,
                             ReversalStatusText = x.ReversalStatusText,
                             ReversedConfirmationID = x.ReversedConfirmationID,
                             CreatedOn = x.CreatedOn,
                             ActualExecutionOnDate = x.ActualExecutionOnDate,
                             SapProductionOrder = x.SapProductionOrder,
                             AxOrderNo = x.AxOrderNo,
                             TaskID = x.TaskID,
                             ProductID = x.ProductID,
                             ProductText = x.ProductText,
                             ProductCategoryID = x.ProductCategoryID,
                             ProductCategoryText = x.ProductCategoryText,
                             CustID = a.Where(y => y.AccountId == x.ProductID.Substring(6, 6)).Select(y => y.ShortName).DefaultIfEmpty("").FirstOrDefault(),
                             LogisticsAreaID = x.LogisticsAreaID,
                             IdentifiedStockID = x.IdentifiedStockID,
                             ConfirmedScrapQty = x.ConfirmedScrapQty,
                             ConfirmedQty = x.ConfirmedQty,
                             IncreasingQty = x.IncreasingQty,
                             DecreasingQty = x.DecreasingQty,
                             EffectiveQty = x.EffectiveQty,
                             RouteCardID = x.RouteCardID,
                             DocStatus = x.DocStatus,
                             DocStatusName = x.DocStatusName,
                             RouteCardCreateDate = x.RouteCardCreateDate,
                             RouteCardTransferDate = x.RouteCardTransferDate,
                             TransferID = x.TransferID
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

        [HttpGet("ConfirmWarehouse_History_ByConfID/{confrimID}")]
        public IActionResult ConfirmWarehouse_History_ByConfID(Int64 confrimID)
        {
            try
            {
                var a = db.DUMPDATA_SAP_Accounts.Select(x => x).ToList();

                var b = (from x in db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s
                         join y in db.PN_RouteCard_Headers on x.RouteCardID equals y.RouteCardID into aa
                         from a1 in aa.DefaultIfEmpty()
                         where !(x.ConfTypeID == 1 && x.ReversalStatusID == 4) && !(x.ConfTypeID == 2 && x.ReversalStatusID == 1) && x.ConfirmedQty > 0 && x.ConfID == confrimID
                         select new
                         {
                             ConfID = x.ConfID,
                             ConfTypeID = x.ConfTypeID,
                             ConfTypeText = x.ConfTypeText,
                             ReversalStatusID = x.ReversalStatusID,
                             ReversalStatusText = x.ReversalStatusText,
                             ReversedConfirmationID = x.ReversedConfirmationID,
                             CreatedOn = x.CreatedOn,
                             ActualExecutionOnDate = x.ActualExecutionOnDate,
                             SapProductionOrder = x.SapProductionOrder,
                             AxOrderNo = x.AxOrderNo,
                             TaskID = x.TaskID,
                             ProductID = x.ProductID,
                             ProductText = x.ProductText,
                             ProductCategoryID = x.ProductCategoryID,
                             ProductCategoryText = x.ProductCategoryText,
                             LogisticsAreaID = x.LogisticsAreaID,
                             IdentifiedStockID = x.IdentifiedStockID,
                             ConfirmedScrapQty = x.ConfirmedScrapQty,
                             ConfirmedQty = x.ConfirmedQty,
                             IncreasingQty = x.IncreasingQty,
                             DecreasingQty = x.DecreasingQty,
                             EffectiveQty = x.EffectiveQty,
                             RouteCardID = x.RouteCardID,
                             DocStatus = (a1 == null ? 0 : a1.DocStatus),
                             DocStatusName = (a1 == null ? "" :
                                              a1.DocStatus == 0 ? "รอสร้างเอกสาร" :
                                              a1.DocStatus == 1 ? "Production Create" :
                                              a1.DocStatus == 2 ? "Send To WH" :
                                              a1.DocStatus == 3 ? "Error ขั้นตอนนำเข้าข้อมูล" :
                                              a1.DocStatus == 4 ? "กำลังนำเข้าข้อมูล Confirm Transfer" :
                                              a1.DocStatus == 5 ? "Transfer สำเร็จ" : ""),
                             RouteCardCreateDate = (a1 == null ? (DateTime?)null : a1.CreateDate),
                             RouteCardTransferDate = (a1 == null ? null : a1.SAP_TransferConfirmationDate),
                             TransferID = (a1 == null ? null : a1.SAP_TransferConfirmationID)
                         }).ToList();



                var q = (from x in b
                         select new
                         {
                             ConfID = x.ConfID,
                             ConfTypeID = x.ConfTypeID,
                             ConfTypeText = x.ConfTypeText,
                             ReversalStatusID = x.ReversalStatusID,
                             ReversalStatusText = x.ReversalStatusText,
                             ReversedConfirmationID = x.ReversedConfirmationID,
                             CreatedOn = x.CreatedOn,
                             ActualExecutionOnDate = x.ActualExecutionOnDate,
                             SapProductionOrder = x.SapProductionOrder,
                             AxOrderNo = x.AxOrderNo,
                             TaskID = x.TaskID,
                             ProductID = x.ProductID,
                             ProductText = x.ProductText,
                             ProductCategoryID = x.ProductCategoryID,
                             ProductCategoryText = x.ProductCategoryText,
                             CustID = a.Where(y => y.AccountId == x.ProductID.Substring(6, 6)).Select(y => y.ShortName).DefaultIfEmpty("").FirstOrDefault(),
                             LogisticsAreaID = x.LogisticsAreaID,
                             IdentifiedStockID = x.IdentifiedStockID,
                             ConfirmedScrapQty = x.ConfirmedScrapQty,
                             ConfirmedQty = x.ConfirmedQty,
                             IncreasingQty = x.IncreasingQty,
                             DecreasingQty = x.DecreasingQty,
                             EffectiveQty = x.EffectiveQty,
                             RouteCardID = x.RouteCardID,
                             DocStatus = x.DocStatus,
                             DocStatusName = x.DocStatusName,
                             RouteCardCreateDate = x.RouteCardCreateDate,
                             RouteCardTransferDate = x.RouteCardTransferDate,
                             TransferID = x.TransferID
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

        [HttpPost("ProductionConfirmFg_To_WH06_ByConfrimID/{confrimID}")]
        public IActionResult ProductionConfirmFg_To_WH06_ByConfrimID(Int64 confrimID)
        {
            try
            {
                List<DUMPDATA_SAP_ProductionConfirmFg_To_WH06> listConf = fnDataSap.ProductionConfirmFg_To_WH06_ByConfrimID("Prod", confrimID);

                if (listConf.Count() > 0)
                {
                    List<Int64> ListReversedConfirmationID = new List<Int64>();

                    foreach (var item in listConf)
                    {
                        DUMPDATA_SAP_ProductionConfirmFg_To_WH06 x = new DUMPDATA_SAP_ProductionConfirmFg_To_WH06();

                        x.ConfID = Convert.ToInt64(item.ConfID);
                        x.ConfTypeID = Convert.ToInt32(item.ConfTypeID);
                        x.ConfTypeText = item.ConfTypeText;
                        x.ReversalStatusID = Convert.ToInt32(item.ReversalStatusID);
                        x.ReversalStatusText = item.ReversalStatusText;
                        x.ReversedConfirmationID = item.ReversedConfirmationID;

                        if (item.ReversedConfirmationID != null)
                        {
                            ListReversedConfirmationID.Add(Convert.ToInt64(item.ReversedConfirmationID));
                        }

                        x.CreatedOn = item.CreatedOn;
                        x.ActualExecutionOnDate = item.ActualExecutionOnDate;

                        if (x.ActualExecutionOnDate < new DateTime(2022,1,1))
                        {
                            Response.StatusCode = StatusCodes.Status400BadRequest;
                            return new JsonResult("ไม่สามารถใส่ ConfID ของปีต่ำกว่า 2022 ได้ !!");
                        }

                        x.SapProductionOrder = item.SapProductionOrder;
                        x.AxOrderNo = item.AxOrderNo;
                        x.TaskID = Convert.ToInt64(item.TaskID);
                        x.ProductID = item.ProductID;
                        x.ProductText = item.ProductText;
                        x.ProductCategoryID = item.ProductCategoryID;
                        x.ProductCategoryText = item.ProductCategoryText;
                        x.LogisticsAreaID = item.LogisticsAreaID;
                        x.IdentifiedStockID = item.IdentifiedStockID;
                        x.ConfirmedScrapQty = Convert.ToDecimal(item.ConfirmedScrapQty);
                        x.ConfirmedQty = Convert.ToDecimal(item.ConfirmedQty);
                        x.IncreasingQty = Convert.ToDecimal(item.IncreasingQty);
                        x.DecreasingQty = Convert.ToDecimal(item.DecreasingQty);
                        x.EffectiveQty = Convert.ToDecimal(item.DecreasingQty);
                        x.AddManual = true;

                        db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s.Add(x);
                    }

                    var Reversal = db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s.Where(x => ListReversedConfirmationID.Contains(x.ConfID)).ToList();
                    Reversal.ForEach(x =>
                    {
                        x.ReversalStatusID = 4;
                        x.ReversalStatusText = "Canceled";
                    });

                    db.SaveChanges();
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult("Success");
                }
                else
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบ ConfirmID นี้ !!");
                }             
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult("ไม่สามารถบันทึกข้อมูลได้"+ Environment.NewLine + ex.Message);
            }
        }
    }
}