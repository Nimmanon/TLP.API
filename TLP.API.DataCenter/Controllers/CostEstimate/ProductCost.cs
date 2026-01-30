using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;

namespace TLP.API.DataCenter.Controllers.CostEstimate
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class ProductCost : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public ProductCost(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpGet("GetCust")]
        public IActionResult GetCust()
        {
            try
            {
                var q = (from x in db.DUMPDATA_SAP_Accounts
                         where x.AccountId.Contains("C1")
                         select new
                         {
                             AccountId = x.AccountId,
                             ShortName = x.ShortName,
                             AccountName = x.AccountName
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

        [HttpGet("GetProductCost/{CustID}")]
        public IActionResult GetProductCost(string CustID)
        {
            try
            {
                var q = (from x in db.DUMPDATA_SAP_ProductDatas
                         where x.ProductCust == CustID
                         select new
                         {
                             CustID = db.DUMPDATA_SAP_Accounts.Where(y => y.AccountId == x.ProductCust).Select(y => y.ShortName).FirstOrDefault(),
                             ProductId = x.ProductId,
                             ProductName = x.ProductName,
                             ProductCust = x.ProductCust,
                             ProductDetail = x.ProductDetail,
                             ProductWeight = x.ProductWeight,
                             WeightScale = "kg"                      
                         }).ToList();

                var listProduct = q.GroupBy(g => g.ProductId).Select(g => g.Key).ToArray();

                var s = (from x in db.DUMPDATA_SAP_CostEstimates
                         where listProduct.Contains(x.ProducID)
                         select new
                         {
                             ProducID = x.ProducID,
                             OutsourceCost = (x.MaterialID.StartsWith("13-") ? x.MaterialCost : 0),
                             MaterialCost = (!x.MaterialID.StartsWith("13-") ? x.MaterialCost : 0),
                             ServiceCost = x.ServiceCost,
                             OverHeadCost = x.OverHeadCost,
                             TotalCost = x.TotalCost,
                         }).GroupBy(g => g.ProducID)
                         .Select(g => new
                         {
                             ProducID = g.Key,
                             OutsourceCost = g.Sum(s => s.OutsourceCost),
                             MaterialCost = g.Sum(s => s.MaterialCost),
                             ServiceCost = g.Sum(s => s.ServiceCost),
                             OverHeadCost = g.Sum(s => s.OverHeadCost),
                             TotalCost = g.Sum(s => s.TotalCost),
                         });

                var data = (from a in q
                            join b in s on a.ProductId equals b.ProducID into aa
                            from a1 in aa.DefaultIfEmpty()
                            where a1 != null
                            select new
                            {
                                CustID = a.CustID,
                                ProductId = a.ProductId,
                                ProductName = a.ProductName,
                                ProductCust = a.ProductCust,
                                ProductDetail = a.ProductDetail,
                                ProductWeight = a.ProductWeight,
                                WeightScale = "kg",
                                OutsourceCost = (a1 == null ? 0 : a1.OutsourceCost),
                                OutsourceCostCurrency = "THB",
                                MaterialCost = (a1 == null ? 0 : a1.MaterialCost),
                                MaterialCostCurrency = "THB",
                                ServiceCost = (a1 == null ? 0 : a1.ServiceCost),
                                ServiceCostCurrency = "THB",
                                OverHeadCost = (a1 == null ? 0 : a1.OverHeadCost),
                                OverHeadCostCurrency = "THB",
                                TotalCost = (a1 == null ? 0 : a1.TotalCost),
                                TotalCostCurrency = "THB"
                            }).Where(x => !(x.MaterialCost == 0 && x.ServiceCost == 0 && x.OverHeadCost == 0 && x.TotalCost ==0)).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("GetProductCostDetail/{ProductID}")]
        public IActionResult GetProductCostDetail(string ProductID)
        {
            try
            {
                ProductID = ProductID.Trim();

                var q = (from x in db.DUMPDATA_SAP_ProductDatas
                         where x.ProductId == ProductID
                         select new
                         {
                             CustID = db.DUMPDATA_SAP_Accounts.Where(y => y.AccountId == x.ProductCust).Select(y => y.ShortName).FirstOrDefault(),
                             ProductId = x.ProductId,
                             ProductName = x.ProductName,
                             ProductCust = x.ProductCust,
                             ProductDetail = x.ProductDetail,
                             ProductWeight = x.ProductWeight,
                             WeightScale = "kg",
                             OutsourceCost = db.DUMPDATA_SAP_CostEstimates.Where(y => y.ProducID == x.ProductId && y.MaterialID.StartsWith("13-")).Sum(y => y.MaterialCost),
                             OutsourceCostCurrency = "THB",
                             MaterialCost = db.DUMPDATA_SAP_CostEstimates.Where(y => y.ProducID == x.ProductId && !y.MaterialID.StartsWith("13-")).Sum(y => y.MaterialCost),
                             MaterialCostCurrency = "THB",
                             ServiceCost = db.DUMPDATA_SAP_CostEstimates.Where(y => y.ProducID == x.ProductId).Sum(y => y.ServiceCost),
                             ServiceCostCurrency = "THB",
                             OverHeadCost = db.DUMPDATA_SAP_CostEstimates.Where(y => y.ProducID == x.ProductId).Sum(y => y.OverHeadCost),
                             OverHeadCostCurrency = "THB",
                             TotalCost = db.DUMPDATA_SAP_CostEstimates.Where(y => y.ProducID == x.ProductId).Sum(y => y.TotalCost),
                             TotalCostCurrency = "THB",
                             CostEstimateDetail = (from y in db.DUMPDATA_SAP_CostEstimates
                                                   where y.ProducID == x.ProductId
                                                   select new
                                                   {
                                                       CostSort = (y.CostTypeID == "01" ? 1 : y.CostTypeID == "95" ? 2 : y.CostTypeID == "02" ? 3 : 4),
                                                       CostTypeID = y.CostTypeID,
                                                       CostTypeName = y.CostTypeName,
                                                       MaterialID = y.MaterialID,
                                                       MaterialName = y.MaterialName,
                                                       OriginalGLID = y.OriginalGLID,
                                                       OriginalGLName = y.OriginalGLName,
                                                       ValueQty = y.ValueQty,
                                                       MaterialCost = y.MaterialCost,
                                                       MaterialCostCurrency = y.MaterialCostCurrency,
                                                       ServiceCost = y.ServiceCost,
                                                       ServiceCostCurrency = y.ServiceCostCurrency,
                                                       OverHeadCost = y.OverHeadCost,
                                                       OverHeadCostCurrency = y.OverHeadCostCurrency,
                                                       TotalCost = y.TotalCost,
                                                       TotalCostCurrency = y.TotalCostCurrency,
                                                       CostEstimateSubDetail = (from z in db.DUMPDATA_SAP_CostEstimates
                                                                             where z.ProducID == y.MaterialID
                                                                             select new
                                                                             {
                                                                                 CostSort = (z.CostTypeID =="01" ? 1: z.CostTypeID == "95" ? 2 : z.CostTypeID == "02" ? 3 : 4),
                                                                                 CostTypeID = z.CostTypeID,
                                                                                 CostTypeName = z.CostTypeName,
                                                                                 MaterialID = z.MaterialID,
                                                                                 MaterialName = z.MaterialName,
                                                                                 OriginalGLID = z.OriginalGLID,
                                                                                 OriginalGLName = z.OriginalGLName,
                                                                                 ValueQty = z.ValueQty,
                                                                                 MaterialCost = z.MaterialCost,
                                                                                 MaterialCostCurrency = z.MaterialCostCurrency,
                                                                                 ServiceCost = z.ServiceCost,
                                                                                 ServiceCostCurrency = z.ServiceCostCurrency,
                                                                                 OverHeadCost = z.OverHeadCost,
                                                                                 OverHeadCostCurrency = z.OverHeadCostCurrency,
                                                                                 TotalCost = z.TotalCost,
                                                                                 TotalCostCurrency = z.TotalCostCurrency
                                                                             }).OrderBy(z => z.CostSort).ThenBy(z => z.MaterialID).ToList(),
                                                   }).OrderBy(y => y.CostSort).ThenBy(y => y.MaterialID).ToList(),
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

        [HttpPost("GetProductCostCompareList")]
        public IActionResult GetProductCost(List<string> ProductID)
        {
            try
            {
                var q = (from x in db.DUMPDATA_SAP_ProductDatas
                         where ProductID.Contains(x.ProductId)
                         select new
                         {
                             CustID = db.DUMPDATA_SAP_Accounts.Where(y => y.AccountId == x.ProductCust).Select(y => y.ShortName).FirstOrDefault(),
                             ProductId = x.ProductId,
                             ProductName = x.ProductName,
                             ProductCust = x.ProductCust,
                             ProductDetail = x.ProductDetail,
                             ProductWeight = x.ProductWeight,
                             WeightScale = "kg",
                             OutsourceCost = db.DUMPDATA_SAP_CostEstimates.Where(y => y.ProducID == x.ProductId && y.MaterialID.StartsWith("13-")).Sum(y => y.MaterialCost),
                             OutsourceCostCurrency = "THB",
                             MaterialCost = db.DUMPDATA_SAP_CostEstimates.Where(y => y.ProducID == x.ProductId && !y.MaterialID.StartsWith("13-")).Sum(y => y.MaterialCost),
                             MaterialCostCurrency = "THB",
                             ServiceCost = db.DUMPDATA_SAP_CostEstimates.Where(y => y.ProducID == x.ProductId).Sum(y => y.ServiceCost),
                             ServiceCostCurrency = "THB",
                             OverHeadCost = db.DUMPDATA_SAP_CostEstimates.Where(y => y.ProducID == x.ProductId).Sum(y => y.OverHeadCost),
                             OverHeadCostCurrency = "THB",
                             TotalCost = db.DUMPDATA_SAP_CostEstimates.Where(y => y.ProducID == x.ProductId).Sum(y => y.TotalCost),
                             TotalCostCurrency = "THB"
                         }).Where(x => !(x.MaterialCost == 0 && x.ServiceCost == 0 && x.OverHeadCost == 0 && x.TotalCost == 0)).ToList();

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
