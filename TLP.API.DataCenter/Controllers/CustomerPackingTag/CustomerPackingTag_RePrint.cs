using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.CustomerPackingTag
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class CustomerPackingTag_RePrint : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public CustomerPackingTag_RePrint(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpGet("GetCustItem/{Item}")]
        public IEnumerable<clsProducData> GetCustItem(string Item)
        {
           var q = (from x in db.DUMPDATA_SAP_ProductDatas
                    where x.ProductName.Contains(Item)
                     select new clsProducData
                     {
                         ProductCust = db.DUMPDATA_SAP_Accounts.Where(y => y.AccountId == x.ProductCust).Select(y => y.ShortName).SingleOrDefault(),
                         ProductId = x.ProductId,
                         ProductName = x.ProductName,
                         ProductDetail = x.ProductDetail,
                         ProductWeight = x.ProductWeight,
                         UnitCode = x.UnitCode
                     }).ToList();
            return q;
        }

        [HttpGet("GetRePackingTagPreview/{Id}")]
        public IEnumerable<PN_CustomerPackingTag_GroupPrintRepack> GetPackingTagPreview(Guid Id)
        {
            var q = db.PN_CustomerPackingTag_GroupPrintRepacks.Where(x => x.GroupPrintId == Id).Select(x => x).ToList();

            //var q = (from x in db.PN_CustomerPackingTag_GroupPrintRepacks
            //         where x.GroupPrintId == Id
            //         select new PN_CustomerPackingTag_GroupPrintRepack
            //         {
            //             Id = x.Id,
            //             Year = x.Year,
            //             Month = x.Month,
            //             RunningNumber = x.RunningNumber,
            //             QrId = x.QrId,
            //             GroupPrintId = x.GroupPrintId,
            //             RunningNumberForCustomer = x.RunningNumberForCustomer,
            //             TagId = x.TagId,
            //             UniqueForCustomer = x.UniqueForCustomer,
            //             RequestQty = x.RequestQty,
            //             PackQty = x.PackQty,
            //             PageQty = x.PageQty,
            //             PageSplit = x.PageSplit,
            //             PageMax = x.PageMax,
            //             CreateBy = x.CreateBy,
            //             CreateDate = x.CreateDate
            //         }).ToList();
            return q;
        }

        [HttpPost("CalSelectRePackingTag")]
        public Guid? CalSelectPackingTag(string[] arr)
        {
            // Create and display the value of two GUIDs.
            Guid g = Guid.NewGuid();
            DateTime now = DateTime.Now;
            Int32 yyyy = now.Year;
            Int32 mm = now.Month;

            List<PN_CustomerPackingTag_GroupPrintRepack> tagPrint = new List<PN_CustomerPackingTag_GroupPrintRepack>();

            try
            {
                PN_CustomerPackingTag_GroupPrintRepack tag = new PN_CustomerPackingTag_GroupPrintRepack();
                Int64 InternalId = TagInternalRunning(yyyy, mm);
                if (InternalId == 0) return null;
                List<string> ExternalId = TagCustomerRunning(yyyy, mm, now, arr[0]);

                tag.GroupPrintId = g;
                tag.Year = Convert.ToInt16(yyyy);
                tag.Month = Convert.ToInt16(mm);
                tag.RunningNumber = InternalId;
                tag.TagId = arr[4]; //arr[0] + "|" + arr[2].Substring(0, arr[2].Length - 2);

                if (ExternalId != null)
                {
                    tag.RunningNumberForCustomer = Convert.ToInt64(ExternalId[0].ToString());
                    tag.UniqueForCustomer = ExternalId[1].ToString();
                }

                tag.RequestQty = Convert.ToDecimal(arr[5]);
                tag.PackQty = Convert.ToDecimal(arr[5]);
                tag.PageQty = Convert.ToDecimal(arr[5]);

                String QrGenerate = TagQrGenerate(arr, InternalId, ExternalId, now, tag.PageQty);
                tag.QrId = QrGenerate;

                tag.Customer = arr[0];
                tag.SapProductId = arr[1];
                tag.SapProductDescription = arr[2];
                tag.SapProductDetail = arr[3];
                tag.ProductionOrder = arr[4];
                tag.CustOrder = arr[6];
                tag.Line = arr[7];
                tag.CustomerSeq = arr[8];
                tag.Shop = arr[9];
                tag.ProductType = arr[10];

                tag.PageSplit = Convert.ToInt16(1);
                tag.PageMax = Convert.ToInt16(1);
                tag.CreateBy = "3605";
                tag.CreateDate = now;

                db.PN_CustomerPackingTag_GroupPrintRepacks.Add(tag);
                db.SaveChanges();

                return g;
            }
            catch (Exception)
            {
                var GroupPrint = new PN_CustomerPackingTag_GroupPrintRepack { GroupPrintId = g };
                db.Remove(GroupPrint);
                db.SaveChanges();

                return null;
            }
        }

        private Int64 TagInternalRunning(Int32 yyyy, Int32 mm)
        {
            var LastId = db.PN_CustomerPackingTag_RunningNumberLogs.Where(x => x.Customer == "TLP" && x.Year == yyyy && x.Month == mm).FirstOrDefault();
            Int64 InternalId;
            try
            {
                if (LastId != null)
                {
                    LastId.RunningNumber = LastId.RunningNumber + 1;
                    InternalId = Convert.ToInt64(yyyy.ToString().Substring(2, 2) + mm.ToString().PadLeft(2, '0') + LastId.RunningNumber.ToString().PadLeft(6, '0'));
                    LastId.RunningNumberText = InternalId.ToString();
                    db.SaveChanges();
                }
                else
                {
                    PN_CustomerPackingTag_RunningNumberLog newLog = new PN_CustomerPackingTag_RunningNumberLog();

                    newLog.Customer = "TLP";
                    newLog.Year = Convert.ToInt16(yyyy);
                    newLog.Month = Convert.ToInt16(mm);
                    newLog.RunningNumber = 1;
                    InternalId = Convert.ToInt64(yyyy.ToString().Substring(2, 2) + mm.ToString().PadLeft(2, '0') + "000001");
                    newLog.RunningNumberText = InternalId.ToString();
                    db.PN_CustomerPackingTag_RunningNumberLogs.Add(newLog);
                    db.SaveChanges();
                }

                return InternalId;
            }
            catch (Exception)
            {
                return 0;
            }
        }
        private List<string> TagCustomerRunning(Int32 yyyy, Int32 mm, DateTime now, string customer)
        {
            try
            {
                List<string> ExternalId = new List<string>();

                if (customer == "MT-T")
                {
                    var LastId = db.PN_CustomerPackingTag_RunningNumberLogs.Where(x => x.Customer == "MT-T" && x.Year == yyyy && x.Month == mm).FirstOrDefault();
                    var yearToLetter = new Dictionary<int, string>
                        {
                            { 2023, "H" },
                            { 2024, "I" },
                            { 2025, "J" },
                            { 2026, "K" },
                            { 2027, "L" },
                            { 2028, "M" },
                            { 2029, "N" },
                            { 2030, "O" },
                            { 2031, "P" },
                            { 2032, "Q" },
                            { 2033, "R" },
                            { 2034, "S" },
                            { 2035, "T" },
                            { 2036, "U" },
                            { 2037, "V" },
                            { 2038, "W" },
                            { 2039, "X" },
                            { 2040, "Y" },
                            { 2041, "Z" },
                        };
                    if (LastId != null)
                    {
                        LastId.RunningNumber = LastId.RunningNumber + 1;
                        //var _yyyy = (yyyy == 2020 ? "D" : "E");
                        var _yyyy = yearToLetter.ContainsKey(yyyy) ? yearToLetter[yyyy] : "A";
                        var _mm = (mm == 10 ? "X" : DateTime.Now.Month == 11 ? "Y" : DateTime.Now.Month == 12 ? "Z" : DateTime.Now.Month.ToString());
                        var _dd = (now.Day.ToString().PadLeft(2, '0'));
                        string Unique = "Y" + _yyyy + _mm.ToString() + _dd + LastId.RunningNumber.ToString().PadLeft(4, '0');

                        ExternalId.Add(LastId.RunningNumber.ToString());
                        ExternalId.Add(Unique);

                        LastId.RunningNumberText = Unique;
                        db.SaveChanges();
                    }
                    else
                    {
                        PN_CustomerPackingTag_RunningNumberLog newLog = new PN_CustomerPackingTag_RunningNumberLog();

                        newLog.Customer = "MT-T";
                        newLog.Year = Convert.ToInt16(yyyy);
                        newLog.Month = Convert.ToInt16(mm);
                        newLog.RunningNumber = 1;
                        //var _yyyy = (yyyy == 2020 ? "D" : "E");
                        var _yyyy = yearToLetter.ContainsKey(yyyy) ? yearToLetter[yyyy] : "A";
                        var _mm = (mm == 10 ? "X" : DateTime.Now.Month == 11 ? "Y" : DateTime.Now.Month == 12 ? "Z" : DateTime.Now.Month.ToString());
                        var _dd = (now.Day.ToString().PadLeft(2, '0'));
                        string Unique = "Y" + _yyyy + _mm.ToString() + _dd + newLog.RunningNumber.ToString().PadLeft(4, '0');

                        ExternalId.Add(newLog.RunningNumber.ToString());
                        ExternalId.Add(Unique);

                        newLog.RunningNumberText = Unique;
                        db.PN_CustomerPackingTag_RunningNumberLogs.Add(newLog);
                        db.SaveChanges();
                    }
                }
                else
                {
                    ExternalId = null;
                }

                return ExternalId;
            }
            catch (Exception)
            {
                return null;
            }
        }
        private string TagQrGenerate(string[] arr, Int64 TagInternalRunning, List<string> TagCustomerRunning, DateTime now, Decimal PageQty)
        {
            string QrGenerate = "";

            int yyyy = now.Year;
            int mm = now.Month;
            int dd = now.Day;
            int hh = now.Hour;
            int mm2 = now.Minute;
            int ss = now.Second;

            if (arr[0] == "MT-T")
            {
                QrGenerate = ","
                           + arr[10] + ","
                           + arr[6] + ","
                           + ","
                           + arr[2].Substring(0, arr[2].Length - 2) + ","
                           + arr[3] + ","
                           + Convert.ToInt32(PageQty).ToString() + ","
                           + TagCustomerRunning[1].ToString() + ","
                           + yyyy.ToString() + "/" + mm.ToString().PadLeft(2, '0') + "/" + dd.ToString().PadLeft(2, '0') + ","
                           + "M202";
            }
            else if (arr[0] == "STX")
            {
                QrGenerate = TagInternalRunning.ToString() + "|" + arr[7] + "|" + arr[2] + "|" + Convert.ToInt32(PageQty).ToString() + "|" + arr[4] + "|" + arr[3];
            }
            //else if(arr[0] == "MCP")
            //{
            //    QrGenerate = arr[6] + "|" + arr[7] + "|" + arr[9] + "|" + arr[8] + "|" + arr[2] + "|" + arr[5] + "|" + yyyy + mm.ToString().PadLeft(2, '0') + dd.ToString().PadLeft(2, '0') + hh.ToString().PadLeft(2, '0') + mm2.ToString().PadLeft(2, '0') + ss.ToString().PadLeft(2, '0') +
            //        "_" + arr[11] + "_" + arr[12];
            //}
            else
            {
                QrGenerate = TagInternalRunning.ToString() + "|" + arr[7] + "|" + arr[2] + "|" + Convert.ToInt32(PageQty).ToString();
            }

            return QrGenerate;
        }
    }
}
