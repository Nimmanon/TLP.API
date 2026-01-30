using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsBioSoftModels;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.dbContext;
using static TLP.API.DataCenter.fnDataSap;

namespace TLP.API.DataCenter.Controllers.ControlSupplyMaterial
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class PrepareSupply : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        private readonly TLP.API.DataCenter.fnDataBiosoft fnDataBiosoft;
        private readonly TLP.API.DataCenter.fnDataShopFloor fnDataShopFloor;

        public PrepareSupply(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
            this.fnDataBiosoft = new fnDataBiosoft(db);
            this.fnDataShopFloor = new fnDataShopFloor(db);
        }

        class supplyDetail
        {
            public string Id { get; set; }
            public Int32 SupplyStatusID { get; set; }
            public string SupplyStatus { get; set; }
            public Int64 ProductionOrderID { get; set; }
            public Int32 ProductionOrderStatusID { get; set; }
            public string ProductionOrderStatus { get; set; }
            public DateTime? ProductionOrderRequestedStartDate { get; set; }
            public DateTime? ProductionOrderRequestedEndDate { get; set; }
            public string ProductID { get; set; }
            public string ProductName { get; set; }
            public Int64 TaskID { get; set; }
            public Int32 StatusID { get; set; }
            public string Status { get; set; }
            public Int32 OperationTypeID { get; set; }
            public string OperationType { get; set; }
            public string InputProduct { get; set; }
            public string InputProductName { get; set; }
            public string InputProductType { get; set; }
            public string InputProductCategoryID { get; set; }
            public string InputProductCategoryName { get; set; }
            public bool Finished { get; set; }
            public string SourceAreaID { get; set; }
            public string IdentifiedStockID { get; set; }
            public Int32 SupplyFullfillStatusID { get; set; }
            public string SupplyFullfillStatus { get; set; }
            public decimal PlannedQty { get; set; }
            public string PlannedUom { get; set; }
            public decimal? PreparePacking { get; set; }
            public decimal? Packing { get; set; }
        }

        [HttpGet("GetSupplyDetails_ByOrderId/{orderId}")]
        public IActionResult GetSupplyDetails_ByOrderId(Int64 orderId)
        {
            try
            {
                string Filter = "";

                //CPO_REQSTART_DATE eq datetime'2022-01-15T00:00:00'
                Filter = " (CPRODUCTION_ORDER_UUID eq '" + orderId + "')";

                List<clsPrepareSupplyConfirmMaterial> ppSupply = fnDataSap.GetPrepareSupplyConfirmMaterial_FG("Prod", Filter).OrderBy(x => x.ProductionOrderID).ThenBy(x => x.InputProduct).ToList();

                Int64[] listProductionOrderID = ppSupply.GroupBy(x => x.ProductionOrderID).Select(x => x.Key).ToArray();
                string[] listID = ppSupply.GroupBy(x => x.Id).Select(x => x.Key).ToArray();

                List<clsPrepareSupplyConfirmMaterial> tagPacking = (from x in db.PC_PrepareSupply_ScanTagPackingToShelfs
                                                                    join y in db.DUMPDATA_SAP_MaterialDatas on x.InputProduct equals y.ProductId into aa
                                                                    from a1 in aa.DefaultIfEmpty()
                                                                    where listProductionOrderID.Contains(x.ProductionOrderID)
                                                                    select new clsPrepareSupplyConfirmMaterial
                                                                    {
                                                                        Id = (x.ProductionOrderID.ToString() + x.InputProduct),
                                                                        ProductionOrderID = Convert.ToInt64(x.ProductionOrderID),
                                                                        ProductionOrderStatusID = 0,
                                                                        ProductionOrderStatus = "",
                                                                        ProductionOrderRequestedStartDate = null,
                                                                        ProductID = "",
                                                                        ProductName = "",
                                                                        TaskID = 0,
                                                                        StatusID = 0,
                                                                        Status = "",
                                                                        OperationTypeID = 0,
                                                                        OperationType = "",
                                                                        InputProduct = x.InputProduct,
                                                                        InputProductName = (a1 == null ? "" : a1.ProductName),
                                                                        InputProductType = (a1 == null ? "" : a1.ProductName.Substring(a1.ProductName.Length - 1, 1)),
                                                                        InputProductCategoryID = (a1 == null ? "" : a1.ProductCatId),
                                                                        InputProductCategoryName = "",
                                                                        Finished = false,
                                                                        SourceAreaID = "Supply (แทน)",
                                                                        IdentifiedStockID = x.IdentifiedStockID,
                                                                        PreparePacking = (x.EndDateTime == null ? x.PackingQty : 0),
                                                                        Packing = (x.EndDateTime != null ? x.PackingQty : 0)
                                                                    }).ToList();

                foreach (var item in ppSupply)
                {
                    item.PreparePacking = tagPacking.Where(x => x.Id == item.Id).Sum(x => x.PreparePacking);
                    item.Packing = tagPacking.Where(x => x.Id == item.Id).Sum(x => x.Packing);
                }

                var unionAll = ((from x in ppSupply select x).Concat
                               (from y in tagPacking where !listID.Contains(y.Id) select y)).OrderBy(z => z.Id);

                var data = (from x in unionAll
                            join y in db.PC_PrepareSupply_PrepareOrder_LineASs on x.ProductionOrderID equals y.ProductionOrderID into aa
                            from a1 in aa.DefaultIfEmpty()
                            select new supplyDetail
                            {
                                Id = x.Id,
                                SupplyStatusID = (a1 == null ? 0 :
                                                      (a1.PP_ReceiveDateTime == null && a1.PP_IssueDateTime == null ? 1 :
                                                      (a1.PP_ReceiveDateTime != null && a1.PP_IssueDateTime == null ? 2 :
                                                      (a1.PP_ReceiveDateTime != null && a1.PP_IssueDateTime != null ? 3 : 0)))),
                                SupplyStatus = (a1 == null ? "1.รอ PC จ่ายออก" :
                                                      (a1.PP_ReceiveDateTime == null && a1.PP_IssueDateTime == null ? "2.PC จ่ายออก" :
                                                      (a1.PP_ReceiveDateTime != null && a1.PP_IssueDateTime == null ? "3.PP รับเข้าจุดเก็บ" :
                                                      (a1.PP_ReceiveDateTime != null && a1.PP_IssueDateTime != null ? "4.PP จ่ายออก" : "?")))),
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderStatusID = x.ProductionOrderStatusID,
                                ProductionOrderStatus = x.ProductionOrderStatus,
                                ProductionOrderRequestedStartDate = x.ProductionOrderRequestedStartDate,
                                ProductionOrderRequestedEndDate = x.ProductionOrderRequestedEndDate,
                                ProductID = x.ProductID,
                                ProductName = x.ProductName,
                                TaskID = x.TaskID,
                                StatusID = x.StatusID,
                                Status = x.Status,
                                OperationTypeID = x.OperationTypeID,
                                OperationType = x.OperationType,
                                InputProduct = x.InputProduct,
                                InputProductName = x.InputProductName,
                                InputProductType = x.InputProductType,
                                InputProductCategoryID = x.InputProductCategoryID,
                                InputProductCategoryName = x.InputProductCategoryName,
                                Finished = x.Finished,
                                SourceAreaID = x.SourceAreaID,
                                IdentifiedStockID = x.IdentifiedStockID,
                                SupplyFullfillStatusID = (x.PlannedQty == x.Packing ? 1
                                                      : x.PlannedQty > x.Packing ? 2
                                                      : x.PlannedQty < x.Packing ? 3
                                                      : x.PreparePacking != 0 ? 4
                                                      : x.PlannedQty == 0 ? 5 : 0),
                                SupplyFullfillStatus = (x.PlannedQty == x.Packing ? "ครบจำนวน"
                                                      : x.PlannedQty > x.Packing ? "ขาด"
                                                      : x.PlannedQty < x.Packing ? "เกิน"
                                                      : x.PreparePacking != 0 ? "กำลังจัด Mat"
                                                      : x.PlannedQty == 0 ? "ทดแทน" : ""),
                                PlannedQty = x.PlannedQty,
                                PlannedUom = x.PlannedUom,
                                PreparePacking = x.PreparePacking,
                                Packing = x.Packing
                            }).ToList();

                //foreach (var item in data)
                //{
                //    item.SupplyFullfillStatus = "";
                //}

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);

            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("GetSupplyDetails_ByDate/{typeDate}/{fDate}/{tDate}")]
        public IActionResult GetSupplyDetails_ByDate(int typeDate, string fDate, string tDate)
        {
            try
            {
                string Filter = "";
                try
                {
                    fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
                    tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);
                }
                catch (Exception)
                {
                    fDate = fDate.Substring(6, 4) + "-" + fDate.Substring(3, 2) + "-" + fDate.Substring(0, 2);
                    tDate = tDate.Substring(6, 4) + "-" + tDate.Substring(3, 2) + "-" + tDate.Substring(0, 2);
                }

                string steFilterDate = (typeDate == 0 ? "CPO_REQSTART_DATE" : "CPO_REQEND_DATE");

                Filter = " (" + steFilterDate + " ge datetime'" + fDate + "T00:00:00' and " + steFilterDate + " le datetime'" + tDate + "T00:00:00')";

                List<clsPrepareSupplyConfirmMaterial> ppSupply = fnDataSap.GetPrepareSupplyConfirmMaterial_FG("Prod", Filter);

                if (ppSupply == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return null;
                }

                Int64[] listProductionOrderID = ppSupply.GroupBy(x => x.ProductionOrderID).Select(x => x.Key).ToArray();
                string[] listID = ppSupply.GroupBy(x => x.Id).Select(x => x.Key).ToArray();

                List<clsPrepareSupplyConfirmMaterial> tagPacking = (from x in db.PC_PrepareSupply_ScanTagPackingToShelfs
                                                                    join y in db.DUMPDATA_SAP_MaterialDatas on x.InputProduct equals y.ProductId into aa
                                                                    from a1 in aa.DefaultIfEmpty()
                                                                    where listProductionOrderID.Contains(x.ProductionOrderID)
                                                                    select new clsPrepareSupplyConfirmMaterial
                                                                    {
                                                                        Id = (x.ProductionOrderID.ToString() + x.InputProduct),
                                                                        ProductionOrderID = Convert.ToInt64(x.ProductionOrderID),
                                                                        ProductionOrderStatusID = 0,
                                                                        ProductionOrderStatus = "",
                                                                        ProductionOrderRequestedStartDate = null,
                                                                        ProductID = "",
                                                                        ProductName = "",
                                                                        TaskID = 0,
                                                                        StatusID = 0,
                                                                        Status = "",
                                                                        OperationTypeID = 0,
                                                                        OperationType = "",
                                                                        InputProduct = x.InputProduct,
                                                                        InputProductName = (a1 == null ? "" : a1.ProductName),
                                                                        InputProductType = (a1 == null ? "" : a1.ProductName.Substring(a1.ProductName.Length - 1, 1)),
                                                                        InputProductCategoryID = (a1 == null ? "" : a1.ProductCatId),
                                                                        InputProductCategoryName = "",
                                                                        Finished = false,
                                                                        SourceAreaID = "Supply (แทน)",
                                                                        IdentifiedStockID = x.IdentifiedStockID,
                                                                        PreparePacking = (x.EndDateTime == null ? x.PackingQty : 0),
                                                                        Packing = (x.EndDateTime != null ? x.PackingQty : 0)
                                                                    }).ToList();

                foreach (var item in ppSupply)
                {
                    item.PreparePacking = tagPacking.Where(x => x.Id == item.Id).Sum(x => x.PreparePacking);
                    item.Packing = tagPacking.Where(x => x.Id == item.Id).Sum(x => x.Packing);
                }

                var unionAll = ((from x in ppSupply select x).Concat
                               (from y in tagPacking where !listID.Contains(y.Id) select y)).OrderBy(z => z.Id);

                var data = (from x in unionAll
                            join y in db.PC_PrepareSupply_PrepareOrder_LineASs on x.ProductionOrderID equals y.ProductionOrderID into aa
                            from a1 in aa.DefaultIfEmpty()
                            select new supplyDetail
                            {
                                Id = x.Id,
                                SupplyStatusID = (a1 == null ? 0 :
                                                         (a1.PP_ReceiveDateTime == null && a1.PP_IssueDateTime == null ? 1 :
                                                         (a1.PP_ReceiveDateTime != null && a1.PP_IssueDateTime == null ? 2 :
                                                         (a1.PP_ReceiveDateTime != null && a1.PP_IssueDateTime != null ? 3 : 0)))),
                                SupplyStatus = (a1 == null ? "1.รอ PC จ่ายออก" :
                                                         (a1.PP_ReceiveDateTime == null && a1.PP_IssueDateTime == null ? "2.PC จ่ายออก" :
                                                         (a1.PP_ReceiveDateTime != null && a1.PP_IssueDateTime == null ? "3.PP รับเข้าจุดเก็บ" :
                                                         (a1.PP_ReceiveDateTime != null && a1.PP_IssueDateTime != null ? "4.PP จ่ายออก" : "?")))),
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderStatusID = x.ProductionOrderStatusID,
                                ProductionOrderStatus = x.ProductionOrderStatus,
                                ProductionOrderRequestedStartDate = x.ProductionOrderRequestedStartDate,
                                ProductionOrderRequestedEndDate = x.ProductionOrderRequestedEndDate,
                                ProductID = x.ProductID,
                                ProductName = x.ProductName,
                                TaskID = x.TaskID,
                                StatusID = x.StatusID,
                                Status = x.Status,
                                OperationTypeID = x.OperationTypeID,
                                OperationType = x.OperationType,
                                InputProduct = x.InputProduct,
                                InputProductName = x.InputProductName,
                                InputProductType = x.InputProductType,
                                InputProductCategoryID = x.InputProductCategoryID,
                                InputProductCategoryName = x.InputProductCategoryName,
                                Finished = x.Finished,
                                SourceAreaID = x.SourceAreaID,
                                IdentifiedStockID = x.IdentifiedStockID,
                                SupplyFullfillStatusID = (x.PlannedQty == x.Packing ? 1
                                                         : x.PlannedQty > x.Packing ? 2
                                                         : x.PlannedQty < x.Packing ? 3
                                                         : x.PreparePacking != 0 ? 4
                                                         : x.PlannedQty == 0 ? 5 : 0),
                                SupplyFullfillStatus = (x.PlannedQty == x.Packing ? "ครบจำนวน"
                                                         : x.PlannedQty > x.Packing ? "ขาด"
                                                         : x.PlannedQty < x.Packing ? "เกิน"
                                                         : x.PreparePacking != 0 ? "กำลังจัด Mat"
                                                         : x.PlannedQty == 0 ? "ทดแทน" : ""),
                                PlannedQty = x.PlannedQty,
                                PlannedUom = x.PlannedUom,
                                PreparePacking = x.PreparePacking,
                                Packing = x.Packing
                            }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("GetSupplySumProductCategory_ByDate/{typeDate}/{fDate}/{tDate}")] // typeDate = 0 ? StartDate , typeDate = 1 ? EndDate
        public IActionResult GetSupplySumProductCategory_ByDate(int typeDate, string fDate, string tDate)
        {
            try
            {
                string Filter = "";
                try
                {
                    fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
                    tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);
                }
                catch (Exception)
                {
                    fDate = fDate.Substring(6, 4) + "-" + fDate.Substring(3, 2) + "-" + fDate.Substring(0, 2);
                    tDate = tDate.Substring(6, 4) + "-" + tDate.Substring(3, 2) + "-" + tDate.Substring(0, 2);
                }
                //---- 14/01/2022

                //CPO_REQSTART_DATE eq datetime'2022-01-15T00:00:00'

                string steFilterDate = (typeDate == 0 ? "CPO_REQSTART_DATE" : "CPO_REQEND_DATE");

                Filter = " (" + steFilterDate + " ge datetime'" + fDate + "T00:00:00' and " + steFilterDate + " le datetime'" + tDate + "T00:00:00')";

                List<clsPrepareSupplyConfirmMaterial> ppSupply = fnDataSap.GetPrepareSupplyConfirmMaterial_FG("Prod", Filter);

                if (ppSupply == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(null);
                }

                Int64[] listProductionOrderID = ppSupply.GroupBy(x => x.ProductionOrderID).Select(x => x.Key).ToArray();
                string[] listID = ppSupply.GroupBy(x => x.Id).Select(x => x.Key).ToArray();

                List<clsPrepareSupplyConfirmMaterial> tagPacking = (from x in db.PC_PrepareSupply_ScanTagPackingToShelfs
                                                                    join y in db.DUMPDATA_SAP_MaterialDatas on x.InputProduct equals y.ProductId into aa
                                                                    from a1 in aa.DefaultIfEmpty()
                                                                    where listProductionOrderID.Contains(x.ProductionOrderID)
                                                                    select new clsPrepareSupplyConfirmMaterial
                                                                    {
                                                                        Id = (x.ProductionOrderID.ToString() + x.InputProduct),
                                                                        ProductionOrderID = Convert.ToInt64(x.ProductionOrderID),
                                                                        ProductionOrderStatusID = 0,
                                                                        ProductionOrderStatus = "",
                                                                        ProductionOrderRequestedStartDate = null,
                                                                        ProductionOrderRequestedEndDate = null,
                                                                        ProductID = "",
                                                                        ProductName = "",
                                                                        TaskID = 0,
                                                                        StatusID = 0,
                                                                        Status = "",
                                                                        OperationTypeID = 0,
                                                                        OperationType = "",
                                                                        InputProduct = x.InputProduct,
                                                                        InputProductName = (a1 == null ? "" : a1.ProductName),
                                                                        InputProductType = (a1 == null ? "" : a1.ProductName.Substring(a1.ProductName.Length - 1, 1)),
                                                                        InputProductCategoryID = (a1 == null ? "" : a1.ProductCatId),
                                                                        InputProductCategoryName = "",
                                                                        Finished = false,
                                                                        SourceAreaID = "Supply (แทน)",
                                                                        IdentifiedStockID = x.IdentifiedStockID,
                                                                        PreparePacking = (x.EndDateTime == null ? x.PackingQty : 0),
                                                                        Packing = (x.EndDateTime != null ? x.PackingQty : 0)
                                                                    }).ToList();

                foreach (var item in ppSupply)
                {
                    item.PreparePacking = tagPacking.Where(x => x.Id == item.Id).Sum(x => x.PreparePacking);
                    item.Packing = tagPacking.Where(x => x.Id == item.Id).Sum(x => x.Packing);
                }

                var unionAll = ((from x in ppSupply select x).Concat
                                (from y in tagPacking where !listID.Contains(y.Id) select y)).OrderBy(z => z.Id);

                var data = (from x in unionAll
                            join y in db.PC_PrepareSupply_PrepareOrder_LineASs on x.ProductionOrderID equals y.ProductionOrderID into aa
                            from a1 in aa.DefaultIfEmpty()
                            select new
                            {
                                Id = x.Id,
                                SupplyStatus = (a1 == null ? "รอ PC จ่ายออก" :
                                                      (a1.PP_ReceiveDateTime == null && a1.PP_IssueDateTime == null ? "PC จ่ายออก" :
                                                      (a1.PP_ReceiveDateTime != null && a1.PP_IssueDateTime == null ? "PP รับเข้าจุดเก็บ" :
                                                      (a1.PP_ReceiveDateTime != null && a1.PP_IssueDateTime != null ? "PP จ่ายออก" : "?")))),
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderStatusID = x.ProductionOrderStatusID,
                                ProductionOrderStatus = x.ProductionOrderStatus,
                                ProductionOrderRequestedStartDate = x.ProductionOrderRequestedStartDate,
                                ProductionOrderRequestedEndDate = x.ProductionOrderRequestedEndDate,
                                ProductID = x.ProductID,
                                ProductName = x.ProductName,
                                TaskID = x.TaskID,
                                StatusID = x.StatusID,
                                Status = x.Status,
                                OperationTypeID = x.OperationTypeID,
                                OperationType = x.OperationType,
                                InputProduct = x.InputProduct,
                                InputProductName = x.InputProductName,
                                InputProductType = x.InputProductType,
                                InputProductCategoryID = x.InputProductCategoryID,
                                InputProductCategoryName = x.InputProductCategoryName,
                                Finished = x.Finished,
                                SourceAreaID = x.SourceAreaID,
                                IdentifiedStockID = x.IdentifiedStockID,
                                PlannedQty = x.PlannedQty,
                                PlannedUom = x.PlannedUom,
                                PreparePacking = x.PreparePacking,
                                Packing = x.Packing
                            }).ToList();

                var inputProductType = new List<InputProductType>() {
                                                        new InputProductType(){ TypeID = "B" ,TypeName ="BOI"},
                                                        new InputProductType(){ TypeID = "N" ,TypeName ="NON BOI"}};

                var categoryType = ppSupply.GroupBy(x => new { InputProductType = x.InputProductType, InputProductCategoryID = x.InputProductCategoryID, InputProductCategoryName = x.InputProductCategoryName })
                                           .Select(x => new { InputProductType = x.Key.InputProductType, InputProductCategoryID = x.Key.InputProductCategoryID, InputProductCategoryName = x.Key.InputProductCategoryName }).ToList();

                var q = (from x in inputProductType
                         select new
                         {
                             TypeID = x.TypeID,
                             TypeName = x.TypeName,
                             CategoryTypeInType = (from y in categoryType
                                                   where y.InputProductType == x.TypeID
                                                   select new
                                                   {
                                                       InputProductCategoryID = y.InputProductCategoryID,
                                                       InputProductCategoryName = y.InputProductCategoryName,
                                                       InputProductDetails = data.Where(z => z.InputProductCategoryID == y.InputProductCategoryID).Select(z => z).ToList()
                                                   }).OrderBy(y => y.InputProductCategoryID)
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

        class InputProductType
        {
            public string TypeID { get; set; }
            public string TypeName { get; set; }
        }

        /*Report*/
        [HttpGet("GetSupplySumProductionOrder_ByOrderId/{orderId}")]
        public IActionResult GetSupplySumProductionOrder_ByOrderId(Int64 orderId)
        {
            //try
            //{
            string Filter = "";
            Filter = " (CPRODUCTION_ORDER_UUID eq '" + orderId + "')";

            List<clsPrepareSupplyConfirmMaterial> ppSupply = fnDataSap.GetPrepareSupplyConfirmMaterial_FG("Prod", Filter);

            var sm = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => x.ProductionOrderID == orderId).Select(x => x).FirstOrDefault();
            if (sm != null)
            {
                //string Filter2 = "";
                //Filter2 = " (CPRODUCTION_ORDER_UUID eq '" + sm + "')";

                //foreach (var item in fnDataSap.GetPrepareSupplyConfirmMaterial_CP("Prod", Filter2))
                //{
                //    item.ProductionOrderID = orderId;
                //    item.InputProduct = "Mat ตัดใช้กระบวนการ ( CP )";
                //    ppSupply.Add(item);
                //}
                var spec = fnDataShopFloor.GetShopFloorSmBomWireOnly(sm.ProductionOrderID_SM);

                if (spec != null)
                {
                    foreach (var item in spec)
                    {
                        clsPrepareSupplyConfirmMaterial sp = new clsPrepareSupplyConfirmMaterial();

                        sp.ProductionOrderID = orderId;
                        sp.InputProductCategoryName = item.InputProductCategory;
                        sp.InputProduct = item.SpecProperty;
                        sp.InputProductName = item.InputProductDescription;
                        sp.PlannedQty = sm.PlanedQty;
                        sp.PlannedUom = "เส้น";

                        ppSupply.Add(sp);
                    }
                }
            }

            Int64[] listProductionOrderID = ppSupply.GroupBy(x => x.ProductionOrderID).Select(x => x.Key).ToArray();
            string[] listID = ppSupply.GroupBy(x => x.Id).Select(x => x.Key).Where(x => x != null).ToArray();

            var tagPacking = (from x in db.PC_PrepareSupply_ScanTagPackingToShelfs
                              join y in db.DUMPDATA_SAP_MaterialDatas on x.InputProduct equals y.ProductId into aa
                              from a1 in aa.DefaultIfEmpty()
                              where listProductionOrderID.Contains(x.ProductionOrderID)
                              select new
                              { 
                                  Id = (x.ProductionOrderID.ToString() + x.InputProduct),
                                  ProductionOrderID = Convert.ToInt64(x.ProductionOrderID),
                                  InputProduct = x.InputProduct,
                                  InputProductName = (a1 == null ? "" : a1.ProductName),
                                  InputProductType = (a1 == null ? "" : a1.ProductName.Substring(a1.ProductName.Length - 1, 1)),
                                  InputProductCategoryID = (a1 == null ? "" : a1.ProductCatId),
                                  SourceAreaID = x.SourceAreaID,
                                  ToShelf = x.ToShelf,
                                  IdentifiedStockID = x.IdentifiedStockID,
                                  PreparePacking = (x.EndDateTime == null ? x.PackingQty : 0),
                                  Packing = (x.EndDateTime != null ? x.PackingQty : 0)
                              }).ToList();

            foreach (var item in tagPacking.GroupBy(x => new { x.ProductionOrderID, x.InputProduct, x.InputProductName, x.InputProductType, x.InputProductCategoryID })
                                           .Select(x => new { Id = (x.Key.ProductionOrderID + x.Key.InputProduct), x.Key.ProductionOrderID, x.Key.InputProduct, x.Key.InputProductName, x.Key.InputProductType, x.Key.InputProductCategoryID })
                                           .Where(x => !listID.Contains(x.Id)))
            {
                clsPrepareSupplyConfirmMaterial pp = new clsPrepareSupplyConfirmMaterial();
                pp.Id = item.Id;
                pp.Add = true;
                pp.ProductionOrderID = item.ProductionOrderID;
                pp.InputProduct = item.InputProduct;
                pp.InputProductName = item.InputProductName;
                pp.InputProductType = item.InputProductType;
                pp.InputProductCategoryID = item.InputProductCategoryID;

                ppSupply.Add(pp);
            }

            List<ProductCatagory> productCat = fnDataSap.Static_ProductCatagory();

            var q = (from x in listProductionOrderID
                     join y in db.DUMPDATA_SAP_ProductionOrderHeaders on x equals y.ProductionOrderID into aa
                     from a1 in aa.DefaultIfEmpty()
                     join z in db.DUMPDATA_SAP_ProductDatas on a1.ProductID equals z.ProductId into bb
                     from b1 in bb.DefaultIfEmpty()
                     select new
                     {
                         ProductionOrderID = x,
                         RequestStartDateTime = (a1 == null ? null : a1.RequestedStart),
                         Customer = (a1 == null ? null : db.DUMPDATA_SAP_Accounts.Where(z => z.AccountId == (db.DUMPDATA_SAP_ProductDatas.Where(y => y.ProductId == a1.ProductID).Select(y => y.ProductCust).First())).Select(z => z.ShortName).First()),
                         KeyRelation = (a1 == null ? null : a1.WO),
                         PlanedQty = (a1 == null ? 0 : a1.PlanedQty),
                         ProductID = (a1 == null ? "" : a1.ProductID),
                         ProductName = (a1 == null ? "" : a1.ProductText),
                         GroupOS = (b1 == null ? "" : b1.GroupOS),
                         QR = (a1 == null ? 0 : db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.Where(z => z.ProductionOrderID == x && z.OperationTypeText == "Supply").Select(z => z.TaskID).FirstOrDefault()),
                         BarCode = x,
                         MatSupply = (from z in ppSupply
                                      where z.ProductionOrderID == x
                                      select new
                                      {
                                          Add = z.Add,
                                          ProductionOrderID = z.ProductionOrderID,
                                          InputProduct = z.InputProduct,
                                          InputProductName = z.InputProductName,
                                          InputProductCategoryName = z.InputProductCategoryName,
                                          PlannedQty = z.PlannedQty,
                                          PlannedUom = z.PlannedUom,
                                          TagPacking = (from zb in tagPacking
                                                        where zb.ProductionOrderID == x && zb.InputProduct == z.InputProduct
                                                        select new
                                                        {
                                                            //InputProduct = zb.InputProduct,
                                                            //InputProductName = zb.InputProductName,
                                                            //SourceAreaID = zb.SourceAreaID,
                                                            //ToShelf = zb.ToShelf,
                                                            //IdentifiedStockID = zb.IdentifiedStockID,
                                                            ToShelf = zb.IdentifiedStockID + " , " + zb.ToShelf,
                                                            PreparePacking = zb.PreparePacking,
                                                            Packing = zb.Packing
                                                        })
                                      })
                     }).ToList();

            Response.StatusCode = StatusCodes.Status200OK;
            return new JsonResult(q);
            //}
            //catch (Exception ex)
            //{
            //    Response.StatusCode = StatusCodes.Status500InternalServerError;
            //    return new JsonResult(ex.Message);
            //}
        }

        /*Report*/
        [HttpGet("GetSupplySumProductionOrder_ByDate/{typeDate}/{fDate}/{tDate}")] // typeDate = 0 ? StartDate , typeDate = 1 ? EndDate
        public IActionResult GetSupplySumProductionOrder_ByDate(int typeDate, string fDate, string tDate)
        {
            try
            {
                string Filter = "";
                try
                {
                    fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
                    tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);
                }
                catch (Exception)
                {
                    fDate = fDate.Substring(6, 4) + "-" + fDate.Substring(3, 2) + "-" + fDate.Substring(0, 2);
                    tDate = tDate.Substring(6, 4) + "-" + tDate.Substring(3, 2) + "-" + tDate.Substring(0, 2);
                }

                string steFilterDate = (typeDate == 0 ? "CPO_REQSTART_DATE" : "CPO_REQEND_DATE");

                Filter = " (" + steFilterDate + " ge datetime'" + fDate + "T00:00:00' and " + steFilterDate + " le datetime'" + tDate + "T00:00:00')";

                List<clsPrepareSupplyConfirmMaterial> ppSupply = fnDataSap.GetPrepareSupplyConfirmMaterial_FG("Prod", Filter);

                if (ppSupply == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(null);
                }

                Int64[] listProductionOrderID = ppSupply.GroupBy(x => x.ProductionOrderID).Select(x => x.Key).ToArray();
                string[] listID = ppSupply.GroupBy(x => x.Id).Select(x => x.Key).ToArray();

                var tagPacking = (from x in db.PC_PrepareSupply_ScanTagPackingToShelfs
                                  join y in db.DUMPDATA_SAP_MaterialDatas on x.InputProduct equals y.ProductId into aa
                                  from a1 in aa.DefaultIfEmpty()
                                  where listProductionOrderID.Contains(x.ProductionOrderID)
                                  select new
                                  {
                                      Id = (x.ProductionOrderID.ToString() + x.InputProduct),
                                      ProductionOrderID = Convert.ToInt64(x.ProductionOrderID),
                                      InputProduct = x.InputProduct,
                                      InputProductName = (a1 == null ? "" : a1.ProductName),
                                      InputProductType = (a1 == null ? "" : a1.ProductName.Substring(a1.ProductName.Length - 1, 1)),
                                      InputProductCategoryID = (a1 == null ? "" : a1.ProductCatId),
                                      SourceAreaID = x.SourceAreaID,
                                      ToShelf = x.ToShelf,
                                      IdentifiedStockID = x.IdentifiedStockID,
                                      PreparePacking = (x.EndDateTime == null ? x.PackingQty : 0),
                                      Packing = (x.EndDateTime != null ? x.PackingQty : 0)
                                  }).ToList();

                foreach (var item in tagPacking.GroupBy(x => new { x.ProductionOrderID, x.InputProduct, x.InputProductName, x.InputProductType, x.InputProductCategoryID })
                                               .Select(x => new { Id = (x.Key.ProductionOrderID + x.Key.InputProduct), x.Key.ProductionOrderID, x.Key.InputProduct, x.Key.InputProductName, x.Key.InputProductType, x.Key.InputProductCategoryID })
                                               .Where(x => !listID.Contains(x.Id)))
                {
                    clsPrepareSupplyConfirmMaterial pp = new clsPrepareSupplyConfirmMaterial();
                    pp.Id = item.Id;
                    pp.Add = true;
                    pp.ProductionOrderID = item.ProductionOrderID;
                    pp.InputProduct = item.InputProduct;
                    pp.InputProductName = item.InputProductName;
                    pp.InputProductType = item.InputProductType;
                    pp.InputProductCategoryID = item.InputProductCategoryID;

                    ppSupply.Add(pp);
                }

                List<ProductCatagory> productCat = fnDataSap.Static_ProductCatagory();

                var q = (from x in listProductionOrderID
                         join y in db.DUMPDATA_SAP_ProductionOrderHeaders on x equals y.ProductionOrderID into aa
                         from a1 in aa.DefaultIfEmpty()
                         join z in db.DUMPDATA_SAP_ProductDatas on a1.ProductID equals z.ProductId into bb
                         from b1 in bb.DefaultIfEmpty()
                         select new
                         {
                             ProductionOrderID = x,
                             RequestStartDateTime = (a1 == null ? null : a1.RequestedStart),
                             Customer = (a1 == null ? null : db.DUMPDATA_SAP_Accounts.Where(z => z.AccountId == (db.DUMPDATA_SAP_ProductDatas.Where(y => y.ProductId == a1.ProductID).Select(y => y.ProductCust).First())).Select(z => z.ShortName).First()),
                             KeyRelation = (a1 == null ? null : a1.WO),
                             PlanedQty = (a1 == null ? 0 : a1.PlanedQty),
                             ProductID = (a1 == null ? "" : a1.ProductID),
                             ProductName = (a1 == null ? "" : a1.ProductText),
                             GroupOS = (b1 == null ? "" : b1.GroupOS),
                             QR = (a1 == null ? 0 : db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.Where(z => z.ProductionOrderID == x && z.OperationTypeText == "Supply").Select(z => z.TaskID).FirstOrDefault()),
                             BarCode = x,
                             MatSupply = (from z in ppSupply
                                              //join za in productCat on z.InputProductCategoryID equals za.ProductCategoryID into cc
                                              //from c1 in cc.DefaultIfEmpty()
                                          where z.ProductionOrderID == x
                                          select new
                                          {
                                              Add = z.Add,
                                              ProductionOrderID = z.ProductionOrderID,
                                              InputProduct = z.InputProduct,
                                              InputProductName = z.InputProductName,
                                              InputProductCategoryName = z.InputProductCategoryName,
                                              PlannedQty = z.PlannedQty,
                                              PlannedUom = z.PlannedUom,
                                              TagPacking = (from zb in tagPacking
                                                            where zb.ProductionOrderID == x && zb.InputProduct == z.InputProduct
                                                            select new
                                                            {

                                                                //InputProduct = zb.InputProduct,
                                                                //InputProductName = zb.InputProductName,
                                                                //SourceAreaID = zb.SourceAreaID,
                                                                //ToShelf = zb.ToShelf,
                                                                //IdentifiedStockID = zb.IdentifiedStockID,
                                                                ToShelf = "StockID : " + zb.IdentifiedStockID + " , " + "To Shelf : " + zb.ToShelf,
                                                                PreparePacking = zb.PreparePacking,
                                                                Packing = zb.Packing
                                                            })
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
