using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.ProductionOrderWithSAP
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class CalProductionSEQ : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        public CalProductionSEQ(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        /*************************************************************/

        [HttpPost("Create_PlanSEQ")]
        public ActionResult CreatePlanSEQ(CAL_SeqProduction_Header header)
        {
            try
            {
                header.CreateDate = DateTime.Now;
                header.WH_Level1_Dump_Complete = false;
                header.WH_Level2_Dump_Complete = false;
                header.CalComplete = false;

                if (string.IsNullOrEmpty(header.WH_Level2) || header.WH_Level2.ToUpper() == "NULL")
                {
                    header.WH_Level2 = null;
                }
                else
                {
                    if (header.WH_Level1 == header.WH_Level2)
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult("ไม่สามารถเลือก WH Level ซ้ำกัน");
                    }

                    string strWH = (header.WH_Level1 + header.WH_Level2);

                    if (strWH == "WH01+WH02WH01" || strWH == "WH01+WH02WH02" || strWH == "WH01WH01+WH02" || strWH == "WH02WH01+WH02")
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult("ไม่สามารถเลือก WH Level ซ้ำกัน");
                    }
                }

                db.CAL_SeqProduction_Header.Add(header);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_SeqProduction(header.Id,1));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpPut("Edit_PlanSEQ")]
        public ActionResult Edit_PlanSEQ(CAL_SeqProduction_Header header)
        {
            try
            {
                var update = db.CAL_SeqProduction_Header.Where(x => x.Id == header.Id && x.CalComplete == false).Select(x => x).FirstOrDefault();

                if (update==null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่สามารถแก้ไข Plan : " + header.Id +" ได้");
                }

                update.SeqPeriod = header.SeqPeriod;
                update.SeqName = header.SeqName;
                update.EstimateDays = header.EstimateDays;
                update.BomChange = header.BomChange;
                update.BomChangeRate = header.BomChangeRate;
                update.CalComplete = false;

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_SeqProduction(header.Id, 1));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpDelete("Delete_PlanSEQ")]
        public ActionResult Delete_PlanSEQ(Int64 HeaderId)
        {
            try
            {
                var Header = new CAL_SeqProduction_Header { Id = HeaderId , CalComplete = false };

                if (Header == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่สามารถแก้ไข Plan : " + HeaderId + " ได้");
                }

                db.CAL_SeqProduction_Header.Attach(Header);
                db.CAL_SeqProduction_Header.Remove(Header);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Delete Success");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        /*************************************************************/

        [HttpPost("Dump_StockOnhand")]
        public ActionResult Dump_StockOnhand(Int64 HeaderId)
        {
            try
            {
                var header = db.CAL_SeqProduction_Header.Where(x => x.Id == HeaderId && x.CalComplete == false).Select(x => x).FirstOrDefault();

                if (header == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่สามารถแก้ไข Plan : " + HeaderId + " ได้");
                }

                if (db.CAL_SeqProduction_StockOnhand.Where(x=>x.CAL_SeqProduction_HeaderId == HeaderId).Count() > 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่สามารถ Dump ข้อมูลได้ !!!" + Environment.NewLine + "ให้ลบข้อมูลเดิมออกก่อนทำการ Dump ข้อมูลใหม่");
                }

                for (int i = 1; i <= 2; i++)
                {
                    int Level = i;
                    string Wh = (i == 1 ? header.WH_Level1 : header.WH_Level2);

                    if (string.IsNullOrEmpty(Wh))
                    {
                        continue;
                    }

                    string filter = "";

                    if (Wh == "WH03")
                    {
                        filter = "(CLOG_AREA_UUID eq 'TLP1-FG/WH03-COMMON-AREA') and (CIML_UUID eq 'WH03')";
                    }
                    else if (Wh == "WH04")
                    {
                        filter = "(CLOG_AREA_UUID eq 'TLP1-FG/WH04-COMMON-AREA') and (CIML_UUID eq 'WH04')";
                    }
                    else if (Wh == "WH01")
                    {
                        filter = "(CIML_UUID eq 'WH01')";
                    }
                    else if (Wh == "WH02")
                    {
                        filter = "(CIML_UUID eq 'WH02')";
                    }
                    else if (Wh == "WH01+WH02")
                    {
                        filter = "((CIML_UUID eq 'WH01') or (CIML_UUID eq 'WH02'))";
                    }
                    else if (Wh == null){ continue; }                    
                    else
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult("WH ไม่ถูกต้อง");
                    }

                    List<clsStockOverview> stock = fnDataSap.StockOverviewByMat("Prod", filter).ToList();

                    foreach (var item in stock.Where(x=>x.MaterialID.Substring(0,2) == "01"))
                    {
                        CAL_SeqProduction_StockOnhand onhand = new CAL_SeqProduction_StockOnhand();

                        onhand.CAL_SeqProduction_HeaderId = HeaderId;
                        onhand.MaterialID = item.MaterialID;
                        onhand.StorageLocation = Wh;
                        onhand.OnhandStock = item.OnHand;

                        db.CAL_SeqProduction_StockOnhand.Add(onhand);
                    }

                    if (i == 1)
                    {
                        header.WH_Level1_Dump_Complete = true;                        
                    }
                    else if (i == 2)
                    {
                        header.WH_Level2_Dump_Complete = true;
                    }
                }

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                //return null;
                return new JsonResult(Get_SeqProduction(HeaderId, 2));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpDelete("Delete_StockOnhand")]
        public ActionResult Delete_StockOnhand(Int64 HeaderId)
        {
            try
            {
                var header = db.CAL_SeqProduction_Header.Where(x => x.Id == HeaderId && x.CalComplete == false).Select(x => x).FirstOrDefault();

                if (header == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่สามารถแก้ไข Plan : " + HeaderId + " ได้");
                }

                header.WH_Level1_Dump_Complete = false;
                header.WH_Level2_Dump_Complete = false;

                db.CAL_SeqProduction_StockOnhand.RemoveRange(db.CAL_SeqProduction_StockOnhand.Where(x=>x.CAL_SeqProduction_HeaderId == HeaderId));
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_SeqProduction(HeaderId, 2));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        /*************************************************************/

        [HttpPost("Import_StockOnhandAdj")]
        public ActionResult Import_StockOnhandAdj(Int64 HeaderId, List<CAL_SeqProduction_StockAdjust> items)
        {
            try
            {
                var header = db.CAL_SeqProduction_Header.Where(x => x.Id == HeaderId && x.CalComplete == false).Select(x => x).FirstOrDefault();

                if (header == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่สามารถแก้ไข Plan : " + HeaderId + " ได้");
                }

                foreach (var item in items)
                {
                    if (item.CAL_SeqProduction_HeaderId != HeaderId)
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult("Conflict HeaderID");
                    }
                    item.CAL_SeqProduction_HeaderId = HeaderId;
                    item.Adj = true;
                    item.Cal = false;
                    item.DocID = null;
                }

                var onhand = db.CAL_SeqProduction_StockOnhand.Where(x => x.CAL_SeqProduction_HeaderId == header.Id).GroupBy(x => new { x.MaterialID, x.StorageLocation }).Select(x => new { MaterialID = x.Key.MaterialID, StorageLocation = x.Key.StorageLocation, OnhandStock = x.Sum(y => y.OnhandStock) }).ToList();

                var stockMat = onhand
                    .Concat(items.GroupBy(x => new { x.MaterialID, x.StorageLocation }).Select(x => new { MaterialID = x.Key.MaterialID, StorageLocation = x.Key.StorageLocation, OnhandStock = x.Sum(y => y.OnhandStock) }))
                    .GroupBy(x => new { x.MaterialID, x.StorageLocation }).Select(x => new { MaterialID = x.Key.MaterialID, StorageLocation = x.Key.StorageLocation, OnhandStock = x.Sum(y => y.OnhandStock) }).ToList();

                var lessStock = stockMat.Where(x => x.OnhandStock < 0).Select(x => x).ToList();

                if (lessStock.Count > 0)
                {
                    string errmsg = "";

                    foreach (var item in lessStock)
                    {
                        errmsg = errmsg + Environment.NewLine + " MaterialID : " + item.MaterialID + " ," + " StorageLocation : " + item.StorageLocation + " ," + " OnhandStock : " + item.OnhandStock;
                    }

                    Response.StatusCode = StatusCodes.Status500InternalServerError;
                    return new JsonResult("พบรายการ Stock ติดลบหลังการ Adjust" + Environment.NewLine + "Detail : " + Environment.NewLine + errmsg);
                }

                db.CAL_SeqProduction_StockAdjust.AddRange(items);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_SeqProduction(HeaderId, 3));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpDelete("Delete_StockOnhandAdj")]
        public ActionResult Delete_StockOnhandAdj(Int64 HeaderId)
        {
            try
            {
                var header = db.CAL_SeqProduction_Header.Where(x => x.Id == HeaderId && x.CalComplete == false).Select(x => x).FirstOrDefault();

                if (header == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่สามารถแก้ไข Plan : " + HeaderId + " ได้");
                }

                db.CAL_SeqProduction_StockAdjust.RemoveRange(db.CAL_SeqProduction_StockAdjust.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId));
                db.SaveChanges();

                var data = db.CAL_SeqProduction_Header.Where(x => x.Id == HeaderId).Select(x => x).FirstOrDefault();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_SeqProduction(HeaderId, 3));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        /*************************************************************/

        [HttpPost("Import_ProductionOrder")]
        public ActionResult Import_ProductionOrder(Int64 HeaderId, List<CAL_SeqProduction_Order> items)
        {
            try
            {
                var header = db.CAL_SeqProduction_Header.Where(x => x.Id == HeaderId && x.CalComplete == false).Select(x => x).FirstOrDefault();

                if (header == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่สามารถแก้ไข Plan : " + HeaderId + " ได้");
                }

                if (db.CAL_SeqProduction_Order.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId).Count() > 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่สามารถ Import ข้อมูลได้ !!!" + Environment.NewLine + "ให้ลบข้อมูลเดิมออกก่อนทำการ Import ข้อมูลใหม่");
                }

                var checkDup = items.GroupBy(x => x.DocID).Select(x => new { DocID = x.Key, _Count = x.Count()}).Where(x => x._Count > 1).ToList();
                if (checkDup.Count > 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Duplicate DocID");
                }

                foreach (var item in items)
                {
                    if (item.CAL_SeqProduction_HeaderId != HeaderId)
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult("Conflict HeaderID");
                    }
                    if (!(item.ProductionProposal == false && item.ProductionRequest == false && item.ProductionOrder == true))
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult("อนุญาตให้ใช้เฉพราะ ProductionOrder");
                    }
                    if (item.OrderProductType != "B" && item.OrderProductType != "N")
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult("กำหนด Production Type เป็น B,N เท่านั้น");
                    }                 
                }

                db.CAL_SeqProduction_Order.AddRange(items);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_SeqProduction(HeaderId, 4));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpDelete("Delete_ProductionOrder")]
        public ActionResult Delete_ProductionOrder(Int64 HeaderId)
        {
            try
            {
                var header = db.CAL_SeqProduction_Header.Where(x => x.Id == HeaderId && x.CalComplete == false).Select(x => x).FirstOrDefault();

                if (header == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่สามารถแก้ไข Plan : " + HeaderId + " ได้");
                }

                db.CAL_SeqProduction_Order.RemoveRange(db.CAL_SeqProduction_Order.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId));
                db.CAL_SeqProduction_SupplyOpen.RemoveRange(db.CAL_SeqProduction_SupplyOpen.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId));
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_SeqProduction(HeaderId, 4));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        /*************************************************************/

        [HttpPost("Dump_SupplyOpen")]
        public ActionResult Dump_SupplyOpen(Int64 HeaderId)
        {
            try
            {
                var header = db.CAL_SeqProduction_Header.Where(x => x.Id == HeaderId && x.CalComplete == false).Select(x => x).FirstOrDefault();

                if (header == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่สามารถแก้ไข Plan : " + HeaderId + " ได้");
                }

                var order = db.CAL_SeqProduction_Order.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId && x.ProductionProposal == false && x.ProductionRequest == false && x.ProductionOrder == true).Select(x => x).ToList();
                if (order.Count == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบ Order สำหรับการหา Supply Open");
                }

                if (db.CAL_SeqProduction_SupplyOpen.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId).Count() > 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่สามารถ Dump ข้อมูลได้ !!!" + Environment.NewLine + "ให้ลบข้อมูลเดิมออกก่อนทำการ Dump ข้อมูลใหม่");
                }

                List<CAL_SeqProduction_SupplyOpen> supplyOpen = new List<CAL_SeqProduction_SupplyOpen>();

                string filter = "";

                for (int i = 1; i <= order.Count; i++)
                {
                    filter = filter + (filter.Length > 0 ? " or " : "") + "CPRODUCTION_ORDER_UUID eq '" + order[i-1].DocID + "'" ;

                    if ((i%100) == 0 || i == order.Count)
                    {
                        filter = "(" + filter + ")";

                        var tmp = fnDataSap.ProductionOrderSupplyOpen("Prod", filter).ToList();

                        supplyOpen.AddRange(tmp.Select(x => new CAL_SeqProduction_SupplyOpen
                        {
                            CAL_SeqProduction_HeaderId = HeaderId,
                            DocID = x.ProductionOrderID,
                            InputMaterialID = x.InputProductID,
                            Open = x.Open,
                            BomRegular_Case1 = false,
                            BomRegular_Case2 = false,
                            BomChangeInputMaterialID = x.InputProductID.Substring(0,(x.InputProductID.Length-2)) + (x.InputProductID.Substring((x.InputProductID.Length - 2),2) == "01" ? "02":"01"),
                            BomChange_Case1 = false,
                            BomChange_Case2 = false,
                            Case3 = false
                        }
                        ));
                        
                        filter = "";
                    }                   
                }

                //List<Int64> notCalResult_Zero = supplyOpen.GroupBy(x => x.DocID).Select(x => new { DocID = x.Key, Result = x.Sum(y => y.Open) }).Where(x => x.Result > 0).Select(x => x.DocID).ToList();

                //db.CAL_SeqProduction_SupplyOpen.AddRange(supplyOpen.OrderBy(x => db.CAL_SeqProduction_Order.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId && x.DocID == x.DocID).Select(x => x.Id).FirstOrDefault()));
                db.CAL_SeqProduction_SupplyOpen.AddRange(supplyOpen/*.Where(x=> !notCalResult_Zero.Contains(x.DocID))*/);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_SeqProduction(HeaderId, 5));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpDelete("Delete_SupplyOpen")]
        public ActionResult Delete_SupplyOpen(Int64 HeaderId)
        {
            try
            {
                var header = db.CAL_SeqProduction_Header.Where(x => x.Id == HeaderId && x.CalComplete == false).Select(x => x).FirstOrDefault();

                if (header == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่สามารถแก้ไข Plan : " + HeaderId + " ได้");
                }

                db.CAL_SeqProduction_SupplyOpen.RemoveRange(db.CAL_SeqProduction_SupplyOpen.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId));
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_SeqProduction(HeaderId, 5));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        /*************************************************************/

        [HttpPut("Complete_PlanSEQ")]
        public ActionResult Complete_PlanSEQ(Int64 HeaderId)
        {
            try
            {
                var update = db.CAL_SeqProduction_Header.Where(x => x.Id == HeaderId && x.CalComplete == false).Select(x => x).FirstOrDefault();

                if (update == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่สามารถแก้ไข Plan : " + HeaderId + " ได้");
                }

                if (db.CAL_SeqProduction_SupplyOpen.Where(x=>x.CAL_SeqProduction_HeaderId == HeaderId).Count() == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่สามารถแก้ไข Plan : " + HeaderId + " ได้" + Environment.NewLine + "Detail : ไม่พบรายการ Supply Open");
                }

                update.CalComplete = true;

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_SeqProduction(HeaderId, 6));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        [HttpPut("Cal_PlanSEQ_Func1")]
        public ActionResult Cal_PlanSEQ_Func1(Int64 HeaderId)
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                httpClient.Timeout = TimeSpan.FromMinutes(10);

                #region CheckError
                var header = db.CAL_SeqProduction_Header.Where(x => x.Id == HeaderId && x.CalComplete == false).Select(x => x).FirstOrDefault();
                if (header == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่สามารถแก้ไข Plan : " + header.Id + " ได้");
                }
                #endregion
                #region CheckError
                if (header.BomChangeRate < 0 || header.BomChangeRate > 100)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Bom ChangeRate Error !!!");
                }
                #endregion
                #region CheckError
                var chkSupply = db.CAL_SeqProduction_SupplyOpen.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId).Select(x => x).ToList();
                if (chkSupply.Count == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบ Supply Open สำหรับการคำนวน");
                }
                #endregion
                #region Stock
                var stockMat = db.CAL_SeqProduction_StockOnhand.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId).GroupBy(x => new { x.MaterialID, x.StorageLocation }).Select(x => new { MaterialID = x.Key.MaterialID, StorageLocation = x.Key.StorageLocation, OnhandStock = x.Sum(y => y.OnhandStock) })
                    .Concat(db.CAL_SeqProduction_StockAdjust.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId && x.Adj == true).GroupBy(x => new { x.MaterialID, x.StorageLocation }).Select(x => new { MaterialID = x.Key.MaterialID, StorageLocation = x.Key.StorageLocation, OnhandStock = x.Sum(y => y.OnhandStock) }))
                    .GroupBy(x => new { x.MaterialID, x.StorageLocation })
                    .Select(x => new
                    {
                        MaterialID = x.Key.MaterialID,
                        StorageLocation = x.Key.StorageLocation,
                        OnhandStock = x.Sum(y => y.OnhandStock)
                    }).ToList();
                #endregion
                #region CheckError
                if (stockMat.Count == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบ ยอดOnhand สำหรับการคำนวน");
                }
                #endregion
                #region Create Temp
                List<CAL_SeqProduction_SupplyOpen> supply = new List<CAL_SeqProduction_SupplyOpen>();
                supply.AddRange(db.CAL_SeqProduction_SupplyOpen.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId)
                                .Select(x => x).ToList());
                foreach (var item in supply) // Cleare Data
                {
                    item.BomRegular_StockLevel1_Onhand = 0;
                    item.BomRegular_StockLevel1_UsedBefore= 0;
                    item.BomRegular_StockLevel1_Balance= 0;
                    item.BomRegular_StockLevel1_Use= 0;
                    item.BomRegular_StockLevel1_Remain= 0;
                    item.BomRegular_StockLevel2_Onhand= 0;
                    item.BomRegular_StockLevel2_UsedBefore= 0;
                    item.BomRegular_StockLevel2_Balance= 0;
                    item.BomRegular_StockLevel2_Use= 0;
                    item.BomRegular_StockLevel2_Remain= 0;
                    item.BomRegular_Case1= false;
                    item.BomRegular_Case2= false;
                    item.BomChange_StockLevel1_Onhand= 0;
                    item.BomChange_StockLevel1_UsedBefore= 0;
                    item.BomChange_StockLevel1_Balance= 0;
                    item.BomChange_StockLevel1_Use= 0;
                    item.BomChange_StockLevel1_Remain= 0;
                    item.BomChange_StockLevel2_Onhand= 0;
                    item.BomChange_StockLevel2_UsedBefore= 0;
                    item.BomChange_StockLevel2_Balance= 0;
                    item.BomChange_StockLevel2_Use= 0;
                    item.BomChange_StockLevel2_Remain= 0;
                    item.BomChange_Case1= false;
                    item.BomChange_Case2= false;
                    item.NotEnough= 0;
                    item.Case3= false;
                    item.CalSequence = 0;
                } // Cleare Data

                List<CAL_SeqProduction_StockAdjust> adj = new List<CAL_SeqProduction_StockAdjust>();
                List<CAL_SeqProduction_SupplyOpen> supplyUpdate = new List<CAL_SeqProduction_SupplyOpen>();

                var order = db.CAL_SeqProduction_Order.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId).Select(x => x).ToList();
                #endregion

                #region Cal
                for (int i = 1; i <= 5; i++)
                {
                    //ถ้าi = 3 , 4 ให้ดูค่า BomChange ว่าเป็น False หรือไม่ถ้า False ให้ทำ Loop ถัดไป
                    if (header.BomChange == false && (i == 3 || i == 4)) continue;

                    // { DocID : 1 , Sort : 24/02/2023}
                    var gDocID = supply.GroupBy(x => x.DocID ).Select(x => new { DocID = x.Key , Sort = order.Where(y=>y.DocID == x.Key).Select(y=>y.RequestEnd).FirstOrDefault()}).ToList();

                    // Loop  จะรับตามจำนวน Order โดยเรียงวันที่ น้อยไปมาก
                    foreach (var docid in gDocID.OrderBy(g=>g.Sort).Select(g=>g.DocID))
                    {
                        // หารายการ Update ล่าสุด
                        int? lastCalSequence = supplyUpdate.Select(x => (int?)x.CalSequence).Max();

                        // ถ้าไม่มีรายการ Update ล่าสุดให้ค่าเป็น 0 ถ้ามีเอาค่าล่าสุด จากนั้น +1
                        int currentCalSequence = (lastCalSequence == null ? 0 : (int)lastCalSequence) + 1;


                        foreach (var item in supply.Where(x => x.DocID == docid).OrderBy(x => x.Id))
                        {
                            CAL_SeqProduction_SupplyOpen supplyTmp = new CAL_SeqProduction_SupplyOpen();
                            supplyTmp = item;
                            supplyTmp.CalSequence = currentCalSequence;

                            #region Task คำนวน ตรงBOM WH Level 1
                            // หาค่า Stock Onhand 
                            supplyTmp.BomRegular_StockLevel1_Onhand = stockMat.Where(x => x.StorageLocation == header.WH_Level1 && x.MaterialID == supplyTmp.InputMaterialID).Select(x => x.OnhandStock).FirstOrDefault();
                            // หาค่า Stock ที่ถูกใช้ไปในรายการเบิกก่อนหน้า
                            supplyTmp.BomRegular_StockLevel1_UsedBefore = adj.Where(x => x.StorageLocation == header.WH_Level1 && x.MaterialID == supplyTmp.InputMaterialID).Sum(x => x.OnhandStock);
                            // ยอด Stock - ใช้ไปก่อนหน้า
                            supplyTmp.BomRegular_StockLevel1_Balance = (supplyTmp.BomRegular_StockLevel1_Onhand - supplyTmp.BomRegular_StockLevel1_UsedBefore);
                            // ถ้า Supply Open น้อยกว่าหรือเท่ากับ (ยอด Stock - ใช้ไปก่อนหน้า) = Supply Open
                            // แต่ถ้า Supply Open ไม่น้อยกว่าหรือเท่ากับ (ยอด Stock - ใช้ไปก่อนหน้า) = (ยอด Stock - ใช้ไปก่อนหน้า)
                            supplyTmp.BomRegular_StockLevel1_Use = (supplyTmp.Open <= supplyTmp.BomRegular_StockLevel1_Balance ? supplyTmp.Open : supplyTmp.BomRegular_StockLevel1_Balance);
                            // หาค่ายอดที่ไม่พอ ( จะมีต่าในกรณี Stock < open )
                            supplyTmp.BomRegular_StockLevel1_Remain = (supplyTmp.Open - supplyTmp.BomRegular_StockLevel1_Use);

                            adj.Add(new CAL_SeqProduction_StockAdjust
                            {
                                CAL_SeqProduction_HeaderId = supplyTmp.CAL_SeqProduction_HeaderId,
                                MaterialID = supplyTmp.InputMaterialID,
                                StorageLocation = header.WH_Level1,
                                OnhandStock = supplyTmp.BomRegular_StockLevel1_Use,
                                Adj = false,
                                Cal = true,
                                DocID = supplyTmp.DocID
                            });
                            if (supplyTmp.BomRegular_StockLevel1_Remain == 0 || i == 1)
                            {
                                supplyUpdate.Add(supplyTmp);
                                continue;
                            }
                            #endregion
                            #region Task คำนวน ตรงBOM WH Level 2
                            decimal task2_open = (supplyTmp.Open - supplyTmp.BomRegular_StockLevel1_Use);
                            supplyTmp.BomRegular_StockLevel2_Onhand = stockMat.Where(x => x.StorageLocation == header.WH_Level2 && x.MaterialID == supplyTmp.InputMaterialID).Select(x => x.OnhandStock).FirstOrDefault();
                            supplyTmp.BomRegular_StockLevel2_UsedBefore = adj.Where(x => x.StorageLocation == header.WH_Level2 && x.MaterialID == supplyTmp.InputMaterialID).Sum(x => x.OnhandStock);
                            supplyTmp.BomRegular_StockLevel2_Balance = (supplyTmp.BomRegular_StockLevel2_Onhand - supplyTmp.BomRegular_StockLevel2_UsedBefore);
                            supplyTmp.BomRegular_StockLevel2_Use = (task2_open <= supplyTmp.BomRegular_StockLevel2_Balance ? task2_open : supplyTmp.BomRegular_StockLevel2_Balance);
                            supplyTmp.BomRegular_StockLevel2_Remain = (supplyTmp.BomRegular_StockLevel1_Remain - supplyTmp.BomRegular_StockLevel2_Use);

                            adj.Add(new CAL_SeqProduction_StockAdjust
                            {
                                CAL_SeqProduction_HeaderId = supplyTmp.CAL_SeqProduction_HeaderId,
                                MaterialID = supplyTmp.InputMaterialID,
                                StorageLocation = header.WH_Level2,
                                OnhandStock = supplyTmp.BomRegular_StockLevel2_Use,
                                Adj = false,
                                Cal = true,
                                DocID = supplyTmp.DocID
                            });
                            if (supplyTmp.BomRegular_StockLevel2_Remain == 0 || i == 2)
                            {
                                supplyUpdate.Add(supplyTmp);
                                continue;
                            }
                            #endregion
                            #region Task คำนวน สลับBOM WH Level 1
                            decimal task3_open = (supplyTmp.Open - (supplyTmp.BomRegular_StockLevel1_Use + supplyTmp.BomRegular_StockLevel2_Use));
                            supplyTmp.BomChange_StockLevel1_Onhand = stockMat.Where(x => x.StorageLocation == header.WH_Level1 && x.MaterialID == supplyTmp.BomChangeInputMaterialID).Select(x => x.OnhandStock).FirstOrDefault();
                            supplyTmp.BomChange_StockLevel1_UsedBefore = adj.Where(x => x.StorageLocation == header.WH_Level1 && x.MaterialID == supplyTmp.BomChangeInputMaterialID).Sum(x => x.OnhandStock);
                            supplyTmp.BomChange_StockLevel1_Balance = ((header.BomChangeRate / 100) * (supplyTmp.BomChange_StockLevel1_Onhand - supplyTmp.BomChange_StockLevel1_UsedBefore));
                            supplyTmp.BomChange_StockLevel1_Use = (task3_open <= supplyTmp.BomChange_StockLevel1_Balance ? task3_open : supplyTmp.BomChange_StockLevel1_Balance);
                            supplyTmp.BomChange_StockLevel1_Remain = (supplyTmp.BomRegular_StockLevel2_Remain - supplyTmp.BomChange_StockLevel1_Use);

                            adj.Add(new CAL_SeqProduction_StockAdjust
                            {
                                CAL_SeqProduction_HeaderId = supplyTmp.CAL_SeqProduction_HeaderId,
                                MaterialID = supplyTmp.BomChangeInputMaterialID,
                                StorageLocation = header.WH_Level1,
                                OnhandStock = supplyTmp.BomChange_StockLevel1_Use,
                                Adj = false,
                                Cal = true,
                                DocID = supplyTmp.DocID
                            });
                            if (supplyTmp.BomChange_StockLevel1_Remain == 0 || i == 3)
                            {
                                supplyUpdate.Add(supplyTmp);
                                continue;
                            }
                            #endregion
                            #region Task คำนวน สลับBOM WH Level 2
                            decimal task4_open = (supplyTmp.Open - (supplyTmp.BomRegular_StockLevel1_Use + supplyTmp.BomRegular_StockLevel2_Use + supplyTmp.BomChange_StockLevel1_Use));
                            supplyTmp.BomChange_StockLevel2_Onhand = stockMat.Where(x => x.StorageLocation == header.WH_Level2 && x.MaterialID == supplyTmp.BomChangeInputMaterialID).Select(x => x.OnhandStock).FirstOrDefault();
                            supplyTmp.BomChange_StockLevel2_UsedBefore = adj.Where(x => x.StorageLocation == header.WH_Level2 && x.MaterialID == supplyTmp.BomChangeInputMaterialID).Sum(x => x.OnhandStock);
                            supplyTmp.BomChange_StockLevel2_Balance = ((header.BomChangeRate / 100) * (supplyTmp.BomChange_StockLevel2_Onhand - supplyTmp.BomChange_StockLevel2_UsedBefore));
                            supplyTmp.BomChange_StockLevel2_Use = (task4_open <= supplyTmp.BomChange_StockLevel2_Balance ? task4_open : supplyTmp.BomChange_StockLevel2_Balance);
                            supplyTmp.BomChange_StockLevel2_Remain = (supplyTmp.BomChange_StockLevel1_Remain - supplyTmp.BomChange_StockLevel2_Use);

                            adj.Add(new CAL_SeqProduction_StockAdjust
                            {
                                CAL_SeqProduction_HeaderId = supplyTmp.CAL_SeqProduction_HeaderId,
                                MaterialID = supplyTmp.BomChangeInputMaterialID,
                                StorageLocation = header.WH_Level2,
                                OnhandStock = supplyTmp.BomChange_StockLevel2_Use,
                                Adj = false,
                                Cal = true,
                                DocID = supplyTmp.DocID
                            });
                            if (supplyTmp.BomChange_StockLevel2_Remain == 0 || i == 4)
                            {
                                supplyUpdate.Add(supplyTmp);
                                continue;
                            }
                            #endregion
                            #region Task คำนวน Case 3
                            decimal task5_open = (supplyTmp.Open - (supplyTmp.BomRegular_StockLevel1_Use + supplyTmp.BomRegular_StockLevel2_Use + supplyTmp.BomChange_StockLevel1_Use + supplyTmp.BomChange_StockLevel2_Use));
                            supplyTmp.NotEnough = task5_open;

                            if (i == 5)
                            {
                                supplyUpdate.Add(supplyTmp);
                                continue;
                            }
                            #endregion
                        }

                        #region Task ตรวจสอบ ตรงBOM WH Level 1
                        if (i == 1 && (supplyUpdate.Where(x => x.DocID == docid).Sum(x => x.Open) == supplyUpdate.Where(x => x.DocID == docid).Sum(x => x.BomRegular_StockLevel1_Use)))
                        {
                            supply.RemoveAll(x => x.DocID == docid);
                            foreach (var item in supplyUpdate.Where(x => x.DocID == docid))
                            {
                                item.BomRegular_Case1 = true;
                            }
                            continue;
                        }
                        else if (i == 1 && (supplyUpdate.Where(x => x.DocID == docid).Sum(x => x.Open) != supplyUpdate.Where(x => x.DocID == docid).Sum(x => x.BomRegular_StockLevel1_Use)))
                        {
                            supplyUpdate.RemoveAll(x => x.DocID == docid);
                            adj.RemoveAll(x => x.DocID == docid);
                            continue;
                        }
                        #endregion
                        #region Task ตรวจสอบ ตรงBOM WH Level 2
                        if (i == 2 && (supplyUpdate.Where(x => x.DocID == docid).Sum(x => x.Open) == supplyUpdate.Where(x => x.DocID == docid).Sum(x => x.BomRegular_StockLevel1_Use + x.BomRegular_StockLevel2_Use)))
                        {
                            supply.RemoveAll(x => x.DocID == docid);
                            foreach (var item in supplyUpdate.Where(x => x.DocID == docid))
                            {
                                item.BomRegular_Case2 = true;
                            }
                            continue;
                        }
                        else if (i == 2 && (supplyUpdate.Where(x => x.DocID == docid).Sum(x => x.Open) != supplyUpdate.Where(x => x.DocID == docid).Sum(x => x.BomRegular_StockLevel1_Use + x.BomRegular_StockLevel2_Use)))
                        {
                            supplyUpdate.RemoveAll(x => x.DocID == docid);
                            adj.RemoveAll(x => x.DocID == docid);
                            continue;
                        }
                        #endregion
                        #region Task ตรวจสอบ สลับBOM WH Level 1
                        if (i == 3 && (supplyUpdate.Where(x => x.DocID == docid).Sum(x => x.Open) == supplyUpdate.Where(x => x.DocID == docid).Sum(x => x.BomRegular_StockLevel1_Use + x.BomChange_StockLevel1_Use)))
                        {
                            supply.RemoveAll(x => x.DocID == docid);
                            foreach (var item in supplyUpdate.Where(x => x.DocID == docid))
                            {
                                item.BomChange_Case1 = true;
                            }
                            continue;
                        }
                        if (i == 3 && (supplyUpdate.Where(x => x.DocID == docid).Sum(x => x.Open) == supplyUpdate.Where(x => x.DocID == docid).Sum(x => x.BomRegular_StockLevel1_Use + x.BomRegular_StockLevel2_Use + x.BomChange_StockLevel1_Use)))
                        {
                            supply.RemoveAll(x => x.DocID == docid);
                            foreach (var item in supplyUpdate.Where(x => x.DocID == docid))
                            {
                                item.BomChange_Case2 = true;
                            }
                            continue;
                        }
                        else if (i == 3 && (supplyUpdate.Where(x => x.DocID == docid).Sum(x => x.Open) != supplyUpdate.Where(x => x.DocID == docid).Sum(x => x.BomRegular_StockLevel1_Use + x.BomRegular_StockLevel2_Use + x.BomChange_StockLevel1_Use)))
                        {
                            supplyUpdate.RemoveAll(x => x.DocID == docid);
                            adj.RemoveAll(x => x.DocID == docid);
                            continue;
                        }
                        #endregion
                        #region Task ตรวจสอบ สลับBOM WH Level 2
                        if (i == 4 && (supplyUpdate.Where(x => x.DocID == docid).Sum(x => x.Open) == supplyUpdate.Where(x => x.DocID == docid).Sum(x => x.BomRegular_StockLevel1_Use + x.BomRegular_StockLevel2_Use + x.BomChange_StockLevel1_Use + x.BomChange_StockLevel2_Use)))
                        {
                            supply.RemoveAll(x => x.DocID == docid);
                            foreach (var item in supplyUpdate.Where(x => x.DocID == docid))
                            {
                                item.BomChange_Case2 = true;
                            }
                            continue;
                        }
                        else if (i == 4 && (supplyUpdate.Where(x => x.DocID == docid).Sum(x => x.Open) != supplyUpdate.Where(x => x.DocID == docid).Sum(x => x.BomRegular_StockLevel1_Use + x.BomRegular_StockLevel2_Use + x.BomChange_StockLevel1_Use + x.BomChange_StockLevel2_Use)))
                        {
                            supplyUpdate.RemoveAll(x => x.DocID == docid);
                            adj.RemoveAll(x => x.DocID == docid);
                            continue;
                        }
                        #endregion
                        #region Task ตรวจสอบ Case 3
                        if (i == 5)
                        {
                            supply.RemoveAll(x => x.DocID == docid);
                            foreach (var item in supplyUpdate.Where(x => x.DocID == docid))
                            {
                                item.Case3 = true;
                            }
                            continue;
                        }
                        #endregion
                    }
                }

                db.CAL_SeqProduction_SupplyOpen.UpdateRange(supplyUpdate);
                db.SaveChanges();
                #endregion

                //var testCal = new { _supply = supply, _supplyUpdate = supplyUpdate, _adj = adj /*, _stockMat = stockMat*/ };

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_SeqProduction(HeaderId, 6));
                //return new JsonResult(testCal);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message + Environment.NewLine + "Detail : " + ex.InnerException.Message);
            }
        }

        /*************************************************************/

        private IEnumerable<object> Get_SeqProduction(Int64 HeaderId,int Tab)
        {
            if (Tab < 1 || Tab > 6)
            {
                return null;
            }

            db.Database.SetCommandTimeout(1800);

            var s1 = db.CAL_SeqProduction_Header.Where(x => x.Id == HeaderId).Select(x =>
                     new {
                         Id = x.Id,
                         SeqPeriod = x.SeqPeriod,
                         SeqName = x.SeqName,
                         EstimateDays = x.EstimateDays,
                         WH_Level1 = x.WH_Level1,
                         WH_Level1_Dump_Complete = x.WH_Level1_Dump_Complete,
                         WH_Level2 = x.WH_Level2,
                         WH_Level2_Dump_Complete = x.WH_Level2_Dump_Complete,
                         CalComplete = x.CalComplete,
                         BomChange = x.BomChange,
                         BomChangeRate = x.BomChangeRate,
                         CreateBy = x.CreateBy,
                         CreateDate = x.CreateDate,
                         CAL_SeqProduction_StockOnhands = (Tab == 2 ? x.CAL_SeqProduction_StockOnhands.ToList() : new List<CAL_SeqProduction_StockOnhand>()),
                         CAL_SeqProduction_StockAdjusts = (Tab == 3 ? x.CAL_SeqProduction_StockAdjusts.ToList() : new List<CAL_SeqProduction_StockAdjust>()),
                         CAL_SeqProduction_Orders = (Tab == 4 ? x.CAL_SeqProduction_Orders.ToList() : new List<CAL_SeqProduction_Order>()),
                         CAL_SeqProduction_SupplyOpens = (Tab == 5 || Tab == 6 ? x.CAL_SeqProduction_SupplyOpens.ToList() : new List<CAL_SeqProduction_SupplyOpen>())
                     }).ToList();

            var matData = db.DUMPDATA_SAP_MaterialDatas.Select(x => x).ToList();

            var data = (from x in s1
                        where x.Id == HeaderId
                        select new
                        {
                            Id = x.Id,
                            seqPeriod = x.SeqPeriod,
                            seqName = x.SeqName,
                            estimateDays = x.EstimateDays,
                            wH_Level1 = x.WH_Level1,
                            wH_Level1_Dump_Complete = x.WH_Level1_Dump_Complete,
                            wH_Level2 = x.WH_Level2,
                            wH_Level2_Dump_Complete = x.WH_Level2_Dump_Complete,
                            calComplete = x.CalComplete,
                            bomChange = x.BomChange,
                            bomChangeRate = x.BomChangeRate,
                            createBy = x.CreateBy,
                            createDate = x.CreateDate,
                            tab2_SeqProduction_StockOnhand = (from y in x.CAL_SeqProduction_StockOnhands
                                                              join z in matData on y.MaterialID equals z.ProductId into z1
                                                              from zz in z1.DefaultIfEmpty()
                                                              select new
                                                              {
                                                                  materialID = y.MaterialID,
                                                                  materialName = (zz == null ? "" : zz.ProductName),
                                                                  storageLocation = y.StorageLocation,
                                                                  Level1 = (x.WH_Level1 == y.StorageLocation ? true : false),
                                                                  Level2 = (x.WH_Level2 == y.StorageLocation ? true : false),
                                                                  onhandStock = y.OnhandStock,
                                                              }),
                            tab3_SeqProduction_StockAdjust = (from y in x.CAL_SeqProduction_StockAdjusts
                                                              join z in matData on y.MaterialID equals z.ProductId into z1
                                                              from zz in z1.DefaultIfEmpty()
                                                              select new
                                                              {
                                                                  materialID = y.MaterialID,
                                                                  materialName = (zz == null ? "" : zz.ProductName),
                                                                  storageLocation = y.StorageLocation,
                                                                  Level1 = (x.WH_Level1 == y.StorageLocation ? true : false),
                                                                  Level2 = (x.WH_Level2 == y.StorageLocation ? true : false),
                                                                  onhandStock = y.OnhandStock,
                                                                  adj = y.Adj,
                                                                  adjRemark = y.AdjRemark,
                                                                  cal = y.Cal,
                                                                  docID = y.DocID
                                                              }),
                            tab4_SeqProduction_Order = (from y in x.CAL_SeqProduction_Orders
                                                        select new
                                                        {
                                                            dueDelivery = y.DueDelivery,
                                                            requestEnd = y.RequestEnd,
                                                            productionProposal = y.ProductionProposal,
                                                            productionRequest = y.ProductionRequest,
                                                            productionOrder = y.ProductionOrder,
                                                            docID = y.DocID,
                                                            customerName = y.CustomerName,
                                                            tagLocation = y.TagLocation,
                                                            orderProductType = y.OrderProductType
                                                        }),
                            tab5_SeqProduction_SupplyOpen = (Tab == 5 ?
                                                             (from y in x.CAL_SeqProduction_SupplyOpens
                                                              join z in matData on y.InputMaterialID equals z.ProductId into z1
                                                              from zz in z1.DefaultIfEmpty()
                                                              select new
                                                              {
                                                                  docID = y.DocID,
                                                                  inputMaterialID = y.InputMaterialID,
                                                                  materialName = (zz == null ? "" : zz.ProductName),
                                                                  open = y.Open
                                                              }) : null),
                            tab6_Seq = (Tab == 6 ?
                                        (from y in x.CAL_SeqProduction_SupplyOpens
                                         join z in matData on y.InputMaterialID equals z.ProductId into z1
                                         from zz in z1.DefaultIfEmpty()
                                         join a in matData on y.BomChangeInputMaterialID equals a.ProductId into a1
                                         from aa in a1.DefaultIfEmpty()
                                         orderby y.CalSequence
                                         select new
                                         {
                                             calSequence = y.CalSequence,
                                             docID = y.DocID,
                                             inputMaterialID = y.InputMaterialID,
                                             inputMaterialName = (zz == null ? "" : zz.ProductName),
                                             open = y.Open,
                                             bomRegular_StockLevel1_Onhand = y.BomRegular_StockLevel1_Onhand,
                                             bomRegular_StockLevel1_UsedBefore = y.BomRegular_StockLevel1_UsedBefore,
                                             bomRegular_StockLevel1_Balance = y.BomRegular_StockLevel1_Balance,
                                             bomRegular_StockLevel1_Use = y.BomRegular_StockLevel1_Use,
                                             bomRegular_StockLevel1_Remain = y.BomRegular_StockLevel1_Remain,
                                             bomRegular_StockLevel2_Onhand = y.BomRegular_StockLevel2_Onhand,
                                             bomRegular_StockLevel2_UsedBefore = y.BomRegular_StockLevel2_UsedBefore,
                                             bomRegular_StockLevel2_Balance = y.BomRegular_StockLevel2_Balance,
                                             bomRegular_StockLevel2_Use = y.BomRegular_StockLevel2_Use,
                                             bomRegular_StockLevel2_Remain = y.BomRegular_StockLevel2_Remain,
                                             bomRegular_Case1 = y.BomRegular_Case1,
                                             bomRegular_Case2 = y.BomRegular_Case2,
                                             bomChangeInputMaterialID = y.BomChangeInputMaterialID,
                                             bomChangeInputMaterialName = (aa == null ? "" : aa.ProductName),
                                             bomChange_StockLevel1_Onhand = y.BomChange_StockLevel1_Onhand,
                                             bomChange_StockLevel1_UsedBefore = y.BomChange_StockLevel1_UsedBefore,
                                             bomChange_StockLevel1_Balance = y.BomChange_StockLevel1_Balance,
                                             bomChange_StockLevel1_Use = y.BomChange_StockLevel1_Use,
                                             bomChange_StockLevel1_Remain = y.BomChange_StockLevel1_Remain,
                                             bomChange_StockLevel2_Onhand = y.BomChange_StockLevel2_Onhand,
                                             bomChange_StockLevel2_UsedBefore = y.BomChange_StockLevel2_UsedBefore,
                                             bomChange_StockLevel2_Balance = y.BomChange_StockLevel2_Balance,
                                             bomChange_StockLevel2_Use = y.BomChange_StockLevel2_Use,
                                             bomChange_StockLevel2_Remain = y.BomChange_StockLevel2_Remain,
                                             bomChange_Case1 = y.BomChange_Case1,
                                             bomChange_Case2 = y.BomChange_Case2,
                                             notEnough = y.NotEnough,
                                             Case3 = y.Case3,
                                         }) : null)
                        }).ToList();
            return data;
        }

        [HttpGet("Cal_SeqProduction_Detail")]
        public ActionResult Cal_SeqProduction_Detail(Int64 HeaderId, int Tab)
        {
            HttpClient httpClient = new HttpClient();
            httpClient.Timeout = TimeSpan.FromMinutes(10);

            //var data = Get_SeqProduction(HeaderId);
            return new JsonResult(Get_SeqProduction(HeaderId, Tab));
        }

        [HttpGet("Cal_SeqProduction_Header")]
        public ActionResult Cal_SeqProduction_Header()
        {
            HttpClient httpClient = new HttpClient();
            httpClient.Timeout = TimeSpan.FromMinutes(10);

            var data = db.CAL_SeqProduction_Header.Select(x =>
                       new
                       {
                           Id = x.Id,
                           SeqPeriod = x.SeqPeriod,
                           SeqName = x.SeqName,
                           EstimateDays = x.EstimateDays,
                           Bomchange =x.BomChange,
                           BomChangeRate = x.BomChangeRate,
                           WH_Level1 = x.WH_Level1,
                           WH_Level1_Dump_Complete = x.WH_Level1_Dump_Complete,
                           WH_Level2 = x.WH_Level2,
                           WH_Level2_Dump_Complete = x.WH_Level2_Dump_Complete,
                           CalComplete = x.CalComplete,
                           CreateDate = x.CreateDate
                       }).OrderByDescending(x=>x.Id);

            return new JsonResult(data);
        }

        [HttpGet("Cal_SeqProduction_Summarize")]
        public ActionResult Cal_SeqProduction_Summarize(Int64 HeaderId)
        {
            HttpClient httpClient = new HttpClient();
            httpClient.Timeout = TimeSpan.FromMinutes(10);

            var header = db.CAL_SeqProduction_Header.Where(x => x.Id == HeaderId && x.CalComplete == true).FirstOrDefault();
            if (header == null)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult("ไม่สามารถ Export ข้อมููลได้" + Environment.NewLine + "Detail : ต้องทำการ Force Complete ก่อน !!!" );
            }

            #region Pre data
            var Doclist = db.CAL_SeqProduction_Order.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId)
                                                        .Select(x => new
                                                        {
                                                            dueDelivery = x.DueDelivery,
                                                            requestEnd = x.RequestEnd,
                                                            productionProposal = x.ProductionProposal,
                                                            productionRequest = x.ProductionRequest,
                                                            productionOrder = x.ProductionOrder,
                                                            docID = x.DocID,
                                                            customerName = x.CustomerName,
                                                            tagLocation = x.TagLocation,
                                                            orderProductType = x.OrderProductType
                                                        }).ToList();

            var MatData = db.DUMPDATA_SAP_MaterialDatas.Select(x => x).ToList();

            var Stock = db.CAL_SeqProduction_StockOnhand.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId).GroupBy(x => new { x.MaterialID, x.StorageLocation }).Select(x => new { MaterialID = x.Key.MaterialID, StorageLocation = x.Key.StorageLocation, OnhandStock = x.Sum(y => y.OnhandStock) })
                                   .Concat(db.CAL_SeqProduction_StockAdjust.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId && x.Adj == true).GroupBy(x => new { x.MaterialID, x.StorageLocation }).Select(x => new { MaterialID = x.Key.MaterialID, StorageLocation = x.Key.StorageLocation, OnhandStock = x.Sum(y => y.OnhandStock) }))
                                   .GroupBy(x => new { x.MaterialID, x.StorageLocation })
                                   .Select(x => new
                                   {
                                       MaterialID = x.Key.MaterialID,
                                       StorageLocation = x.Key.StorageLocation,
                                       OnhandStock = x.Sum(y => y.OnhandStock)
                                   }).ToList();

      

            var WH_Level1_Use_RegularBom = db.CAL_SeqProduction_SupplyOpen.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId).GroupBy(x => x.InputMaterialID)
                                                        .Select(x => new
                                                        {
                                                            MaterialID = x.Key,
                                                            StorageLocation = header.WH_Level1,
                                                            Use_RegularBom_Cal = x.Where(y => y.Case3 == false).Sum(y => y.BomRegular_StockLevel1_Use),
                                                            Use_ChangeBom_Cal = Convert.ToDecimal(0),
                                                            Use_Case3_Cal = x.Where(y => y.Case3 == true).Sum(y => y.BomRegular_StockLevel1_Use),
                                                        }).ToList();

            var WH_Level2_Use_RegularBom = string.IsNullOrEmpty(header.WH_Level2) ? null :
                                           db.CAL_SeqProduction_SupplyOpen.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId).GroupBy(x => x.InputMaterialID)
                                                                   .Select(x => new
                                                                   {
                                                                       MaterialID = x.Key,
                                                                       StorageLocation = header.WH_Level2,
                                                                       Use_RegularBom_Cal = x.Where(y => y.Case3 == false).Sum(y => y.BomRegular_StockLevel2_Use),
                                                                       Use_ChangeBom_Cal = Convert.ToDecimal(0),
                                                                       Use_Case3_Cal = x.Where(y => y.Case3 == true).Sum(y => y.BomRegular_StockLevel2_Use),
                                                                   }).ToList();

            var WH_Level1_Use_ChangeBom = db.CAL_SeqProduction_SupplyOpen.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId).GroupBy(x => x.BomChangeInputMaterialID)
                                            .Select(x => new
                                            {
                                                MaterialID = x.Key,
                                                StorageLocation = header.WH_Level1,
                                                Use_RegularBom_Cal = Convert.ToDecimal(0),
                                                Use_ChangeBom_Cal = x.Where(y => y.Case3 == false).Sum(y => y.BomChange_StockLevel1_Use),
                                                Use_Case3_Cal = x.Where(y => y.Case3 == true).Sum(y => y.BomChange_StockLevel1_Use),
                                            }).ToList();

            var WH_Level2_Use_ChangeBom = string.IsNullOrEmpty(header.WH_Level2) ? null :
                                           db.CAL_SeqProduction_SupplyOpen.Where(x => x.CAL_SeqProduction_HeaderId == HeaderId).GroupBy(x => x.BomChangeInputMaterialID)
                                                                   .Select(x => new
                                                                   {
                                                                       MaterialID = x.Key,
                                                                       StorageLocation = header.WH_Level2,
                                                                       Use_RegularBom_Cal = Convert.ToDecimal(0),
                                                                       Use_ChangeBom_Cal = x.Where(y => y.Case3 == false).Sum(y => y.BomChange_StockLevel2_Use),
                                                                       Use_Case3_Cal = x.Where(y => y.Case3 == true).Sum(y => y.BomChange_StockLevel2_Use),
                                                                   }).ToList();

            var WH_Level1_Use = WH_Level1_Use_RegularBom.Concat(WH_Level1_Use_ChangeBom);
            var WH_Level2_Use = string.IsNullOrEmpty(header.WH_Level2) ? null : WH_Level2_Use_RegularBom.Concat(WH_Level2_Use_ChangeBom);

            var TMP_WH_use = string.IsNullOrEmpty(header.WH_Level2) ? WH_Level1_Use :
                                                                  WH_Level1_Use.Concat(WH_Level2_Use);

            var WH_use = TMP_WH_use.GroupBy(x => new { x.MaterialID, x.StorageLocation }).Select(x => 
                                             new {
                                                 MaterialID = x.Key.MaterialID, 
                                                 StorageLocation = x.Key.StorageLocation , 
                                                 Use_RegularBom_Cal = x.Sum(y=>y.Use_RegularBom_Cal) ,
                                                 Use_ChangeBom_Cal = x.Sum(y => y.Use_ChangeBom_Cal),
                                                 Use_Case3_Cal = x.Sum(y => y.Use_Case3_Cal)
                                             }).ToList();

            var StockAdjust = (from x in db.CAL_SeqProduction_StockAdjust
                               join y in db.DUMPDATA_SAP_MaterialDatas on x.MaterialID equals y.ProductId into z1
                               from z in z1.DefaultIfEmpty()
                               where x.CAL_SeqProduction_HeaderId == HeaderId
                               select new
                               {
                                   materialID = x.MaterialID,
                                   materialName = (z == null ? "" : z.ProductName),
                                   storageLocation = x.StorageLocation,
                                   Level1 = (header.WH_Level1 == x.StorageLocation ? true : false),
                                   Level2 = (header.WH_Level2 == x.StorageLocation ? true : false),
                                   onhandStock = x.OnhandStock,
                                   adj = x.Adj,
                                   adjRemark = x.AdjRemark,
                                   cal = x.Cal,
                                   docID = x.DocID
                               }).ToList();

            var Cal = (from y in db.CAL_SeqProduction_SupplyOpen
                       join z in db.DUMPDATA_SAP_MaterialDatas on y.InputMaterialID equals z.ProductId into z1
                       from zz in z1.DefaultIfEmpty()
                       join a in db.DUMPDATA_SAP_MaterialDatas on y.BomChangeInputMaterialID equals a.ProductId into a1
                       from aa in a1.DefaultIfEmpty()
                       where y.CAL_SeqProduction_HeaderId == HeaderId
                       orderby y.CalSequence
                       select new
                       {
                           calSequence = y.CalSequence,
                           docID = y.DocID,
                           inputMaterialID = y.InputMaterialID,
                           inputMaterialName = (zz == null ? "" : zz.ProductName),
                           open = y.Open,
                           bomRegular_StockLevel1_Onhand = y.BomRegular_StockLevel1_Onhand,
                           bomRegular_StockLevel1_UsedBefore = y.BomRegular_StockLevel1_UsedBefore,
                           bomRegular_StockLevel1_Balance = y.BomRegular_StockLevel1_Balance,
                           bomRegular_StockLevel1_Use = y.BomRegular_StockLevel1_Use,
                           bomRegular_StockLevel1_Remain = y.BomRegular_StockLevel1_Remain,
                           bomRegular_StockLevel2_Onhand = y.BomRegular_StockLevel2_Onhand,
                           bomRegular_StockLevel2_UsedBefore = y.BomRegular_StockLevel2_UsedBefore,
                           bomRegular_StockLevel2_Balance = y.BomRegular_StockLevel2_Balance,
                           bomRegular_StockLevel2_Use = y.BomRegular_StockLevel2_Use,
                           bomRegular_StockLevel2_Remain = y.BomRegular_StockLevel2_Remain,
                           bomRegular_Case1 = y.BomRegular_Case1,
                           bomRegular_Case2 = y.BomRegular_Case2,
                           bomChangeInputMaterialID = y.BomChangeInputMaterialID,
                           bomChangeInputMaterialName = (aa == null ? "" : aa.ProductName),
                           bomChange_StockLevel1_Onhand = y.BomChange_StockLevel1_Onhand,
                           bomChange_StockLevel1_UsedBefore = y.BomChange_StockLevel1_UsedBefore,
                           bomChange_StockLevel1_Balance = y.BomChange_StockLevel1_Balance,
                           bomChange_StockLevel1_Use = y.BomChange_StockLevel1_Use,
                           bomChange_StockLevel1_Remain = y.BomChange_StockLevel1_Remain,
                           bomChange_StockLevel2_Onhand = y.BomChange_StockLevel2_Onhand,
                           bomChange_StockLevel2_UsedBefore = y.BomChange_StockLevel2_UsedBefore,
                           bomChange_StockLevel2_Balance = y.BomChange_StockLevel2_Balance,
                           bomChange_StockLevel2_Use = y.BomChange_StockLevel2_Use,
                           bomChange_StockLevel2_Remain = y.BomChange_StockLevel2_Remain,
                           bomChange_Case1 = y.BomChange_Case1,
                           bomChange_Case2 = y.BomChange_Case2,
                           notEnough = y.NotEnough,
                           Case3 = y.Case3,
                       }).ToList();

            // Capacity Of New Seq
            var ProductionOrderList = Cal.Where(x => x.Case3 == false).GroupBy(x=>x.docID).Select(x => Convert.ToInt32(x.Key)).ToList();
            List<clsProductionProcessingTimes> ResourceTime = new List<clsProductionProcessingTimes>();
            while (ProductionOrderList.Count > 0)
            {
                var selectOrder = ProductionOrderList.Take(50).ToList();
                ProductionOrderList = ProductionOrderList.Except(selectOrder).ToList();

                string strFindOrder = "";
                foreach (var item in selectOrder)
                {
                    if (strFindOrder != "")
                    {
                        strFindOrder = strFindOrder + " or ";
                    }
                    strFindOrder = strFindOrder + $"CPRD_ORD_UUID eq '{item.ToString()}'";
                }

                ResourceTime.AddRange(fnDataSap.ProductionProcessingTimes("Prod", strFindOrder).OrderBy(x=>x.ProductionOrderID).ThenBy(x=>x.ResourceID));
            }
            //*****************************************//

            // Capacity Of Old Seq
            //var RemainCpOrderWithSeq = (from x in db.DUMPDATA_SAP_ProductionOrderHeaders
            //                            join y in db.PD_ProductionRequestMatSEQs on x.ProductionOrderID equals y.ProductionOrderID into y1
            //                            from yy in y1.DefaultIfEmpty()
            //                            join z in db.DUMPDATA_SAP_ProductionResourceReportingPoints on x.ProductionOrderID equals z.ProductionOrderID into z1
            //                            from zz in z1.DefaultIfEmpty()
            //                            where x.MainOrder == false && x.ProductionOrderStatusID == 2 && x.OpenQty > 0 && yy.SeqActive == true
            //                            select new
            //                            {
            //                                ProductionOrderID = x.ProductionOrderID,
            //                                Type = "ค้างผลิต CP",
            //                                SeqName = (yy == null ? null : yy.SeqName),
            //                                ResourceID = (zz == null ? null : zz.ResourceID),
            //                                ResourceText = db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.Where(a=>a.TaskID == (zz==null? 0 : zz.TaskID)).Select(a=>a.ResourceText).FirstOrDefault(),
            //                                PlannedProcessingTime = (zz == null ? 0 : ((zz.OpenQuantity/zz.PlannedQuantity) * zz.PlannedProcessingTime) )
            //                            }).ToList();
            //*****************************************//
            #endregion

            var data = new {
                Header = header,
                DocList = Doclist,
                StockAdjust = StockAdjust,
                StockAdjustBalance = (from x in Stock
                                      join y in MatData on x.MaterialID equals y.ProductId into z1
                                      from zz in z1.DefaultIfEmpty()
                                      select new
                                      {
                                          MaterialID = x.MaterialID,
                                          MaterialName = (zz == null ? "" : zz.ProductName),
                                          StorageLocation = x.StorageLocation,
                                          OnhandStock = x.OnhandStock
                                      }),
                Cal = Cal.Where(x => x.Case3 == false).Select(x => x),
                Cal_Case3 = Cal.Where(x => x.Case3 == true).Select(x => x),
                StockCalBalance = (from x in Stock
                                   join y in WH_use on new { x.MaterialID, x.StorageLocation } equals new { y.MaterialID, y.StorageLocation } into z1
                                   from zz in z1.DefaultIfEmpty()
                                   join a in MatData on x.MaterialID equals a.ProductId into a1
                                   from aa in a1.DefaultIfEmpty()
                                   select new
                                   {
                                       MaterialID = x.MaterialID,
                                       MaterialName = (aa == null ? "" : aa.ProductName),
                                       StorageLocation = x.StorageLocation,
                                       OnhandStock = x.OnhandStock,
                                       Use_RegularBom_Cal = (zz == null ? 0 : zz.Use_RegularBom_Cal),
                                       Use_ChangeBom_Cal = (zz == null ? 0 : zz.Use_ChangeBom_Cal),
                                       Onhand_Used_Balance = (x.OnhandStock - (zz == null ? 0 : zz.Use_RegularBom_Cal) - (zz == null ? 0 : zz.Use_ChangeBom_Cal)),
                                       Use_Case3_Cal = (zz == null ? 0 : zz.Use_Case3_Cal),
                                       Onhand_Case3_Balance = ((x.OnhandStock - (zz == null ? 0 : zz.Use_RegularBom_Cal) - (zz == null ? 0 : zz.Use_ChangeBom_Cal)) - (zz == null ? 0 : zz.Use_Case3_Cal))
                                   }),
                Case3 = Cal.Where(x => x.Case3 == true && x.notEnough > 0).Select(x => new { calSequence = x.calSequence, docID = x.docID, inputMaterialID = x.inputMaterialID, inputMaterialName = x.inputMaterialName, notEnough = x.notEnough }),
                WH_Level1_Use = (from x in WH_Level1_Use
                                 join y in MatData on x.MaterialID equals y.ProductId into z1
                                 from zz in z1.DefaultIfEmpty()
                                 where (x.Use_RegularBom_Cal + x.Use_ChangeBom_Cal) > 0
                                 select new
                                 {
                                     MaterialID = x.MaterialID,
                                     MaterialName = (zz == null ? "" : zz.ProductName),
                                     StorageLocation = x.StorageLocation,
                                     Use_RegularBom_Cal = x.Use_RegularBom_Cal,
                                     Use_ChangeBom_Cal = x.Use_ChangeBom_Cal,
                                     Use_Sum = (x.Use_RegularBom_Cal + x.Use_ChangeBom_Cal)
                                 }),
                WH_Level2_Use = (WH_Level2_Use == null ? null : (from x in WH_Level2_Use
                                                                 join y in MatData on x.MaterialID equals y.ProductId into z1
                                                                 from zz in z1.DefaultIfEmpty()
                                                                 where (x.Use_RegularBom_Cal + x.Use_ChangeBom_Cal) > 0
                                                                 select new
                                                                 {
                                                                     MaterialID = x.MaterialID,
                                                                     MaterialName = (zz == null ? "" : zz.ProductName),
                                                                     StorageLocation = x.StorageLocation,
                                                                     Use_RegularBom_Cal = x.Use_RegularBom_Cal,
                                                                     Use_ChangeBom_Cal = x.Use_ChangeBom_Cal,
                                                                     Use_Sum = (x.Use_RegularBom_Cal + x.Use_ChangeBom_Cal)
                                                                 })),
                ForApprove = new {
                    Period = header.SeqPeriod,
                    CreateDate = header.CreateDate,
                    WH_Level1 = new
                    {
                        Name = header.WH_Level1,
                        Use_RegularBom_Cal = WH_Level1_Use.Sum(x => x.Use_RegularBom_Cal),
                        Use_ChangeBom_N_To_B = WH_Level1_Use.Where(x => x.MaterialID.EndsWith("-01")).Sum(x => x.Use_ChangeBom_Cal),
                        Use_ChangeBom_B_To_N = WH_Level1_Use.Where(x => x.MaterialID.EndsWith("-02")).Sum(x => x.Use_ChangeBom_Cal),
                        Use_Total = WH_Level1_Use.Sum(x => x.Use_RegularBom_Cal + x.Use_ChangeBom_Cal),
                        Per_RegularBom_Cal = WH_Level1_Use.Sum(x => x.Use_RegularBom_Cal + x.Use_ChangeBom_Cal) == 0 ? 0 :
                                                                            ((WH_Level1_Use.Sum(x => x.Use_RegularBom_Cal) / WH_Level1_Use.Sum(x => x.Use_RegularBom_Cal + x.Use_ChangeBom_Cal)) * 100),
                        Per_ChangeBom_N_To_B = WH_Level1_Use.Sum(x => x.Use_RegularBom_Cal + x.Use_ChangeBom_Cal) == 0 ? 0 :
                                                                              ((WH_Level1_Use.Where(x => x.MaterialID.EndsWith("-01")).Sum(x => x.Use_ChangeBom_Cal) / WH_Level1_Use.Sum(x => x.Use_RegularBom_Cal + x.Use_ChangeBom_Cal)) * 100),
                        Per_ChangeBom_B_To_N = WH_Level1_Use.Sum(x => x.Use_RegularBom_Cal + x.Use_ChangeBom_Cal) == 0 ? 0 :
                                                                              ((WH_Level1_Use.Where(x => x.MaterialID.EndsWith("-02")).Sum(x => x.Use_ChangeBom_Cal) / WH_Level1_Use.Sum(x => x.Use_RegularBom_Cal + x.Use_ChangeBom_Cal)) * 100),
                    },
                    WH_Level2 = new
                    {
                        Name = string.IsNullOrEmpty(header.WH_Level2) ? "" : header.WH_Level2,
                        Use_RegularBom_Cal = WH_Level2_Use.Sum(x => x.Use_RegularBom_Cal),
                        Use_ChangeBom_N_To_B = WH_Level2_Use.Where(x => x.MaterialID.EndsWith("-01")).Sum(x => x.Use_ChangeBom_Cal),
                        Use_ChangeBom_B_To_N = WH_Level2_Use.Where(x => x.MaterialID.EndsWith("-02")).Sum(x => x.Use_ChangeBom_Cal),
                        Use_Total = WH_Level2_Use.Sum(x => x.Use_RegularBom_Cal + x.Use_ChangeBom_Cal),
                        Per_RegularBom_Cal = WH_Level2_Use.Sum(x => x.Use_RegularBom_Cal + x.Use_ChangeBom_Cal) == 0 ? 0 :
                                                                            ((WH_Level2_Use.Sum(x => x.Use_RegularBom_Cal) / WH_Level2_Use.Sum(x => x.Use_RegularBom_Cal + x.Use_ChangeBom_Cal)) * 100),
                        Per_ChangeBom_N_To_B = WH_Level2_Use.Sum(x => x.Use_RegularBom_Cal + x.Use_ChangeBom_Cal) == 0 ? 0 :
                                                                              ((WH_Level2_Use.Where(x => x.MaterialID.EndsWith("-01")).Sum(x => x.Use_ChangeBom_Cal) / WH_Level2_Use.Sum(x => x.Use_RegularBom_Cal + x.Use_ChangeBom_Cal)) * 100),
                        Per_ChangeBom_B_To_N = WH_Level2_Use.Sum(x => x.Use_RegularBom_Cal + x.Use_ChangeBom_Cal) == 0 ? 0 :
                                                                              ((WH_Level2_Use.Where(x => x.MaterialID.EndsWith("-02")).Sum(x => x.Use_ChangeBom_Cal) / WH_Level2_Use.Sum(x => x.Use_RegularBom_Cal + x.Use_ChangeBom_Cal)) * 100),
                    }
                },
                ResourceLoad_NewSeq = ResourceTime.Select(x => x).OrderBy(x => x.ProductionOrderID).ThenBy(x => x.ResourceID),
                //ResourceLoad_RemainCP = RemainCpOrderWithSeq.Select(x => x).OrderBy(x => x.ProductionOrderID).ThenBy(x => x.ResourceID)
            };

            return new JsonResult(data);
        }

        /*************************************************************/
    }
}
