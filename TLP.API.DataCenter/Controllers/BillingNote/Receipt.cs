using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.BillingNote
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class Receipt : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public Receipt(dbDataCenter_Context db)
        {
            this.db = db;
        }


        [HttpGet("Get_ReceiptByDate/{fDate}/{tDate}")]
        public IActionResult Get_ReceiptByDate(string fDate, string tDate)
        {
            try
            {
                string[] _fdateStr = fDate.Replace("%2F", "/").Split("/");
                string[] _tdateStr = tDate.Replace("%2F", "/").Split("/");

                DateTime _fDate = new DateTime(Convert.ToInt32(_fdateStr[2]), Convert.ToInt32(_fdateStr[1]), Convert.ToInt32(_fdateStr[0]));
                DateTime _tDate = new DateTime(Convert.ToInt32(_tdateStr[2]), Convert.ToInt32(_tdateStr[1]), Convert.ToInt32(_tdateStr[0]));

                var q = (from x in db.AC_BillingNote_Receipts
                         where x.ReceiptDate >= _fDate && x.ReceiptDate <= _tDate
                         select new
                         {
                             H_AccountId = x.AC_BillingNote_DocHeader.AccountId,
                             H_AccountName = x.AC_BillingNote_DocHeader.AccountName,
                             H_DocId = x.AC_BillingNote_DocHeader.DocId,
                             H_Amount = x.AC_BillingNote_DocHeader.TotalGrossPrice,
                             H_Amount_Text = x.AC_BillingNote_DocHeader.ThaiBahtText,

                             id = x.Id,
                             AC_BillingNote_DocHeaderId = x.AC_BillingNote_DocHeaderId,
                             DocId = x.DocId,
                             ReceiptDate = x.ReceiptDate,
                             SelectCheque = x.SelectCheque,
                             BankCheque = x.BankCheque,
                             ChequeNo = x.ChequeNo,
                             ChequeDate = x.ChequeDate,
                             SelectTransfer = x.SelectTransfer,
                             BankTransfer = x.BankTransfer,
                             SelectCash = x.SelectCash,
                             CreateDate = x.CreateDate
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

        [HttpPost("Create")]
        public IActionResult CreateReceipt(AC_BillingNote_Receipt receipt)
        {
            try
            {
                receipt.CreateDate = DateTime.Now;
                db.AC_BillingNote_Receipts.Add(receipt);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(receipt.DocId);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("Get_ReceiptById/{Id}")]
        public IActionResult Get_ReceiptById(Int64 Id)
        {
            try
            {
                var q = (from x in db.AC_BillingNote_Receipts
                         where x.Id == Id
                         select new
                         {
                             H_AccountId = x.AC_BillingNote_DocHeader.AccountId,
                             H_AccountName = x.AC_BillingNote_DocHeader.AccountName + ( x.AC_BillingNote_DocHeader.AccountId == "C10007" ? db.DUMPDATA_SAP_Accounts.Where(y => y.AccountId == "C10007").Select(y => " ( " + y.BranchName + " )").FirstOrDefault() : "" ),
                             H_TaxNumber = db.DUMPDATA_SAP_Accounts.Where(y => y.AccountId == x.AC_BillingNote_DocHeader.AccountId).Select(x=>x.TaxNumber).FirstOrDefault(),
                             H_PayOf =  x.AC_BillingNote_DocHeader.DocId,
                             H_Amount = x.AC_BillingNote_DocHeader.TotalGrossPrice,
                             H_Amount_Text = x.AC_BillingNote_DocHeader.ThaiBahtText,

                             id = x.Id,
                             AC_BillingNote_DocHeaderId = x.AC_BillingNote_DocHeaderId,
                             DocId = x.DocId,
                             ForPaymentOf = x.ForPaymentOf,
                             ReceiptDate = x.ReceiptDate,
                             SelectCheque = x.SelectCheque,
                             BankCheque = x.BankCheque,
                             ChequeNo = x.ChequeNo,
                             ChequeDate = x.ChequeDate,
                             SelectTransfer = x.SelectTransfer,
                             BankTransfer = x.BankTransfer,
                             SelectCash = x.SelectCash,
                             CreateDate = x.CreateDate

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

        [HttpPut("Update")]
        public IActionResult UpdateReceipt(AC_BillingNote_Receipt receipt)
        {
            try
            {
                db.Update(receipt);
                db.SaveChanges();

                var q = (from x in db.AC_BillingNote_Receipts
                         where x.Id == receipt.Id
                         select new
                         {
                             H_AccountName = x.AC_BillingNote_DocHeader.AccountName,
                             H_PayOf = "ค่าสินค้าตามใบวางบิลเลขที่ " + x.AC_BillingNote_DocHeader.DocId,
                             H_Amount = x.AC_BillingNote_DocHeader.TotalGrossPrice,
                             H_Amount_Text = x.AC_BillingNote_DocHeader.ThaiBahtText,

                             id = x.Id,
                             AC_BillingNote_DocHeaderId = x.AC_BillingNote_DocHeaderId,
                             DocId = x.DocId,
                             ForPaymentOf = x.ForPaymentOf,
                             ReceiptDate = x.ReceiptDate,
                             SelectCheque = x.SelectCheque,
                             BankCheque = x.BankCheque,
                             ChequeNo = x.ChequeNo,
                             ChequeDate = x.ChequeDate,
                             SelectTransfer = x.SelectTransfer,
                             BankTransfer = x.BankTransfer,
                             SelectCash = x.SelectCash,
                             CreateDate = x.CreateDate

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
