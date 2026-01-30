using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.clsSapModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.ConfirmNgByOrder
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class ConfirmNgByOrder : ControllerBase
    {
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        private readonly dbDataCenter_Context db;
        public ConfirmNgByOrder(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        [HttpGet("Get_All_ConfirmNgByOrder")]
        public IActionResult Get_All_ConfirmNgByOrder()
        {
            try
            {              
                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_All_ConfirmNgByOrderHeader());
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Create_Doc_ConfirmNgByOrder")]
        public IActionResult Create_Doc_ConfirmNgByOrder(PD_ConfirmNgByOrderHeader listConfirmNgByOrderHeader)
        {
            try
            {
                if (listConfirmNgByOrderHeader.Section != "SM" && listConfirmNgByOrderHeader.Section != "AS")
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : Section Not Found !!");
                }

                var chkAnotherNotComplete = db.PD_ConfirmNgByOrderHeader.Where(x => (x.Status > 0 && x.Status < 6) && x.Section == listConfirmNgByOrderHeader.Section).Count();
                if (chkAnotherNotComplete > 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : มีรายการอื่นค้าง Process อยุ่ !!");
                }

                DateTime now = DateTime.Now;
                listConfirmNgByOrderHeader.Status = 1;
                listConfirmNgByOrderHeader.CreateDate = now;

                int num = db.PD_ConfirmNgByOrderHeader.Where(x => x.CreateDate.Year == now.Year && x.CreateDate.Month == now.Month).Count() + 1;

                listConfirmNgByOrderHeader.DocId = "SCRAP" + now.ToString("yyMM") + "-" + num.ToString().PadLeft(4, '0');

                foreach (var item in listConfirmNgByOrderHeader.PD_ConfirmNgByOrderDetails.Where(x=>x.ScarpQty <= 0))
                {
                    listConfirmNgByOrderHeader.PD_ConfirmNgByOrderDetails.Remove(item);
                }

                db.PD_ConfirmNgByOrderHeader.Add(listConfirmNgByOrderHeader);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_All_ConfirmNgByOrderHeader());
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut("Doc_Cancel")]
        public IActionResult Doc_Cancel(Int64 Id)
        {
            try
            {
                if (Id == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : ระบุ Id ที่ต้องการยกเลิก Doc !!");
                }
                PD_ConfirmNgByOrderHeader header = db.PD_ConfirmNgByOrderHeader.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
                if (header.Status != 1 && header.Status != 2)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : สถานะการทำงานไม่อยู่ในขั้นตอนการยกเลิก Doc !!");
                }

                header.Status = 0;
                db.PD_ConfirmNgByOrderHeader.Update(header);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_All_ConfirmNgByOrderHeader());
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        private IEnumerable<object> Get_All_ConfirmNgByOrderHeader()
        {
            try
            {
                List<string> section = new List<string>() { "SM","FG" };

                var data = (from x in db.PD_ConfirmNgByOrderHeader
                            where section.Contains(x.Section)
                            orderby x.Id descending
                            select new
                            {
                                Id = x.Id,
                                DocId = x.DocId,
                                DocumentName = x.DocumentName,
                                NgStatrDate = x.NgStatrDate,
                                NgEndDate = x.NgEndDate,
                                Section = x.Section,
                                ImportStatusName = (x.PD_ConfirmNgByOrderDetails.Count > 0 ? "มีรายการ Import" : "Not Found"),
                                ImportCount = x.PD_ConfirmNgByOrderDetails.Count,
                                CalDate = x.CalDate,
                                MoveDate = x.MoveDate,
                                MoveConfirmationID = x.MoveConfirmationID,
                                CompleteDate = x.CompleteDate,
                                StatusCode = x.Status,
                                StatusName = (x.Status == 0 ? "Cancel" :
                                              x.Status == 1 ? "Create" :
                                              x.Status == 2 ? "Cal" :
                                              x.Status == 3 ? "Move" :
                                              x.Status == 4 ? "กำลังทำรายการตัด NG ตาม Order" :
                                              x.Status == 5 ? "Finish But Some Record Are Wrong" :
                                              x.Status == 6 ? "Complete" : ""),
                                CreateDate = x.CreateDate
                            }).ToList();

                return data;
            }
            catch (Exception)
            {
                return null;
                throw;
            }         
        }

        [HttpGet("Get_Doc_ConfirmNgByOrder")]
        public IActionResult Get_Doc_ConfirmNgByOrder(Int64 Id ,int Tab)
        {
            try
            {
                if (Id == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : ระบุ Id ที่ต้องการค้นหา !!");
                }
                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_Doc_ConfirmNgByOrderHeader(Id, Tab));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Import_Detail_ConfirmNgByOrder")]
        public IActionResult Import_Detail_ConfirmNgByOrder(Int64 Id, List<PD_ConfirmNgByOrderDetail> listConfirmNgByOrderDetail)
        {
            try
            {
                if (Id == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : ระบุ Id ที่ต้องการImport !!");
                }
                PD_ConfirmNgByOrderHeader header = db.PD_ConfirmNgByOrderHeader.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
                if (header.Status != 1 && header.Status != 2)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : สถานะการทำงานไม่อยู่ในขั้นตอน Import รายการได้ !!");
                }

                if (db.PD_ConfirmNgByOrderDetail.Where(x=>x.PD_ConfirmNgByOrderHeaderId == Id).Count() > 0)
                {
                    var removeList = db.PD_ConfirmNgByOrderDetail.Where(x => x.PD_ConfirmNgByOrderHeaderId == Id);
                    db.PD_ConfirmNgByOrderDetail.RemoveRange(removeList);
                    db.SaveChanges();
                }

                header.Status = 1;
                db.PD_ConfirmNgByOrderHeader.Update(header);
                db.PD_ConfirmNgByOrderDetail.AddRange(listConfirmNgByOrderDetail);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_Doc_ConfirmNgByOrderHeader(Id,2));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpDelete("Import_Remove")] 
        public IActionResult Import_Remove(Int64 Id)
        {
            try
            {
                if (Id == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : ระบุ Id ที่ต้องการลบImport !!");
                }
                PD_ConfirmNgByOrderHeader header = db.PD_ConfirmNgByOrderHeader.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
                if ( header.Status != 1 && header.Status != 2 )
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : สถานะการทำงานไม่อยู่ในขั้นตอนการลบ Import รายการได้ !!");
                }

                if (db.PD_ConfirmNgByOrderDetail.Where(x => x.PD_ConfirmNgByOrderHeaderId == Id).Count() > 0)
                {
                    var removeList = db.PD_ConfirmNgByOrderDetail.Where(x => x.PD_ConfirmNgByOrderHeaderId == Id);
                    db.PD_ConfirmNgByOrderDetail.RemoveRange(removeList);
                    db.SaveChanges();
                }

                header.Status = 1;
                header.CalDate = null;
                header.MoveDate = null;
                header.MoveConfirmationID = null;
                header.CompleteDate = null;
                db.PD_ConfirmNgByOrderHeader.Update(header);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_Doc_ConfirmNgByOrderHeader(Id,2));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Cal_ReserveLot")]//Prod
        public IActionResult Cal_ReserveLot(Int64 Id)
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                httpClient.Timeout = TimeSpan.FromMinutes(180);

                if (Id == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : ระบุ Id ที่ต้องการคำนวน !!");
                }

                PD_ConfirmNgByOrderHeader header = db.PD_ConfirmNgByOrderHeader.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
                if (header.Status != 1 && header.Status != 2)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : สถานะการทำงานไม่อยู่ในขั้นตอน Cal รายการได้ !!" );
                }

                #region Clear Data
                if (db.PD_ConfirmNgByOrderReserveLot.Where(x => x.PD_ConfirmNgByOrderDetail.PD_ConfirmNgByOrderHeaderId == Id).Count() > 0)
                {
                    var removeList = db.PD_ConfirmNgByOrderReserveLot.Where(x => x.PD_ConfirmNgByOrderDetail.PD_ConfirmNgByOrderHeaderId == Id);
                    db.PD_ConfirmNgByOrderReserveLot.RemoveRange(removeList);
                    db.SaveChanges();
                }
                #endregion

                var listConfirmNgByOrderDetail = db.PD_ConfirmNgByOrderDetail.Where(x => x.PD_ConfirmNgByOrderHeaderId == Id).Select(x=>x).OrderBy(x=>x.ProductionOrderID).ThenBy(x=>x.ProductionTaskID).ThenBy(x=>x.OperationID).ThenBy(x=>x.ActivityID).ThenBy(x=>x.LineItemGroupID).ThenBy(x=>x.ProcessedBy).ToList();
                #region Stock Onhand
                string Location = header.Section == "SM" ? "(CLOG_AREA_UUID eq 'TLP1-FG/WH03-COMMON-AREA') and (CIML_UUID eq 'WH03')" : "(CLOG_AREA_UUID eq 'TLP1-FG/WH04-COMMON-AREA') and (CIML_UUID eq 'WH04')";
                List<clsStockOverview> stock = fnDataSap.StockOverview("Prod", Location).ToList();
                var stockOnhand = (from x in stock
                                   select new
                                   {
                                       MaterialID = x.MaterialID,
                                       MaterialName = x.MaterialName,
                                       CategoryID = x.CategoryID,
                                       CategoryName = x.CategoryName,
                                       IdentifiedStockD = x.IdentifiedStockD,
                                       LogisticsAreaID = x.LogisticsAreaID,
                                       OnHand = Convert.ToDecimal(x.OnHand),
                                       OnHand_Uom = x.OnHand_Uom,
                                   
                                   }).Where(x => !(x.OnHand_Uom == "Piece" && x.OnHand < 1)).ToList();
                #endregion

                //List<PD_ConfirmNgByOrderReserveLot> reserve = new List<PD_ConfirmNgByOrderReserveLot>();

                var unit = db.DUMPDATA_SAP_MaterialDatas.Select(x => new { x.ProductId, x.UnitCode }).ToList();

                foreach (var item in listConfirmNgByOrderDetail)
                {
                    var balanceQty = item.ScarpQty;
                    var reserveLot = db.PD_ConfirmNgByOrderReserveLot.Where(x=> x.PD_ConfirmNgByOrderDetail.PD_ConfirmNgByOrderHeaderId == Id && x.PD_ConfirmNgByOrderDetail.ProductID == item.ProductID).Select(x=>x).ToList();
                    var balanceTempStock = (from x in stockOnhand
                                            where x.MaterialID == item.ProductID
                                            orderby x.IdentifiedStockD
                                            select new
                                            {
                                                IdentifiedStockD = x.IdentifiedStockD,
                                                LogisticsAreaID = x.LogisticsAreaID,
                                                OnHand = x.OnHand,
                                                Useed = reserveLot.Where(y=>y.IdentifiedStockID == x.IdentifiedStockD).Sum(y=>y.ReserveQty),
                                                Balance = (x.OnHand - reserveLot.Where(y => y.IdentifiedStockID == x.IdentifiedStockD).Sum(y => y.ReserveQty))
                                            }).Where(x=>x.Balance > 0).ToList();

                    List<PD_ConfirmNgByOrderReserveLot> tempReserve = new List<PD_ConfirmNgByOrderReserveLot>();

                    foreach (var lot in balanceTempStock)
                    {
                        PD_ConfirmNgByOrderReserveLot addReserve = new PD_ConfirmNgByOrderReserveLot();
                        addReserve.PD_ConfirmNgByOrderDetailId = item.Id;
                        addReserve.IdentifiedStockID = lot.IdentifiedStockD;
                        addReserve.SourceLogisticsAreaID = lot.LogisticsAreaID;

                        string unitId = unit.Where(x => x.ProductId == item.ProductID).Select(x => x.UnitCode).FirstOrDefault();
                        if (unitId ==null)
                        {
                            Response.StatusCode = StatusCodes.Status400BadRequest;
                            return new JsonResult("Warning : " + item.ProductName + " = ไม่พบ Unit Code !!");
                        }
                        addReserve.UnitCode = unitId;

                        if (balanceQty <= lot.Balance)
                        {
                            addReserve.ReserveQty = balanceQty;
                        }
                        else
                        {
                            addReserve.ReserveQty = lot.Balance;
                        }

                        balanceQty = (balanceQty - addReserve.ReserveQty);

                        if (addReserve.ReserveQty > 0)
                        {                         
                            tempReserve.Add(addReserve);
                        }                        
                    }

                    if (item.ScarpQty == tempReserve.Sum(x=>x.ReserveQty))
                    {
                        //reserve.AddRange(tempReserve);
                        db.PD_ConfirmNgByOrderReserveLot.AddRange(tempReserve);
                        db.SaveChanges();
                    }

                }

                header.Status = 2;
                header.CalDate = DateTime.Now;
                db.PD_ConfirmNgByOrderHeader.Update(header);


                List<PD_ConfirmNgByOrderDetail> detail = new List<PD_ConfirmNgByOrderDetail>();
                detail.AddRange(db.PD_ConfirmNgByOrderDetail.Where(x => x.PD_ConfirmNgByOrderHeaderId == Id));
                foreach (var item in detail)
                {
                    if (item.PD_ConfirmNgByOrderReserveLots.Sum(x=>x.ReserveQty) > 0)
                    {
                        item.ErrorMessage = null;
                        item.Complete = false;
                    }
                    else
                    { 
                        item.ErrorMessage = "Not Reserve Lots !!";
                        item.Complete = true;
                    }                    
                }

                db.PD_ConfirmNgByOrderDetail.UpdateRange(detail);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                //return new JsonResult(Get_Doc_ConfirmNgByOrderHeader(Id,3));
                return new JsonResult(null);
            }
            catch (Exception ex)
            {
                var removeList = db.PD_ConfirmNgByOrderReserveLot.Where(x => x.PD_ConfirmNgByOrderDetail.PD_ConfirmNgByOrderHeaderId == Id);
                db.PD_ConfirmNgByOrderReserveLot.RemoveRange(removeList);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("Get_Cal_Report")]
        public IActionResult Get_Cal_Report(Int64 Id)
        {
            try
            {
                if (Id == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : ระบุ Id ที่ต้องการค้นหา !!");
                }

                var detail = db.PD_ConfirmNgByOrderDetail.Where(x => x.PD_ConfirmNgByOrderHeaderId == Id)
                            .Select(x => new { ProductionOrderID = x.ProductionOrderID , ScarpQty = x.ScarpQty , ReserveQty = x.PD_ConfirmNgByOrderReserveLots.Sum(y=>y.ReserveQty) }).OrderBy(x=>x.ProductionOrderID).ToList();

                var TotalOrder = detail.GroupBy(x => x.ProductionOrderID).Select(x => x.Key).Count();

                var Data = detail.GroupBy(x => x.ProductionOrderID).Select(x => new
                {
                    ProductionOrderID = x.Key,
                    Total = x.Sum(y => y.ScarpQty),
                    Reserve = x.Sum(y => y.ReserveQty),
                    Percent = ((x.Sum(y => y.ReserveQty) / x.Sum(y => y.ScarpQty)) * 100)
                }).ToList();

                var Pie = new { Total = detail.Sum(x=>x.ScarpQty) , Reserve = detail.Sum(x=>x.ReserveQty) };

                var xBar = new 
                { 
                    xContent = "จำนวน Production Order ทั้งหมด : " + TotalOrder + " Order",
                    xPer100_91 = Data.Where(x=>x.Percent > 90 && x.Percent <= 100).Count(),
                    xPer90_81 = Data.Where(x => x.Percent > 80 && x.Percent <= 90).Count(),
                    xPer80_71 = Data.Where(x => x.Percent > 70 && x.Percent <= 80).Count(),
                    xPer70_61 = Data.Where(x => x.Percent > 60 && x.Percent <= 70).Count(),
                    xPer60_51 = Data.Where(x => x.Percent > 50 && x.Percent <= 60).Count(),
                    xPerLess50 = Data.Where(x => x.Percent <= 50).Count(),
                };

                var report = new
                {
                    Pie = Pie,
                    xBar = xBar,
                    Data = Data
                };

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(report);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Move_ReserveLot")]//Prod
        public IActionResult Move_ReserveLot(Int64 Id)
        {
            try
            {
                if (Id == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : ระบุ Id ที่ต้องการ Move Location !!");
                }

                PD_ConfirmNgByOrderHeader header = db.PD_ConfirmNgByOrderHeader.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
                if (header.Status != 2)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : สถานะการทำงานไม่อยู่ในขั้นตอน Move Location รายการได้ !!");
                }

                string SourceLogisticsAreaID = header.Section == "SM" ? "WH03-TEMP" : "WH04-TEMP";

                DateTime nowUTC = DateTime.Now.AddHours(-7);
                string strNow = nowUTC.Year.ToString() + "-" + nowUTC.Month.ToString().PadLeft(2, '0') + "-" + nowUTC.Day.ToString().PadLeft(2, '0')
                                      + "T" + nowUTC.Hour.ToString().PadLeft(2, '0') + ":" + nowUTC.Minute.ToString().PadLeft(2, '0') + ":" + nowUTC.Second.ToString().PadLeft(2, '0');

                #region เช็คยอดจองเกินยอด Scarp
                var chkOverCal = db.PD_ConfirmNgByOrderDetail
                                 .Where(x => x.PD_ConfirmNgByOrderHeaderId == Id)
                                 .Select(x =>
                                 new {
                                     Id = x.Id,
                                     Scarp = x.ScarpQty,
                                     Reserve = x.PD_ConfirmNgByOrderReserveLots.Sum(y=>y.ReserveQty)
                                }).Where(z => z.Reserve > z.Scarp).Count();
                if (chkOverCal > 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ตรวจพบรายการ ยอดจองเกินยอดที่ลงบันทึก Scarp !!" + Environment.NewLine + "ให้ย้อนกลับไปคำนวนรายการใหม่");
                }
                #endregion

                var reserveLot = db.PD_ConfirmNgByOrderReserveLot
                                 .Where(x => x.PD_ConfirmNgByOrderDetail.PD_ConfirmNgByOrderHeaderId == Id)
                                 .GroupBy(x=> new { x.PD_ConfirmNgByOrderDetail.ProductID , x.IdentifiedStockID , x.SourceLogisticsAreaID ,x.UnitCode })
                                 .Select(x => 
                                 new {
                                        ProductID = x.Key.ProductID,
                                        IdentifiedStockID = x.Key.IdentifiedStockID ,
                                        SourceLogisticsAreaID = x.Key.SourceLogisticsAreaID,
                                        UnitCode = x.Key.UnitCode,
                                        ReserveQty = x.Sum(y=>y.ReserveQty)
                                 }).ToList();

                if (reserveLot.Count == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : ไม่มีการคำนวนจอง Lot ไว้ !!");
                }

                string strXmlDetail = "";

                int ExternalItemID = 10000;
                foreach (var item in reserveLot)
                {
                    ExternalItemID = ExternalItemID + 1;
                    string loopXmlDetail = "";
                    loopXmlDetail = "   	    <InventoryChangeItemGoodsMovement>\r\n";
                    loopXmlDetail = loopXmlDetail + "                       <ExternalItemID>" + ExternalItemID + "</ExternalItemID>\r\n";
                    loopXmlDetail = loopXmlDetail + "                       <MaterialInternalID>" + item.ProductID + "</MaterialInternalID>\r\n";
                    loopXmlDetail = loopXmlDetail + "                       <OwnerPartyInternalID>TLP1</OwnerPartyInternalID>\r\n";
                    loopXmlDetail = loopXmlDetail + "                       <InventoryRestrictedUseIndicator>false</InventoryRestrictedUseIndicator>\r\n";
                    loopXmlDetail = loopXmlDetail + "                       <InventoryStockStatusCode></InventoryStockStatusCode>\r\n";
                    loopXmlDetail = loopXmlDetail + "                       <IdentifiedStockID>" + item.IdentifiedStockID + "</IdentifiedStockID>\r\n";
                    loopXmlDetail = loopXmlDetail + "                       <SourceLogisticsAreaID>" + item.SourceLogisticsAreaID + "</SourceLogisticsAreaID>\r\n";
                    loopXmlDetail = loopXmlDetail + "                       <TargetLogisticsAreaID>" + SourceLogisticsAreaID + "</TargetLogisticsAreaID>\r\n";
                    loopXmlDetail = loopXmlDetail + "                       <InventoryItemChangeQuantity>\r\n";
                    loopXmlDetail = loopXmlDetail + "                           <Quantity unitCode=\"" + item.UnitCode  +"\">"+ item.ReserveQty +"</Quantity>\r\n";
                    loopXmlDetail = loopXmlDetail + "                           <QuantityTypeCode>" + item.UnitCode + "</QuantityTypeCode>\r\n";
                    loopXmlDetail = loopXmlDetail + "                       </InventoryItemChangeQuantity>\r\n";
                    loopXmlDetail = loopXmlDetail + "   	    </InventoryChangeItemGoodsMovement>\r\n";

                    strXmlDetail = strXmlDetail + loopXmlDetail;
                }

                string strXmlHeader = "";
                strXmlHeader = "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:glob=\"http://sap.com/xi/SAPGlobal20/Global\" xmlns:a3y=\"http://sap.com/xi/AP/CustomerExtension/BYD/A3YVU\">\r\n";
                strXmlHeader = strXmlHeader + "    <soapenv:Header/>\r\n";
                strXmlHeader = strXmlHeader + "    <soapenv:Body>\r\n";
                strXmlHeader = strXmlHeader + "        <glob:GoodsAndActivityConfirmationGoodsMovement>\r\n";
                strXmlHeader = strXmlHeader + "             <GoodsAndActivityConfirmation>\r\n";
                strXmlHeader = strXmlHeader + "                 <ExternalID>" + "MoveForNG-" + Id.ToString() + "</ExternalID>\r\n";
                strXmlHeader = strXmlHeader + "                 <SiteID>TLP1-FG</SiteID>\r\n";
                strXmlHeader = strXmlHeader + "                 <TransactionDateTime timeZoneCode=\"UTC\">" + strNow + ".000Z</TransactionDateTime>\r\n";

                strXmlHeader = strXmlHeader + strXmlDetail;

                strXmlHeader = strXmlHeader + "             </GoodsAndActivityConfirmation>\r\n";
                strXmlHeader = strXmlHeader + "        </glob:GoodsAndActivityConfirmationGoodsMovement>\r\n";
                strXmlHeader = strXmlHeader + "    </soapenv:Body>\r\n";
                strXmlHeader = strXmlHeader + "</soapenv:Envelope>";

                sapReturnMessageWebAPI msgWebAPI = fnDataSap.Post_GoodMovement("ProdService", strXmlHeader);

                if (msgWebAPI.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    Response.StatusCode = StatusCodes.Status500InternalServerError;
                    return new JsonResult(msgWebAPI.Message);
                }

                header.Status = 3;
                header.MoveDate = DateTime.Now;
                header.MoveConfirmationID = Convert.ToInt64(msgWebAPI.GACID);
                db.PD_ConfirmNgByOrderHeader.Update(header);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_Doc_ConfirmNgByOrderHeader(Id,5));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut("Change_Status_ReserveLot")]
        public IActionResult Change_Status_ReserveLot(Int64 Id)
        {
            try
            {
                if (Id == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : ระบุ Id ที่ต้องการเปลี่ยนสถานะ !!");
                }
                PD_ConfirmNgByOrderHeader header = db.PD_ConfirmNgByOrderHeader.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
                if (header.Status != 3)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : สถานะการทำงานไม่อยู่ในขั้นตอนการเปลี่ยนสถานะ รายการได้ !!");
                }

                header.Status = 4;
                db.PD_ConfirmNgByOrderHeader.Update(header);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_Doc_ConfirmNgByOrderHeader(Id, 6));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        private IEnumerable<object> Get_Doc_ConfirmNgByOrderHeader(Int64 Id,int Tab)
        {
            try
            {

                if (Id == 0)
                {
                    return null;
                }

                if (Tab == 1)
                {
                    var data = (from x in db.PD_ConfirmNgByOrderHeader
                                where x.Id == Id
                                select new
                                {
                                    Id = x.Id,
                                    DocumentName = x.DocumentName,
                                    NgStatrDate = x.NgStatrDate,
                                    NgEndDate = x.NgEndDate,
                                    Section = x.Section,
                                    ImportStatusName = (x.PD_ConfirmNgByOrderDetails.Count > 0 ? "มีรายการ Import" : "Not Found"),
                                    ImportCount = x.PD_ConfirmNgByOrderDetails.Count,
                                    CalDate = x.CalDate,
                                    MoveDate = x.MoveDate,
                                    MoveConfirmationID = x.MoveConfirmationID,
                                    CompleteDate = x.CompleteDate,
                                    StatusCode = x.Status,
                                    StatusName = (x.Status == 0 ? "Cancel" :
                                                  x.Status == 1 ? "Create" :
                                                  x.Status == 2 ? "Cal" :
                                                  x.Status == 3 ? "Move" :
                                                  x.Status == 4 ? "กำลังทำรายการตัด NG ตาม Order" :
                                                  x.Status == 5 ? "Finish But Some Record Are Wrong" :
                                                  x.Status == 6 ? "Complete" : ""),
                                    CreateDate = x.CreateDate,
                                    PD_ConfirmNgByOrderDetail = x.PD_ConfirmNgByOrderDetails.ToList()
                                }).ToList();
                    return data;
                } // Tab 1 : ข้อมูลเอกสาร
                else if (Tab == 2)
                {
                    var data = (from x in db.PD_ConfirmNgByOrderDetail
                                where x.PD_ConfirmNgByOrderHeaderId == Id
                                orderby x.ReffShopFloorID
                                select new
                                {
                                    ReffShopFloorID = x.ReffShopFloorID,
                                    ProductionOrderID = x.ProductionOrderID,
                                    ProductionTaskID = x.ProductionTaskID,
                                    OperationID = x.OperationID,
                                    ActivityID = x.ActivityID,
                                    LineItemGroupID = x.LineItemGroupID,
                                    ProductID = x.ProductID,
                                    ProductName = x.ProductName,
                                    ScarpQty = x.ScarpQty,
                                    ProcessedBy = x.ProcessedBy       
                                }).ToList();
                    return data;
                } // Tab 2 : ข้อมูลรายการ Import
                else if (Tab == 3)
                {
                    var data = (from x in db.PD_ConfirmNgByOrderDetail
                                where x.PD_ConfirmNgByOrderHeaderId == Id
                                orderby x.ReffShopFloorID
                                select new
                                {
                                    ReffShopFloorID = x.ReffShopFloorID,
                                    ProductionOrderID = x.ProductionOrderID,
                                    ProductionTaskID = x.ProductionTaskID,
                                    OperationID = x.OperationID,
                                    ActivityID = x.ActivityID,
                                    LineItemGroupID = x.LineItemGroupID,
                                    ProductID = x.ProductID,
                                    ProductName = x.ProductName,
                                    ScarpQty = x.ScarpQty,
                                    ReserveLotQty = x.PD_ConfirmNgByOrderReserveLots.Sum(y=>y.ReserveQty),
                                    ProcessedBy = x.ProcessedBy,
                                    ReserveLot = (from y in x.PD_ConfirmNgByOrderReserveLots
                                                  select new
                                                  {
                                                      IdentifiedStockID = y.IdentifiedStockID,
                                                      SourceLogisticsAreaID = y.SourceLogisticsAreaID,
                                                      UnitCode = y.UnitCode,
                                                      ReserveQty = y.ReserveQty
                                                  })
                                }).ToList();
                    return data;
                } // Tab 3 : ข้อมูลรายการ คำนวนจอง Lot
                else if (Tab == 4)
                {
                    return null;
                } // Tab 4 : ใช้ API : Get_Cal_Report
                else if (Tab == 5)
                {
                    var data = db.PD_ConfirmNgByOrderHeader.Where(x => x.Id == Id).Select(x => new { MoveConfirmationID = x.MoveConfirmationID, MoveDate = x.MoveDate }).ToList();
                    return data;
                } // Tab 5 : ข้อมูล Confirmation ID ที่ทำ Movement
                else if (Tab == 6)
                {
                    var data = (from x in db.PD_ConfirmNgByOrderHeader
                                where x.Id == Id
                                select new
                                {
                                    Status = x.Status,
                                    ProgressRows = x.PD_ConfirmNgByOrderDetails.Where(y => y.Complete == true).Count().ToString() 
                                                   + "/" +  x.PD_ConfirmNgByOrderDetails.Count().ToString(),
                                    ProgressPercent = (Convert.ToDecimal(x.PD_ConfirmNgByOrderDetails.Where(y => y.Complete == true).Count()) / Convert.ToDecimal(x.PD_ConfirmNgByOrderDetails.Count())) * Convert.ToDecimal(100.00),                                    
                                    PD_ConfirmNgByOrderDetails = (from y in x.PD_ConfirmNgByOrderDetails
                                                                  orderby y.ReffShopFloorID
                                                                  select new
                                                                  {
                                                                      ReffShopFloorID = y.ReffShopFloorID,
                                                                      ProductionOrderID = y.ProductionOrderID,
                                                                      ProductionTaskID = y.ProductionTaskID,
                                                                      OperationID = y.OperationID,
                                                                      ActivityID = y.ActivityID,
                                                                      LineItemGroupID = y.LineItemGroupID,
                                                                      ProductID = y.ProductID,
                                                                      ProductName = y.ProductName,
                                                                      ScarpQty = y.ScarpQty,
                                                                      ReserveQty = y.PD_ConfirmNgByOrderReserveLots.Sum(z => z.ReserveQty),
                                                                      CompleteStep_1 = y.CompleteStep_1,
                                                                      CompleteStep_2 = y.CompleteStep_2,
                                                                      CompleteStep_3 = y.CompleteStep_3,
                                                                      CompleteStep_4 = y.CompleteStep_4,
                                                                      CompleteStep_5 = y.CompleteStep_5,
                                                                      CompleteStep_6 = y.CompleteStep_6,
                                                                      Complete = y.Complete,
                                                                      ErrorStep = y.ErrorStep,
                                                                      ErrorMessage = y.ErrorMessage,
                                                                      LastXmlText = y.LastXmlText
                                                                  })
                                }).ToList();
                    return data;
                } // Tab 6 : หน้า Progress การตัด Make
                else if (Tab == 7)
                {
                    var data = (from x in db.PD_ConfirmNgByOrderHeader
                                where x.Id == Id && x.Status == 6
                                select new
                                {
                                    DocId = x.DocId,
                                    DocumentName = x.DocumentName,
                                    Section = x.Section,
                                    CreateDate = x.CreateDate,
                                    NgStartDate = x.NgStatrDate,
                                    NgEndDate = x.NgEndDate,
                                    CalDate = x.CalDate,
                                    MoveDate = x.MoveDate,
                                    MoveConfirmationID = x.MoveConfirmationID,
                                    CompleteDate = x.CompleteDate,
                                    ConfirmNgByOrderDetail = (from y in x.PD_ConfirmNgByOrderDetails
                                                              orderby y.ReffShopFloorID
                                                              select new
                                                              {
                                                                  ReffShopFloorID = y.ReffShopFloorID,
                                                                  ProductionOrderID = y.ProductionOrderID,
                                                                  ProductionTaskID = y.ProductionTaskID,
                                                                  OperationID = y.OperationID,
                                                                  ActivityID = y.ActivityID,
                                                                  LineItemGroupID = y.LineItemGroupID,
                                                                  ProductID = y.ProductID,
                                                                  ProductName = y.ProductName,
                                                                  ScarpQty = y.ScarpQty,
                                                                  ReserveLotQty = y.PD_ConfirmNgByOrderReserveLots.Sum(z => z.ReserveQty),
                                                                  DiiffQty = (y.ScarpQty - y.PD_ConfirmNgByOrderReserveLots.Sum(z => z.ReserveQty)),
                                                                  ProcessedBy = y.ProcessedBy,
                                                                  Complete = y.Complete,
                                                                  ErrorStep = y.ErrorStep,
                                                                  ErrorMessage = y.ErrorMessage
                                                              })
                                }).ToList();
                    return data;
                } // Tab 7 : สรุปการตัด Make และยอดที่ตัดไม่ได้
                else if (Tab == 8)
                {
                    var header = db.PD_ConfirmNgByOrderHeader.Where(x => x.Id == Id && x.Status == 6).Select(x=>x.Id).FirstOrDefault();
                    if (header != Id)
                    {
                        return null;
                    }

                    var valu = fnDataSap.Get_MaterialPrice("Prod");

                    var mat = (from x in db.PD_ConfirmNgByOrderDetail
                               where x.PD_ConfirmNgByOrderHeaderId == Id
                               select new
                               {
                                   ProductID = x.ProductID,  
                                   ScarpQty = x.ScarpQty,
                                   ReserveLotQty = x.PD_ConfirmNgByOrderReserveLots.Sum(z => z.ReserveQty),
                                   DiiffQty = (x.ScarpQty - x.PD_ConfirmNgByOrderReserveLots.Sum(z => z.ReserveQty))
                               }).ToList();

                    var catValue = (from x in mat
                                    join y in valu on x.ProductID equals y.ProductId into y1
                                    from yy in y1.DefaultIfEmpty()
                                    select new
                                    {
                                        Category = (yy == null ? "" : yy.Category),
                                        ScarpQty = x.ScarpQty,
                                        ScarpValu = (x.ScarpQty * (yy == null ? 0 : yy.Price)),
                                        ReserveLotQty = x.ReserveLotQty,
                                        ReserveLotValu = (x.ReserveLotQty * (yy == null ? 0 : yy.Price)),
                                        DiiffQty = x.DiiffQty,
                                        DiiffValu = (x.DiiffQty * (yy == null ? 0 : yy.Price)),
                                    }).GroupBy(x=>x.Category)
                                    .OrderBy(x=>x.Key)
                                    .Select(x => new 
                                    { 
                                        Category = x.Key,
                                        ScarpQty = x.Sum(y=>y.ScarpQty),
                                        ScarpValu = x.Sum(y => y.ScarpValu),
                                        ReserveLotQty = x.Sum(y => y.ReserveLotQty),
                                        ReserveLotValu = x.Sum(y => y.ReserveLotValu),
                                        DiiffQty = x.Sum(y => y.DiiffQty),
                                        DiiffValu = x.Sum(y => y.DiiffValu),
                                    }).ToList();

                    //var test = (from x in mat
                    //            join y in valu on x.ProductID equals y.ProductId into y1
                    //            from yy in y1.DefaultIfEmpty()
                    //            select new
                    //            {
                    //                ProductID = x.ProductID,
                    //                Category = (yy == null ? "" : yy.Category),
                    //                ScarpQty = x.ScarpQty,
                    //                ScarpValu = (x.ScarpQty * (yy == null ? 0 : yy.Price)),
                    //                ReserveLotQty = x.ReserveLotQty,
                    //                ReserveLotValu = (x.ReserveLotQty * (yy == null ? 0 : yy.Price)),
                    //                DiiffQty = x.DiiffQty,
                    //                DiiffValu = (x.DiiffQty * (yy == null ? 0 : yy.Price)),
                    //            }).ToList();

                    //return test.Where(x=>x.Category == "");

                    var data = (from x in db.PD_ConfirmNgByOrderHeader
                                where x.Id == Id && x.Status == 6
                                select new
                                {
                                    DocId = x.DocId,
                                    DocumentName = x.DocumentName,
                                    Section = x.Section,
                                    CreateDate = x.CreateDate,
                                    NgStartDate = x.NgStatrDate,
                                    NgEndDate = x.NgEndDate,
                                    CalDate = x.CalDate,
                                    MoveDate = x.MoveDate,
                                    MoveConfirmationID = x.MoveConfirmationID,
                                    CompleteDate = x.CompleteDate,
                                    Total_TransDetail = x.PD_ConfirmNgByOrderDetails.Count(),
                                    FullReserve_TransDetail = x.PD_ConfirmNgByOrderDetails.Where(y => y.ScarpQty == y.PD_ConfirmNgByOrderReserveLots.Sum(z => z.ReserveQty)).Count(),
                                    NotFullReserve_TransDetail = x.PD_ConfirmNgByOrderDetails.Where(y => y.ScarpQty > y.PD_ConfirmNgByOrderReserveLots.Sum(z => z.ReserveQty)).Count(),
                                    GetValuationDate = DateTime.Now,
                                    CatagoryValu = catValue,
                                    ConfirmNgByOrderDetail = (from y in x.PD_ConfirmNgByOrderDetails
                                                              orderby y.ReffShopFloorID
                                                              select new
                                                              {
                                                                  ReffShopFloorID = y.ReffShopFloorID,
                                                                  ProductionOrderID = y.ProductionOrderID,
                                                                  ProductID = y.ProductID,
                                                                  ProductName = y.ProductName,
                                                                  ScarpQty = y.ScarpQty,
                                                                  ReserveLotQty = y.PD_ConfirmNgByOrderReserveLots.Sum(z => z.ReserveQty),
                                                                  DiiffQty = (y.ScarpQty - y.PD_ConfirmNgByOrderReserveLots.Sum(z => z.ReserveQty)),
                                                                  ProcessedBy = y.ProcessedBy
                                                              })
                                }).ToList();
                    return data;
                } // Tab 8 : ใบปะหน้าและสรุป
                else
                {
                    return null;
                }
            }
            catch (Exception)
            {
                return null;
                throw;
            }
        }

        ////////////////////  ทำงาน Back End  ////////////////////    
        [HttpGet("Queue_Check_Make_ReserveLot")]
        public Int64 Queue_Check_Make_ReserveLot()
        {
            try
            {
                Int64 Id = db.PD_ConfirmNgByOrderHeader.Where(x => x.Status == 4).Select(x => x.Id).FirstOrDefault();

                Response.StatusCode = StatusCodes.Status200OK;
                return (Id == null ? 0 : Id);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return 0;
            }
        }
        
        public class MaterialInputConfirm
        {
            public string OperationUUID { get; set; }
            public string ActivityID { get; set; }
            public string ActivityUUID { get; set; }
            public string MaterialInputUUID { get; set; }
            public string SourceLogisticsAreaID { get; set; }
            public string IdentifiedStockID { get; set; }
            public string UnitCode { get; set; }
            public decimal ReserveQty { get; set; }
        }
        
        [HttpPost("Make_ReserveLot")]//Prod
        public IActionResult Make_ReserveLot(Int64 Id)
        {
            if (Id == 0)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult("Warning : ระบุ Id ที่ต้องการ Move Location !!");
            }
            PD_ConfirmNgByOrderHeader header = db.PD_ConfirmNgByOrderHeader.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
            if (header.Status != 4)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult("Warning : สถานะการทำงานไม่อยู่ในขั้นตอน Make รายการได้ !!");
            }
            else
            {
                header.Status = 4;
                db.PD_ConfirmNgByOrderHeader.Update(header);
                db.SaveChanges();
            }

            try
            {
                DateTime startNow = DateTime.Now;
                string SourceLogisticsAreaID = header.Section == "SM" ? "WH03-TEMP" : "WH04-TEMP";

                #region Group Data
                var groupDetail = db.PD_ConfirmNgByOrderDetail
                                .Where(x => x.PD_ConfirmNgByOrderHeaderId == Id && x.ScarpQty > 0 && (x.ErrorStep == false && x.Complete == false))
                                .GroupBy(x => new { x.ProductionOrderID, x.ProductionTaskID, x.OperationID, x.ActivityID, x.ProcessedBy })
                                .Select(x => new
                                {
                                    Key = (x.Key.ProductionOrderID.ToString() +"|"+ x.Key.ProductionTaskID.ToString() + "|" + x.Key.OperationID + "|" + x.Key.ActivityID + "|" + x.Key.ProcessedBy),
                                    ProductionOrderID = x.Key.ProductionOrderID,
                                    ProductionTaskID = x.Key.ProductionTaskID,
                                    OperationID = x.Key.OperationID,
                                    ActivityID = x.Key.ActivityID,
                                    ProcessedBy = x.Key.ProcessedBy                               
                                }).ToList();

                var groupReserveLot = db.PD_ConfirmNgByOrderReserveLot
                                            .Where(x => x.PD_ConfirmNgByOrderDetail.PD_ConfirmNgByOrderHeaderId == Id && x.ReserveQty > 0)
                                            .GroupBy(x => new 
                                            {
                                                x.PD_ConfirmNgByOrderDetail.ProductionOrderID,
                                                x.PD_ConfirmNgByOrderDetail.ProductionTaskID,
                                                x.PD_ConfirmNgByOrderDetail.OperationID,
                                                x.PD_ConfirmNgByOrderDetail.ActivityID,
                                                x.PD_ConfirmNgByOrderDetail.ProcessedBy,
                                                x.PD_ConfirmNgByOrderDetail.ProductID, 
                                                x.IdentifiedStockID,
                                                x.UnitCode                                             
                                            })
                                            .Select(x =>
                                            new
                                            {
                                                Key = (x.Key.ProductionOrderID.ToString() + "|" + x.Key.ProductionTaskID.ToString() + "|" + x.Key.OperationID + "|" + x.Key.ActivityID + "|" + x.Key.ProcessedBy),
                                                ProductID = x.Key.ProductID,
                                                IdentifiedStockID = x.Key.IdentifiedStockID,                                            
                                                UnitCode = x.Key.UnitCode,
                                                ReserveQty = x.Sum(y=>y.ReserveQty)
                                            }).ToList();

                var preData = groupDetail.Select(x => new
                {
                    Key = x.Key,
                    ProductionOrderID = x.ProductionOrderID,
                    ProductionTaskID = x.ProductionTaskID,
                    OperationID = x.OperationID,
                    ActivityID = x.ActivityID,
                    ProcessedBy = x.ProcessedBy,
                    ReserveLot = groupReserveLot.Where(y=>y.Key == x.Key).Select(x=>x).ToList()
                }).ToList();

                #endregion

                DateTime nowUTC = DateTime.Now.AddHours(-7);
                string strNow = nowUTC.Year.ToString() + "-" + nowUTC.Month.ToString().PadLeft(2, '0') + "-" + nowUTC.Day.ToString().PadLeft(2, '0')
                                      + "T" + nowUTC.Hour.ToString().PadLeft(2, '0') + ":" + nowUTC.Minute.ToString().PadLeft(2, '0') + ":" + nowUTC.Second.ToString().PadLeft(2, '0');                

                foreach (var grp in preData.Where(x => x.ReserveLot.Sum(y=>y.ReserveQty) > 0))
                {
                    string ProductionLotID = "";
                    string ProductionLotUUID = "";
                    string ProductionOrderID = "";
                    string ProductionOrderUUID = "";
                    string ConfirmationGroupUUID = "";
                    string ProcessingStatusCode = "";
                    string ProducionTaskUUID = "";
                    string OperationUUID = "";

                    #region Step 1 Query

                    #region textXml - Step 1 Query
                    string Step_1_textXml = "";
                    Step_1_textXml = "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:glob=\"http://sap.com/xi/SAPGlobal20/Global\">\r\n";
                    Step_1_textXml = Step_1_textXml + "<soapenv:Header/>\r\n";
                    Step_1_textXml = Step_1_textXml + "<soapenv:Body>\r\n";
                    Step_1_textXml = Step_1_textXml + "<glob:ProductionLotByElementsQuery_sync>\r\n";
                    Step_1_textXml = Step_1_textXml + "<ProductionLotSelectionByElements>\r\n";
                    Step_1_textXml = Step_1_textXml + "<SelectionByProductionOrderID>\r\n";
                    Step_1_textXml = Step_1_textXml + "<InclusionExclusionCode>I</InclusionExclusionCode>\r\n";
                    Step_1_textXml = Step_1_textXml + "<IntervalBoundaryTypeCode>1</IntervalBoundaryTypeCode>\r\n";
                    Step_1_textXml = Step_1_textXml + "<LowerBoundaryProductionOrderID>" + grp.ProductionOrderID + "</LowerBoundaryProductionOrderID>\r\n";
                    Step_1_textXml = Step_1_textXml + "</SelectionByProductionOrderID>\r\n";
                    Step_1_textXml = Step_1_textXml + "</ProductionLotSelectionByElements>\r\n";
                    Step_1_textXml = Step_1_textXml + "<ProcessingConditions>\r\n";
                    Step_1_textXml = Step_1_textXml + "<QueryHitsMaximumNumberValue>1000</QueryHitsMaximumNumberValue>\r\n";
                    Step_1_textXml = Step_1_textXml + "<QueryHitsUnlimitedIndicator>false</QueryHitsUnlimitedIndicator>\r\n";
                    Step_1_textXml = Step_1_textXml + "</ProcessingConditions>\r\n";
                    Step_1_textXml = Step_1_textXml + "</glob:ProductionLotByElementsQuery_sync>\r\n";
                    Step_1_textXml = Step_1_textXml + "</soapenv:Body>\r\n";
                    Step_1_textXml = Step_1_textXml + "</soapenv:Envelope>";
                    #endregion 

                    var step1_Query = fnDataSap.Query_ProductionLot("ProdService", Step_1_textXml);
                    if (step1_Query == null)
                    {
                        updateGroupDetail(grp.Key,1,true, "Step 1 : Query Production Order Is  NULL !!", Step_1_textXml);
                        continue;
                    }

                    try
                    {
                         ProductionLotID = step1_Query.soapenvEnvelope.soapenvBody.n0ProductionLotByElementsResponse_sync.ProductionLot.ProductionLotID;
                         ProductionLotUUID = step1_Query.soapenvEnvelope.soapenvBody.n0ProductionLotByElementsResponse_sync.ProductionLot.ProductionLotUUID;
                         ProductionOrderID = step1_Query.soapenvEnvelope.soapenvBody.n0ProductionLotByElementsResponse_sync.ProductionLot.ProductionOrderID;
                         ProductionOrderUUID = step1_Query.soapenvEnvelope.soapenvBody.n0ProductionLotByElementsResponse_sync.ProductionLot.ProductionOrderUUID;

                        var pre = step1_Query.soapenvEnvelope.soapenvBody.n0ProductionLotByElementsResponse_sync.ProductionLot.ConfirmationGroup
                                             .Where(x => x.ProductionTask.ProductionTaskID == grp.ProductionTaskID.ToString())
                                             .Select(x => x).FirstOrDefault();

                         ConfirmationGroupUUID = pre.ConfirmationGroupUUID;
                         ProcessingStatusCode = pre.ProductionTask.Status.ProcessingStatusCode; // 1 = Not Started , 2 = In Process , 3 = finished
                         ProducionTaskUUID = pre.ProductionTask.ProducionTaskUUID;
                         OperationUUID = pre.Operation.OperationUUID;
                    }
                    catch (Exception ex)
                    {
                        updateGroupDetail(grp.Key, 1, true, "Step 1 : " + ex.Message, Step_1_textXml);
                        continue;
                    }

                    updateGroupDetail(grp.Key, 1, false, "Step 1 : " + "Pass", null);

                    #endregion

                    #region Step 2 Restart Task

                    if (ProcessingStatusCode == "3")
                    {
                        #region textXml - Step 2 Restart Task
                        string Step_2_textXml = "";
                        Step_2_textXml = "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:glob=\"http://sap.com/xi/SAPGlobal20/Global\">\r\n";
                        Step_2_textXml = Step_2_textXml + "<soapenv:Header/>\r\n";
                        Step_2_textXml = Step_2_textXml + "<soapenv:Body>\r\n";
                        Step_2_textXml = Step_2_textXml + "<glob:ProductionLotsBundleMaintainRequest_sync_V1>\r\n";
                        Step_2_textXml = Step_2_textXml + "<BasicMessageHeader/>\r\n";
                        Step_2_textXml = Step_2_textXml + "<ProductionLot>\r\n";
                        Step_2_textXml = Step_2_textXml + "<ProductionOrderUUID>" + ProductionOrderUUID + "</ProductionOrderUUID>\r\n";
                        Step_2_textXml = Step_2_textXml + "<ProductionLotUUID>" + ProductionLotUUID + "</ProductionLotUUID>\r\n";
                        Step_2_textXml = Step_2_textXml + "<ConfirmationGroup>\r\n";
                        Step_2_textXml = Step_2_textXml + "<ConfirmationGroupUUID>" + ConfirmationGroupUUID + "</ConfirmationGroupUUID>\r\n";
                        Step_2_textXml = Step_2_textXml + "<ProductionTask>\r\n";
                        Step_2_textXml = Step_2_textXml + "<ProducionTaskUUID>" + ProducionTaskUUID + "</ProducionTaskUUID>\r\n";
                        Step_2_textXml = Step_2_textXml + "<RestartOfTaskIndicator>true</RestartOfTaskIndicator>\r\n";
                        Step_2_textXml = Step_2_textXml + "<ProcessorEmployeeID>" + grp.ProcessedBy + "</ProcessorEmployeeID>\r\n";
                        Step_2_textXml = Step_2_textXml + "<AssignResponsibleIndicator>true</AssignResponsibleIndicator>\r\n";
                        Step_2_textXml = Step_2_textXml + "<ExecutionDateTime>"+ strNow + ".1234567Z</ExecutionDateTime>\r\n";
                        Step_2_textXml = Step_2_textXml + "</ProductionTask>\r\n";
                        Step_2_textXml = Step_2_textXml + "</ConfirmationGroup>\r\n";
                        Step_2_textXml = Step_2_textXml + "</ProductionLot>\r\n";
                        Step_2_textXml = Step_2_textXml + "</glob:ProductionLotsBundleMaintainRequest_sync_V1>\r\n";
                        Step_2_textXml = Step_2_textXml + "</soapenv:Body>\r\n";
                        Step_2_textXml = Step_2_textXml + "</soapenv:Envelope>";
                        #endregion

                        sapReturnMessageWebAPI msgWebAPI_step2_Query = fnDataSap.Change_TaskStatus("ProdService", Step_2_textXml);
                        if (msgWebAPI_step2_Query.StatusCode != System.Net.HttpStatusCode.OK)
                        {
                            updateGroupDetail(grp.Key, 2, true, "Step 2 : " + msgWebAPI_step2_Query.Message, Step_2_textXml);
                            continue;
                        }

                        updateGroupDetail(grp.Key, 2, false, "Step 2 : " + "Pass", null);
                    }

                    #endregion

                    #region Step 3 Add Input Material

                    #region textXml - 3 Add Input Material
                    string Step_3_Detail = "";

                    foreach (var item in grp.ReserveLot)
                    {
                        Step_3_Detail = Step_3_Detail + "<MaterialInput ActionCode=\"01\">\r\n";
                        Step_3_Detail = Step_3_Detail + "<ProductID>"+item.ProductID+"</ProductID>\r\n";
                        Step_3_Detail = Step_3_Detail + "<ConfirmationMethodCode>2</ConfirmationMethodCode>\r\n";
                        Step_3_Detail = Step_3_Detail + "<SourceLogisticsAreaID>"+ SourceLogisticsAreaID  + "</SourceLogisticsAreaID>\r\n";
                        Step_3_Detail = Step_3_Detail + "</MaterialInput>\r\n";
                    }

                    string Step_3_textXml = "";
                    Step_3_textXml = "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:glob=\"http://sap.com/xi/SAPGlobal20/Global\">\r\n";
                    Step_3_textXml = Step_3_textXml + "<soapenv:Header/>\r\n";
                    Step_3_textXml = Step_3_textXml + "<soapenv:Body>\r\n";
                    Step_3_textXml = Step_3_textXml + "<glob:ProductionLotsBundleMaintainRequest_sync_V1>\r\n";
                    Step_3_textXml = Step_3_textXml + "<BasicMessageHeader/>\r\n";
                    Step_3_textXml = Step_3_textXml + "<ProductionLot>\r\n";
                    Step_3_textXml = Step_3_textXml + "<ProductionOrderUUID>" + ProductionOrderUUID + "</ProductionOrderUUID>\r\n";
                    Step_3_textXml = Step_3_textXml + "<ProductionLotUUID>" + ProductionLotUUID + "</ProductionLotUUID>\r\n";
                    Step_3_textXml = Step_3_textXml + "<ConfirmationGroup>\r\n";
                    Step_3_textXml = Step_3_textXml + "<ConfirmationGroupUUID>" + ConfirmationGroupUUID + "</ConfirmationGroupUUID>\r\n";

                    Step_3_textXml = Step_3_textXml + Step_3_Detail;

                    Step_3_textXml = Step_3_textXml + "</ConfirmationGroup>\r\n";
                    Step_3_textXml = Step_3_textXml + "</ProductionLot>\r\n";
                    Step_3_textXml = Step_3_textXml + "</glob:ProductionLotsBundleMaintainRequest_sync_V1>\r\n";
                    Step_3_textXml = Step_3_textXml + "</soapenv:Body>\r\n";
                    Step_3_textXml = Step_3_textXml + "</soapenv:Envelope>";
                    #endregion

                    sapReturnMessageWebAPI msgWebAPI_step3_Query = fnDataSap.Add_MaterialInput("ProdService", Step_3_textXml, (grp.ReserveLot.Count > 1 ? true : false));
                    if (msgWebAPI_step3_Query.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        updateGroupDetail(grp.Key, 3, true, "Step 3 : " + msgWebAPI_step3_Query.Message, Step_3_textXml);
                        continue;
                    }

                    updateGroupDetail(grp.Key, 3, false, "Step 3 : " + "Pass",null);
                    #endregion

                    #region Step 4 Query After Add Input Material
                    List<MaterialInputConfirm> listConfirm = new List<MaterialInputConfirm>();
                    var step4_Query = fnDataSap.Query_ProductionLot("ProdService", Step_1_textXml);
                    if (step4_Query == null)
                    {
                        updateGroupDetail(grp.Key, 4, true, "Step 4 : Query Production Order Is  NULL !!", Step_1_textXml);
                        continue;
                    }
                    try
                    {                       
                        foreach (var ConfirmationGroup in step4_Query.soapenvEnvelope.soapenvBody.n0ProductionLotByElementsResponse_sync.ProductionLot.ConfirmationGroup.Where(x => x.ConfirmationGroupUUID == ConfirmationGroupUUID))
                        {
                            foreach (var MaterialInput in ConfirmationGroup.MaterialInput
                                    .Where(y => y.LineItemGroupID == "$DEFAULT" && y.ConfirmationMethodCode == "2" && y.SourceLogisticsAreaID == SourceLogisticsAreaID && y.ConfirmationFinished == null && (y.TotalConfirmedQuantity.text == "0.0"  || y.TotalConfirmedQuantity.text == "0")))
                            {
                                List<string> usedIdentifi = new List<string>();
                                usedIdentifi.AddRange(listConfirm.Select(a => a.IdentifiedStockID).ToArray());

                                MaterialInputConfirm confirm = new MaterialInputConfirm();

                                confirm.OperationUUID = OperationUUID;
                                confirm.ActivityID = grp.ActivityID;
                                confirm.ActivityUUID = ConfirmationGroup.Activity.Where(z => z.ActivityID == grp.ActivityID).Select(z => z.ActivityUUID).FirstOrDefault();
                                confirm.MaterialInputUUID = MaterialInput.MaterialInputUUID;                              
                                var Lot = grp.ReserveLot.Where(z => z.ProductID == MaterialInput.ProductID && !usedIdentifi.Contains(z.IdentifiedStockID)).FirstOrDefault();
                                confirm.SourceLogisticsAreaID = SourceLogisticsAreaID;
                                confirm.IdentifiedStockID = Lot.IdentifiedStockID;
                                confirm.UnitCode = Lot.UnitCode;
                                confirm.ReserveQty = Lot.ReserveQty;

                                listConfirm.Add(confirm);
                            }
                        }

                        if (grp.ReserveLot.Sum(x => x.ReserveQty) != listConfirm.Sum(x => x.ReserveQty))
                        {
                            updateGroupDetail(grp.Key, 4, true, "Step 4 : ReserveQty Not Equals ( Add Input Material )  !!",null);
                            continue;
                        }
                    }
                    catch (Exception ex)
                    {
                        updateGroupDetail(grp.Key, 4, true, "Step 4 : " + ex.Message, Step_1_textXml);
                        continue;
                    }

                    updateGroupDetail(grp.Key, 4, false, "Step 4 : " + "Pass",null);
                    #endregion

                    #region Step 5 Confirm Input Material

                    #region textXml - 5 Confirm Input Material
                    string Step_5_Detail = "";

                    foreach (var item in listConfirm)
                    {
                        Step_5_Detail = Step_5_Detail + "<MaterialInput ActionCode=\"02\">\r\n";
                        Step_5_Detail = Step_5_Detail + "<OperationUUID>"+ item .OperationUUID +"</OperationUUID>\r\n";
                        
                        if (!string.IsNullOrEmpty(item.ActivityUUID))
                        {
                            Step_5_Detail = Step_5_Detail + "<ActivityUUID>" + item.ActivityUUID + "</ActivityUUID>\r\n";
                        }                        

                        Step_5_Detail = Step_5_Detail + "<ActivityID>" + item.ActivityID + "</ActivityID>\r\n";
                        Step_5_Detail = Step_5_Detail + "<MaterialInputUUID>"+ item.MaterialInputUUID +"</MaterialInputUUID>\r\n";
                        Step_5_Detail = Step_5_Detail + "<SourceLogisticsAreaID>"+ SourceLogisticsAreaID + "</SourceLogisticsAreaID>\r\n";
                        Step_5_Detail = Step_5_Detail + "<IdentifiedStockID>"+ item.IdentifiedStockID +"</IdentifiedStockID>\r\n";
                        Step_5_Detail = Step_5_Detail + "<ConfirmQuantity unitCode=\""+ item.UnitCode + "\">"+ item.ReserveQty+ "</ConfirmQuantity>\r\n";
                        Step_5_Detail = Step_5_Detail + "<ConfirmationFinished>true</ConfirmationFinished>\r\n";
                        Step_5_Detail = Step_5_Detail + "<ConfirmationMethodCode>2</ConfirmationMethodCode>\r\n";
                        Step_5_Detail = Step_5_Detail + "</MaterialInput>\r\n";
                    }

                    string Step_5_textXml = "";
                    Step_5_textXml = "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:glob=\"http://sap.com/xi/SAPGlobal20/Global\">\r\n";
                    Step_5_textXml = Step_5_textXml + "<soapenv:Header/>\r\n";
                    Step_5_textXml = Step_5_textXml + "<soapenv:Body>\r\n";
                    Step_5_textXml = Step_5_textXml + "<glob:ProductionLotsBundleMaintainRequest_sync_V1>\r\n";
                    Step_5_textXml = Step_5_textXml + "<BasicMessageHeader/>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ProductionLot>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ProductionOrderUUID>" + ProductionOrderUUID + "</ProductionOrderUUID>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ProductionLotUUID>" + ProductionLotUUID + "</ProductionLotUUID>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ConfirmationGroup>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ConfirmationGroupUUID>" + ConfirmationGroupUUID + "</ConfirmationGroupUUID>\r\n";

                    Step_5_textXml = Step_5_textXml + "<ProductionTask>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ProducionTaskUUID>"+ ProducionTaskUUID + "</ProducionTaskUUID>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ConfirmationCompletedRequiredIndicator>false</ConfirmationCompletedRequiredIndicator>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ProcessorEmployeeID>"+grp.ProcessedBy+"</ProcessorEmployeeID>\r\n";
                    Step_5_textXml = Step_5_textXml + "<AssignResponsibleIndicator>true</AssignResponsibleIndicator>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ExecutionDateTime>"+ strNow + ".1234567Z</ExecutionDateTime>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ProcessedOnDateTime>"+ strNow + ".1234567Z</ProcessedOnDateTime>\r\n";
                    Step_5_textXml = Step_5_textXml + "</ProductionTask>\r\n";

                    Step_5_textXml = Step_5_textXml + Step_5_Detail;

                    Step_5_textXml = Step_5_textXml + "</ConfirmationGroup>\r\n";
                    Step_5_textXml = Step_5_textXml + "</ProductionLot>\r\n";
                    Step_5_textXml = Step_5_textXml + "</glob:ProductionLotsBundleMaintainRequest_sync_V1>\r\n";
                    Step_5_textXml = Step_5_textXml + "</soapenv:Body>\r\n";
                    Step_5_textXml = Step_5_textXml + "</soapenv:Envelope>";
                    #endregion

                    sapReturnMessageWebAPI msgWebAPI_step5_Query = fnDataSap.Confirm_MaterialInput("ProdService", Step_5_textXml, (listConfirm.Count > 1 ? true : false));
                    if (msgWebAPI_step5_Query.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        updateGroupDetail(grp.Key, 5, true, "Step 5 : " + msgWebAPI_step5_Query.Message, Step_5_textXml);
                        continue;
                    }

                    updateGroupDetail(grp.Key, 5, false, "Step 5 : " + "Pass",null);
                    #endregion

                    #region Step 6 Finish Task

                    if (ProcessingStatusCode == "3")
                    {
                        #region textXml - Step 6 Finish Task
                        string Step_6_textXml = "";
                        Step_6_textXml = "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:glob=\"http://sap.com/xi/SAPGlobal20/Global\">\r\n";
                        Step_6_textXml = Step_6_textXml + "<soapenv:Header/>\r\n";
                        Step_6_textXml = Step_6_textXml + "<soapenv:Body>\r\n";
                        Step_6_textXml = Step_6_textXml + "<glob:ProductionLotsBundleMaintainRequest_sync_V1>\r\n";
                        Step_6_textXml = Step_6_textXml + "<BasicMessageHeader/>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ProductionLot>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ProductionOrderUUID>" + ProductionOrderUUID + "</ProductionOrderUUID>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ProductionLotUUID>" + ProductionLotUUID + "</ProductionLotUUID>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ConfirmationGroup>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ConfirmationGroupUUID>" + ConfirmationGroupUUID + "</ConfirmationGroupUUID>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ProductionTask>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ProducionTaskUUID>" + ProducionTaskUUID + "</ProducionTaskUUID>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ConfirmationCompletedRequiredIndicator>true</ConfirmationCompletedRequiredIndicator>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ProcessorEmployeeID>" + grp.ProcessedBy + "</ProcessorEmployeeID>\r\n";
                        Step_6_textXml = Step_6_textXml + "<AssignResponsibleIndicator>true</AssignResponsibleIndicator>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ExecutionDateTime>" + strNow + ".1234567Z</ExecutionDateTime>\r\n";
                        Step_6_textXml = Step_6_textXml + "</ProductionTask>\r\n";
                        Step_6_textXml = Step_6_textXml + "</ConfirmationGroup>\r\n";
                        Step_6_textXml = Step_6_textXml + "</ProductionLot>\r\n";
                        Step_6_textXml = Step_6_textXml + "</glob:ProductionLotsBundleMaintainRequest_sync_V1>\r\n";
                        Step_6_textXml = Step_6_textXml + "</soapenv:Body>\r\n";
                        Step_6_textXml = Step_6_textXml + "</soapenv:Envelope>";
                        #endregion

                        sapReturnMessageWebAPI msgWebAPI_step6_Query = fnDataSap.Change_TaskStatus("ProdService", Step_6_textXml);
                        if (msgWebAPI_step6_Query.StatusCode != System.Net.HttpStatusCode.OK)
                        {
                            if (msgWebAPI_step6_Query.Message.IndexOf("not permitted due to processing status Finished") > -1)
                            {
                                updateGroupDetail(grp.Key, 6, false, "Step 6 : " + msgWebAPI_step6_Query.Message, null);
                            }
                            else
                            {
                                updateGroupDetail(grp.Key, 6, true, "Step 6 : " + msgWebAPI_step6_Query.Message, Step_6_textXml);
                                continue;
                            }
                        }
                        else
                        {
                            updateGroupDetail(grp.Key, 6, false, "Step 6 : " + "Pass", null);
                        }                        
                    }

                    #endregion

                    updateGroupDetail(grp.Key, 7, false, "All Step Complete",null);
                }

                DateTime endNow = DateTime.Now;

                header.Status = (db.PD_ConfirmNgByOrderDetail.Where(x=> x.PD_ConfirmNgByOrderHeaderId == Id && x.Complete == false).Count() > 0 ? 5 : 6);
                header.CompleteDate = (header.Status == 5 ? null : DateTime.Now);
                db.PD_ConfirmNgByOrderHeader.Update(header);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Loop Finished" + Environment.NewLine 
                                    + "Start Step : " + startNow.ToShortDateString() + " " + startNow.ToLongTimeString() + Environment.NewLine 
                                    + "End Step : " + endNow.ToShortDateString() + " " + endNow.ToLongTimeString());
            }
            catch (Exception ex)
            {
                header.Status = 7;
                db.PD_ConfirmNgByOrderHeader.Update(header);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Make_ReserveLot_By_Task")]//Test
        public IActionResult Make_ReserveLot_By_Task(Int64 Id , Int64 TaskId)
        {
            try
            {
                if (Id == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : ระบุ Id ที่ต้องการ Move Location !!");
                }

                DateTime startNow = DateTime.Now;

                PD_ConfirmNgByOrderHeader header = db.PD_ConfirmNgByOrderHeader.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
                if (header.Status != 4 && header.Status != 5)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : สถานะการทำงานไม่อยู่ในขั้นตอน Make รายการได้ !!");
                }
                else
                {
                    header.Status = 4;
                    db.PD_ConfirmNgByOrderHeader.Update(header);
                    db.SaveChanges();
                }

                string SourceLogisticsAreaID = header.Section == "SM" ? "WH03-TEMP" : "WH04-TEMP";

                #region Group Data
                var groupDetail = db.PD_ConfirmNgByOrderDetail
                                .Where(x => x.PD_ConfirmNgByOrderHeaderId == Id && x.ScarpQty > 0 && x.ProductionTaskID == TaskId && x.Complete == false)
                                .GroupBy(x => new { x.ProductionOrderID, x.ProductionTaskID, x.OperationID, x.ActivityID, x.ProcessedBy })
                                .Select(x => new
                                {
                                    Key = (x.Key.ProductionOrderID.ToString() + "|" + x.Key.ProductionTaskID.ToString() + "|" + x.Key.OperationID + "|" + x.Key.ActivityID + "|" + x.Key.ProcessedBy),
                                    ProductionOrderID = x.Key.ProductionOrderID,
                                    ProductionTaskID = x.Key.ProductionTaskID,
                                    OperationID = x.Key.OperationID,
                                    ActivityID = x.Key.ActivityID,
                                    ProcessedBy = x.Key.ProcessedBy
                                }).ToList();

                var groupReserveLot = db.PD_ConfirmNgByOrderReserveLot
                                            .Where(x => x.PD_ConfirmNgByOrderDetail.PD_ConfirmNgByOrderHeaderId == Id && x.ReserveQty > 0)
                                            .GroupBy(x => new
                                            {
                                                x.PD_ConfirmNgByOrderDetail.ProductionOrderID,
                                                x.PD_ConfirmNgByOrderDetail.ProductionTaskID,
                                                x.PD_ConfirmNgByOrderDetail.OperationID,
                                                x.PD_ConfirmNgByOrderDetail.ActivityID,
                                                x.PD_ConfirmNgByOrderDetail.ProcessedBy,
                                                x.PD_ConfirmNgByOrderDetail.ProductID,
                                                x.IdentifiedStockID,
                                                x.UnitCode
                                            })
                                            .Select(x =>
                                            new
                                            {
                                                Key = (x.Key.ProductionOrderID.ToString() + "|" + x.Key.ProductionTaskID.ToString() + "|" + x.Key.OperationID + "|" + x.Key.ActivityID + "|" + x.Key.ProcessedBy),
                                                ProductID = x.Key.ProductID,
                                                IdentifiedStockID = x.Key.IdentifiedStockID,
                                                UnitCode = x.Key.UnitCode,
                                                ReserveQty = x.Sum(y => y.ReserveQty)
                                            }).ToList();

                var preData = groupDetail.Select(x => new
                {
                    Key = x.Key,
                    ProductionOrderID = x.ProductionOrderID,
                    ProductionTaskID = x.ProductionTaskID,
                    OperationID = x.OperationID,
                    ActivityID = x.ActivityID,
                    ProcessedBy = x.ProcessedBy,
                    ReserveLot = groupReserveLot.Where(y => y.Key == x.Key).Select(x => x).ToList()
                }).ToList();

                #endregion

                DateTime nowUTC = DateTime.Now.AddHours(-7);
                string strNow = nowUTC.Year.ToString() + "-" + nowUTC.Month.ToString().PadLeft(2, '0') + "-" + nowUTC.Day.ToString().PadLeft(2, '0')
                                      + "T" + nowUTC.Hour.ToString().PadLeft(2, '0') + ":" + nowUTC.Minute.ToString().PadLeft(2, '0') + ":" + nowUTC.Second.ToString().PadLeft(2, '0');

                foreach (var grp in preData.Where(x => x.ReserveLot.Sum(y => y.ReserveQty) > 0))
                {
                    string ProductionLotID = "";
                    string ProductionLotUUID = "";
                    string ProductionOrderID = "";
                    string ProductionOrderUUID = "";
                    string ConfirmationGroupUUID = "";
                    string ProcessingStatusCode = "";
                    string ProducionTaskUUID = "";
                    string OperationUUID = "";

                    #region Step 1 Query

                    #region textXml - Step 1 Query
                    string Step_1_textXml = "";
                    Step_1_textXml = "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:glob=\"http://sap.com/xi/SAPGlobal20/Global\">\r\n";
                    Step_1_textXml = Step_1_textXml + "<soapenv:Header/>\r\n";
                    Step_1_textXml = Step_1_textXml + "<soapenv:Body>\r\n";
                    Step_1_textXml = Step_1_textXml + "<glob:ProductionLotByElementsQuery_sync>\r\n";
                    Step_1_textXml = Step_1_textXml + "<ProductionLotSelectionByElements>\r\n";
                    Step_1_textXml = Step_1_textXml + "<SelectionByProductionOrderID>\r\n";
                    Step_1_textXml = Step_1_textXml + "<InclusionExclusionCode>I</InclusionExclusionCode>\r\n";
                    Step_1_textXml = Step_1_textXml + "<IntervalBoundaryTypeCode>1</IntervalBoundaryTypeCode>\r\n";
                    Step_1_textXml = Step_1_textXml + "<LowerBoundaryProductionOrderID>" + grp.ProductionOrderID + "</LowerBoundaryProductionOrderID>\r\n";
                    Step_1_textXml = Step_1_textXml + "</SelectionByProductionOrderID>\r\n";
                    Step_1_textXml = Step_1_textXml + "</ProductionLotSelectionByElements>\r\n";
                    Step_1_textXml = Step_1_textXml + "<ProcessingConditions>\r\n";
                    Step_1_textXml = Step_1_textXml + "<QueryHitsMaximumNumberValue>1000</QueryHitsMaximumNumberValue>\r\n";
                    Step_1_textXml = Step_1_textXml + "<QueryHitsUnlimitedIndicator>false</QueryHitsUnlimitedIndicator>\r\n";
                    Step_1_textXml = Step_1_textXml + "</ProcessingConditions>\r\n";
                    Step_1_textXml = Step_1_textXml + "</glob:ProductionLotByElementsQuery_sync>\r\n";
                    Step_1_textXml = Step_1_textXml + "</soapenv:Body>\r\n";
                    Step_1_textXml = Step_1_textXml + "</soapenv:Envelope>";
                    #endregion 

                    var step1_Query = fnDataSap.Query_ProductionLot("ProdService", Step_1_textXml);
                    if (step1_Query == null)
                    {
                        updateGroupDetail(grp.Key, 1, true, "Step 1 : Query Production Order Is  NULL !!", Step_1_textXml);
                        continue;
                    }

                    try
                    {
                        ProductionLotID = step1_Query.soapenvEnvelope.soapenvBody.n0ProductionLotByElementsResponse_sync.ProductionLot.ProductionLotID;
                        ProductionLotUUID = step1_Query.soapenvEnvelope.soapenvBody.n0ProductionLotByElementsResponse_sync.ProductionLot.ProductionLotUUID;
                        ProductionOrderID = step1_Query.soapenvEnvelope.soapenvBody.n0ProductionLotByElementsResponse_sync.ProductionLot.ProductionOrderID;
                        ProductionOrderUUID = step1_Query.soapenvEnvelope.soapenvBody.n0ProductionLotByElementsResponse_sync.ProductionLot.ProductionOrderUUID;

                        var pre = step1_Query.soapenvEnvelope.soapenvBody.n0ProductionLotByElementsResponse_sync.ProductionLot.ConfirmationGroup
                                             .Where(x => x.ProductionTask.ProductionTaskID == grp.ProductionTaskID.ToString())
                                             .Select(x => x).FirstOrDefault();

                        ConfirmationGroupUUID = pre.ConfirmationGroupUUID;
                        ProcessingStatusCode = pre.ProductionTask.Status.ProcessingStatusCode; // 1 = Not Started , 2 = In Process , 3 = finished
                        ProducionTaskUUID = pre.ProductionTask.ProducionTaskUUID;
                        OperationUUID = pre.Operation.OperationUUID;
                    }
                    catch (Exception ex)
                    {
                        updateGroupDetail(grp.Key, 1, true, "Step 1 : " + ex.Message, Step_1_textXml);
                        continue;
                    }

                    updateGroupDetail(grp.Key, 1, false, "Step 1 : " + "Pass", null);

                    #endregion

                    #region Step 2 Restart Task

                    if (ProcessingStatusCode == "3")
                    {
                        #region textXml - Step 2 Restart Task
                        string Step_2_textXml = "";
                        Step_2_textXml = "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:glob=\"http://sap.com/xi/SAPGlobal20/Global\">\r\n";
                        Step_2_textXml = Step_2_textXml + "<soapenv:Header/>\r\n";
                        Step_2_textXml = Step_2_textXml + "<soapenv:Body>\r\n";
                        Step_2_textXml = Step_2_textXml + "<glob:ProductionLotsBundleMaintainRequest_sync_V1>\r\n";
                        Step_2_textXml = Step_2_textXml + "<BasicMessageHeader/>\r\n";
                        Step_2_textXml = Step_2_textXml + "<ProductionLot>\r\n";
                        Step_2_textXml = Step_2_textXml + "<ProductionOrderUUID>" + ProductionOrderUUID + "</ProductionOrderUUID>\r\n";
                        Step_2_textXml = Step_2_textXml + "<ProductionLotUUID>" + ProductionLotUUID + "</ProductionLotUUID>\r\n";
                        Step_2_textXml = Step_2_textXml + "<ConfirmationGroup>\r\n";
                        Step_2_textXml = Step_2_textXml + "<ConfirmationGroupUUID>" + ConfirmationGroupUUID + "</ConfirmationGroupUUID>\r\n";
                        Step_2_textXml = Step_2_textXml + "<ProductionTask>\r\n";
                        Step_2_textXml = Step_2_textXml + "<ProducionTaskUUID>" + ProducionTaskUUID + "</ProducionTaskUUID>\r\n";
                        Step_2_textXml = Step_2_textXml + "<RestartOfTaskIndicator>true</RestartOfTaskIndicator>\r\n";
                        Step_2_textXml = Step_2_textXml + "<ProcessorEmployeeID>" + grp.ProcessedBy + "</ProcessorEmployeeID>\r\n";
                        Step_2_textXml = Step_2_textXml + "<AssignResponsibleIndicator>true</AssignResponsibleIndicator>\r\n";
                        Step_2_textXml = Step_2_textXml + "<ExecutionDateTime>" + strNow + ".1234567Z</ExecutionDateTime>\r\n";
                        Step_2_textXml = Step_2_textXml + "</ProductionTask>\r\n";
                        Step_2_textXml = Step_2_textXml + "</ConfirmationGroup>\r\n";
                        Step_2_textXml = Step_2_textXml + "</ProductionLot>\r\n";
                        Step_2_textXml = Step_2_textXml + "</glob:ProductionLotsBundleMaintainRequest_sync_V1>\r\n";
                        Step_2_textXml = Step_2_textXml + "</soapenv:Body>\r\n";
                        Step_2_textXml = Step_2_textXml + "</soapenv:Envelope>";
                        #endregion

                        sapReturnMessageWebAPI msgWebAPI_step2_Query = fnDataSap.Change_TaskStatus("ProdService", Step_2_textXml);
                        if (msgWebAPI_step2_Query.StatusCode != System.Net.HttpStatusCode.OK)
                        {
                            updateGroupDetail(grp.Key, 2, true, "Step 2 : " + msgWebAPI_step2_Query.Message, Step_2_textXml);
                            continue;
                        }

                        updateGroupDetail(grp.Key, 2, false, "Step 2 : " + "Pass", null);
                    }

                    #endregion

                    #region Step 3 Add Input Material

                    #region textXml - 3 Add Input Material
                    string Step_3_Detail = "";

                    foreach (var item in grp.ReserveLot)
                    {
                        Step_3_Detail = Step_3_Detail + "<MaterialInput ActionCode=\"01\">\r\n";
                        Step_3_Detail = Step_3_Detail + "<ProductID>" + item.ProductID + "</ProductID>\r\n";
                        Step_3_Detail = Step_3_Detail + "<ConfirmationMethodCode>2</ConfirmationMethodCode>\r\n";
                        Step_3_Detail = Step_3_Detail + "<SourceLogisticsAreaID>" + SourceLogisticsAreaID + "</SourceLogisticsAreaID>\r\n";
                        Step_3_Detail = Step_3_Detail + "</MaterialInput>\r\n";
                    }

                    string Step_3_textXml = "";
                    Step_3_textXml = "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:glob=\"http://sap.com/xi/SAPGlobal20/Global\">\r\n";
                    Step_3_textXml = Step_3_textXml + "<soapenv:Header/>\r\n";
                    Step_3_textXml = Step_3_textXml + "<soapenv:Body>\r\n";
                    Step_3_textXml = Step_3_textXml + "<glob:ProductionLotsBundleMaintainRequest_sync_V1>\r\n";
                    Step_3_textXml = Step_3_textXml + "<BasicMessageHeader/>\r\n";
                    Step_3_textXml = Step_3_textXml + "<ProductionLot>\r\n";
                    Step_3_textXml = Step_3_textXml + "<ProductionOrderUUID>" + ProductionOrderUUID + "</ProductionOrderUUID>\r\n";
                    Step_3_textXml = Step_3_textXml + "<ProductionLotUUID>" + ProductionLotUUID + "</ProductionLotUUID>\r\n";
                    Step_3_textXml = Step_3_textXml + "<ConfirmationGroup>\r\n";
                    Step_3_textXml = Step_3_textXml + "<ConfirmationGroupUUID>" + ConfirmationGroupUUID + "</ConfirmationGroupUUID>\r\n";

                    Step_3_textXml = Step_3_textXml + Step_3_Detail;

                    Step_3_textXml = Step_3_textXml + "</ConfirmationGroup>\r\n";
                    Step_3_textXml = Step_3_textXml + "</ProductionLot>\r\n";
                    Step_3_textXml = Step_3_textXml + "</glob:ProductionLotsBundleMaintainRequest_sync_V1>\r\n";
                    Step_3_textXml = Step_3_textXml + "</soapenv:Body>\r\n";
                    Step_3_textXml = Step_3_textXml + "</soapenv:Envelope>";
                    #endregion

                    sapReturnMessageWebAPI msgWebAPI_step3_Query = fnDataSap.Add_MaterialInput("ProdService", Step_3_textXml,(grp.ReserveLot.Count > 1 ? true : false));
                    if (msgWebAPI_step3_Query.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        updateGroupDetail(grp.Key, 3, true, "Step 3 : " + msgWebAPI_step3_Query.Message, Step_3_textXml);
                        continue;
                    }

                    updateGroupDetail(grp.Key, 3, false, "Step 3 : " + "Pass", null);
                    #endregion

                    #region Step 4 Query After Add Input Material
                    List<MaterialInputConfirm> listConfirm = new List<MaterialInputConfirm>();
                    var step4_Query = fnDataSap.Query_ProductionLot("ProdService", Step_1_textXml);
                    if (step4_Query == null)
                    {
                        updateGroupDetail(grp.Key, 4, true, "Step 4 : Query Production Order Is  NULL !!", Step_1_textXml);
                        continue;
                    }
                    try
                    {
                        foreach (var ConfirmationGroup in step4_Query.soapenvEnvelope.soapenvBody.n0ProductionLotByElementsResponse_sync.ProductionLot.ConfirmationGroup.Where(x => x.ConfirmationGroupUUID == ConfirmationGroupUUID))
                        {
                            foreach (var MaterialInput in ConfirmationGroup.MaterialInput 
                                    .Where(y => y.LineItemGroupID == "$DEFAULT" && y.ConfirmationMethodCode == "2" && y.SourceLogisticsAreaID == SourceLogisticsAreaID && y.ConfirmationFinished == null && (y.TotalConfirmedQuantity.text == "0.0" || y.TotalConfirmedQuantity.text == "0")))
                            {
                                List<string> usedIdentifi = new List<string>();
                                usedIdentifi.AddRange(listConfirm.Select(a => a.IdentifiedStockID).ToArray());

                                MaterialInputConfirm confirm = new MaterialInputConfirm();

                                confirm.OperationUUID = OperationUUID;
                                confirm.ActivityID = grp.ActivityID;
                                confirm.ActivityUUID = ConfirmationGroup.Activity.Where(z => z.ActivityID == grp.ActivityID).Select(z => z.ActivityUUID).FirstOrDefault();
                                confirm.MaterialInputUUID = MaterialInput.MaterialInputUUID;
                                var Lot = grp.ReserveLot.Where(z => z.ProductID == MaterialInput.ProductID && !usedIdentifi.Contains(z.IdentifiedStockID)).FirstOrDefault();
                                confirm.SourceLogisticsAreaID = SourceLogisticsAreaID;
                                confirm.IdentifiedStockID = Lot.IdentifiedStockID;
                                confirm.UnitCode = Lot.UnitCode;
                                confirm.ReserveQty = Lot.ReserveQty;

                                listConfirm.Add(confirm);
                            }
                        }

                        if (grp.ReserveLot.Sum(x => x.ReserveQty) != listConfirm.Sum(x => x.ReserveQty))
                        {
                            updateGroupDetail(grp.Key, 4, true, "Step 4 : ReserveQty Not Equals ( Add Input Material )  !!", null);
                            continue;
                        }
                    }
                    catch (Exception ex)
                    {
                        updateGroupDetail(grp.Key, 4, true, "Step 4 : " + ex.Message, Step_1_textXml);
                        continue;
                    }

                    updateGroupDetail(grp.Key, 4, false, "Step 4 : " + "Pass", null);
                    #endregion

                    #region Step 5 Confirm Input Material

                    #region textXml - 5 Confirm Input Material
                    string Step_5_Detail = "";

                    foreach (var item in listConfirm)
                    {
                        Step_5_Detail = Step_5_Detail + "<MaterialInput ActionCode=\"02\">\r\n";
                        Step_5_Detail = Step_5_Detail + "<OperationUUID>" + item.OperationUUID + "</OperationUUID>\r\n";

                        if (!string.IsNullOrEmpty(item.ActivityUUID))
                        {
                            Step_5_Detail = Step_5_Detail + "<ActivityUUID>" + item.ActivityUUID + "</ActivityUUID>\r\n";
                        }

                        Step_5_Detail = Step_5_Detail + "<ActivityID>" + item.ActivityID + "</ActivityID>\r\n";
                        Step_5_Detail = Step_5_Detail + "<MaterialInputUUID>" + item.MaterialInputUUID + "</MaterialInputUUID>\r\n";
                        Step_5_Detail = Step_5_Detail + "<SourceLogisticsAreaID>" + SourceLogisticsAreaID + "</SourceLogisticsAreaID>\r\n";
                        Step_5_Detail = Step_5_Detail + "<IdentifiedStockID>" + item.IdentifiedStockID + "</IdentifiedStockID>\r\n";
                        Step_5_Detail = Step_5_Detail + "<ConfirmQuantity unitCode=\"" + item.UnitCode + "\">" + item.ReserveQty + "</ConfirmQuantity>\r\n";
                        Step_5_Detail = Step_5_Detail + "<ConfirmationFinished>true</ConfirmationFinished>\r\n";
                        Step_5_Detail = Step_5_Detail + "<ConfirmationMethodCode>2</ConfirmationMethodCode>\r\n";
                        Step_5_Detail = Step_5_Detail + "</MaterialInput>\r\n";
                    }

                    string Step_5_textXml = "";
                    Step_5_textXml = "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:glob=\"http://sap.com/xi/SAPGlobal20/Global\">\r\n";
                    Step_5_textXml = Step_5_textXml + "<soapenv:Header/>\r\n";
                    Step_5_textXml = Step_5_textXml + "<soapenv:Body>\r\n";
                    Step_5_textXml = Step_5_textXml + "<glob:ProductionLotsBundleMaintainRequest_sync_V1>\r\n";
                    Step_5_textXml = Step_5_textXml + "<BasicMessageHeader/>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ProductionLot>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ProductionOrderUUID>" + ProductionOrderUUID + "</ProductionOrderUUID>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ProductionLotUUID>" + ProductionLotUUID + "</ProductionLotUUID>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ConfirmationGroup>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ConfirmationGroupUUID>" + ConfirmationGroupUUID + "</ConfirmationGroupUUID>\r\n";

                    Step_5_textXml = Step_5_textXml + "<ProductionTask>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ProducionTaskUUID>" + ProducionTaskUUID + "</ProducionTaskUUID>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ConfirmationCompletedRequiredIndicator>false</ConfirmationCompletedRequiredIndicator>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ProcessorEmployeeID>" + grp.ProcessedBy + "</ProcessorEmployeeID>\r\n";
                    Step_5_textXml = Step_5_textXml + "<AssignResponsibleIndicator>true</AssignResponsibleIndicator>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ExecutionDateTime>" + strNow + ".1234567Z</ExecutionDateTime>\r\n";
                    Step_5_textXml = Step_5_textXml + "<ProcessedOnDateTime>" + strNow + ".1234567Z</ProcessedOnDateTime>\r\n";
                    Step_5_textXml = Step_5_textXml + "</ProductionTask>\r\n";

                    Step_5_textXml = Step_5_textXml + Step_5_Detail;

                    Step_5_textXml = Step_5_textXml + "</ConfirmationGroup>\r\n";
                    Step_5_textXml = Step_5_textXml + "</ProductionLot>\r\n";
                    Step_5_textXml = Step_5_textXml + "</glob:ProductionLotsBundleMaintainRequest_sync_V1>\r\n";
                    Step_5_textXml = Step_5_textXml + "</soapenv:Body>\r\n";
                    Step_5_textXml = Step_5_textXml + "</soapenv:Envelope>";
                    #endregion

                    sapReturnMessageWebAPI msgWebAPI_step5_Query = fnDataSap.Confirm_MaterialInput("ProdService", Step_5_textXml, (listConfirm.Count> 1 ? true : false));
                    if (msgWebAPI_step5_Query.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        updateGroupDetail(grp.Key, 5, true, "Step 5 : " + msgWebAPI_step5_Query.Message, Step_5_textXml);
                        continue;
                    }

                    updateGroupDetail(grp.Key, 5, false, "Step 5 : " + "Pass", null);
                    #endregion

                    #region Step 6 Finish Task

                    if (ProcessingStatusCode == "3")
                    {
                        #region textXml - Step 6 Finish Task
                        string Step_6_textXml = "";
                        Step_6_textXml = "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:glob=\"http://sap.com/xi/SAPGlobal20/Global\">\r\n";
                        Step_6_textXml = Step_6_textXml + "<soapenv:Header/>\r\n";
                        Step_6_textXml = Step_6_textXml + "<soapenv:Body>\r\n";
                        Step_6_textXml = Step_6_textXml + "<glob:ProductionLotsBundleMaintainRequest_sync_V1>\r\n";
                        Step_6_textXml = Step_6_textXml + "<BasicMessageHeader/>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ProductionLot>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ProductionOrderUUID>" + ProductionOrderUUID + "</ProductionOrderUUID>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ProductionLotUUID>" + ProductionLotUUID + "</ProductionLotUUID>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ConfirmationGroup>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ConfirmationGroupUUID>" + ConfirmationGroupUUID + "</ConfirmationGroupUUID>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ProductionTask>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ProducionTaskUUID>" + ProducionTaskUUID + "</ProducionTaskUUID>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ConfirmationCompletedRequiredIndicator>true</ConfirmationCompletedRequiredIndicator>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ProcessorEmployeeID>" + grp.ProcessedBy + "</ProcessorEmployeeID>\r\n";
                        Step_6_textXml = Step_6_textXml + "<AssignResponsibleIndicator>true</AssignResponsibleIndicator>\r\n";
                        Step_6_textXml = Step_6_textXml + "<ExecutionDateTime>" + strNow + ".1234567Z</ExecutionDateTime>\r\n";
                        Step_6_textXml = Step_6_textXml + "</ProductionTask>\r\n";
                        Step_6_textXml = Step_6_textXml + "</ConfirmationGroup>\r\n";
                        Step_6_textXml = Step_6_textXml + "</ProductionLot>\r\n";
                        Step_6_textXml = Step_6_textXml + "</glob:ProductionLotsBundleMaintainRequest_sync_V1>\r\n";
                        Step_6_textXml = Step_6_textXml + "</soapenv:Body>\r\n";
                        Step_6_textXml = Step_6_textXml + "</soapenv:Envelope>";
                        #endregion

                        sapReturnMessageWebAPI msgWebAPI_step6_Query = fnDataSap.Change_TaskStatus("ProdService", Step_6_textXml);
                        if (msgWebAPI_step6_Query.StatusCode != System.Net.HttpStatusCode.OK)
                        {
                            if (msgWebAPI_step6_Query.StatusCode != System.Net.HttpStatusCode.OK)
                            {
                                if (msgWebAPI_step6_Query.Message.IndexOf("not permitted due to processing status Finished") > -1)
                                {
                                    updateGroupDetail(grp.Key, 6, false, "Step 6 : " + msgWebAPI_step6_Query.Message, null);
                                }
                                else
                                {
                                    updateGroupDetail(grp.Key, 6, true, "Step 6 : " + msgWebAPI_step6_Query.Message, Step_6_textXml);
                                    continue;
                                }
                            }
                            else
                            {
                                updateGroupDetail(grp.Key, 6, false, "Step 6 : " + "Pass", null);
                            }
                        }
                    }

                    #endregion

                    updateGroupDetail(grp.Key, 7, false, "All Step Complete", null);
                }

                DateTime endNow = DateTime.Now;

                header.Status = (db.PD_ConfirmNgByOrderDetail.Where(x => x.PD_ConfirmNgByOrderHeaderId == Id && x.Complete == false).Count() > 0 ? 5 : 6);
                header.CompleteDate = (header.Status == 5 ? null : DateTime.Now);
                db.PD_ConfirmNgByOrderHeader.Update(header);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Loop Finished" + Environment.NewLine
                                    + "Start Step : " + startNow.ToShortDateString() + " " + startNow.ToLongTimeString() + Environment.NewLine
                                    + "End Step : " + endNow.ToShortDateString() + " " + endNow.ToLongTimeString());
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        private string updateGroupDetail(string grpKey, int Step , bool Error , string Message,string LastXmlText)
        {
            try
            {
                string[] srt_grpKey = grpKey.Split("|");

                List<PD_ConfirmNgByOrderDetail> detail = new List<PD_ConfirmNgByOrderDetail>();
                detail.AddRange(db.PD_ConfirmNgByOrderDetail.Where(x => (x.ProductionOrderID == Convert.ToInt64(srt_grpKey[0]) &&
                                                                        x.ProductionTaskID == Convert.ToInt64(srt_grpKey[1]) &&
                                                                        x.OperationID == srt_grpKey[2] &&
                                                                        x.ActivityID == srt_grpKey[3] &&
                                                                        x.ProcessedBy == srt_grpKey[4]) && x.Complete == false).Select(x => x).ToList());

                foreach (var item in detail)
                {
                    if (Error == false)
                    {
                        if (Step == 1)
                        {
                            item.CompleteStep_1 = true;
                            item.ErrorMessage = Message;
                        }
                        else if (Step == 2)
                        {
                            item.CompleteStep_2 = true;
                            item.ErrorMessage = Message;
                        }
                        else if (Step == 3)
                        {
                            item.CompleteStep_3 = true;
                            item.ErrorMessage = Message;
                        }
                        else if (Step == 4)
                        {
                            item.CompleteStep_4 = true;
                            item.ErrorMessage = Message;
                        }
                        else if (Step == 5)
                        {
                            item.CompleteStep_5 = true;
                            item.ErrorMessage = Message;
                        }
                        else if (Step == 6)
                        {
                            item.CompleteStep_6 = true;
                            item.ErrorMessage = Message;
                        }
                        else
                        {
                            item.Complete = true;
                            item.ErrorMessage = Message;
                        }
                    }
                    else
                    {
                        item.ErrorStep = true;
                        item.ErrorMessage = Message;
                        item.LastXmlText = LastXmlText;
                    }
                }

                db.PD_ConfirmNgByOrderDetail.UpdateRange(detail);
                db.SaveChanges();

                return "Pass";
            }
            catch (Exception ex)
            {
                return ex.Message;
                throw;
            }
        }
        /////////////////////////////////////////////////////////

        //[HttpPost("Test")]//Test
        //public string Test()
        //{
        //    string Step_2_textXml = "";
        //    Step_2_textXml = "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:glob=\"http://sap.com/xi/SAPGlobal20/Global\">\r\n";
        //    Step_2_textXml = Step_2_textXml + "<soapenv:Header/>\r\n";
        //    Step_2_textXml = Step_2_textXml + "<soapenv:Body>\r\n";
        //    Step_2_textXml = Step_2_textXml + "<glob:ProductionLotsBundleMaintainRequest_sync_V1>\r\n";
        //    Step_2_textXml = Step_2_textXml + "<BasicMessageHeader/>\r\n";
        //    Step_2_textXml = Step_2_textXml + "<ProductionLot>\r\n";
        //    Step_2_textXml = Step_2_textXml + "<ProductionOrderUUID>fa163ec8-f6db-1edd-868d-8ffd89d0d427</ProductionOrderUUID>\r\n";
        //    Step_2_textXml = Step_2_textXml + "<ProductionLotUUID>fa163ec8-f6db-1eed-8690-4e2200db798a</ProductionLotUUID>\r\n";
        //    Step_2_textXml = Step_2_textXml + "<ConfirmationGroup>\r\n";
        //    Step_2_textXml = Step_2_textXml + "<ConfirmationGroupUUID>fa163ec8-f6db-1eed-8690-4e58dae0b9bb</ConfirmationGroupUUID>\r\n";
        //    Step_2_textXml = Step_2_textXml + "<ProductionTask>\r\n";
        //    Step_2_textXml = Step_2_textXml + "<ProducionTaskUUID>fa163ec8-f6db-1eed-8690-4e86a4fc99e3</ProducionTaskUUID>\r\n";
        //    Step_2_textXml = Step_2_textXml + "<RestartOfTaskIndicator>true</RestartOfTaskIndicator>\r\n";
        //    Step_2_textXml = Step_2_textXml + "<ProcessorEmployeeID>5907</ProcessorEmployeeID>\r\n";
        //    Step_2_textXml = Step_2_textXml + "<AssignResponsibleIndicator>true</AssignResponsibleIndicator>\r\n";
        //    Step_2_textXml = Step_2_textXml + "<ExecutionDateTime>2022-12-17T01:23:36.1234567Z</ExecutionDateTime>\r\n";
        //    Step_2_textXml = Step_2_textXml + "</ProductionTask>\r\n";
        //    Step_2_textXml = Step_2_textXml + "</ConfirmationGroup>\r\n";
        //    Step_2_textXml = Step_2_textXml + "</ProductionLot>\r\n";
        //    Step_2_textXml = Step_2_textXml + "</glob:ProductionLotsBundleMaintainRequest_sync_V1>\r\n";
        //    Step_2_textXml = Step_2_textXml + "</soapenv:Body>\r\n";
        //    Step_2_textXml = Step_2_textXml + "</soapenv:Envelope>";

        //    sapReturnMessageWebAPI msgWebAPI_step2_Query = fnDataSap.Change_TaskStatus("TestService", Step_2_textXml);
        //    return msgWebAPI_step2_Query.Message;
        //}
    }
}