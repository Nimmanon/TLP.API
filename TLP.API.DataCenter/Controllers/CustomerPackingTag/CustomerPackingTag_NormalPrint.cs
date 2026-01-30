using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.CustomerPackingTag
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class CustomerPackingTag_NormalPrint : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public CustomerPackingTag_NormalPrint(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpGet("GetPackingTagPreview/{Id}")]
        public IEnumerable<PN_CustomerPackingTag_GroupPrint> GetPackingTagPreview(Guid Id)
        {
            var q = (from x in db.PN_CustomerPackingTag_GroupPrints
                     where x.GroupPrintId == Id
                     select new PN_CustomerPackingTag_GroupPrint
                     {
                         Id = x.Id,
                         PN_CustomerPackingTag_HeaderId = x.PN_CustomerPackingTag_HeaderId,
                         Year = x.Year,
                         Month = x.Month,
                         RunningNumber = x.RunningNumber,
                         QrId = x.QrId,
                         GroupPrintId = x.GroupPrintId,
                         RunningNumberForCustomer = x.RunningNumberForCustomer,
                         TagId = x.TagId,
                         UniqueForCustomer = x.UniqueForCustomer,
                         RequestQty = x.RequestQty,
                         PackQty = x.PackQty,
                         PageQty = x.PageQty,
                         PageSplit = x.PageSplit,
                         PageMax = x.PageMax,
                         CreateBy = x.CreateBy,
                         CreateDate = x.CreateDate,
                         PN_CustomerPackingTag_Header = x.PN_CustomerPackingTag_Header
                     }).ToList();
            return q;
        }

        [HttpPost("CalSelectPackingTag")]
        public Guid? CalSelectPackingTag(Int64[] arr)
        {
            // Create and display the value of two GUIDs.
            Guid g = Guid.NewGuid();
            DateTime now = DateTime.Now;
            Int32 yyyy = now.Year;
            Int32 mm = now.Month;

            List<PN_CustomerPackingTag_GroupPrint> tagPrint = new List<PN_CustomerPackingTag_GroupPrint>();

            var q = db.PN_CustomerPackingTag_Headers.Where(x => arr.Contains(x.Id)).ToList();
            if (q.Count > 0)
            {
                try
                {
                    foreach (var item in q)
                    {
                        for (int i = 1; i <= item.SumPack; i++)
                        {
                            PN_CustomerPackingTag_GroupPrint tag = new PN_CustomerPackingTag_GroupPrint();
                            Int64 InternalId = TagInternalRunning(yyyy, mm);
                            if (InternalId == 0) return null;
                            List<string> ExternalId = TagCustomerRunning(yyyy, mm, now, item.Customer);

                            tag.GroupPrintId = g;
                            tag.Year = Convert.ToInt16(yyyy);
                            tag.Month = Convert.ToInt16(mm);
                            tag.RunningNumber = InternalId;
                            tag.PN_CustomerPackingTag_HeaderId = item.Id;
                            tag.TagId = item.ProdOrderId;//item.Customer + "|" + item.SapProductDescription.Substring(0, item.SapProductDescription.Length - 2);

                            if (ExternalId != null)
                            {
                                tag.RunningNumberForCustomer = Convert.ToInt64(ExternalId[0].ToString());
                                tag.UniqueForCustomer = ExternalId[1].ToString();
                            }

                            tag.RequestQty = item.RequestQty;
                            tag.PackQty = item.UnitPack;

                            if (i == item.SumPack)
                            {
                                if (item.SumPack == 1)
                                {
                                    tag.PageQty = item.RequestQty;
                                }
                                else
                                {
                                    tag.PageQty = item.Remainpack > 0 ? item.Remainpack : item.UnitPack;
                                }

                            }
                            else
                            {
                                tag.PageQty = item.UnitPack;
                            }

                            String QrGenerate = TagQrGenerate(item, InternalId, ExternalId, now, tag.PageQty);
                            tag.QrId = QrGenerate;

                            tag.PageSplit = Convert.ToInt16(i);
                            tag.PageMax = Convert.ToInt16(item.SumPack);
                            tag.CreateBy = "3605";
                            tag.CreateDate = now;

                            db.PN_CustomerPackingTag_GroupPrints.Add(tag);
                            db.SaveChanges();
                        }
                    }

                    return g;
                }
                catch (Exception)
                {
                    var GroupPrint = new PN_CustomerPackingTag_GroupPrint { GroupPrintId = g };
                    db.Remove(GroupPrint);
                    db.SaveChanges();

                    return null;
                }
            }
            else
            {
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
                        //var _yyyy = (yyyy == 2020 ? "D" : yyyy == 2021 ? "E" : yyyy == 2022 ? "F" : "G");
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
                        //var _yyyy = (yyyy == 2020 ? "D" : yyyy == 2021 ? "E" : yyyy == 2022 ? "F" : "G");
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
        private string TagQrGenerate(PN_CustomerPackingTag_Header PackingHeader, Int64 TagInternalRunning, List<string> TagCustomerRunning, DateTime now, Decimal PageQty)
        {
            string QrGenerate = "";

            int yyyy = now.Year;
            int mm = now.Month;
            int dd = now.Day;

            if (PackingHeader.Customer == "MT-T")
            {
                QrGenerate = ","
                           + PackingHeader.ProductType + ","
                           + PackingHeader.CustOrder + ","
                           + ","
                           + PackingHeader.SapProductDescription.Substring(0, PackingHeader.SapProductDescription.Length - 2) + ","
                           + PackingHeader.SapProductDetail + ","
                           + Convert.ToInt32(PageQty).ToString() + ","
                           + TagCustomerRunning[1].ToString() + ","
                           + yyyy.ToString() + "/" + mm.ToString().PadLeft(2, '0') + "/" + dd.ToString().PadLeft(2, '0') + ","
                           + "M202";
            }
            else if (PackingHeader.Customer == "STX")
            {
                QrGenerate = TagInternalRunning.ToString() + "|" + PackingHeader.Line + "|" + PackingHeader.SapProductDescription + "|" + Convert.ToInt32(PageQty).ToString() + "|" + PackingHeader.ProdOrderId + "|" + PackingHeader.SapProductDetail;
            }
            else
            {
                QrGenerate = TagInternalRunning.ToString() + "|" + PackingHeader.Line + "|" + PackingHeader.SapProductDescription + "|" + Convert.ToInt32(PageQty).ToString();
            }

            return QrGenerate;
        }

    }
}
