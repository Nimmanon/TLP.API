using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.RouteCard
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class RouteCard : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        //private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        public RouteCard(dbDataCenter_Context db)
        {
            this.db = db;
            //this.fnDataSap = new fnDataSap(db);
        }

        [HttpGet("RouteCardHeader_GetAll/{cancel}/{fDate}/{tDate}")]
        public IActionResult GetRouteCardHeader(bool cancel, string fDate, string tDate)
        {
            try
            {
                List<int> status = new List<int>();

                if (cancel == true)
                {
                    status = new List<int> { 0, 1, 2, 3, 4, 5 };
                }
                else 
                {
                    status = new List<int> {  1, 2, 3, 4, 5 };
                }

                List<int> statusInProcess = new List<int>() { 1, 2, 3, 4 };

                string[] strfDate = fDate.Split("%2F");
                string[] strtDate = tDate.Split("%2F");

                DateTime _fDate = new DateTime(Convert.ToInt32(strfDate[2]), Convert.ToInt32(strfDate[1]), Convert.ToInt32(strfDate[0]), 0, 0, 0);
                DateTime _tDate = new DateTime(Convert.ToInt32(strtDate[2]), Convert.ToInt32(strtDate[1]), Convert.ToInt32(strtDate[0]), 23, 59, 59);

                var emp = db.Get_Employee.FromSqlRaw("EXEC Get_Biosoft_Employee").ToList();

                var tmp = (from x in db.PN_RouteCard_Headers
                           where (status.Contains(x.DocStatus)  && x.CreateDate >= _fDate && x.CreateDate <= _tDate) || statusInProcess.Contains(x.DocStatus)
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

        [HttpPost("Create_RouteCard")]
        public string Create_RouteCard(PN_RouteCard_Header item)
        {
            try
            {

                var checkDetail = db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s.Where(x => item.PN_RouteCard_ConfirmationDetails.Select(y => y.ConfID).Contains(x.ConfID)).GroupBy(x => new { account = x.ProductID.Substring(6, 6), type = x.ProductID.Substring(x.ProductID.Length - 2, x.ProductID.Length)}).Select(x=>new { x.Key.account,x.Key.type }).ToList();
                if (checkDetail.Count > 1)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;

                    string msgError = "ไม่สามารสร้างเอกสาร เบอร์ Product ลูกค้าต่างกัน หรือ ประเภท B , N รวมกันได้ !!";

                    foreach (var chk in checkDetail)
                    {
                        msgError = msgError + Environment.NewLine + chk.account + " : " + chk.type;
                    }

                    return msgError;
                }

                DateTime now = DateTime.Now;
                Int32 yyyy = now.Year;
                Int32 mm = now.Month;

                if (string.IsNullOrEmpty(item.CreateBy))
                {
                    string msgError = "รหัสพนักงานไม่ถูกต้อง !!";

                    foreach (var chk in checkDetail)
                    {
                        msgError = msgError + Environment.NewLine + chk.account + " : " + chk.type;
                    }

                    return msgError;
                }

                //item.CreateBy = "3605";
                item.CreateDate = now;
                item.DocStatus = 1;

                List<string> RunningText = DocIdRouteCard(yyyy, mm, now);

                item.RouteCardID = RunningText[1];

                string dupError = "";

                List<Int64> ListConfirmationID = new List<Int64>();
                foreach (var conf in item.PN_RouteCard_ConfirmationDetails)
                {
                    ListConfirmationID.Remove(conf.ConfID); //ลบ Conf ID กันส่งมาซ้ำ
                    ListConfirmationID.Add(conf.ConfID);
                    conf.Cancel = false;

                    if (item.PN_RouteCard_ConfirmationDetails.Where(x=>x.ConfID == conf.ConfID).Count() > 1)
                    {
                        item.PN_RouteCard_ConfirmationDetails.Remove(conf);
                        continue;
                    }                    

                    var confDup = db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s.Where(x => x.ConfID == conf.ConfID && x.RouteCardID != null).FirstOrDefault();
                    if (confDup != null)
                    {
                        dupError = dupError + Environment.NewLine + "Confirm ID : " + confDup.ConfID + " : ถูกเลือกไปแล้ว";
                    }
                    var confDupError = db.PN_RouteCard_ConfirmationDetails.Where(x => x.ConfID == conf.ConfID && x.Cancel == false).FirstOrDefault();
                    if (confDupError != null)
                    {
                        dupError = dupError + Environment.NewLine + "Confirm ID : " + confDup.ConfID + " : ถูกเลือกไปแล้ว เกิดปัญหาข้อมูลไม่พร้อมใช้งาน แจ้ง 503 เพื่อให้ IT ตรวจสอบ !!!";
                    }

                }

                if (dupError != "")
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return dupError;
                }

                var newRouteCard = db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s.Where(x => ListConfirmationID.Contains(x.ConfID)).ToList();
                newRouteCard.ForEach(x =>
                {
                    x.RouteCardID = item.RouteCardID;
                });

                db.PN_RouteCard_Headers.Add(item);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return item.RouteCardID;
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return ex.Message;
            }
        }

        private List<string> DocIdRouteCard(Int32 yyyy, Int32 mm, DateTime now)
        {
            try
            {
                List<string> RunningText = new List<string>();

                var LastId = db.PN_RouteCard_RunningNumberLogs.Where(x => x.Year == yyyy && x.Month == mm).FirstOrDefault();

                if (LastId != null)
                {
                    LastId.RunningNumber = LastId.RunningNumber + 1;
                    var _yyyy = yyyy.ToString();
                    var _mm = (mm.ToString().PadLeft(2, '0'));
                    string Unique = "RC" + _yyyy + _mm + LastId.RunningNumber.ToString().PadLeft(5, '0');
                    LastId.RunningNumberText = Unique;

                    RunningText.Add(LastId.RunningNumber.ToString());
                    RunningText.Add(Unique);

                    db.SaveChanges();
                }
                else
                {
                    PN_RouteCard_RunningNumberLog newLog = new PN_RouteCard_RunningNumberLog();

                    newLog.Year = Convert.ToInt16(yyyy);
                    newLog.Month = Convert.ToInt16(mm);
                    newLog.RunningNumber = 1;

                    var _yyyy = yyyy.ToString();
                    var _mm = (mm.ToString().PadLeft(2, '0'));
                    string Unique = "RC" + _yyyy + _mm + newLog.RunningNumber.ToString().PadLeft(5, '0');
                    newLog.RunningNumberText = Unique;

                    RunningText.Add(newLog.RunningNumber.ToString());
                    RunningText.Add(Unique);

                    db.PN_RouteCard_RunningNumberLogs.Add(newLog);
                    db.SaveChanges();
                }

                return RunningText;
            }
            catch (Exception)
            {
                return null;
            }
        }

        [HttpGet("RouteCardDetail_ByID/{Id}")]
        public IActionResult GetRouteCardDetail(Int64 Id)
        {
            try
            {
                var a = db.DUMPDATA_SAP_Accounts.Select(x => x).ToList();

                var b = (from x in db.PN_RouteCard_ConfirmationDetails
                         join y in db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s on x.ConfID equals y.ConfID into y2
                         from z in y2.DefaultIfEmpty()
                         where x.PN_RouteCard_HeaderId == Id && z.ReversalStatusID != 4
                         select new
                         {
                             Id = x.Id,
                             PN_RouteCard_HeaderId = x.PN_RouteCard_HeaderId,
                             ConfID = x.ConfID,
                             ProductID = (z==null ? "" : z.ProductID),
                             ProductText = (z == null ? "" : z.ProductText),
                             CustID = "",
                             IdentifiedStockID = (z == null ? "" : z.IdentifiedStockID),
                             ConfirmedQty = ((z == null ? 0 : z.ConfirmedQty) - (x.SampleConfirmedQty == null ? 0 : x.SampleConfirmedQty)),
                             SampleConfirmedQty = x.SampleConfirmedQty,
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
                             SampleConfirmedQty = x.SampleConfirmedQty,
                             Cancel = x.Cancel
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

        [HttpPut("Split_SampleConfirmation/{Id}/{SampleConfirmation}")]
        public string Split_SampleConfirmation(Int64 Id,decimal SampleConfirmation)
        {
            try
            {
                var ConfirmationDetails = db.PN_RouteCard_ConfirmationDetails.Where(x => x.Id == Id && (x.Cancel == false && x.PN_RouteCard_Header.DocStatus == 1)).FirstOrDefault();

                if (ConfirmationDetails == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return "ไม่เจอรายการที่เลือก !!!";
                }

                decimal SampleQty = ConfirmationDetails.SampleConfirmedQty.GetValueOrDefault();
                decimal ConfirmationQty = db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s.Where(x => x.ConfID == ConfirmationDetails.ConfID).Select(x => x.ConfirmedQty).FirstOrDefault();

                ConfirmationDetails.SampleConfirmedQty = (SampleQty + SampleConfirmation);

                if (ConfirmationDetails.SampleConfirmedQty > ConfirmationQty || ConfirmationDetails.SampleConfirmedQty < 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return "ผลรวม Sample มากกว่า  หรือ น้อยกว่า ConfirmationQty !!!";
                }

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return "Success";
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return ex.Message;
            }
        }

        [HttpPost("Cancel_RouteCard/{Id}")]
        public string Cancel_RouteCard(Int64 Id)
        {
            try
            {
                DateTime now = DateTime.Now;
                List<Int64> ListConfirmationID = new List<Int64>();

                var routeCard = db.PN_RouteCard_Headers.Where(x => x.Id == Id && x.DocStatus == 1).FirstOrDefault();
                if (routeCard == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return "Not Update";
                }

                routeCard.DocStatus = 0;
                routeCard.ErrorMessage = null;

                var ConfirmationDetails = db.PN_RouteCard_ConfirmationDetails.Where(x => x.PN_RouteCard_HeaderId == Id && x.Cancel == false).ToList();
                ConfirmationDetails.ForEach(x =>
                {
                    x.Cancel = true;
                    x.CancelBy = "3605";
                    x.CancelDate = now;

                    ListConfirmationID.Add(x.ConfID);
                });

                var cancelDump = db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s.Where(x => ListConfirmationID.Contains(x.ConfID) && x.RouteCardID == routeCard.RouteCardID).ToList();
                cancelDump.ForEach(x =>
                {
                    x.RouteCardID = null;
                });

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return "Success";
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return ex.Message;
            }
        }

        [HttpPost("Cancel_ConfirmLine/{Id}")]
        public string Cancel_ConfirmLine(Int64 Id)
        {
            try
            {
                DateTime now = DateTime.Now;

                var cancel = db.PN_RouteCard_ConfirmationDetails.Where(x => x.Id == Id && x.PN_RouteCard_Header.DocStatus == 1 && x.Cancel == false).FirstOrDefault();
                if (cancel == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return "Not Update";
                }
                cancel.Cancel = true;
                cancel.CancelBy = "3605";
                cancel.CancelDate = now;

                var RouteCardID = db.PN_RouteCard_Headers.Where(x => x.Id == cancel.PN_RouteCard_HeaderId).Select(x => x.RouteCardID).FirstOrDefault();

                var cancelDump = db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s.Where(x => x.ConfID == cancel.ConfID && x.RouteCardID == RouteCardID).FirstOrDefault();
                if (cancelDump != null)
                {
                    cancelDump.RouteCardID = null;
                }

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return "Success";
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return ex.Message;
            }
        }

        [HttpPost("SendToWH/{Id}")]
        public string SendToWH(Int64 Id)
        {
            try
            {
                DateTime now = DateTime.Now;

                var send = db.PN_RouteCard_Headers.Where(x => x.Id == Id && x.DocStatus == 1 && x.PN_RouteCard_ConfirmationDetails.Where(y => y.Cancel == false).Count() > 0).FirstOrDefault();
                if (send == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return "No Action";
                }

                send.DocStatus = 2;
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return "Success";
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return ex.Message;
            }
        }

        //[HttpGet("RouteCardHistory_Transfer_ByDate/{fDate}/{tDate}")]
        //public IActionResult RouteCardDetail_ByDate(string fDate, string tDate)
        //{
        //    try
        //    {
        //        var a = db.DUMPDATA_SAP_Accounts.Select(x => x).ToList();

        //        var b = (from x in db.PN_RouteCard_ConfirmationDetails
        //                 join y in db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s on x.ConfID equals y.ConfID into y2
        //                 from z in y2.DefaultIfEmpty()
        //                 where x.PN_RouteCard_HeaderId == Id && z.ReversalStatusID != 4
        //                 select new
        //                 {
        //                     Id = x.Id,
        //                     PN_RouteCard_HeaderId = x.PN_RouteCard_HeaderId,
        //                     ConfID = x.ConfID,
        //                     ProductID = (z == null ? "" : z.ProductID),
        //                     ProductText = (z == null ? "" : z.ProductText),
        //                     CustID = "",
        //                     IdentifiedStockID = (z == null ? "" : z.IdentifiedStockID),
        //                     ConfirmedQty = (z == null ? 0 : z.ConfirmedQty),
        //                     Cancel = x.Cancel

        //                 }).ToList();

        //        var q = (from x in b
        //                 select new
        //                 {
        //                     Id = x.Id,
        //                     PN_RouteCard_HeaderId = x.PN_RouteCard_HeaderId,
        //                     ConfID = x.ConfID,
        //                     ProductID = x.ProductID,
        //                     ProductText = x.ProductText,
        //                     CustID = a.Where(y => y.AccountId == x.ProductID.Substring(6, 6)).Select(y => y.ShortName).DefaultIfEmpty("").FirstOrDefault(),
        //                     IdentifiedStockID = x.IdentifiedStockID,
        //                     ConfirmedQty = x.ConfirmedQty,
        //                     Cancel = x.Cancel
        //                 }).ToList();

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(q);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status400BadRequest;
        //        return new JsonResult(ex.Message);
        //    }
        //}
    }
}
