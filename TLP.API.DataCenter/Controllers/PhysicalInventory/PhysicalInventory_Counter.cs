using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.PhysicalInventory
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class PhysicalInventory_Counter : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        public PhysicalInventory_Counter(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        [HttpGet("CounterData_Productcategory/{Guid}")]
        public ActionResult CounterData_Productcategory(Guid Guid)
        {
            try
            {
                var pCat = fnDataSap.Static_ProductCatagory().Where(x=>x.ProductCategoryID.EndsWith("B")).Select(x=> new { ProductCategoryID = x.ProductCategoryID.Substring(0, 5) , x.ProductCategoryName });

                //var q = (from x in db.AC_PhysicalInventory_TaskDetails
                //         where x.AC_PhysicalInventory_Period.AuditGroupGUID == Guid && x.ProductID != ""
                //         select new
                //         {
                //             ProductCategoryID = x.ProductCategoryID.Substring(0, 5)
                //         }).GroupBy(x => x.ProductCategoryID).Select(x => new { ProductCategoryID = x.Key }).ToList();

                var q = (from x in db.DUMPDATA_SAP_MaterialDatas
                         select new
                         {
                             ProductCategoryID = x.ProductCatId.Substring(0, 5)
                         }).GroupBy(x => x.ProductCategoryID).Select(x => new { ProductCategoryID = x.Key }).ToList();

                var qCat = (from x in q
                            join y in pCat on x.ProductCategoryID equals y.ProductCategoryID into a1
                            from aa in a1.DefaultIfEmpty()
                            select new
                            {
                                ProductCategoryID = x.ProductCategoryID,
                                ProductCategoryName = (aa ==null ? "" : aa.ProductCategoryName).Replace("กลุ่มสินค้าที่เป็นวัตถุดิบ","").Replace("กลุ่มวัตถุดิบที่", "")
                            }).ToList().OrderBy(x=>x.ProductCategoryID);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(qCat);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("CounterData_Filter/{Guid}/{ProductCategory}/{ProductType}/{CountType}")]
        public ActionResult CounterData_Filter(Guid Guid,string ProductCategory, string ProductType, int CountType)
        {
            //CountType == 1 // ข้อมูลตาม Tag หรือ เลือกเอง
            //CountType == 2 //  Identified ล่าสุด ตาม Location

            if (ProductType != "B" && ProductType != "N")
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult("ProductType : ไม่ตรงตามเงื่อนไข !!!");
            }

            var pCat = fnDataSap.Static_ProductCatagory().Where(x=> x.ProductCategoryID == (ProductCategory + "-" + ProductType)).Select(x=>x).FirstOrDefault();
            if (pCat == null)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult("ProductCategory : ไม่พบข้อมูล "+ ProductCategory + " !!!");
            }

            var pUnit = fnDataSap.Static_Unit();

            try
            {
                var q = (from x in db.AC_PhysicalInventory_TaskDetails
                         where x.AC_PhysicalInventory_Period.AuditGroupGUID == Guid && x.ProductID != "" && x.ProductCategoryID == (ProductCategory + "-" + ProductType) //x.ProductCategoryID.EndsWith(ProductType)
                         select new
                         {
                             Id = x.Id,
                             TaskID = x.TaskID,
                             ResponsibleEmployeeID = x.ResponsibleEmployeeID,
                             ItemID = x.ItemID,
                             LogisticsAreaID = x.LogisticsAreaID,
                             ProductCategoryID = x.ProductCategoryID,
                             StdPacking = x.StdPacking,
                             ProductID = x.ProductID,
                             ProductDescription = x.ProductDescription,
                             CountedQuantity = x.AC_PhysicalInventory_Counters.Sum(y => y.CountedQuantity),
                             UnitCode = x.UnitCode,
                             IdentifiedStockID = x.IdentifiedStockID,
                             AddData = x.AddData
                         }).ToList();

                if (CountType == 1)
                {
                    var data = (from x in q
                                join xy in pUnit on x.UnitCode equals xy.UnitID into xyz
                                from xy1 in xyz.DefaultIfEmpty()
                                select new
                                {
                                    Id = x.Id,
                                    TaskID = x.TaskID,
                                    ResponsibleEmployeeID = x.ResponsibleEmployeeID,
                                    ItemID = x.ItemID,
                                    LogisticsAreaID = x.LogisticsAreaID,
                                    ProductCategoryID = x.ProductCategoryID,
                                    StdPacking = x.StdPacking,
                                    ProductID = x.ProductID,
                                    ProductDescription = x.ProductDescription,
                                    CountedQuantity = x.CountedQuantity,
                                    UnitCode = (xy1 == null ? "" : xy1.UnitName),
                                    IdentifiedStockID = x.IdentifiedStockID,
                                    AddData = x.AddData
                                }).ToList();

                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(data);
                }
                else if (CountType == 2)
                {
                    var g = q.GroupBy(x => new { x.LogisticsAreaID, x.ProductID })
                             .Select(x => new { x.Key.LogisticsAreaID, x.Key.ProductID, IdentifiedStockID = x.OrderByDescending(x => x.IdentifiedStockID).Select(x => x.IdentifiedStockID).FirstOrDefault() }).ToList();

                    var l = (from x in g
                             join y in q on new { x.LogisticsAreaID,x.ProductID,x.IdentifiedStockID } equals new { y.LogisticsAreaID, y.ProductID, y.IdentifiedStockID } into a1
                             from z in a1.DefaultIfEmpty()
                             join xy in pUnit on (z == null ? "" : z.UnitCode) equals xy.UnitID into xyz
                             from xy1 in xyz.DefaultIfEmpty()
                             select new 
                             {
                                 Id = (z ==null ? 0 : z.Id),
                                 TaskID = (z == null ? 0 : z.TaskID),
                                 ResponsibleEmployeeID = (z == null ? "" : z.ResponsibleEmployeeID),
                                 ItemID = (z == null ? 0 : z.ItemID),
                                 LogisticsAreaID = (z == null ? "" : z.LogisticsAreaID),
                                 ProductCategoryID = (z == null ? "" : z.ProductCategoryID),
                                 StdPacking = (z == null ? 0 : z.StdPacking),
                                 ProductID = (z == null ? "" : z.ProductID),
                                 ProductDescription = (z == null ? "" : z.ProductDescription),
                                 CountedQuantity = (z == null ? 0 : z.CountedQuantity),
                                 UnitCode = (xy1 == null ? "" : xy1.UnitName),
                                 IdentifiedStockID = (z == null ? "" : z.IdentifiedStockID),
                                 AddData = (z == null ? false : z.AddData)
                             }).Where(x=>x.Id > 0).ToList();

                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(l);
                }
                else
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("CountType : ไม่ตรงตามเงื่อนไข !!!");
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("CounterData/{Guid}")]
        public ActionResult CounterData(Guid Guid, AC_PhysicalInventory_Counter calCounter)
        {
            try
            {
                if (calCounter.CountedQuantity == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("จำนวนนับต้องไม่เท่ากับ 0");
                }

                var q = db.AC_PhysicalInventory_TaskDetails.Where(x => x.Id == calCounter.AC_PhysicalInventory_TaskDetailId).Select(x => new { AuditGroupGUID = x.AC_PhysicalInventory_Period.AuditGroupGUID, Status = x.AC_PhysicalInventory_Period.Status }).FirstOrDefault();
                if (q == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่่พบรายการตรวจนับ !!!");
                }
                if (q.AuditGroupGUID != Guid)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("การจับคู่รายการตรวจนับผิดผลาด !!!");
                }
                if (q.Status != 4)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Status Period ไม่พร้อมไช้งาน");
                }

                DateTime now = DateTime.Now;

                calCounter.CountedDate = now;

                db.AC_PhysicalInventory_Counters.Add(calCounter);
                db.SaveChanges();

                var data = new { AuditGroupGUID = q.AuditGroupGUID , Id = calCounter.Id };

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpGet("CounterData_Log/{Guid}/{Id}")]
        public ActionResult CounterData_Log(Guid Guid , Int64 Id)
        {
            try
            {
                var q = (from x in db.AC_PhysicalInventory_Counters
                         where x.AC_PhysicalInventory_TaskDetail.AC_PhysicalInventory_Period.AuditGroupGUID == Guid && x.AC_PhysicalInventory_TaskDetailId == Id
                         select new
                         {
                             AuditGroupGUID = x.AC_PhysicalInventory_TaskDetail.AC_PhysicalInventory_Period.AuditGroupGUID,
                             Id = x.Id,
                             AC_PhysicalInventory_TaskDetailId = x.AC_PhysicalInventory_TaskDetailId,
                             CalculatorFuntion = x.CalculatorFuntion,
                             Packing = x.Packing,
                             CountedQuantity = x.CountedQuantity,
                             CountedDate = x.CountedDate
                         }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }

        [HttpDelete("CounterData_Delete/{Guid}/{Id}")]
        public ActionResult CounterData_Delete(Guid Guid, Int64 Id)
        {
            try
            {
                var delete = db.AC_PhysicalInventory_Counters.Where(x => x.AC_PhysicalInventory_TaskDetail.AC_PhysicalInventory_Period.AuditGroupGUID == Guid && x.Id == Id).Select(x => x).FirstOrDefault();
                if (delete == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบรายการที่ต้องการลบ !!!");
                }             

                var chk = db.AC_PhysicalInventory_Counters.Where(x => x.AC_PhysicalInventory_TaskDetail.AC_PhysicalInventory_Period.AuditGroupGUID == Guid && x.Id == Id).Select(x => x.AC_PhysicalInventory_TaskDetail.AC_PhysicalInventory_Period.Status).FirstOrDefault();
                if (chk != 4)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Status Period ไม่พร้อมไช้งาน");
                }

                db.Remove(delete);
                db.SaveChanges();

                return StatusCode(200);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        class Tag
        {
            public Guid AuditGroupGUID { get; set; }
            public Int64 Id { get; set; }
            public decimal Packing { get; set; }
            public decimal CountedQuantity { get; set; }
            public string Unit { get; set; }
            public DateTime CountedDate { get; set; }
            public string ProductCategoryID { get; set; }
            public string ProductID { get; set; }
            public string ProductName { get; set; }
            public string IdentifiedStockID { get; set; }
            public string LogisticsAreaID { get; set; }
            public string QR { get; set; }
        }

        [HttpGet("CounterData_PrintTag/{Guid}/{Id}")]
        public ActionResult CounterData_PrintTag(Guid Guid, Int64 Id)
        {
            try
            {
                var pUnit = fnDataSap.Static_Unit();

                var q = (from x in db.AC_PhysicalInventory_Counters
                         where x.AC_PhysicalInventory_TaskDetail.AC_PhysicalInventory_Period.AuditGroupGUID == Guid && x.Id == Id
                         select new
                         {
                             AuditGroupGUID = x.AC_PhysicalInventory_TaskDetail.AC_PhysicalInventory_Period.AuditGroupGUID,
                             Id = x.Id,
                             Packing = x.Packing,
                             CountedQuantity = x.CountedQuantity,
                             UnitCode = x.AC_PhysicalInventory_TaskDetail.UnitCode,
                             CountedDate = x.CountedDate,
                             ProductCategoryID = x.AC_PhysicalInventory_TaskDetail.ProductCategoryID,
                             ProductID = x.AC_PhysicalInventory_TaskDetail.ProductID,
                             ProductName = x.AC_PhysicalInventory_TaskDetail.ProductDescription,
                             IdentifiedStockID = x.AC_PhysicalInventory_TaskDetail.IdentifiedStockID,
                             LogisticsAreaID = x.AC_PhysicalInventory_TaskDetail.LogisticsAreaID,
                             QR = (x.AC_PhysicalInventory_TaskDetail.ProductID +"|" + x.AC_PhysicalInventory_TaskDetail.LogisticsAreaID + "|" + x.AC_PhysicalInventory_TaskDetail.IdentifiedStockID)
                         }).FirstOrDefault();

                List<Tag> listTag = new List<Tag>();
                

                if (q.Packing == 0)
                {
                    Tag tag = new Tag();
                    tag.AuditGroupGUID = q.AuditGroupGUID;
                    tag.Id = q.Id;
                    tag.CountedQuantity = q.CountedQuantity;
                    tag.Unit = pUnit.Where(y => y.UnitID == q.UnitCode).Select(y => y.UnitName).FirstOrDefault();
                    tag.CountedDate = q.CountedDate;
                    tag.ProductCategoryID = q.ProductCategoryID + " : ( " + 1 + "/" + 1 + " )";
                    tag.ProductID = q.ProductID;
                    tag.ProductName = q.ProductName;
                    tag.IdentifiedStockID = q.IdentifiedStockID;
                    tag.LogisticsAreaID = q.LogisticsAreaID;
                    tag.QR = q.QR;

                    listTag.Add(tag);
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(listTag);
                }

                decimal full = Convert.ToDecimal(Math.Floor(q.CountedQuantity / q.Packing));
                decimal divide = Convert.ToDecimal(q.CountedQuantity % q.Packing);
                int maxPage = Convert.ToInt32(full + (divide > 0 ? 1 : 0));

                for (int i = 0; i < full; i++)
                {
                    Tag tag = new Tag();
                    tag.AuditGroupGUID = q.AuditGroupGUID;
                    tag.Id = q.Id;
                    tag.CountedQuantity = q.Packing;
                    tag.Unit = pUnit.Where(y => y.UnitID == q.UnitCode).Select(y => y.UnitName).FirstOrDefault();
                    tag.CountedDate = q.CountedDate;
                    tag.ProductCategoryID = q.ProductCategoryID + " : ( " + (i+1).ToString() +"/" + maxPage +" )";
                    tag.ProductID = q.ProductID;
                    tag.ProductName = q.ProductName;
                    tag.IdentifiedStockID = q.IdentifiedStockID;
                    tag.LogisticsAreaID = q.LogisticsAreaID;
                    tag.QR = q.QR;

                    listTag.Add(tag);
                }

                if (divide > 0)
                {
                    Tag tag = new Tag();
                    tag.AuditGroupGUID = q.AuditGroupGUID;
                    tag.Id = q.Id;
                    tag.CountedQuantity = divide;
                    tag.Unit = pUnit.Where(y => y.UnitID == q.UnitCode).Select(y => y.UnitName).FirstOrDefault();
                    tag.CountedDate = q.CountedDate;
                    tag.ProductCategoryID = q.ProductCategoryID + " : ( " + maxPage + "/" + maxPage + " )";
                    tag.ProductID = q.ProductID;
                    tag.ProductName = q.ProductName;
                    tag.IdentifiedStockID = q.IdentifiedStockID;
                    tag.LogisticsAreaID = q.LogisticsAreaID;
                    tag.QR = q.QR;

                    listTag.Add(tag);
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(listTag);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult(ex.Message);
            }
        }
    }
}
