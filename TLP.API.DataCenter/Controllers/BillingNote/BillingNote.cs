using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DbModels;
using GreatFriends.ThaiBahtText;

namespace TLP.API.DataCenter.Controllers.BillingNote
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class BillingNote : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        public BillingNote(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        /* ดึงข้อมูล Invoice จาก SAP */
        [HttpGet("Get_Invoice_ForBillingNote_Sap/{AccountId}/{filterDateType}/{fDate}/{tDate}")]
        public IActionResult Get_Invoice_ForBillingNote_Sap(string AccountId, int filterDateType, string fDate, string tDate)
        {
            try
            {
                List<clsBillingNote> bill = fnDataSap.Get_BillingNote("Prod", AccountId, filterDateType, fDate, tDate);
                if (bill== null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(null);
                }

                var q = (from a in bill//from a in fnDataSap.Get_BillingNote("Prod", AccountId, filterDateType, fDate, tDate)
                         join b in db.AC_BillingNote_DocLines on a.InvoiceId equals b.InvoiceId into b2
                         from c in b2.DefaultIfEmpty()
                         join d in db.DUMPDATA_SAP_Accounts on a.AccountId equals d.AccountId into d2
                         from e in d2.DefaultIfEmpty()
                         where c == null
                         select new
                         {
                             AccountId = a.AccountId,
                             ShotName = (e == null ? "-" : e.ShortName),
                             InvoiceId = a.InvoiceId,
                             InvoiceDate = a.InvoiceDate,
                             AR_StatusId = a.AR_StatusId,
                             AR_StatusName = a.AR_StatusName,
                             NetPrice = Convert.ToDecimal(a.NetPrice),
                             TaxPrice = Convert.ToDecimal(a.TaxPrice),
                             TotalPrice = Convert.ToDecimal(a.TotalPrice)
                             //}).ToList();//.OrderBy(x => x.InvoiceDate).ThenBy(x => x.InvoiceId);
                         }).GroupBy(x => new { x.AccountId, x.ShotName, x.InvoiceId, x.InvoiceDate,x.AR_StatusId,x.AR_StatusName })
                         .Select( g=> new
                         {
                             AccountId = g.Key.AccountId,
                             ShotName = g.Key.ShotName,
                             InvoiceId = g.Key.InvoiceId,
                             InvoiceDate = g.Key.InvoiceDate,
                             AR_StatusId = g.Key.AR_StatusId,
                             AR_StatusName = g.Key.AR_StatusName,
                             NetPrice = g.Sum(s => s.NetPrice),
                             TaxPrice = g.Sum(s => s.TaxPrice),
                             TotalPrice = g.Sum(s => s.TotalPrice)
                         });

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Create")]
        public IActionResult CreateBillingNote(AC_BillingNote_DocHeader note)
        {
            try
            {
                //decimal amount = 121.50M;
                //string s = amount.ThaiBahtText();
                if (note.AC_BillingNote_DocLines.Count == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่ได้เลือกรายการ Invoice");
                }
                else
                {
                    try
                    {
                        var cust = db.DUMPDATA_SAP_Accounts.Where(x => x.AccountId == note.AccountId).Select(x => x).FirstOrDefault();

                        note.ShortName = cust.ShortName;
                        note.AccountName = cust.AccountName;
                        note.Address = cust.Address;

                        DateTime BillDate = Convert.ToDateTime(note.BillDate);

                        note.DocId = DocIdBillingNote(BillDate)[1];
                        note.BillDate = BillDate;
                        note.CreateDate = DateTime.Now;

                        note.TotalNetPrice = note.AC_BillingNote_DocLines.Sum(x => x.NetPrice);
                        note.TotalVatPrice = note.AC_BillingNote_DocLines.Sum(x => x.VatPrice);
                        note.TotalGrossPrice = note.AC_BillingNote_DocLines.Sum(x => x.GrossPrice);
                        note.ThaiBahtText = note.TotalGrossPrice.ThaiBahtText();

                        db.AC_BillingNote_DocHeaders.Add(note);
                        db.SaveChanges();

                        Response.StatusCode = StatusCodes.Status200OK;
                        return new JsonResult(note.DocId);
                    }
                    catch (Exception ex)
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult(ex);
                    }
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        private List<string> DocIdBillingNote(DateTime billDate)
        {
            try
            {
                List<string> RunningText = new List<string>();

                var LastId = db.AC_RunningNumberLogs.Where(x => x.RunningKey == "BN" && x.Year == billDate.Year && x.Month == billDate.Month).FirstOrDefault();

                if (LastId != null)
                {
                    LastId.RunningNumber = LastId.RunningNumber + 1;
                    var _yyyy = billDate.Year.ToString();
                    var _mm = (billDate.Month.ToString().PadLeft(2, '0'));
                    string Unique = "BN" + _yyyy + _mm + "-" + LastId.RunningNumber.ToString().PadLeft(4, '0');
                    LastId.RunningNumberText = Unique;

                    RunningText.Add(LastId.RunningNumber.ToString());
                    RunningText.Add(Unique);

                    db.SaveChanges();
                }
                else
                {
                    AC_RunningNumberLog newLog = new AC_RunningNumberLog();

                    newLog.RunningKey = "BN";
                    newLog.Year = Convert.ToInt16(billDate.Year);
                    newLog.Month = Convert.ToInt16(billDate.Month);
                    newLog.RunningNumber = 1;

                    var _yyyy = billDate.Year.ToString();
                    var _mm = (billDate.Month.ToString().PadLeft(2, '0'));
                    string Unique = "BN" + _yyyy + _mm + "-" + newLog.RunningNumber.ToString().PadLeft(4, '0');
                    newLog.RunningNumberText = Unique;

                    RunningText.Add(newLog.RunningNumber.ToString());
                    RunningText.Add(Unique);

                    db.AC_RunningNumberLogs.Add(newLog);
                    db.SaveChanges();
                }

                return RunningText;
            }
            catch (Exception)
            {
                return null;
            }
        }

        [HttpPost("AddLine")]
        public IActionResult AddLine(AC_BillingNote_DocHeader note)
        {
            try
            {
                if (note.AC_BillingNote_DocLines.Count == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่ได้เลือกรายการ Invoice");
                }
                else
                {
                    try
                    {
                        var bill = db.AC_BillingNote_DocHeaders.Where(x => x.DocId == note.DocId && x.AccountId == note.AccountId).Select(x => x).FirstOrDefault();
                        if (bill == null )
                        {
                            Response.StatusCode = StatusCodes.Status400BadRequest;
                            return new JsonResult("ไม่พบเอกสาร Billing Note ID : " + note.DocId);
                        }

                        foreach (var item in note.AC_BillingNote_DocLines)
                        {
                            item.AC_BillingNote_DocHeaderId = bill.Id;
                            db.AC_BillingNote_DocLines.Add(item);
                        }
                     
                        db.SaveChanges();

                        /****************************************** คำนวนผลรวม ใหม่ ******************************************/

                        bill.TotalNetPrice = db.AC_BillingNote_DocLines.Where(x => x.AC_BillingNote_DocHeaderId == bill.Id).Sum(x => x.NetPrice);
                        bill.TotalVatPrice = db.AC_BillingNote_DocLines.Where(x => x.AC_BillingNote_DocHeaderId == bill.Id).Sum(x => x.VatPrice);
                        bill.TotalGrossPrice = db.AC_BillingNote_DocLines.Where(x => x.AC_BillingNote_DocHeaderId == bill.Id).Sum(x => x.GrossPrice);
                        bill.ThaiBahtText = bill.TotalGrossPrice.ThaiBahtText();
                        db.Update(bill);
                        db.SaveChanges();

                        /***************************************************************************************************/
                       
                        Response.StatusCode = StatusCodes.Status200OK;
                        return new JsonResult(note.DocId);
                    }
                    catch (Exception ex)
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult(ex);
                    }
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }


        [HttpGet("Get_BillingNoteByDate/{fDate}/{tDate}")]
        public IActionResult Get_BillingNoteByDate(string fDate, string tDate)
        {
            try
            {
                string[] _fdateStr = fDate.Replace("%2F", "/").Split("/");
                string[] _tdateStr = tDate.Replace("%2F", "/").Split("/");

                DateTime _fDate = new DateTime(Convert.ToInt32(_fdateStr[2]), Convert.ToInt32(_fdateStr[1]), Convert.ToInt32(_fdateStr[0]));
                DateTime _tDate = new DateTime(Convert.ToInt32(_tdateStr[2]), Convert.ToInt32(_tdateStr[1]), Convert.ToInt32(_tdateStr[0]));

                var q = (from x in db.AC_BillingNote_DocHeaders
                         where x.BillDate >= _fDate && x.BillDate <= _tDate
                         select new
                         {
                             Id = x.Id,
                             AccountId = x.AccountId,
                             ShortName = x.ShortName,
                             AccountName = x.AccountName,
                             Address = x.Address,
                             DocId = x.DocId,
                             BillDate = x.BillDate,
                             PaymentTerms = x.PaymentTerms,
                             DueDate = x.DueDate,
                             ReffNo = x.ReffNo,
                             Remark = x.Remark,
                             ThaiBahtText = x.ThaiBahtText,
                             TotalNetPrice = x.TotalNetPrice,
                             TotalVatPrice = x.TotalVatPrice,
                             TotalGrossPrice = x.TotalGrossPrice,
                             CreateDate = x.CreateDate,
                             ReceiptId = x.AC_BillingNote_Receipts.Select(y => y.Id).FirstOrDefault(),
                             ReceiptDocId = x.AC_BillingNote_Receipts.Select(y => y.DocId).FirstOrDefault(),
                             CountLine = x.AC_BillingNote_DocLines.Count
                         }).ToList().OrderBy(x => x.Id);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        //[HttpGet("TEST/{fDate}/{tDate}")]
        //public IActionResult TEST(string fDate, string tDate)
        //{
        //    try
        //    {
        //        string[] _fdateStr = fDate.Replace("%2F", "/").Split("/");
        //        string[] _tdateStr = tDate.Replace("%2F", "/").Split("/");

        //        DateTime _fDate = new DateTime(Convert.ToInt32(_fdateStr[2]), Convert.ToInt32(_fdateStr[1]), Convert.ToInt32(_fdateStr[0]));
        //        DateTime _tDate = new DateTime(Convert.ToInt32(_tdateStr[2]), Convert.ToInt32(_tdateStr[1]), Convert.ToInt32(_tdateStr[0]));

        //        //DateTime _fDate = Convert.ToDateTime(fDate.Replace("%2F", "/"));
        //        //DateTime _tDate = Convert.ToDateTime(tDate.Replace("%2F", "/"));

        //        string str = _fDate + Environment.NewLine + _tDate;

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(new { _fDate , _tDate });
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex.Message);
        //    }
        //}

        [HttpGet("Get_BillingNoteById/{Id}")]
        public IActionResult Get_BillingNoteById(Int64 Id)
        {
            try
            {
                var q = (from x in db.AC_BillingNote_DocHeaders
                         where x.Id == Id
                         select new
                         {
                             Id = x.Id,
                             AccountId = x.AccountId,
                             ShortName = x.ShortName,
                             AccountName = x.AccountName,
                             Address = x.Address,
                             DocId = x.DocId,
                             BillDate = x.BillDate,
                             PaymentTerms = x.PaymentTerms,
                             DueDate = x.DueDate,
                             ReffNo = x.ReffNo,
                             Remark = x.Remark,
                             ThaiBahtText = x.ThaiBahtText,
                             TotalNetPrice = x.TotalNetPrice,
                             TotalVatPrice = x.TotalVatPrice,
                             TotalGrossPrice = x.TotalGrossPrice,
                             CreateDate = x.CreateDate,
                             AC_BillingNote_DocLines = (from y in x.AC_BillingNote_DocLines
                                                        orderby y.InvoiceId,y.InvoiceDate
                                                        select new
                                                        {
                                                            Id = y.Id,
                                                            AC_BillingNote_DocHeaderId = y.AC_BillingNote_DocHeaderId,
                                                            InvoiceId = y.InvoiceId,
                                                            InvoiceDate = y.InvoiceDate,
                                                            NetPrice = y.NetPrice,
                                                            VatPrice = y.VatPrice,
                                                            GrossPrice = y.GrossPrice
                                                        })
                         }).ToList();
                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut("UpdateBillingNote")]
        public IActionResult UpdateReceipt(AC_BillingNote_DocHeader note)
        {
            try
            {

                note.TotalNetPrice = db.AC_BillingNote_DocLines.Where(x => x.AC_BillingNote_DocHeaderId == note.Id).Sum(x => x.NetPrice);
                note.TotalVatPrice = db.AC_BillingNote_DocLines.Where(x => x.AC_BillingNote_DocHeaderId == note.Id).Sum(x => x.VatPrice);
                note.TotalGrossPrice = db.AC_BillingNote_DocLines.Where(x => x.AC_BillingNote_DocHeaderId == note.Id).Sum(x => x.GrossPrice);
                note.ThaiBahtText = note.TotalGrossPrice.ThaiBahtText();

                db.Update(note);
                db.SaveChanges();

                var q = (from x in db.AC_BillingNote_DocHeaders
                         where x.Id == note.Id
                         select new
                         {
                             Id = x.Id,
                             AccountId = x.AccountId,
                             ShortName = x.ShortName,
                             AccountName = x.AccountName,
                             Address = x.Address,
                             DocId = x.DocId,
                             BillDate = x.BillDate,
                             PaymentTerms = x.PaymentTerms,
                             DueDate = x.DueDate,
                             ReffNo = x.ReffNo,
                             Remark = x.Remark,
                             ThaiBahtText = x.ThaiBahtText,
                             TotalNetPrice = x.TotalNetPrice,
                             TotalVatPrice = x.TotalVatPrice,
                             TotalGrossPrice = x.TotalGrossPrice,
                             CreateDate = x.CreateDate,
                             AC_BillingNote_DocLines = (from y in x.AC_BillingNote_DocLines
                                                        select new 
                                                        {
                                                            Id = y.Id,
                                                            AC_BillingNote_DocHeaderId = y.AC_BillingNote_DocHeaderId,
                                                            InvoiceId = y.InvoiceId,
                                                            InvoiceDate = y.InvoiceDate,
                                                            NetPrice = y.NetPrice,
                                                            VatPrice = y.VatPrice,
                                                            GrossPrice = y.GrossPrice,
                                                        })
                         }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpDelete("DeleteLine/{Id}")]
        public ActionResult DeleteLine(Int64 Id)
        {
            try
            {
                //var delete = new AC_BillingNote_DocLine { Id = Id };
                var delete = db.AC_BillingNote_DocLines.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
                if (delete == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบรายการที่ต้องการลบ !!!");
                }

                db.Remove(delete);
                db.SaveChanges();

                /****************************************** คำนวนผลรวม ใหม่ ******************************************/

                var bill = db.AC_BillingNote_DocHeaders.Where(x => x.Id == delete.AC_BillingNote_DocHeaderId).Select(x => x).FirstOrDefault();
                bill.TotalNetPrice = db.AC_BillingNote_DocLines.Where(x => x.AC_BillingNote_DocHeaderId == bill.Id).Sum(x => x.NetPrice);
                bill.TotalVatPrice = db.AC_BillingNote_DocLines.Where(x => x.AC_BillingNote_DocHeaderId == bill.Id).Sum(x => x.VatPrice);
                bill.TotalGrossPrice = db.AC_BillingNote_DocLines.Where(x => x.AC_BillingNote_DocHeaderId == bill.Id).Sum(x => x.GrossPrice);
                bill.ThaiBahtText = bill.TotalGrossPrice.ThaiBahtText();
          
                db.Update(bill);
                db.SaveChanges();

                /***************************************************************************************************/

                var q = (from x in db.AC_BillingNote_DocHeaders
                         where x.Id == bill.Id
                         select new
                         {
                             Id = x.Id,
                             AccountId = x.AccountId,
                             ShortName = x.ShortName,
                             AccountName = x.AccountName,
                             Address = x.Address,
                             DocId = x.DocId,
                             BillDate = x.BillDate,
                             PaymentTerms = x.PaymentTerms,
                             DueDate = x.DueDate,
                             ReffNo = x.ReffNo,
                             Remark = x.Remark,
                             ThaiBahtText = x.ThaiBahtText,
                             TotalNetPrice = x.TotalNetPrice,
                             TotalVatPrice = x.TotalVatPrice,
                             TotalGrossPrice = x.TotalGrossPrice,
                             CreateDate = x.CreateDate,
                             AC_BillingNote_DocLines = (from y in x.AC_BillingNote_DocLines
                                                        select new AC_BillingNote_DocLine
                                                        {
                                                            Id = y.Id,
                                                            AC_BillingNote_DocHeaderId = y.AC_BillingNote_DocHeaderId,
                                                            InvoiceId = y.InvoiceId,
                                                            InvoiceDate = y.InvoiceDate,
                                                            NetPrice = y.NetPrice,
                                                            VatPrice = y.VatPrice,
                                                            GrossPrice = y.GrossPrice,
                                                        })
                         }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }     

    }
}
