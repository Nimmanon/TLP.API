using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Scaffolding.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;


namespace TLP.API.DataCenter.Controllers.CustomerPackingTag
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class CustomerPackingTagHeader : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public CustomerPackingTagHeader(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpPost()]
        public ActionResult CreateCustomerPackingTag_Header(PN_CustomerPackingTag_ImportLog item)
        {
            try
            {
                //if (item.PN_CustomerPackingTag_Headers.Where(x => x.Customer != "MCP").Count() > 0)
                //{
                //    Response.StatusCode = StatusCodes.Status400BadRequest;
                //    return new JsonResult("กำหนดให้ใส่แค่ MCP !!!");
                //}              

                #region Calculate Packing
                foreach (var item_h in item.PN_CustomerPackingTag_Headers)
                {
                    item_h.PN_CustomerPackingTag_ImportLogId = item.Id;

                    if (string.IsNullOrWhiteSpace(item_h.UnitPack.ToString()) || item_h.UnitPack == 0)
                    {
                        item_h.UnitPack = item_h.LotQty;
                    }

                    decimal remain, full;
                    if (item_h.RequestQty <= item_h.UnitPack)
                    {
                        remain = 0;
                        full = 1;
                    }
                    else
                    {
                        remain = item_h.RequestQty;
                        full = 0;
                        while (remain >= item_h.UnitPack)
                        {
                            remain = remain - item_h.UnitPack;
                            full++;
                        }
                    }

                    item_h.FullPack = full;
                    item_h.Remainpack = remain;
                    item_h.SumPack = full + (remain > 0 ? 1 : 0);
                }
                #endregion  

                db.PN_CustomerPackingTag_ImportLogs.Add(item);
                db.SaveChanges();

                return StatusCode(200);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }       

        [HttpGet("GetPackingTag")]
        public ActionResult GetPackingTag(string Customer,
                                          string SaleOrderId, 
                                          string SapProductDescription, 
                                          string ProdOrderId,
                                          string CustomerSeq,
                                          string Line,
                                          string Shop,
                                          bool Print)
        {
            try
            {
                var q = (from x in db.PN_CustomerPackingTag_Headers
                         select new
                         {
                             Id = x.Id,
                             Customer = x.Customer,
                             ProdYYYYMM = x.ProdYYYYMM,
                             ProdOrderId = x.ProdOrderId,
                             SaleOrderId = x.SaleOrderId,
                             CustProductId = x.CustProductId,
                             CustProductDetail = x.CustProductDetail,
                             SapProductId = x.SapProductId,
                             SapProductDescription = x.SapProductDescription,
                             SapProductDetail = x.SapProductDetail,
                             ProductType = x.ProductType,
                             CustomerSeq = x.CustomerSeq,
                             Line = x.Line,
                             Shop = x.Shop,
                             UniqueRemark = x.UniqueRemark,
                             DueDate = x.DueDate,
                             LotQty = x.LotQty,
                             RequestQty = x.RequestQty,
                             UnitPack = x.UnitPack,
                             FullPack = x.FullPack,
                             Remainpack = x.Remainpack,
                             SumPack = x.SumPack,
                             CountPrint = x.PN_CustomerPackingTag_GroupPrints.Count()
                         });

                if (Customer != null)
                {
                    q = q.Where(x => x.Customer.Contains(Customer));
                }
                if (SaleOrderId != null)
                {
                    q = q.Where(x => x.SaleOrderId.Contains(SaleOrderId));
                }
                if (SapProductDescription != null)
                {
                    q = q.Where(x => x.SapProductDescription.Contains(SapProductDescription));
                }
                if (ProdOrderId != null)
                {
                    q = q.Where(x => x.ProdOrderId.Contains(ProdOrderId));
                }
                if (CustomerSeq != null)
                {
                    q = q.Where(x => x.CustomerSeq.Contains(CustomerSeq));
                }
                if (Line != null)
                {
                    q = q.Where(x => x.Line.Contains(Line));
                }
                if (Shop != null)
                {
                    q = q.Where(x => x.Shop.Contains(Shop));
                }
                if (Print == false)
                {
                    q = q.Where(x => x.CountPrint == 0);
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q.ToList());
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }

        
        }

        //[HttpGet("GetPackingTag/{fDate}/{tDate}/{count}/{CustShotName}")]
        //public IEnumerable<PN_CustomerPackingTag_Header> GetPackingTag(string fDate, string tDate, int count, string CustShotName)
        //{
        //    string[] _fdateStr = fDate.Replace("%2F", "/").Split("/");
        //    string[] _tdateStr = tDate.Replace("%2F", "/").Split("/");

        //    DateTime _fDate = new DateTime(Convert.ToInt32(_fdateStr[2]), Convert.ToInt32(_fdateStr[1]), Convert.ToInt32(_fdateStr[0]));
        //    DateTime _tDate = new DateTime(Convert.ToInt32(_tdateStr[2]), Convert.ToInt32(_tdateStr[1]), Convert.ToInt32(_tdateStr[0]));

        //    var q = (from x in db.PN_CustomerPackingTag_Headers
        //             where (x.DueDate >= _fDate && x.DueDate <= _tDate) && x.Customer == CustShotName
        //             select new PN_CustomerPackingTag_Header
        //             {
        //                 Id = x.Id,
        //                 Customer = x.Customer,
        //                 ProdYYYYMM = x.ProdYYYYMM,
        //                 ProdOrderId = x.ProdOrderId,
        //                 SaleOrderId = x.SaleOrderId,
        //                 CustProductId = x.CustProductId,
        //                 CustProductDetail = x.CustProductDetail,
        //                 SapProductId = x.SapProductId,
        //                 SapProductDescription = x.SapProductDescription,
        //                 SapProductDetail = x.SapProductDetail,
        //                 ProductType = x.ProductType,
        //                 CustomerSeq = x.CustomerSeq,
        //                 Line = x.Line,
        //                 Shop = x.Shop,
        //                 UniqueRemark = x.UniqueRemark,
        //                 DueDate = x.DueDate,
        //                 LotQty = x.LotQty,
        //                 RequestQty = x.RequestQty,
        //                 UnitPack = x.UnitPack,
        //                 FullPack = x.FullPack,
        //                 Remainpack = x.Remainpack,
        //                 SumPack = x.SumPack
        //             });

        //    if (count == 0)
        //    {
        //        q = q.Where(x => x.PN_CustomerPackingTag_GroupPrints.Count == 0);
        //    }         

        //    return q.ToList();
        //}
        //[HttpGet("GetByImportLogDate/{fDate}/{tDate}")]
        //public IEnumerable<PN_CustomerPackingTag_ImportLog> GetPN_CustomerPackingTag_ImportLog(string fDate, string tDate)
        //{
        //    fDate = fDate.Substring(0, 2) + "/" + fDate.Substring(5, 2) + "/" + fDate.Substring(10, 4);
        //    tDate = tDate.Substring(0, 2) + "/" + tDate.Substring(5, 2) + "/" + tDate.Substring(10, 4);

        //    DateTime _fDate = Convert.ToDateTime(fDate);
        //    DateTime _tDate = Convert.ToDateTime(tDate).AddHours(23).AddMinutes(59).AddSeconds(59);

        //    var q = (from x in db.PN_CustomerPackingTag_ImportLogs
        //             where x.CreateDate >= _fDate && x.CreateDate <= _tDate
        //             select new PN_CustomerPackingTag_ImportLog
        //             {
        //                 Id = x.Id,
        //                 Remark = x.Remark,
        //                 CreateBy = x.CreateBy,
        //                 CreateDate = x.CreateDate

        //             }).ToList();
        //    return q;
        //}

        //[HttpGet("FindByImportLogId/{Id}")]
        //public IEnumerable<PN_CustomerPackingTag_ImportLog> FindPN_CustomerPackingTag_ImportLog(Int64 Id)
        //{
        //    var q = (from x in db.PN_CustomerPackingTag_ImportLogs
        //             where x.Id == Id
        //             select new PN_CustomerPackingTag_ImportLog
        //             {
        //                 Id = x.Id,
        //                 Remark = x.Remark,
        //                 CreateBy = x.CreateBy,
        //                 CreateDate = x.CreateDate,
        //                 PN_CustomerPackingTag_Headers = x.PN_CustomerPackingTag_Headers.ToList()
        //             }).ToList();
        //    return q;
        //}

        //[HttpGet("GetPackingTagNotPrint")]
        //public IEnumerable<PN_CustomerPackingTag_Header> GetPackingTagNotPrint()
        //{
        //    var q = (from x in db.PN_CustomerPackingTag_Headers
        //             where x.PN_CustomerPackingTag_GroupPrints.Count == 0
        //             select new PN_CustomerPackingTag_Header
        //             {
        //                 Id = x.Id,
        //                 Customer = x.Customer,
        //                 ProdYYYYMM = x.ProdYYYYMM,
        //                 ProdOrderId = x.ProdOrderId,
        //                 SaleOrderId = x.SaleOrderId,
        //                 CustProductId = x.CustProductId,
        //                 CustProductDetail = x.CustProductDetail,
        //                 SapProductId = x.SapProductId,
        //                 SapProductDescription = x.SapProductDescription,
        //                 SapProductDetail = x.SapProductDetail,
        //                 ProductType = x.ProductType,
        //                 CustomerSeq = x.CustomerSeq,
        //                 Line = x.Line,
        //                 Shop = x.Shop,
        //                 UniqueRemark = x.UniqueRemark,
        //                 DueDate = x.DueDate,
        //                 LotQty = x.LotQty,
        //                 RequestQty = x.RequestQty,
        //                 UnitPack = x.UnitPack,
        //                 FullPack = x.FullPack,
        //                 Remainpack = x.Remainpack,
        //                 SumPack = x.SumPack
        //             }).ToList();
        //    return q;
        //}

        //[HttpGet("GetPackingTag/{SapProductDescription}/{ProdOrderId}")]
        //public IEnumerable<PN_CustomerPackingTag_Header> GetPackingTagNotPrint(string SapProductDescription, string ProdOrderId)
        //{
        //    var q = (from x in db.PN_CustomerPackingTag_Headers
        //             select new PN_CustomerPackingTag_Header
        //             {
        //                 Id = x.Id,
        //                 Customer = x.Customer,
        //                 ProdYYYYMM = x.ProdYYYYMM,
        //                 ProdOrderId = x.ProdOrderId,
        //                 SaleOrderId = x.SaleOrderId,
        //                 CustProductId = x.CustProductId,
        //                 CustProductDetail = x.CustProductDetail,
        //                 SapProductId = x.SapProductId,
        //                 SapProductDescription = x.SapProductDescription,
        //                 SapProductDetail = x.SapProductDetail,
        //                 ProductType = x.ProductType,
        //                 CustomerSeq = x.CustomerSeq,
        //                 Line = x.Line,
        //                 Shop = x.Shop,
        //                 UniqueRemark = x.UniqueRemark,
        //                 DueDate = x.DueDate,
        //                 LotQty = x.LotQty,
        //                 RequestQty = x.RequestQty,
        //                 UnitPack = x.UnitPack,
        //                 FullPack = x.FullPack,
        //                 Remainpack = x.Remainpack,
        //                 SumPack = x.SumPack
        //             });

        //    if (SapProductDescription != "?")
        //    {
        //        q = q.Where(x => x.SapProductDescription.Contains(SapProductDescription));
        //    }
        //    if (ProdOrderId != "?")
        //    {
        //        q = q.Where(x => x.ProdOrderId.Contains(ProdOrderId));
        //    }

        //    return q.ToList();
        //}

    }
}
