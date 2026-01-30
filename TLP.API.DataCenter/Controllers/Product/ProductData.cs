using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.dbContext;

namespace TLP.API.DataCenter.Controllers
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class ProductData : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        private readonly TLP.API.DataCenter.fnDataBiosoft fnDataBiosoft;
        public ProductData(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
            this.fnDataBiosoft = new fnDataBiosoft(db);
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

        [HttpGet("GetAccountPayWithOutCust")]
        public IActionResult GetAccountPayWithOutCust()
        {
            //List<string> acc = new List<string>();
            //acc.Add("C1");
            //acc.Add("C2");

            try
            {
                var q = (from x in db.DUMPDATA_SAP_Accounts
                             //where acc.Contains(x.AccountId)
                         where x.AccountId.Contains("C2")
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

        [HttpGet("GetAccountPay")]
        public IActionResult GetAccountPay()
        {
                 try
            {
                var q = (from x in db.DUMPDATA_SAP_Accounts
                         //where acc.Contains(x.AccountId)
                         where x.AccountId.Contains("C")
                               || x.AccountId == "S10065" || x.AccountId == "S10092"

                               || x.AccountId == "S30002" || x.AccountId == "S30003" || x.AccountId == "S30004" || x.AccountId == "S30005" || x.AccountId == "S30006" 
                               || x.AccountId == "S30007" || x.AccountId == "S30009" || x.AccountId == "S30017" || x.AccountId == "S30018" || x.AccountId == "S30019"
                               || x.AccountId == "S30106" || x.AccountId == "S30109" || x.AccountId == "S30118" || x.AccountId == "S30119" || x.AccountId == "S30120"
                               || x.AccountId == "S30121" || x.AccountId == "S30122" || x.AccountId == "S30124" || x.AccountId == "S30125" || x.AccountId == "S30128"
                               || x.AccountId == "S30130" || x.AccountId == "S30131" || x.AccountId == "S30132" || x.AccountId == "S30133" || x.AccountId == "S30134"

                               || x.AccountId == "S80003" || x.AccountId == "S80005" || x.AccountId == "S80044" || x.AccountId == "S80075"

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

        [HttpGet("GetProduct/{CustID}")]
        public IActionResult GetProduct(string CustID)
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
                             WeightScale = "kg",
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

        [HttpGet("GetProductImage/{ProductID}")]
        public IActionResult GetProductImage(string ProductID)
        {
            try
            {
                var q = fnDataSap.GetProductImage("Prod", ProductID);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("GetProductImageByTaskChk/{TaskID}")]
        public IActionResult GetProductImageByTaskChk(Int64 TaskID)
        {
            try
            {
                //7000,7100,7200

                var task = db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.Where(x => x.TaskID == TaskID && (x.ResourceText == "7000" || x.ResourceText == "7100" || x.ResourceText == "7200" || x.ResourceText == "8000")).Select(x => x.ProductionOrderID).FirstOrDefault();
                if (task == 0) 
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(null);
                }

                var productid = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => x.ProductionOrderID == task).Select(x => x.ProductID).FirstOrDefault();

                var q = fnDataSap.GetProductImage("Prod", productid);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("GetProductImageByOrderID/{OrderID}")]
        public IActionResult GetProductImageByOrderID(Int64 OrderID)
        {
            try
            {
                var productid = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => x.ProductionOrderID == OrderID).Select(x => x.ProductID).FirstOrDefault();
                if (productid == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(null);
                }

                var q = fnDataSap.GetProductImage("Prod", productid);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("GetProductImageByTagOS/{TagID}")]
        public IActionResult GetProductImageByTagOS(Int64 TagID)
        {
            try
            {
                var productid = db.OS_Recieve_DocLines.Where(x => x.DocId == TagID).Select(x => ("02" + x.ItemId.Substring(2, x.ItemId.Length-2))).FirstOrDefault();
                if (productid == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(null);
                }

                var q = fnDataSap.GetProductImage("Prod", productid);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("GetProductImageTop1/{ProductID}")]
        public string GetProductImageTop1(string ProductID)
        {
            try
            {
                string q = fnDataSap.GetProductImageTop1("Prod", ProductID);

                Response.StatusCode = StatusCodes.Status200OK;
                return q;
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return null;
            }
        }

        [HttpGet("GetProductDataTop1_Detail/{ProductID}")]
        public IEnumerable<clsProducData> GetProductDataTop1(string ProductID)
        {

            var q = db.DUMPDATA_SAP_ProductDatas.Where(x => x.ProductId == ProductID).Select(x => x).FirstOrDefault();

            List<clsProducData> listclsProducData = new List<clsProducData>();

            if (q != null)
            {
                clsProducData x = new clsProducData();

                x.ProductId = q.ProductId;
                x.ProductName = q.ProductName;
                x.ProductDetail = q.ProductDetail;
                x.ProductCust = q.ProductCust;

                listclsProducData.Add(x);
            }

            return listclsProducData;
        }

        [HttpGet("GetBomDetail/{ProductID}")]
        public IActionResult GetBomDetail(string ProductID)
        {
            try
            {
               List<clsBomByItemWithPrice> bom = fnDataSap.Get_BomByItem("Prod", ProductID).Where(x => x.ProductId.StartsWith("01-")).ToList();

                var data = (from x in bom
                         select new
                         {
                            ProductId = x.ProductId,
                            ProductName = x.ProductName.Substring(0,x.ProductName.Length -2),     
                            Qty = x.Qty,
                            Unit = x.Unit
                         }).ToList();

                var q = (from x in data
                         select new
                         {
                             ProductId = x.ProductId,
                             ProductName = x.ProductName,
                             BoiCode = x.ProductId.Substring(3, 2) == "01" ? "000001" :
                                       x.ProductId.Substring(3, 2) == "02" ? "000002" :
                                       x.ProductId.Substring(3, 2) == "03" ? "000003" :
                                       x.ProductId.Substring(3, 2) == "04" ? "000004" :
                                       x.ProductId.Substring(3, 2) == "05" ? "000005" :
                                       x.ProductId.Substring(3, 2) == "06" ? "000006" :
                                       x.ProductId.Substring(3, 2) == "07" ? "000007" :
                                       x.ProductId.Substring(3, 2) == "08" ? "000008" :
                                       x.ProductId.Substring(3, 2) == "09" ? "000009" :
                                       x.ProductId.Substring(3, 2) == "10" ? "000010" :
                                       x.ProductId.Substring(3, 2) == "11" ? "000011" :
                                       x.ProductId.Substring(3, 2) == "12" ? "000012" :
                                       x.ProductId.Substring(3, 2) == "13" ? "000013" :
                                       x.ProductId.Substring(3, 2) == "14" ? "000014" :
                                       x.ProductId.Substring(3, 2) == "27" ? "000015" : "",
                             ProductType = x.ProductId.Substring(3, 2) == "01" ? "Cable Tie" :
                                           x.ProductId.Substring(3, 2) == "02" ? "Closed-End (CE)" :
                                           x.ProductId.Substring(3, 2) == "03" ? "Housing" :
                                           x.ProductId.Substring(3, 2) == "04" ? "Sleeve" :
                                           x.ProductId.Substring(3, 2) == "05" ? "Terminal" :
                                           x.ProductId.Substring(3, 2) == "06" ? "Tube" :
                                           x.ProductId.Substring(3, 2) == "07" ? "Wire" :
                                           x.ProductId.Substring(3, 2) == "08" ? "Core" :
                                           x.ProductId.Substring(3, 2) == "09" ? "Plug Cord" :
                                           x.ProductId.Substring(3, 2) == "10" ? "Fuse" :
                                           x.ProductId.Substring(3, 2) == "11" ? "Tape" :
                                           x.ProductId.Substring(3, 2) == "12" ? "Wire Jack" :
                                           x.ProductId.Substring(3, 2) == "13" ? "Fuse Holder" :
                                           x.ProductId.Substring(3, 2) == "14" ? "Terminal Block" :
                                           x.ProductId.Substring(3, 2) == "15" ? "Poly Bag" :
                                           x.ProductId.Substring(3, 2) == "16" ? "Vinyl Tie" :
                                           x.ProductId.Substring(3, 2) == "17" ? "Insulation (Sponge)" :
                                           x.ProductId.Substring(3, 2) == "18" ? "Sticker & Label" :
                                           x.ProductId.Substring(3, 2) == "19" ? "Wire Mark" :
                                           x.ProductId.Substring(3, 2) == "20" ? "Solder" :
                                           x.ProductId.Substring(3, 2) == "21" ? "Other" :
                                           x.ProductId.Substring(3, 2) == "22" ? "ลูกค้า Supply" :
                                           x.ProductId.Substring(3, 2) == "23" ? "วัตถุดิบทางอ้อม Production" :
                                           x.ProductId.Substring(3, 2) == "24" ? "Resistor" :
                                           x.ProductId.Substring(3, 2) == "25" ? "Capacitor" :
                                           x.ProductId.Substring(3, 2) == "26" ? "Switch" : 
                                           x.ProductId.Substring(3, 2) == "27" ? "Thermistor" : 
                                           x.ProductId.Substring(3, 2) == "28" ? "Thermal Protector" : 
                                           x.ProductId.Substring(3, 2) == "29" ? "Connector" :
                                           x.ProductId.Substring(3, 2) == "30" ? "Diode" : 
                                           x.ProductId.Substring(3, 2) == "31" ? "LEAD BUSH" : 
                                           x.ProductId.Substring(3, 2) == "32" ? "O-RING" : "",
                             Qty = x.Qty,
                             Unit = x.Unit
                         }).ToList().OrderBy(x => x.ProductId);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("ProductionSpec")]
        public ActionResult ProductionSpec()
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                httpClient.Timeout = TimeSpan.FromMinutes(10);

                List<clsProductionSpec> prodSpec = fnDataSap.GetProductionSpec("Prod").ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(prodSpec);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("ProductionModelSpec")]
        public ActionResult ProductionModelSpec()
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                httpClient.Timeout = TimeSpan.FromMinutes(30);

                List<clsProductionSpecAssignment> model = fnDataSap.GetProductionSpecAssignment("Prod").ToList();
                List<clsProductionSpecAssignment_Act> modelAct = fnDataSap.GetProductionSpecAssignment_Act("Prod").ToList();
                List<clsProductionSpecAssignment_Item> modelItem = fnDataSap.GetProductionSpecAssignment_Item("Prod").ToList();

                var q = (from x in model
                         join y in modelAct on (x==null? "" : x.ID) equals y.ProductionSpecAssignmentID into aa
                         from a1 in aa.DefaultIfEmpty()
                         join z in modelItem on (a1 == null ? "" : a1.ID)  equals z.ProductionSpecAssignment_ActID into bb
                         from b1 in bb.DefaultIfEmpty()
                         select new
                         {
                             ProductionModelID = x.ProductionModelID,
                             VersionID = x.VersionID,
                             OperationID = (a1 == null ? "" : a1.OperationID),
                             ActivityID = (a1 == null ? "" : a1.ActivityID),
                             ColumnText = (b1 == null ? "" : b1.ColumnText),

                             InUseProdspc1_Code = (b1 == null ? false : b1.InUseProdspc1_Code),
                             Prodspc1_Code = (b1 == null || b1.InUseProdspc1_Code == false ? "" : (a1 == null ? "" : a1.Prodspc1_Code)),
                             Prodspc1_Name = (b1 == null || b1.InUseProdspc1_Code == false ? "" : (a1 == null ? "" : a1.Prodspc1_Name)),

                             InUseProdspc2_Code = (b1 == null ? false : b1.InUseProdspc2_Code),
                             Prodspc2_Code = (b1 == null || b1.InUseProdspc2_Code == false ? "" : (a1 == null ? "" : a1.Prodspc2_Code)),
                             Prodspc2_Name = (b1 == null || b1.InUseProdspc2_Code == false ? "" : (a1 == null ? "" : a1.Prodspc2_Name)),

                             MaterialProductID = (b1 == null ? "" : b1.State_MaterialProductID),
                             MaterialProductDescription = (b1 == null ? "" : b1.State_MaterialProductDescription),
                             State_Quantity = (b1 == null ? "" : b1.State_Quantity),
                             unitCode = (b1 == null ? "" : b1.unitCode),
                         }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("GetStockOverview")]
        public ActionResult GetStockOverview()
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                httpClient.Timeout = TimeSpan.FromMinutes(10);

                List<clsStockOverview> stock = fnDataSap.StockOverview("Prod", "(CLOG_AREA_UUID eq 'TLP1-FG/WH03-COMMON-AREA') and (CIML_UUID eq 'WH03')").ToList();

                var q = (from x in stock
                         select new
                         {
                             MaterialID = x.MaterialID,
                             MaterialName = x.MaterialName,
                             CategoryID = x.CategoryID,
                             CategoryName = x.CategoryName,
                             IdentifiedStockD = x.IdentifiedStockD,
                             LogisticsAreaID = x.LogisticsAreaID,
                             OnHand = Convert.ToDecimal(x.OnHand).ToString("0.0000"),
                             OnHand_Uom = x.OnHand_Uom,
                             Qr = x.MaterialID +";"+ x.LogisticsAreaID + ";" + x.IdentifiedStockD + ";" + "" + ";" 
                         }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }             

        public class clsPackingWeightFG
        {
            public Int64? ProductionOrderID { get; set; }
            public Int64? TaskID { get; set; }
            public string FDate { get; set; }
            public string TDate { get; set; }
            public string ProductName { get; set; }
        }

        [HttpPost("GetPackingWeightFG")]
        public ActionResult GetPackingWeightFG(clsPackingWeightFG findPacking)
        {
            try
            {
                List<clsBioSoftModels.biosoftEmployee> emp = new List<clsBioSoftModels.biosoftEmployee>();
                emp.AddRange(fnDataBiosoft.GetEmployee());

                var q = (from x in db.QA_PackingWeighFGs
                         join y in db.DUMPDATA_SAP_ProductDatas on x.ProductId equals y.ProductId into y1
                         from yy in y1.DefaultIfEmpty()
                         join z in db.DUMPDATA_SAP_ProductionOrderHeaders on x.ProductionOrderID equals z.ProductionOrderID into z1
                         from zz in z1.DefaultIfEmpty()
                         join a in db.QA_PackingWeighTags on x.Id equals a.QA_PackingWeighFGId into a1
                         from aa in a1.DefaultIfEmpty()

                             //join a in emp on x.CreateBy equals a.Code into a1
                             //from aa in a1.DefaultIfEmpty()
                         //orderby x.CreateDate
                         select new
                         {
                             Id = x.Id,
                             ProductionOrderID = x.ProductionOrderID,
                             RefKey = (zz == null ? null : (zz.ProductSpecificationID == null || zz.ProductSpecificationID == "" ? zz.WO : zz.ProductSpecificationID)),
                             TaskID = x.TaskID,
                             ProductID = x.ProductId,
                             ProductName = (yy == null ? null : yy.ProductName),
 
                             Qty_Convert = x.Qty_Convert,
                             Qty_Adj = (aa == null ? 0 : aa.AdjQty),

                             Weight_PerUnit = x.Weight_PerUnit,
                             Weight_Net = x.Weight_Net,
                             Weight_Tare = x.Weight_Tare,
                             Weight_Package = x.Weight_Package,
                             Weight_Gross = x.Weight_Gross,

                             CreateBy = x.CreateBy,
                             //CreateName = emp.Where(y => y.Code == x.CreateBy).Select(y => y.Name).FirstOrDefault(),
                             CreateDate = x.CreateDate,
                             SaveImage = x.SaveImage
                         }) ;

                string[] strfDate;
                string[] strtDate;

                if (findPacking.FDate != "" && findPacking.TDate != "")
                {
                    strfDate = findPacking.FDate.Split("/");
                    strtDate = findPacking.TDate.Split("/");

                    DateTime _fDate = new DateTime(Convert.ToInt32(strfDate[2]), Convert.ToInt32(strfDate[1]), Convert.ToInt32(strfDate[0]), 0, 0, 0);
                    DateTime _tDate = new DateTime(Convert.ToInt32(strtDate[2]), Convert.ToInt32(strtDate[1]), Convert.ToInt32(strtDate[0]), 23, 59, 59);

                   q = q.Where(x => x.CreateDate >= _fDate && x.CreateDate <= _tDate);
                }
                if (findPacking.ProductionOrderID != null)
                {
                   q = q.Where(x => x.ProductionOrderID == findPacking.ProductionOrderID);
                }
                if (findPacking.TaskID != null)
                {
                   q = q.Where(x => x.TaskID == findPacking.TaskID);
                }
                if (findPacking.ProductName != "")
                {
                   q = q.Where(x => x.ProductName.Contains(findPacking.ProductName));
                }

                var preData = q.ToList();

                var data = (from x in preData
                            join y in emp on x.CreateBy equals y.Code into y1
                            from yy in y1.DefaultIfEmpty()
                            orderby x.CreateDate
                            select new
                            {
                                Id = x.Id,
                                ProductionOrderID = x.ProductionOrderID,
                                RefKey = x.RefKey,
                                TaskID = x.TaskID,
                                ProductID = x.ProductID,
                                ProductName = x.ProductName,

                                Qty_Convert = x.Qty_Convert,
                                Qty_Adj = x.Qty_Adj,

                                Weight_PerUnit = x.Weight_PerUnit,
                                Weight_Net = x.Weight_Net,
                                Weight_Tare = x.Weight_Tare,
                                Weight_Package = x.Weight_Package,
                                Weight_Gross = x.Weight_Gross,

                                CreateBy = x.CreateBy,
                                CreateName = (yy == null ? null : yy.Name),
                                CreateDate = x.CreateDate,
                                SaveImage = x.SaveImage
                            }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        public class clsFindBom
        {
            public string ProductID { get; set; }
            public string SortGroup { get; set; }
            public decimal OutputQuantity  { get; set; }
        }
        public class clsBomWithProductionModelsOutput
        {
            public string ProductID { get; set; }
            public string ErrorMessage { get; set; }
            public string SortGroup { get; set; }
            public string ProductType { get; set; }
            public string ProductionModelID { get; set; }
            public string ProductionModelDescription { get; set; }
            public string BomID { get; set; }
            public string BomDescription { get; set; }
            public string InputProductID { get; set; }
            public string InputProductText { get; set; }
            public decimal InputQuantity { get; set; }
            public decimal OutputQuantity { get; set; }
            public decimal UsedQuantity { get; set; }
            public string UnitCode { get; set; }
            public string UnitText { get; set; }
        }

        [HttpPost("GetBomCalInputQuantity")]
        public ActionResult GetBomCalInputQuantity(List<clsFindBom> findBom)
        {
            try
            {
                List<string> findBomProduct = findBom.GroupBy(x => x.ProductID).Select(x => x.Key).ToList();
                List<clsBomWithProductionModels> BomWithProductionModels = fnDataSap.BomWithProductionModels("Prod").Where(x=> findBomProduct.Contains(x.ProductID)).ToList();

                var bomGroup1 = BomWithProductionModels.GroupBy(x => new { x.ProductID, x.ProductType }).Select(x => new { ProductID = x.Key.ProductID, ProductType = x.Key.ProductType }).ToList();
                var bomGroup2 = bomGroup1.GroupBy(x =>  x.ProductID)
                                         .Select(x => new { ProductID = x.Key, 
                                                            FG = x.Where(y => y.ProductID == x.Key && y.ProductType == "FG").Count(), 
                                                            SM = x.Where(y => y.ProductID == x.Key && y.ProductType == "SM").Count()}).ToList();

                var checkFindBomProduct = (from x in findBomProduct
                                           join y in bomGroup2 on x equals y.ProductID into g1
                                           from z in g1.DefaultIfEmpty()
                                           select new
                                           {
                                               ProductID = x,
                                               FG = (z == null ? 0 : z.FG),
                                               SM = (z == null ? 0 : z.SM)
                                           }).ToList();

                List<clsBomWithProductionModelsOutput> bomWithProductionModelsOutput = new List<clsBomWithProductionModelsOutput>();

                foreach (var item in checkFindBomProduct.Where(x=> !(x.FG == 1 && x.SM == 1)))
                {
                    clsBomWithProductionModelsOutput error = new clsBomWithProductionModelsOutput();
                    error.ProductID = item.ProductID;
                    error.ErrorMessage = "Production Models ไม่สมบูรณ์ หรือ เงื่อนไขบางอย่างไม่ถูกต้อง !!!";
                    bomWithProductionModelsOutput.Add(error);
                }

                var bom = (from x in findBom
                           join y in checkFindBomProduct on x.ProductID equals y.ProductID into z1
                           from z in z1.DefaultIfEmpty()
                           join a in BomWithProductionModels on x.ProductID equals a.ProductID into b1
                           from b in b1.DefaultIfEmpty()
                           where ((z == null ? 0 : z.FG) == 1 && (z == null ? 0 : z.SM) == 1)
                           select new clsBomWithProductionModelsOutput
                           {
                               ProductID = x.ProductID,
                               ErrorMessage = "",
                               SortGroup = x.SortGroup,
                               ProductType = (b == null ? "" : b.ProductType),
                               ProductionModelID = (b == null ? "" : b.ProductionModelID),
                               ProductionModelDescription = (b == null ? "" : b.ProductionModelDescription),
                               BomID = (b == null ? "" : b.BomID),
                               BomDescription = (b == null ? "" : b.BomDescription),
                               InputProductID = (b == null ? "" : b.InputProductID),
                               InputProductText = (b == null ? "" : b.InputProductText),
                               InputQuantity = Convert.ToDecimal(b == null ? 0 : b.InputQuantity),
                               OutputQuantity = Convert.ToDecimal(x.OutputQuantity),
                               UsedQuantity = Convert.ToDecimal(Convert.ToDecimal(b == null ? 0 : b.InputQuantity) * Convert.ToDecimal(x.OutputQuantity)),
                               UnitCode = (b == null ? "" : b.UnitCode),
                               UnitText = (b == null ? "" : b.UnitText)
                           }).ToList();

                bomWithProductionModelsOutput.AddRange(bom);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(bom);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

    }
}
