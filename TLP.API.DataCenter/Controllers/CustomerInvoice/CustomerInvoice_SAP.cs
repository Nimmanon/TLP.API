using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.dbContext;
using GreatFriends.ThaiBahtText;
using TLP.API.DbModels;
using Microsoft.EntityFrameworkCore;

namespace TLP.API.DataCenter.Controllers.CustomerInvoice_Daikin
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class CustomerInvoice_SAP : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        public CustomerInvoice_SAP(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        [HttpGet("Get_CustomerInvoice_Header/{AccountId}/{fDate}/{tDate}")]
        public IActionResult Get_CustomerInvoice_Header(string AccountId, string fDate, string tDate)
        {
            try
            {
                List<clsCustInvoice_Header> custHeader = fnDataSap.Get_CustomerInvoice_Header("Prod", AccountId, fDate, tDate);
                if (custHeader == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(null);
                }

                var q = (from x in custHeader
                         
                         select new clsCustInvoice_Header
                         {
                             AccountID = x.AccountID,
                             AccountName = x.AccountName,
                             BillType = x.BillType,
                             InvoiceID = x.InvoiceID,
                             InvoiceGroup = x.InvoiceGroup,
                             InvoiceDate = x.InvoiceDate,
                             DueDate = x.DueDate,
                             PaymentTerms = x.PaymentTerms,
                             PaymentTermsCurrentInvoice = x.PaymentTermsCurrentInvoice,
                             PaymentTermsByAccount = x.PaymentTermsByAccount,
                             AX_Reff = x.AX_Reff,
                             ShowText = x.ShowText
                         }).ToList().OrderBy(x => x.InvoiceDate).ThenBy(x => x.InvoiceID);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        //[HttpGet("Get_CustomerInvoice_Item/{InvoiceIDList}")]
        //public IActionResult Get_CustomerInvoice_Item(string InvoiceIDList)
        //{
        //    try
        //    {
        //        List<string> _InvoiceIDList = new List<string>();

        //        string[] str = InvoiceIDList.Split(",");
        //        foreach (var item in str)
        //        {
        //            _InvoiceIDList.Add(item);
        //        }

        //        List<clsCustInvoice_Item> custItem = fnDataSap.Get_CustomerInvoice_GroupItem("Prod", _InvoiceIDList);
        //        if (custItem == null)
        //        {
        //            Response.StatusCode = StatusCodes.Status200OK;
        //            return new JsonResult(null);
        //        }

        //        var q = (from x in custItem
        //                 select new
        //                 {
        //                     InvoiceID = x.InvoiceID,
        //                     ProductID = x.ProductID,
        //                     ProductName = x.ProductName,
        //                     Qty = x.Qty,
        //                     NetPrice = x.NetPrice,
        //                     TaxPrice = x.TaxPrice,
        //                     TotalPrice = x.TotalPrice
        //                 }).ToList().OrderBy(x => x.InvoiceID);

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(q);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex.Message);
        //    }
        //}

        [HttpPost("Get_CustomerInvoice_SumItem_Report")]
        public IActionResult Get_CustomerInvoice_Report(List<clsCustInvoice_Header> InvoiceList)
        {
            try
            {
                List<string> _InvoiceIDList = new List<string>();
                foreach (var item in InvoiceList)
                {
                    if (item.InvoiceID == null)
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult(null);
                    }
                    _InvoiceIDList.Add(item.InvoiceID);
                }

                List<clsCustInvoice_Item> custItem = fnDataSap.Get_CustomerInvoice_GroupItem("Prod", _InvoiceIDList);

                var q = (from a in InvoiceList
                         join b in db.DUMPDATA_SAP_Accounts on a.AccountID equals b.AccountId into b2
                         from c in b2.DefaultIfEmpty()
                         select new
                         {
                             AccountID = a.AccountID,
                             AccountName = a.AccountName,
                             AccountAddress = (c == null ? "" : c.Address),
                             BranchID = (c == null ? "" : c.BranchID),
                             BranchName = (c == null ? "" : c.BranchName),
                             TaxNumber = (c == null ? "" : c.TaxNumber),
                             BillType = (a.BillType.Substring(0, 1).ToUpper() == "B" ? "BOI" : "NON BOI"),
                             InvoiceID = a.InvoiceID,
                             InvoiceDate = a.InvoiceDate.ToShortDateString(),
                             DueDate = a.DueDate.HasValue  ? a.DueDate.Value.ToShortDateString() : null  ,
                             PaymentTerms = a.PaymentTerms,
                             AX_Reff = a.AX_Reff,
                             ShowText = a.ShowText,
                             InvoiceItem = (from e in custItem
                                            select new
                                            {
                                                InvoiceID = e.InvoiceID,
                                                //ProductID = e.ProductID,
                                                ProductName = e.ProductName,
                                                ProductDesc = db.DUMPDATA_SAP_ProductDatas.Where(f => f.ProductId == e.ProductID).Select(f => f.ProductDetail).FirstOrDefault(),
                                                Qty = e.Qty,
                                                UnitPrice = (e.NetPrice / e.Qty),
                                                NetPrice = e.NetPrice,
                                                TaxPrice = e.TaxPrice,
                                                TotalPrice = e.TotalPrice
                                            }),
                             SumQty = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.Qty),
                             SumNetPrice = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.NetPrice),
                             SumTaxPrice = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.TaxPrice),
                             SumTotalPrice = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.TotalPrice),
                             SumTotalPrice_ThaiBahtText = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.TotalPrice).ThaiBahtText(),
                             Vat = (a.AccountID == "C10002" || a.AccountID == "C10029" || a.AccountID == "C10008" || a.AccountID == "C10039" ? "0%" : "7%")

                         }).ToList().OrderBy(x => x.InvoiceID);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Get_CustomerInvoice_ByLineItem_Report")]
        public IActionResult Get_CustomerInvoice_ReportByLine(List<clsCustInvoice_Header> InvoiceList)
        {
            try
            {
                List<string> _InvoiceIDList = new List<string>();
                foreach (var item in InvoiceList)
                {
                    if (item.InvoiceID == null)
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult(null);
                    }
                    _InvoiceIDList.Add(item.InvoiceID);
                }

                List<clsCustInvoice_Item> custItem = fnDataSap.Get_CustomerInvoice_ByLine("Prod", _InvoiceIDList);

                string CustPO = custItem.Min(x=>x.CustPO) + " - " + custItem.Max(x => x.CustPO);
                string OutBound = custItem.Min(x => x.OutBound) + " - " + custItem.Max(x => x.OutBound);

                var q = (from a in InvoiceList
                         join b in db.DUMPDATA_SAP_Accounts on a.AccountID equals b.AccountId into b2
                         from c in b2.DefaultIfEmpty()
                         select new
                         {
                             AccountID = a.AccountID,
                             AccountName = a.AccountName,
                             AccountAddress = (c == null ? "" : c.Address),
                             BranchID = (c == null ? "" : c.BranchID),
                             BranchName = (c == null ? "" : c.BranchName),
                             TaxNumber = (c == null ? "" : c.TaxNumber),
                             BillType = (a.BillType.Substring(0, 1).ToUpper() == "B" ? "BOI" : "NON BOI"),
                             InvoiceID = a.InvoiceID,
                             InvoiceDate = a.InvoiceDate.ToShortDateString(),
                             DueDate = a.DueDate.HasValue ? a.DueDate.Value.ToShortDateString() : null,
                             PaymentTerms = a.PaymentTerms,
                             CustPO = CustPO,
                             OutBound = OutBound,
                             AX_Reff = a.AX_Reff,
                             ShowText = a.ShowText,
                             InvoiceItem = (from e in custItem
                                            select new
                                            {
                                                InvoiceID = e.InvoiceID,
                                                //ProductID = e.ProductID,
                                                ProductName = e.ProductName,
                                                ProductDesc = db.DUMPDATA_SAP_ProductDatas.Where(f => f.ProductId == e.ProductID).Select(f => f.ProductDetail).FirstOrDefault() + " " +e.ProductExtended,
                                                Qty = e.Qty,
                                                UnitPrice = (e.NetPrice / e.Qty),
                                                NetPrice = e.NetPrice,
                                                TaxPrice = e.TaxPrice,
                                                TotalPrice = e.TotalPrice
                                            }),
                             SumQty = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.Qty),
                             SumNetPrice = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.NetPrice),
                             SumTaxPrice = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.TaxPrice),
                             SumTotalPrice = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.TotalPrice),
                             SumTotalPrice_ThaiBahtText = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.TotalPrice).ThaiBahtText(),
                             Vat = (a.AccountID == "C10002" || a.AccountID == "C10029" || a.AccountID == "C10008" || a.AccountID == "C10039" ? "0%" : "7%")

                         }).ToList().OrderBy(x => x.InvoiceID);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Get_CustomerInvoice_SumItem_ReportGroup")]
        public IActionResult Get_CustomerInvoice_SumItem_ReportGroup(List<clsCustInvoice_Header> InvoiceList)
        {
            try
            {
                if (InvoiceList.Count > 1)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ห้ามเลือกรายการเกิน 1 Inv");
                }

                List<string> _InvoiceIDList = new List<string>();
                foreach (var item in InvoiceList)
                {
                    if (item.InvoiceID == null)
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult(null);
                    }
                    _InvoiceIDList.Add(item.InvoiceID);
                }

                List<clsCustInvoice_Item> custItem = fnDataSap.Get_CustomerInvoice_GroupItem_ReportGroup("Prod", _InvoiceIDList);

                var q = (from a in InvoiceList
                         join b in db.DUMPDATA_SAP_Accounts on a.AccountID equals b.AccountId into b2
                         from c in b2.DefaultIfEmpty()
                         select new
                         {
                             AccountID = a.AccountID,
                             AccountName = a.AccountName,
                             AccountAddress = (c == null ? "" : c.Address),
                             BranchID = (c == null ? "" : c.BranchID),
                             BranchName = (c == null ? "" : c.BranchName),
                             TaxNumber = (c == null ? "" : c.TaxNumber),
                             BillType = (a.BillType.Substring(0, 1).ToUpper() == "B" ? "BOI" : "NON BOI"),
                             InvoiceID = a.InvoiceID,
                             InvoiceDate = a.InvoiceDate.ToShortDateString(),
                             DueDate = a.DueDate.HasValue ? a.DueDate.Value.ToShortDateString() : null,
                             PaymentTerms = a.PaymentTerms,
                             AX_Reff = a.AX_Reff,
                             ShowText = a.ShowText,
                             InvoiceItem = (from e in custItem
                                            select new
                                            {
                                                InvoiceID = e.InvoiceID,
                                                //ProductID = e.ProductID,
                                                ProductName = e.ProductName,
                                                ProductDesc = db.DUMPDATA_SAP_ProductDatas.Where(f => f.ProductId == e.ProductID).Select(f => f.ProductDetail).FirstOrDefault(),
                                                Qty = e.Qty,
                                                UnitPrice = (e.NetPrice / e.Qty),
                                                NetPrice = e.NetPrice,
                                                TaxPrice = e.TaxPrice,
                                                TotalPrice = e.TotalPrice
                                            }),
                             SumQty = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.Qty),
                             SumNetPrice = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.NetPrice),
                             SumTaxPrice = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.TaxPrice),
                             SumTotalPrice = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.TotalPrice),
                             SumTotalPrice_ThaiBahtText = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.TotalPrice).ThaiBahtText(),
                             Vat = (a.AccountID == "C10002" || a.AccountID == "C10029" || a.AccountID == "C10008" || a.AccountID == "C10039" ? "0%" : "7%")

                         }).ToList().OrderBy(x => x.InvoiceID);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Get_CustomerInvoice_ByLineItem_ReportGroup")]
        public IActionResult Get_CustomerInvoice_ByLineItem_ReportGroup(List<clsCustInvoice_Header> InvoiceList)
        {
            try
            {
                if (InvoiceList.Count > 1)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ห้ามเลือกรายการเกิน 1 Inv");
                }

                List<string> _InvoiceIDList = new List<string>();
                foreach (var item in InvoiceList)
                {
                    if (item.InvoiceID == null)
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult(null);
                    }
                    _InvoiceIDList.Add(item.InvoiceID);
                }

                List<clsCustInvoice_Item> custItem = fnDataSap.Get_CustomerInvoice_ByLine_ReportGroup("Prod", _InvoiceIDList);

                var q = (from a in InvoiceList
                         join b in db.DUMPDATA_SAP_Accounts on a.AccountID equals b.AccountId into b2
                         from c in b2.DefaultIfEmpty()
                         select new
                         {
                             AccountID = a.AccountID,
                             AccountName = a.AccountName,
                             AccountAddress = (c == null ? "" : c.Address),
                             BranchID = (c == null ? "" : c.BranchID),
                             BranchName = (c == null ? "" : c.BranchName),
                             TaxNumber = (c == null ? "" : c.TaxNumber),
                             BillType = (a.BillType.Substring(0, 1).ToUpper() == "B" ? "BOI" : "NON BOI"),
                             InvoiceID = a.InvoiceID,
                             InvoiceDate = a.InvoiceDate.ToShortDateString(),
                             DueDate = a.DueDate.HasValue ? a.DueDate.Value.ToShortDateString() : null,
                             PaymentTerms = a.PaymentTerms,
                             AX_Reff = a.AX_Reff,
                             ShowText = a.ShowText,
                             InvoiceItem = (from e in custItem
                                            select new
                                            {
                                                InvoiceID = e.InvoiceID,
                                                //ProductID = e.ProductID,
                                                ProductName = e.ProductName,
                                                ProductDesc = db.DUMPDATA_SAP_ProductDatas.Where(f => f.ProductId == e.ProductID).Select(f => f.ProductDetail).FirstOrDefault(),
                                                Qty = e.Qty,
                                                UnitPrice = (e.NetPrice / e.Qty),
                                                NetPrice = e.NetPrice,
                                                TaxPrice = e.TaxPrice,
                                                TotalPrice = e.TotalPrice
                                            }),
                             SumQty = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.Qty),
                             SumNetPrice = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.NetPrice),
                             SumTaxPrice = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.TaxPrice),
                             SumTotalPrice = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.TotalPrice),
                             SumTotalPrice_ThaiBahtText = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.TotalPrice).ThaiBahtText(),
                             Vat = (a.AccountID == "C10002" || a.AccountID == "C10029" || a.AccountID == "C10008" || a.AccountID == "C10039" ? "0%" : "7%")

                         }).ToList().OrderBy(x => x.InvoiceID);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Get_CustomerInvoice_ByLineItem_ReportGroup_FreeZone")]
        public IActionResult Get_CustomerInvoice_ByLineItem_ReportGroup_FreeZone(List<clsCustInvoice_Header> InvoiceList)
        {
            try
            {
                if (InvoiceList.Count > 1)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ห้ามเลือกรายการเกิน 1 Inv");
                }

                List<string> _InvoiceIDList = new List<string>();
                foreach (var item in InvoiceList)
                {
                    if (item.InvoiceID == null)
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult(null);
                    }
                    _InvoiceIDList.Add(item.InvoiceID);
                }

                List<clsCustInvoice_Item> custItem = fnDataSap.Get_CustomerInvoice_ByLine_ReportGroup_FreeZone("Prod", _InvoiceIDList);

                var q = (from a in InvoiceList
                         join b in db.DUMPDATA_SAP_Accounts on a.AccountID equals b.AccountId into b2
                         from c in b2.DefaultIfEmpty()
                         select new
                         {
                             AccountID = a.AccountID,
                             AccountName = (c == null ? "" : c.AccountName),
                             AccountAddress = (c == null ? "" : (c.Address2 == null ? c.Address : c.Address2)),
                             ShipTO = (c == null ? "" : (c.Address2 == null ? c.Address : c.Address2)),
                             TaxNumber = (c == null ? "" : c.TaxNumber),
                             BillType = (a.BillType.Substring(0, 1).ToUpper() == "B" ? "BOI" : "NON BOI"),
                             InvoiceID = a.InvoiceID,
                             InvoiceDate = a.InvoiceDate.ToShortDateString(),
                             DueDate = a.DueDate.HasValue ? a.DueDate.Value.ToShortDateString() : null,
                             PaymentTerms = a.PaymentTerms,
                             AX_Reff = a.AX_Reff,
                             ShowText = a.ShowText,
                             InvoiceItem = (from e in custItem
                                            select new
                                            {
                                                InvoiceID = e.InvoiceID,
                                                //ProductID = e.ProductID,
                                                ProductName = e.ProductName,
                                                CustPO = e.CustPO,
                                                OrderItem = e.OrderItem,
                                                Qty = e.Qty,
                                                UnitPrice = (e.NetPrice / e.Qty),
                                                NetPrice = e.NetPrice,
                                                TaxPrice = e.TaxPrice,
                                                TotalPrice = e.TotalPrice
                                            }),
                             SumQty = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.Qty),
                             SumNetPrice = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.NetPrice),
                             SumTaxPrice = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.TaxPrice),
                             SumTotalPrice = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.TotalPrice),
                             SumTotalPrice_ThaiBahtText = custItem.Where(d => d.InvoiceID == a.InvoiceID).Sum(d => d.TotalPrice).ThaiBahtText(),
                             Vat = (a.AccountID == "C10002" || a.AccountID == "C10029" || a.AccountID == "C10008" || a.AccountID == "C10039" ? "0%" : "7%")

                         }).ToList().OrderBy(x => x.InvoiceID);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Get_CustomerInvoice_ByLineItem_ReportGroup_PackingList")]
        public IActionResult Get_CustomerInvoice_ByLineItem_ReportGroup_PackingList(List<clsCustInvoice_Header> InvoiceList)
        {
            try
            {
                if (InvoiceList.Count > 1)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ห้ามเลือกรายการเกิน 1 Inv");
                }

                List<string> _InvoiceIDList = new List<string>();
                foreach (var item in InvoiceList)
                {
                    if (item.InvoiceID == null)
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult(null);
                    }
                    _InvoiceIDList.Add(item.InvoiceID);
                }

                List<clsCustInvoice_Item> custItem = fnDataSap.Get_CustomerInvoice_GroupItem_ReportGroup("Prod", _InvoiceIDList);

                var q = (from a in InvoiceList
                         join b in db.DUMPDATA_SAP_Accounts on a.AccountID equals b.AccountId into b2
                         from c in b2.DefaultIfEmpty()
                         select new
                         {
                             AccountID = a.AccountID,
                             AccountName = (c == null ? "" : c.AccountName),
                             AccountAddress = (c == null ? "" : (c.Address2 == null ? c.Address : c.Address2)),
                             ShipTO = (c == null ? "" : (c.Address2 == null ? c.Address : c.Address2)),
                             TaxNumber = (c == null ? "" : c.TaxNumber),
                             BillType = (a.BillType.Substring(0, 1).ToUpper() == "B" ? "BOI" : "NON BOI"),
                             InvoiceID = a.InvoiceID,
                             InvoiceDate = a.InvoiceDate.ToShortDateString(),
                             DueDate = a.DueDate.HasValue ? a.DueDate.Value.ToShortDateString() : null,
                             PaymentTerms = a.PaymentTerms,
                             AX_Reff = a.AX_Reff,
                             ShowText = a.ShowText,
                             InvoiceItem = (from e in custItem
                                            join f in db.DUMPDATA_SAP_ProductDatas on e.ProductID equals f.ProductId into f2
                                            from g in f2.DefaultIfEmpty()
                                            select new
                                            {
                                                InvoiceID = e.InvoiceID,
                                                ProductID = e.ProductID,
                                                ProductName = e.ProductName,
                                                ProductDesc = (g == null ? "" : g.ProductDetail),//db.DUMPDATA_SAP_ProductDatas.Where(f => f.ProductId == e.ProductID).Select(f => f.ProductDetail).FirstOrDefault(),
                                                Qty = e.Qty,
                                                NetWeight = (g == null ? 0 : g.ProductWeight * e.Qty),
                                                TotalPacking = (g == null ? 0 : g.ProductPacking == 0 ? 0 : Math.Ceiling(e.Qty / g.ProductPacking)),
                                                TotalPackingtWeight = (g == null ? 0 : (g.ProductPacking == 0 || g.PackingWeight == 0 ? 0 : Math.Ceiling(e.Qty / g.ProductPacking) * g.PackingWeight)),
                                                GrosstWeight = (g == null ? 0 : (g.ProductPacking == 0 || g.PackingWeight == 0 ? 0 : Math.Ceiling(e.Qty / g.ProductPacking) * g.PackingWeight)) + (g == null ? 0 : (g.ProductWeight == 0 ? 0 : g.ProductWeight * e.Qty)),
                                                CartonSize = (g == null ? "" : g.CartonSize + " " + g.PackingWeight.ToString() + "kg")
                                            })


                         }).ToList().OrderBy(x => x.InvoiceID);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        class tag 
        {
            public string InvoiceID { get; set; }
            public int InvoiceLineID { get; set; }
            public string ProductName { get; set; }
            public int Qty { get; set; }
            public int Pack { get; set; }
            public int TagQty { get; set; }
            public int Page { get; set; }
        }

        [HttpPost("Cal_CustomerInvoice_PackingTag")]
        public IActionResult Cal_CustomerInvoice_PackingTag(List<clsCustInvoice_Header> InvoiceList)
        {
            try
            {
                List<string> _InvoiceIDList = new List<string>();
                foreach (var item in InvoiceList)
                {
                    _InvoiceIDList.Add(item.InvoiceID);
                }

                List<clsCustInvoice_Item> custItem = fnDataSap.Get_CustomerInvoice_ByLine("Prod", _InvoiceIDList);

                var q = (from x in custItem
                         join y in db.DUMPDATA_SAP_ProductDatas on x.ProductID equals y.ProductId into y2
                         from z in y2.DefaultIfEmpty()
                         select new
                          {
                              InvoiceID = x.InvoiceID,
                              InvoiceLineID = x.InvoiceLineID,
                              //ProductID = e.ProductID,                              
                              ProductName = x.ProductName,
                              Qty = x.Qty,
                              Pack = (z == null ? 0 : z.ProductPacking)
                          }).ToList().OrderBy(d => d.InvoiceID).ThenBy(d => d.InvoiceLineID);

                List<tag> listTag = new List<tag>();

                foreach (var item in q)
                {
                    int page = 1;

                    while ((item.Qty - Convert.ToDecimal((listTag.Where(x => x.InvoiceID == item.InvoiceID && x.InvoiceLineID == item.InvoiceLineID).Select(x => x.TagQty).DefaultIfEmpty(0).Sum()))) > 0)
                    {
                        int balance = Convert.ToInt32((item.Qty - Convert.ToDecimal((listTag.Where(x => x.InvoiceID == item.InvoiceID && x.InvoiceLineID == item.InvoiceLineID).Select(x => x.TagQty).DefaultIfEmpty(0).Sum()))));

                        if (balance > item.Pack && Convert.ToInt32(item.Pack) != 0)
                        {
                            tag _tag = new tag();
                            _tag.InvoiceID = item.InvoiceID;
                            _tag.InvoiceLineID = item.InvoiceLineID;
                            _tag.ProductName = item.ProductName;
                            _tag.Qty = Convert.ToInt32(item.Qty);//จำนวนส่งเต็ม
                            _tag.Pack = Convert.ToInt32(item.Pack);//จำนวนต่อกล่อง
                            _tag.TagQty = Convert.ToInt32(item.Pack);
                            _tag.Page = page;

                            listTag.Add(_tag);
                        }
                        else if (balance <= item.Pack || /*item.Pack == 0 ||*/ item.Pack <= 1)
                        {
                            tag _tag = new tag();
                            _tag.InvoiceID = item.InvoiceID;
                            _tag.InvoiceLineID = item.InvoiceLineID;
                            _tag.ProductName = item.ProductName;
                            _tag.Qty = Convert.ToInt32(item.Qty);
                            _tag.Pack = Convert.ToInt32(item.Pack);
                            _tag.TagQty = balance;
                            _tag.Page = page;

                            listTag.Add(_tag);
                        }

                                               
                        page = page + 1;
                    }
                }

                var data = (from x in listTag
                            select new
                            {
                                InvoiceID = x.InvoiceID,
                                InvoiceLineID = x.InvoiceLineID,
                                ProductName = x.ProductName,
                                Qty = x.Qty,
                                Pack = x.Pack,
                                TagQty = x.TagQty,
                                Page = x.Page,
                                OfPage = listTag.Where(y => y.InvoiceID == x.InvoiceID && y.InvoiceLineID == x.InvoiceLineID).Count()
                            }).ToList().OrderBy(x => x.InvoiceID).ThenBy(x => x.InvoiceLineID).ThenBy(x => x.Page);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Create_TMP_CustomerInvoice_PackingTag")]
        public IActionResult Create_TMP_CustomerInvoice_PackingTag(List<PN_TMP_CustomerInvoice_RinningTag> tagList)
        {
            try
            {
                if (tagList.Count == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบรายการ");
                }

                Guid g = Guid.NewGuid();
                foreach (var item in tagList)
                {
                    item.GroupId = g;
                    db.PN_TMP_CustomerInvoice_RinningTags.Add(item);
                }

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(g);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("Get_TMP_CustomerInvoice_PackingTag/{tmpGuid}")]
        public IActionResult Get_TMP_CustomerInvoice_PackingTag(Guid tmpGuid)
        {
            try
            {
                var q = (from x in db.PN_TMP_CustomerInvoice_RinningTags
                         where x.GroupId == tmpGuid
                         select new 
                         {
                             InvoiceID = x.InvoiceID,
                             InvoiceLineID = x.InvoiceLineID,
                             ProductName = x.ProductName,
                             Qty = x.Qty,
                             Pack = x.Pack,
                             TagQty = x.TagQty,
                             Page = x.Page,
                             OfPage = db.PN_TMP_CustomerInvoice_RinningTags.Where(y => y.InvoiceID == x.InvoiceID && y.InvoiceLineID == x.InvoiceLineID).Count()
                         }).ToList().OrderBy(x => x.InvoiceID).ThenBy(x => x.InvoiceLineID).ThenBy(x => x.Page);

                db.PN_TMP_CustomerInvoice_RinningTags.RemoveRange(db.PN_TMP_CustomerInvoice_RinningTags.Select(x=>x));
                db.SaveChanges();

                //db.Database.ExecuteSqlRaw("TRUNCATE TABLE [Customers]");
                ////string stringQuery = String.Format("DELETE FROM dbo.PN_TMP_CustomerInvoice_RinningTags WHERE GroupId = '{0}'", tmpGuid);
                ////var execQuery = db.Database.ExecuteSqlRaw(stringQuery); // Clear Data In Table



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
