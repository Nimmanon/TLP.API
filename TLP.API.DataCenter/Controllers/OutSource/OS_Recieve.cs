using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsSapModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.OutSource
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class OS_Recieve : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public OS_Recieve(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpPost("CreateOs_Recieve")] // สร้างเอกสารรายการรับ
        public Int64 CreateOs_Recieve(OS_Recieve_DocHeader item)
        {
            try
            {
                DateTime now = DateTime.Now;
                Int32 yyyy = now.Year;
                Int32 mm = now.Month;

                item.DeliveredBy = "3605";
                item.ReceiveDate = now;

                foreach (var x in item.OS_Recieve_DocLines)
                {
                    List<string> RunningText = DocIdOutSourceRecieveRunning(yyyy, mm, now);
                    x.Year = Convert.ToInt16(yyyy);
                    x.Month = Convert.ToInt16(mm);
                    x.RunningNumber = Convert.ToInt64(RunningText[0]);
                    x.DocId = Convert.ToInt64(RunningText[1]);

                    OS_Recieve_DocLine_DocStatusChange log = new OS_Recieve_DocLine_DocStatusChange();
                    log.DocStatus = 1;
                    log.ChangeBy = "3605";
                    log.ChangeDate = now;

                    x.OS_Recieve_DocLine_DocStatusChanges.Add(log);

                    string acc = x.ItemId.Substring(6, 6);

                    x.ItemForCustomer = db.DUMPDATA_SAP_Accounts.Where(y => y.AccountId == acc).Select(y => y.ShortName).SingleOrDefault();
                    x.CreatePurchaseDate = db.DUMPDATA_SAP_PurchaseOrderMonitorings.Where(y => y.PurchaseOrderId == x.PurchaseOrderId && y.PurchaseOrderLine == x.PurchaseOrderLine).Select(y => y.CreatePurchaseDate).SingleOrDefault();
                }

                db.OS_Recieve_DocHeaders.Add(item);
                db.SaveChanges();

                return item.Id;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        // สร้างเลขที่ Running Number
        private List<string> DocIdOutSourceRecieveRunning(Int32 yyyy, Int32 mm, DateTime now)
        {
            try
            {                
                List<string> RunningText = new List<string>();
                string cust = "OS-Recieve";

                var LastId = db.OS_Recieve_RunningNumberLogs.Where(x => x.Customer == cust && x.Year == yyyy && x.Month == mm).FirstOrDefault();

                if (LastId != null)
                {
                    LastId.RunningNumber = LastId.RunningNumber + 1;
                    var _yyyy = yyyy.ToString();
                    var _mm = (mm.ToString().PadLeft(2,'0'));
                    string Unique = _yyyy + _mm  + LastId.RunningNumber.ToString().PadLeft(5, '0');
                    LastId.RunningNumberText = Unique;

                    RunningText.Add(LastId.RunningNumber.ToString());
                    RunningText.Add(Unique);

                    db.SaveChanges();
                }
                else
                {
                    OS_Recieve_RunningNumberLog newLog = new OS_Recieve_RunningNumberLog();

                    newLog.Customer = cust;
                    newLog.Year = Convert.ToInt16(yyyy);
                    newLog.Month = Convert.ToInt16(mm);
                    newLog.RunningNumber = 1;
                   
                    var _yyyy = yyyy.ToString();
                    var _mm = (mm.ToString().PadLeft(2, '0'));
                    string Unique = _yyyy + _mm + newLog.RunningNumber.ToString().PadLeft(5, '0');
                    newLog.RunningNumberText = Unique;

                    RunningText.Add(newLog.RunningNumber.ToString());
                    RunningText.Add(Unique);

                    db.OS_Recieve_RunningNumberLogs.Add(newLog);
                    db.SaveChanges();
                }

                return RunningText;
            }
            catch (Exception)
            {
                return null;
            }
        }

        // ดูข้อมูลรายการรับ
        [HttpGet("GetOs_Recieve/{Id}")]
        public IEnumerable<OS_Recieve_DocHeader> GetOs_Recieve(Int64 Id)
        {
            var q = (from x in db.OS_Recieve_DocHeaders
                     where x.Id == Id
                     select new OS_Recieve_DocHeader
                     {
                         Id = x.Id,
                         ShortName = x.ShortName,
                         Remark = x.Remark,
                         DeliveredBy = x.DeliveredBy,
                         ReceiveDate = x.ReceiveDate,
                         OS_Recieve_DocLines = db.OS_Recieve_DocLines.Where(y => y.OS_Recieve_DocHeaderId == Id).Select(y => y).ToList()
                     }).ToList();

            return q;
        }

        // พิมพ์ใบรับ
        [HttpGet("GetOs_RecieveRePrint/{Id}")]
        public IEnumerable<OS_Recieve_DocHeader> GetOs_RecieveRePrint(Int64 Id)
        {
            var q = (from x in db.OS_Recieve_DocLines
                     where x.Id == Id
                     select new OS_Recieve_DocHeader
                     {
                         Id = x.OS_Recieve_DocHeader.Id,
                         ShortName = x.OS_Recieve_DocHeader.ShortName,
                         Remark = x.OS_Recieve_DocHeader.Remark,
                         DeliveredBy = x.OS_Recieve_DocHeader.DeliveredBy,
                         ReceiveDate = x.OS_Recieve_DocHeader.ReceiveDate,
                         OS_Recieve_DocLines = db.OS_Recieve_DocLines.Where(y => y.Id == Id).Select(y => y).ToList()
                     }).ToList();

            return q;
        }

        // เช็ครายการรับจากเอกสาร เลขที่ PO
        [HttpGet("GetOs_RecieveDetail/{PurchaseOrderId}/{PurchaseOrderLine}")]
        public IEnumerable<OS_Recieve_DocLine> GetOs_Recieve(string PurchaseOrderId,int PurchaseOrderLine)
        {
            var q = (from x in db.OS_Recieve_DocLines
                     where x.PurchaseOrderId == PurchaseOrderId && x.PurchaseOrderLine == PurchaseOrderLine
                     select new OS_Recieve_DocLine
                     {
                         Id = x.Id,
                         DocId = x.DocId,
                         DocLineType = x.DocLineType,
                         DocLineStatus = x.DocLineStatus,
                         DeliveredQty = x.DeliveredQty,
                         WeighedQty = x.WeighedQty,
                         ConfirmQty = x.ConfirmQty,
                         OS_Recieve_DocHeader = x.OS_Recieve_DocHeader,
                         OS_Recieve_DocLineWeighs = x.OS_Recieve_DocLineWeighs.ToList(),
                         OS_Recieve_DocLineWeigh_GroupPrints = x.OS_Recieve_DocLineWeigh_GroupPrints.ToList(),
                         OS_Recieve_ProcessControlLines = (from y in x.OS_Recieve_ProcessControlLines
                                                           where y.OS_Recieve_ProcessControl_Header.DocStatus != 0
                                                           select new OS_Recieve_ProcessControl_Line
                                                           { 
                                                             OS_Recieve_ProcessControl_Header = y.OS_Recieve_ProcessControl_Header
                                                           }).ToList()
                     }).ToList();

            return q;
        }

        // ยกเลิกรายการรับ
        [HttpPost("CancelOs_Recieve/{Id}")]
        public Int64 CancelOs_Recieve(Int64 Id)
        {
            try
            {
                DateTime now = DateTime.Now;

                var cancel = db.OS_Recieve_DocLines.Where(d => d.Id == Id).First();

                if (cancel != null && cancel.DocLineStatus == 1)
                {
                    cancel.DocLineStatus = 0;

                    OS_Recieve_DocLine_DocStatusChange log = new OS_Recieve_DocLine_DocStatusChange();
                    log.DocStatus = 0;
                    log.ChangeBy = "3605";
                    log.ChangeDate = now;

                    cancel.OS_Recieve_DocLine_DocStatusChanges.Add(log);
                }

                db.SaveChanges();

                return Id;
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }
}
