using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;
using System.Globalization;

namespace TLP.API.DataCenter.Controllers.CustomerPackingTag
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class PackingTagMCP : Controller
    {
        private readonly dbDataCenter_Context db;
        public PackingTagMCP(dbDataCenter_Context db)
        {
            this.db = db;
        }

        #region class Input Output

        public class cls_Input_InputTagMcp_ExcelTagMcp
        {
            public string ProductionOrderIDMCP { get; set; }
            public string Line { get; set; }
            public string ShopName { get; set; }
            public string Seq { get; set; }
            public string ProductName { get; set; }
            public string ProductDetail { get; set; }
            public int LabelQty { get; set; }
            public string ProductionOrderIDTLP { get; set; }
            public string DeliveryDate { get; set; }
            public string DeliveryTime { get; set; }
            public string Po { get; set; }
            public string PoItem { get; set; }
            public string DoItem { get; set; }
            public string User { get; set; }
        }

        public class cls_Input_PrintTagMCP_Index
        {
            public List<long> id { get; set; }
            public string user { get; set; }
        }

        public class cls_Input_PrintTagMCP_NewTagMcp
        {
            public List<long> id { get; set; }
            public string user { get; set; }
        }

        public class cls_Output_PrintTagMCP_NewTagMcp
        {
            public string runNumber { get; set; }
            public List<clsPackingTagMCPHeader> data { get; set; }
        }

        public class cls_Input_PrintTagMCP_NewTagRemainMcp
        {
            public string user { get; set; }
            public string po { get; set; }
            public string productId { get; set; }
            public string productName { get; set; }
            public string productDetail { get; set; }
            public string line { get; set; }
            public string shopName { get; set; }
            public string seq { get; set; }
            public int qty { get; set; }
        }

        public class cls_Input_RePrintTagMcp_Date
        {
            public string fdate { get; set; }
            public string tdate { get; set; }
        }

        public class cls_Input_RePrintTagMcp_QrCode
        {
            public long id { get; set; }
            public int index { get; set; }
        }

        public class cls_Input_RePrintTagMcp_PlateNo
        {
            public string fdate { get; set; }
        }

        public class cls_Input_CheckAreaMCP_NewArea
        {
            public string Area { get; set; }
            public string User { get; set; }
        }

        public class cls_Input_CheckAreaMCP_EndArea
        {
            public int Id { get; set; }
            public string User { get; set; }
        }

        public class cls_Input_CheckAreaMCP_CheckAreaConfirm
        {
            public long Id { get; set; }
            public int LabelSubIndex { get; set; }
            public DateTime DeliveryDate { get; set; }
            public long IdArea { get; set; }
            public string User { get; set; }
        }

        public class cls_Input_CheckPlateNoMCP_EndPlateNo
        {
            public string Plateno { get; set; }
            public List<long> Idarea { get; set; }
            public string User { get; set; }
        }

        #endregion

        #region InputTagMcp

        [HttpPost("Post_InputTagMcp_ExcelTagMcp")]
        public ActionResult Post_InputTagMcp_ExcelTagMcp(List<cls_Input_InputTagMcp_ExcelTagMcp> item)
        {
            try
            {
                List<PN_PackingTagMCP_Header> tagHeader = new List<PN_PackingTagMCP_Header>();
                DateTime now = DateTime.Now;

                foreach (var rowdata in item)
                {
                    var tag = CreateTagHeader(rowdata, now);
                    tagHeader.Add(tag);
                }

                db.PN_PackingTagMCP_Headers.AddRange(tagHeader);
                db.SaveChanges();

                var data = DataInputTagMcp();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        private PN_PackingTagMCP_Header CreateTagHeader(cls_Input_InputTagMcp_ExcelTagMcp input, DateTime now)
        {
            var tag = new PN_PackingTagMCP_Header
            {
                ID = 0,
                ProductionOrderIDMCP = input.ProductionOrderIDMCP,
                Line = input.Line,
                ShopName = input.ShopName,
                Seq = input.Seq,
                ProductDetail = input.ProductDetail,
                LabelQty = input.LabelQty,
                ProductionOrderIDTLP = input.ProductionOrderIDTLP,
                RunningNumberText = null,
                UserInput = input.User,
                DeliveryDate = DateTime.FromOADate(Int32.Parse(input.DeliveryDate)),//DateTime.Parse(input.DeliveryDate),
                DeliveryDateTrue = DateTime.FromOADate(Int32.Parse(input.DeliveryDate)),//DateTime.Parse(input.DeliveryDate),1462
                DeliveryTimeText = input.DeliveryTime,
                DeliveryTimeID = 0,
                Po = input.Po,
                PoItem = input.PoItem,
                DoItem = input.DoItem,
                Create_ByUser = input.User,
                Create_ByDate = now,
                Update_ByUser = input.User,
                Update_ByDate = now
            };

            var productData = GetProductData(input.ProductionOrderIDTLP);

            if (productData == null)
            {
                tag.Status = 3;
                tag.ErrorMessage = $"ไม่พบข้อมูลของ {input.ProductionOrderIDTLP}";

                return tag;
            }

            if (productData.ProductText != input.ProductName)
            {
                tag.Status = 3;
                tag.ErrorMessage = $"ไม่ Product Name กับ Model Name ไม่ตรงกัน";

                return tag;
            }

            if (string.IsNullOrWhiteSpace(input.Po))
            {
                tag.Status = 3;
                tag.ErrorMessage = "ระบุ Po";

                return tag;
            }

            if (string.IsNullOrWhiteSpace(input.PoItem))
            {
                tag.Status = 3;
                tag.ErrorMessage = "ระบุ PoItem";

                return tag;
            }

            tag.ProductID = productData.ProductID;
            tag.ProductName = productData.ProductText;
            tag.StdPack = Convert.ToInt32(productData.ProductPacking);
            tag.CartonSize = productData.CartonSize;

            if (tag.StdPack == 0)
            {
                tag.Status = 3;
                tag.ErrorMessage = $"ไม่พบ Std Pack ของ {input.ProductionOrderIDTLP}";

                return tag;
            }

            var inputTime = TimeSpan.Parse(input.DeliveryTime.Length == 4 ? "0" + input.DeliveryTime : input.DeliveryTime);

            var plan = db.PN_PackingTagMCP_DeliveryTimes
                .Where(x => !string.IsNullOrWhiteSpace(x.Name) && x.Name.Contains("-"))
                .AsEnumerable()
                .Select(x =>
                {
                    var parts = x.Name.Split('-');

                    if (TimeSpan.TryParse(parts[0].Trim(), out var start) &&
                        TimeSpan.TryParse(parts[1].Trim(), out var end))
                    {
                        bool isMatch = inputTime >= start && inputTime <= end;

                        return new
                        {
                            x.ID,
                            x.Name,
                            IsMatch = isMatch
                        };
                    }

                    return new { x.ID, x.Name, IsMatch = false };
                })
                .FirstOrDefault(t => t.IsMatch)
                ?? new { ID = 0, Name = "ไม่พบรอบส่ง", IsMatch = false };

            tag.DeliveryTimeID = plan.ID;

            if (tag.DeliveryTimeID == 4)
            {
                tag.DeliveryDateTrue = tag.DeliveryDateTrue.Value.AddDays(-1);
            }

            if (plan.ID == 0)
            {
                tag.Status = 3;
                tag.ErrorMessage = plan.Name;

                return tag;
            }

            var doitem = db.PN_PackingTagMCP_Headers.FirstOrDefault(x => x.Status != 0 && x.DoItem == tag.DoItem);
            if (doitem != null)
            {
                tag.Status = 3;
                tag.ErrorMessage = "Do Item ซ้ำในระบบ";

                return tag;
            }

            tag.Status = 1;
            tag.ErrorMessage = null;

            return tag;
        }

        private dynamic GetProductData(string productionOrderIdTlp)
        {
            long.TryParse(productionOrderIdTlp, out var prodId);

            return (from z in db.DUMPDATA_SAP_ProductionOrderHeaders
                    join y in db.DUMPDATA_SAP_ProductDatas on z.ProductID equals y.ProductId into yy
                    from x in yy.DefaultIfEmpty()
                    where x != null && z.MainOrder && z.ProductionOrderID == prodId
                    select new
                    {
                        z.ProductID,
                        z.ProductText,
                        x.ProductPacking,
                        x.CartonSize
                    }).FirstOrDefault();
        }

        [HttpGet("Get_InputTagMcp_ShowData")]
        public ActionResult GetInputTagMcp()
        {
            try
            {
                var data = DataInputTagMcp();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("Post_InputTagMcp_Cancel")]
        public ActionResult Post_InputTagMcp_Cancel(cls_Input_PrintTagMCP_Index ojbInputData)
        {
            try
            {
                DateTime now = DateTime.Now;

                if (ojbInputData.id.Count != 0)
                {
                    foreach (var i in ojbInputData.id)
                    {
                        var item = db.PN_PackingTagMCP_Headers.FirstOrDefault(x => x.ID == i);

                        item.Status = 0;
                        item.Update_ByUser = ojbInputData.user;
                        item.Update_ByDate = now;

                        db.SaveChanges();
                    }
                }

                var data = DataInputTagMcp();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        private List<clsPackingTagMCPHeader> DataInputTagMcp()
        {
            var data = (from y in db.PN_PackingTagMCP_Headers
                        join z in db.PN_PackingTagMCP_Statuses on y.Status equals z.ID
                        where y.Status == 1 || y.Status == 3
                        select new clsPackingTagMCPHeader
                        {
                            ID = y.ID,
                            ProductionOrderIDMCP = y.ProductionOrderIDMCP,
                            Line = y.Line,
                            ShopName = y.ShopName,
                            Seq = y.Seq,
                            ProductID = y.ProductID,
                            ProductName = y.ProductName,
                            ProductDetail = y.ProductDetail,
                            LabelQty = y.LabelQty,
                            StdPack = y.StdPack,
                            ProductionOrderIDTLP = y.ProductionOrderIDTLP,
                            StatusId = z.ID,
                            StatusName = z.Name,
                            UserInput = y.UserInput,
                            CartonSize = y.CartonSize,
                            DeliveryDate = y.DeliveryDate,
                            DeliveryDateTrue = y.DeliveryDateTrue,
                            DeliveryTimeText = y.DeliveryTimeText,
                            ErrorMessage = y.ErrorMessage,
                            Po = y.Po,
                            PoItem = y.PoItem,
                            DoItem = y.DoItem
                        }).AsEnumerable()
                        .OrderByDescending(x => x.StatusId)
                        .ThenBy(x => x.DeliveryDate)
                        .ThenBy(x =>
                        {
                            string timeText = x.DeliveryTimeText?.Trim() ?? "";
                            if (string.IsNullOrEmpty(timeText) || !timeText.Contains(":"))
                                return TimeSpan.MinValue;
                            var parts = timeText.Split(':');
                            if (parts.Length > 0 && int.TryParse(parts[0], out int hour))
                            {
                                string formatted = hour.ToString("D2");
                                if (parts.Length > 1)
                                    formatted += ":" + parts[1];
                                else
                                    formatted += ":00";
                                if (TimeSpan.TryParse(formatted, out var t))
                                    return t;
                            }
                            return TimeSpan.MinValue;
                        })
                        .ToList();

            return data;
        }

        #endregion

        #region PrintTagMcp

        [HttpGet("Get_PrintTagMCP_ShowData")]
        public ActionResult Get_PrintTagMCP_ShowData()
        {
            try
            {
                var data = DataPrintTagMcp();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("Post_PrintTagMCP_NewTagMcp")]
        public ActionResult Post_PrintTagMCP_NewTagMcp(cls_Input_PrintTagMCP_NewTagMcp ojbInputData)
        {
            try
            {
                PN_PackingTagMCP_Header dataTagMcp = new PN_PackingTagMCP_Header();

                var runNumber = "";

                DateTime now = DateTime.Now;

                if (ojbInputData.id.Count != 0)
                {
                    var headerList = db.PN_PackingTagMCP_Headers.Where(x => ojbInputData.id.Contains(x.ID)).ToList();

                    var missingIds = ojbInputData.id.Except(headerList.Select(x => x.ID)).ToList();
                    if (missingIds.Any())
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult($"ไม่พบข้อมูลดังนี้ (ID: {string.Join(",", missingIds)})");
                    }

                    var zeroStatusIds = headerList.Where(x => x.Status != 1).Select(x => new { x.ID, x.ProductName }).ToList();
                    if (zeroStatusIds.Any())
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult($"รายการต่อไปนี้อยู่สถานะอื่นแล้ว (ID: {string.Join(",", zeroStatusIds.Select(x => x.ID))} , ProductName: {string.Join(",", zeroStatusIds.Select(x => x.ProductName))})");
                    }

                    runNumber = DataRunNumber(now);

                    foreach (var ojbData in headerList)
                    {

                        ojbData.Status = 2;
                        ojbData.Update_ByUser = ojbInputData.user;
                        ojbData.Update_ByDate = now;
                        ojbData.RunningNumberText = runNumber;

                        var n = (int)Math.Ceiling((double)ojbData.LabelQty / ojbData.StdPack);
                        var remainingQty = ojbData.LabelQty;

                        List<PN_PackingTagMCP_Detail> tagDetail = new List<PN_PackingTagMCP_Detail>();

                        for (var i = 0; i < n; i++)
                        {

                            tagDetail.Add(new PN_PackingTagMCP_Detail
                            {
                                PN_PackingTagMCP_Headers_ID = ojbData.ID,
                                GenerateDate = now.ToString("yyyyMMddHHmmss"),
                                LabelSubIndex = i + 1,
                                Qty = remainingQty >= ojbData.StdPack ? ojbData.StdPack : remainingQty,
                                Status = 4,
                                Create_ByUser = ojbInputData.user,
                                Create_ByDate = now,
                                Update_ByUser = ojbInputData.user,
                                Update_ByDate = now
                            });

                            remainingQty -= Math.Min(remainingQty, ojbData.StdPack);
                        }

                        db.PN_PackingTagMCP_Details.AddRange(tagDetail);

                        db.SaveChanges();
                    }
                }

                var data = new cls_Output_PrintTagMCP_NewTagMcp
                {
                    runNumber = runNumber,
                    data = DataPrintTagMcp(),
                };

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("Get_PrintTagMCP_PoNewTagRemain")]
        public ActionResult Get_PrintTagMCP_PoNewTagRemain(string po)
        {
            try
            {
                var data = (from x in db.DUMPDATA_SAP_ProductionOrderHeaders
                            join y in db.DUMPDATA_SAP_ProductDatas on x.ProductID equals y.ProductId into y1
                            from z in y1.DefaultIfEmpty()
                            where z != null && x.MainOrder == true && x.ProductionOrderID == long.Parse(po)
                            select new { x.ProductID, x.ProductText, z.ProductDetail }).FirstOrDefault();

                if (data == null)
                {
                    return StatusCode(404, "Header not found");
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("Post_PrintTagMCP_NewTagRemainMcp")]
        public ActionResult Post_PrintTagMCP_NewTagRemainMcp(cls_Input_PrintTagMCP_NewTagRemainMcp ojbInputData)
        {
            try
            {
                DateTime now = DateTime.Now;

                var runNumber = DataRunNumber(now);

                //แอดเข้า H
                var dataHeader = new PN_PackingTagMCP_Header
                {
                    ProductionOrderIDMCP = "-",
                    Line = ojbInputData.line,
                    ShopName = ojbInputData.shopName,
                    Seq = ojbInputData.seq,
                    ProductID = ojbInputData.productId,
                    ProductName = ojbInputData.productName,
                    ProductDetail = ojbInputData.productDetail,
                    LabelQty = ojbInputData.qty,
                    StdPack = ojbInputData.qty,
                    ProductionOrderIDTLP = ojbInputData.po,
                    Status = 5,
                    RunningNumberText = runNumber,
                    UserInput = ojbInputData.user,
                    Po = "-",
                    PoItem = "-",
                    Create_ByUser = ojbInputData.user,
                    Create_ByDate = now,
                    Update_ByUser = ojbInputData.user,
                    Update_ByDate = now,
                };

                db.PN_PackingTagMCP_Headers.Add(dataHeader);

                db.SaveChanges();

                var dataDetail = new PN_PackingTagMCP_Detail
                {

                    PN_PackingTagMCP_Headers_ID = dataHeader.ID,
                    GenerateDate = now.ToString("yyyyMMddHHmmss"),
                    LabelSubIndex = 1,
                    Qty = ojbInputData.qty,
                    Status = 5,
                    Create_ByUser = ojbInputData.user,
                    Create_ByDate = now,
                    Update_ByUser = ojbInputData.user,
                    Update_ByDate = now,
                };

                db.PN_PackingTagMCP_Details.Add(dataDetail);

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(runNumber);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        private string DataRunNumber(DateTime now)
        {
            var y = now.Year;
            var m = now.Month;

            var data = db.PN_PackingTagMCP_RunningNumbers.FirstOrDefault(x => x.Year == y && x.Month == m);

            if (data == null)
            {
                data = new PN_PackingTagMCP_RunningNumber
                {
                    Year = (short)y,
                    Month = (short)m,
                    RunningNumber = 1
                };
                data.RunningNumberText = y.ToString() + m.ToString("D2") + data.RunningNumber.ToString("D5");

                db.PN_PackingTagMCP_RunningNumbers.Add(data);
            }
            else
            {
                //ดึงและ+ค่า1
                data.RunningNumber++;
                data.RunningNumberText = y.ToString() + m.ToString("D2") + data.RunningNumber.ToString("D5");

                db.PN_PackingTagMCP_RunningNumbers.Update(data);
            }
            db.SaveChanges();

            return data.RunningNumberText;
        }

        private List<clsPackingTagMCPHeader> DataPrintTagMcp()
        {
            var data = (from y in db.PN_PackingTagMCP_Headers
                        join z in db.PN_PackingTagMCP_Statuses on y.Status equals z.ID
                        where y.Status == 1
                        select new clsPackingTagMCPHeader
                        {
                            ID = y.ID,
                            ProductionOrderIDMCP = y.ProductionOrderIDMCP,
                            Line = y.Line,
                            ShopName = y.ShopName,
                            Seq = y.Seq,
                            ProductID = y.ProductID,
                            ProductName = y.ProductName,
                            ProductDetail = y.ProductDetail,
                            LabelQty = y.LabelQty,
                            StdPack = y.StdPack,
                            CartonSize = y.CartonSize,
                            ProductionOrderIDTLP = y.ProductionOrderIDTLP,
                            StatusId = z.ID,
                            StatusName = z.Name,
                            UserInput = y.UserInput,
                            DeliveryDate = y.DeliveryDate,
                            DeliveryDateTrue = y.DeliveryDateTrue,
                            DeliveryTimeText = y.DeliveryTimeText,
                            Po = y.Po,
                            PoItem = y.PoItem,
                            DoItem = y.DoItem
                        }).AsEnumerable()
                        .OrderByDescending(x => x.StatusId)
                        .ThenBy(x => x.DeliveryDate)
                        .ThenBy(x =>
                        {
                            string timeText = x.DeliveryTimeText?.Trim() ?? "";
                            if (string.IsNullOrEmpty(timeText) || !timeText.Contains(":"))
                                return TimeSpan.MinValue;
                            var parts = timeText.Split(':');
                            if (parts.Length > 0 && int.TryParse(parts[0], out int hour))
                            {
                                string formatted = hour.ToString("D2");
                                if (parts.Length > 1)
                                    formatted += ":" + parts[1];
                                else
                                    formatted += ":00";
                                if (TimeSpan.TryParse(formatted, out var t))
                                    return t;
                            }
                            return TimeSpan.MinValue;
                        })
                        .ToList();
            return data;
        }

        #endregion

        #region Check Area

        [HttpGet("Get_CheckAreaMCP_ShowData")]
        public ActionResult Get_CheckAreaMCP_ShowData(DateTime item)
        {
            try
            {
                var data = GetCheckArea_Data(item);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpGet("Get_CheckAreaMCP_ShowAreaWork")]
        public ActionResult Get_CheckAreaMCP_ShowAreaWork()
        {
            try
            {
                var data = db.PN_PackingTagMCP_AreaHeaders.Where(x => x.Status == 7).Select(x => new { x.Id, x.Name, x.Create_ByUser, x.Create_ByDate }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpPost("Post_CheckAreaMCP_NewArea")]
        public ActionResult Post_CheckAreaMCP_NewArea(cls_Input_CheckAreaMCP_NewArea item)
        {
            try
            {
                DateTime now = DateTime.Now;

                var data = new PN_PackingTagMCP_AreaHeader
                {
                    Name = item.Area,
                    Status = 7,
                    Create_ByUser = item.User,
                    Create_ByDate = now,
                    Update_ByUser = item.User,
                    Update_ByDate = now
                };

                db.PN_PackingTagMCP_AreaHeaders.Add(data);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data.Id);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpPost("Post_CheckAreaMCP_EndArea")]
        public ActionResult Post_CheckAreaMCP_EndArea(cls_Input_CheckAreaMCP_EndArea item)
        {
            try
            {
                DateTime now = DateTime.Now;

                var data = db.PN_PackingTagMCP_AreaHeaders.Where(x => x.Id == item.Id).FirstOrDefault();

                if (data == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบ Area ในระบบ");
                }

                data.Status = 8;
                data.Update_ByUser = item.User;
                data.Update_ByDate = now;

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(null);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpPost("Post_CheckAreaMCP_CheckAreaConfirm")]
        public ActionResult Post_CheckAreaMCP_CheckAreaConfirm(cls_Input_CheckAreaMCP_CheckAreaConfirm item)
        {
            try
            {
                //1 = ผ่าน
                //2 = ซ้ำ
                //3 = ไม่พบ

                DateTime now = DateTime.Now;

                var dataEdit = (from z in db.PN_PackingTagMCP_Details
                                join y in db.PN_PackingTagMCP_Headers on z.PN_PackingTagMCP_Headers_ID equals y.ID
                                where y.ID == item.Id && z.LabelSubIndex == item.LabelSubIndex && (z.Status == 4 || z.Status == 6) && y.Status != 0
                                select new { z, y }).FirstOrDefault();

                if (dataEdit == null || dataEdit.y.DeliveryDateTrue != item.DeliveryDate)
                {

                    var response = (new
                    {
                        type = 3,
                        listData = dataEdit?.y
                    });

                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(response);
                }

                if (dataEdit.z.Status == 6)
                {
                    var response = (new
                    {
                        type = 2,
                        listData = (object?)null
                    });

                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(response);
                }

                dataEdit.z.Status = 6;
                dataEdit.z.Check_ByUser = item.User;
                dataEdit.z.Check_ByDate = now;
                dataEdit.z.Update_ByUser = item.User;
                dataEdit.z.Update_ByDate = now;

                db.PN_PackingTagMCP_AreaDetails.Add(new PN_PackingTagMCP_AreaDetail
                {
                    PD_PackingTagMCP_Details_Id = dataEdit.z.ID,
                    PN_PackingTagMCP_AreaHeader_Id = item.IdArea,
                    Create_ByUser = item.User,
                    Create_ByDate = now,
                    Update_ByUser = item.User,
                    Update_ByDate = now
                });

                db.SaveChanges();

                var data = (new
                {
                    type = 1,
                    listData = GetCheckArea_Data(item.DeliveryDate)
                });

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        private List<object> GetCheckArea_Data(DateTime deliveryDate)
        {
            var data = (from z in db.PN_PackingTagMCP_Details
                        join y in db.PN_PackingTagMCP_Headers on z.PN_PackingTagMCP_Headers_ID equals y.ID
                        join x in db.PN_PackingTagMCP_AreaDetails on z.ID equals x.PD_PackingTagMCP_Details_Id into xx
                        from w in xx.DefaultIfEmpty()
                        join v in db.PN_PackingTagMCP_AreaHeaders on w.PN_PackingTagMCP_AreaHeader_Id equals v.Id into vv
                        from u in vv.DefaultIfEmpty()
                        where y.DeliveryDateTrue == deliveryDate && (z.Status == 4 || z.Status == 6) && !new[] { 0, 3, 5 }.Contains(y.Status)
                        select new
                        {
                            y.ID,
                            y.ProductionOrderIDMCP,
                            y.Line,
                            y.ShopName,
                            y.Seq,
                            y.ProductID,
                            y.ProductName,
                            y.ProductDetail,
                            z.Qty,
                            z.LabelSubIndex,
                            z.Update_ByUser,
                            z.Update_ByDate,
                            y.DeliveryDate,
                            y.DeliveryTimeText,
                            z.Status,
                            y.Po,
                            y.PoItem,
                            y.DoItem,
                            Area = u.Name,
                            StatusText = db.PN_PackingTagMCP_Statuses.Where(a => a.ID == z.Status).Select(a => a.Name).FirstOrDefault(),
                        }).AsEnumerable()
                          .OrderBy(x => x.Status)
                          .ThenBy(x => x.DeliveryDate)
                          .ThenBy(x => ParseTime(x.DeliveryTimeText))
                          .ThenByDescending(x => x.ID)
                          .ToList<object>();

            return data;
        }

        static TimeSpan ParseTime(string timeText)
        {
            if (String.IsNullOrWhiteSpace(timeText) || !timeText.Contains(":"))
                return TimeSpan.Zero;

            var parts = timeText.Split(':');

            if (!int.TryParse(parts[0], out int hour))
                return TimeSpan.Zero;

            int minute = 0;
            if (parts.Length > 1)
                int.TryParse(parts[1], out minute);

            string formatted = $"{hour:D2}:{minute:D2}";

            if (TimeSpan.TryParse(formatted, out var result))
                return result;

            return TimeSpan.Zero;
        }

        #endregion

        #region CheckPlateNo

        [HttpGet("Get_CheckPlateNoMCP_ShowData")]
        public ActionResult Get_CheckPlateNoMCP_ShowData()
        {
            try
            {
                var data = GetCheckPlateNo_Data();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpPost("Post_CheckPlateNoMCP_EndPlateNo")]
        public ActionResult Post_CheckPlateNoMCP_EndPlateNo(cls_Input_CheckPlateNoMCP_EndPlateNo item)
        {
            try
            {
                DateTime now = DateTime.Now;

                PN_PackingTagMCP_PlateNo add = new PN_PackingTagMCP_PlateNo
                {
                    PlateNo = item.Plateno,
                    Status = 9,
                    Print = 0,
                    Start_ByDate = now,
                    Start_ByUser = item.User,
                    End_ByDate = now,
                    End_ByUser = item.User,
                    Create_ByDate = now,
                    Create_ByUser = item.User,
                    Update_ByDate = now,
                    Update_ByUser = item.User,
                };

                db.PN_PackingTagMCP_PlateNos.Add(add);
                db.SaveChanges();

                var matchList = item.Idarea.Select(areaId => new PN_PackingTagMCP_MatchAreaPlateNo {
                    PN_PackingTagMCP_AreaHeader_Id = areaId,
                    PN_PackingTagMCP_PlateNos_Id = add.ID
                }).ToList();

                db.PN_PackingTagMCP_MatchAreaPlateNos.AddRange(matchList);

                var detailList = db.PN_PackingTagMCP_AreaHeaders.Where(d => item.Idarea.Contains(d.Id)).ToList();

                foreach (var detail in detailList)
                {
                    detail.Status = 9;
                }

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(null);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        private List<object> GetCheckPlateNo_Data()
        {
            var data = (from z in db.PN_PackingTagMCP_AreaHeaders
                        where z.Status == 8
                        select new
                        {
                            z.Id,
                            z.Name,
                            z.Create_ByDate,
                            z.Create_ByUser,
                            DetailCount = db.PN_PackingTagMCP_AreaDetails.Count(d => d.PN_PackingTagMCP_AreaHeader_Id == z.Id)
                        }).Where(x => x.DetailCount > 0).ToList<object>();

            return data;
        }

        #endregion

        #region R_PlanningsRePrintMCP

        [HttpPost("Post_R_PlanningsRePrintMCP_ShowData")]
        public ActionResult Post_R_PlanningsRePrintMCP_ShowData(string item, bool status)
        {
            try
            {
                List<clsPackingTagMCPHeader> data = new List<clsPackingTagMCPHeader>();
                if (status)
                {
                    data = (from y in db.PN_PackingTagMCP_Headers
                            join z in db.PN_PackingTagMCP_Statuses on y.Status equals z.ID
                            where y.RunningNumberText == item
                            select new clsPackingTagMCPHeader
                            {
                                ID = y.ID,
                                ProductionOrderIDMCP = y.ProductionOrderIDMCP,
                                Line = y.Line,
                                ShopName = y.ShopName,
                                Seq = y.Seq,
                                ProductID = y.ProductID,
                                ProductName = y.ProductName,
                                ProductDetail = y.ProductDetail,
                                LabelQty = y.LabelQty,
                                StdPack = y.StdPack,
                                ProductionOrderIDTLP = y.ProductionOrderIDTLP,
                                StatusId = z.ID,
                                StatusName = z.Name,
                                UserInput = y.UserInput,
                                Po = y.Po,
                                PoItem = y.PoItem,
                                DoItem = y.DoItem,
                                MaxPage = db.PN_PackingTagMCP_Details.Where(x => x.PN_PackingTagMCP_Headers_ID == y.ID).Count(),
                                ListPackingTagMCPDetails = db.PN_PackingTagMCP_Details
                                      .Where(x => x.PN_PackingTagMCP_Headers_ID == y.ID)
                                      .Select(x => new clsPackingTagMCPDetail
                                      {
                                          ID = x.ID,
                                          PN_PackingTagMCP_Headers_ID = x.PN_PackingTagMCP_Headers_ID,
                                          GenerateDate = x.GenerateDate,
                                          LabelSubIndex = x.LabelSubIndex,
                                          Qty = x.Qty,
                                          RePrint = x.RePrint,
                                          Create_ByUser = x.Create_ByUser,
                                          Create_ByDate = x.Create_ByDate,
                                          Update_ByUser = x.Update_ByUser,
                                          Update_ByDate = x.Update_ByDate
                                      }).ToList()
                            }).ToList();
                }

                if (!status)
                {
                    var split = item.Split('|');

                    var detail = db.PN_PackingTagMCP_Details.Where(z => z.PN_PackingTagMCP_Headers_ID == long.Parse(split[0]) && z.LabelSubIndex == int.Parse(split[1])).FirstOrDefault();

                    if (detail == null || detail.RePrint >= int.Parse(split[3]))
                    {
                        Response.StatusCode = StatusCodes.Status200OK;
                        return new JsonResult(null);
                    }

                    detail.RePrint = int.Parse(split[3]);

                    var header = db.PN_PackingTagMCP_Headers.Where(z => z.ID == long.Parse(split[0])).FirstOrDefault();

                    header.Update_ByUser = split[2];
                    header.Update_ByDate = DateTime.Now;

                    db.SaveChanges();

                    data = (from y in db.PN_PackingTagMCP_Headers
                            join z in db.PN_PackingTagMCP_Statuses on y.Status equals z.ID
                            where y.ID == long.Parse(split[0])
                            select new clsPackingTagMCPHeader
                            {
                                ID = y.ID,
                                ProductionOrderIDMCP = y.ProductionOrderIDMCP,
                                Line = y.Line,
                                ShopName = y.ShopName,
                                Seq = y.Seq,
                                ProductID = y.ProductID,
                                ProductName = y.ProductName,
                                ProductDetail = y.ProductDetail,
                                LabelQty = y.LabelQty,
                                StdPack = y.StdPack,
                                ProductionOrderIDTLP = y.ProductionOrderIDTLP,
                                StatusId = z.ID,
                                StatusName = z.Name,
                                UserInput = y.UserInput,
                                Po = y.Po,
                                PoItem = y.PoItem,
                                DoItem = y.DoItem,
                                MaxPage = db.PN_PackingTagMCP_Details.Where(x => x.PN_PackingTagMCP_Headers_ID == y.ID).Count(),
                                ListPackingTagMCPDetails = db.PN_PackingTagMCP_Details
                                      .Where(x => x.PN_PackingTagMCP_Headers_ID == y.ID && x.LabelSubIndex == int.Parse(split[1]))
                                      .Select(x => new clsPackingTagMCPDetail
                                      {
                                          ID = x.ID,
                                          PN_PackingTagMCP_Headers_ID = x.PN_PackingTagMCP_Headers_ID,
                                          GenerateDate = x.GenerateDate,
                                          LabelSubIndex = x.LabelSubIndex,
                                          Qty = x.Qty,
                                          RePrint = x.RePrint,
                                          Create_ByUser = x.Create_ByUser,
                                          Create_ByDate = x.Create_ByDate,
                                          Update_ByUser = x.Update_ByUser,
                                          Update_ByDate = x.Update_ByDate
                                      }).ToList()
                            }).ToList();
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        #endregion

        #region RePrintTagMcp

        [HttpPost("Post_RePrintTagMcp_Date")]
        public ActionResult Post_RePrintTagMcp_Date(cls_Input_RePrintTagMcp_Date item)
        {
            try
            {
                string stringfdate = item.fdate;
                string stringtdate = item.tdate;

                DateTime datatimefdate = DateTime.ParseExact(stringfdate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime datatimetdate = DateTime.ParseExact(stringtdate, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                var data = (from z in db.PN_PackingTagMCP_Headers
                            join y in db.PN_PackingTagMCP_Details on z.ID equals y.PN_PackingTagMCP_Headers_ID into yy
                            from x in yy.DefaultIfEmpty()
                            join w in db.PN_PackingTagMCP_Statuses on z.Status equals w.ID
                            join v in db.PN_PackingTagMCP_Statuses on x.Status equals v.ID into vv
                            from u in vv.DefaultIfEmpty()
                            join t in db.PN_PackingTagMCP_Factorys on z.Line equals t.Line into tt
                            from s in tt.DefaultIfEmpty()
                            join r in db.PN_PackingTagMCP_AreaDetails on x.ID equals r.PD_PackingTagMCP_Details_Id into rr
                            from q in rr.DefaultIfEmpty()
                            join p in db.PN_PackingTagMCP_AreaHeaders on q.PN_PackingTagMCP_AreaHeader_Id equals p.Id into pp
                            from o in pp.DefaultIfEmpty()
                            join n in db.PN_PackingTagMCP_MatchAreaPlateNos on o.Id equals n.PN_PackingTagMCP_AreaHeader_Id into nn
                            from m in nn.DefaultIfEmpty()
                            join l in db.PN_PackingTagMCP_PlateNos on m.PN_PackingTagMCP_PlateNos_Id equals l.ID into ll
                            from k in ll.DefaultIfEmpty()
                            where !new[] { 0, 3, 5 }.Contains(z.Status) && (z.DeliveryDateTrue >= datatimefdate && z.DeliveryDateTrue <= datatimetdate)
                            select new
                            {
                                z.ID,
                                z.ProductionOrderIDMCP,
                                z.Line,
                                s.Factory,
                                z.ShopName,
                                z.Seq,
                                z.ProductID,
                                z.ProductName,
                                z.ProductDetail,
                                LabelQty = x != null ? x.Qty : z.LabelQty,
                                LabelSubIndex = x != null ? x.LabelSubIndex : (int?)null,
                                z.StdPack,
                                z.ProductionOrderIDTLP,
                                z.Po,
                                z.PoItem,
                                z.DoItem,
                                z.DeliveryDate,
                                z.DeliveryTimeText,
                                z.Status,
                                RePrint = x != null ? x.RePrint : (int?)null,
                                StatusName = (z.Status == 1) ? w.Name : (z.Status == 2 && x != null && (x.Status == 4 || x.Status == 6)) ? u.Name : null,
                                CreateUser = z.Create_ByUser,
                                CreateDate = z.Create_ByDate,
                                PrintUser = z.Status == 2 ? z.Update_ByUser : null,
                                PrintDate = z.Status == 2 ? (DateTime?)z.Update_ByDate : null,
                                CheckUser = x != null && x.Status == 6 ? x.Update_ByUser : null,
                                CheckDate = x != null && x.Status == 6 ? (DateTime?)x.Update_ByDate : null,
                                AreaName = o != null ? o.Name : null,
                                PlateNo = m != null ? k.PlateNo : null,
                                PlateDate = m != null ? (DateTime?)k.Start_ByDate : null
                            }).OrderBy(r => r.ID).ThenBy(r => r.LabelSubIndex == null).ThenBy(r => r.LabelSubIndex ?? 0).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("Post_RePrintTagMcp_QrCode")]
        public ActionResult Post_RePrintTagMcp_QrCode(cls_Input_RePrintTagMcp_QrCode item)
        {
            try
            {

                var data = (from z in db.PN_PackingTagMCP_Headers
                            join y in db.PN_PackingTagMCP_Details on z.ID equals y.PN_PackingTagMCP_Headers_ID into yy
                            from x in yy.DefaultIfEmpty()
                            join w in db.PN_PackingTagMCP_Statuses on z.Status equals w.ID
                            join v in db.PN_PackingTagMCP_Statuses on x.Status equals v.ID into vv
                            from u in vv.DefaultIfEmpty()
                            join t in db.PN_PackingTagMCP_Factorys on z.Line equals t.Line into tt
                            from s in tt.DefaultIfEmpty()
                            join r in db.PN_PackingTagMCP_AreaDetails on x.ID equals r.PD_PackingTagMCP_Details_Id into rr
                            from q in rr.DefaultIfEmpty()
                            join p in db.PN_PackingTagMCP_AreaHeaders on q.PN_PackingTagMCP_AreaHeader_Id equals p.Id into pp
                            from o in pp.DefaultIfEmpty()
                            join n in db.PN_PackingTagMCP_MatchAreaPlateNos on o.Id equals n.PN_PackingTagMCP_AreaHeader_Id into nn
                            from m in nn.DefaultIfEmpty()
                            join l in db.PN_PackingTagMCP_PlateNos on m.PN_PackingTagMCP_PlateNos_Id equals l.ID into ll
                            from k in ll.DefaultIfEmpty()
                            where !new[] { 0, 3, 5 }.Contains(z.Status) && z.ID == item.id && x.LabelSubIndex == item.index
                            select new
                            {
                                z.ID,
                                z.ProductionOrderIDMCP,
                                z.Line,
                                s.Factory,
                                z.ShopName,
                                z.Seq,
                                z.ProductID,
                                z.ProductName,
                                z.ProductDetail,
                                LabelQty = x != null ? x.Qty : z.LabelQty,
                                LabelSubIndex = x != null ? x.LabelSubIndex : (int?)null,
                                z.StdPack,
                                z.ProductionOrderIDTLP,
                                z.Po,
                                z.PoItem,
                                z.DoItem,
                                z.DeliveryDate,
                                z.DeliveryTimeText,
                                z.Status,
                                RePrint = x != null ? x.RePrint : (int?)null,
                                StatusName = (z.Status == 1) ? w.Name : (z.Status == 2 && x != null && (x.Status == 4 || x.Status == 6)) ? u.Name : null,
                                CreateUser = z.Create_ByUser,
                                CreateDate = z.Create_ByDate,
                                PrintUser = z.Status == 2 ? z.Update_ByUser : null,
                                PrintDate = z.Status == 2 ? (DateTime?)z.Update_ByDate : null,
                                CheckUser = x != null && x.Status == 6 ? x.Update_ByUser : null,
                                CheckDate = x != null && x.Status == 6 ? (DateTime?)x.Update_ByDate : null,
                                AreaName = o != null ? o.Name : null,
                                PlateNo = m != null ? k.PlateNo : null,
                                PlateDate = m != null ? (DateTime?)k.Start_ByDate : null
                            }).OrderBy(r => r.ID).ThenBy(r => r.LabelSubIndex == null).ThenBy(r => r.LabelSubIndex ?? 0).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {

                return StatusCode(500, ex.Message);
            }
        }

        //7 แก้ไข
        [HttpPost("Post_RePrintTagMcp_PlateNo")]
        public ActionResult Post_RePrintTagMcp_PlateNo(cls_Input_RePrintTagMcp_PlateNo item)
        {
            try
            {
                string stringfdate = item.fdate;

                DateTime datatimefdate = DateTime.ParseExact(stringfdate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime datatimetdate = DateTime.ParseExact(stringfdate, "dd/MM/yyyy", CultureInfo.InvariantCulture).AddDays(1).AddSeconds(-1);

                var data = (from z in db.PN_PackingTagMCP_PlateNos
                            join y in db.PN_PackingTagMCP_Statuses on z.Status equals y.ID
                            where z.Start_ByDate >= datatimefdate && z.Start_ByDate <= datatimetdate
                            select new
                            {
                                z.ID,
                                z.PlateNo,
                                z.Start_ByUser,
                                z.Start_ByDate,
                                z.End_ByUser,
                                z.End_ByDate,
                                z.Status,
                                y.Name,
                            }).ToList()
                            .Select(z => new
                            {
                                z.ID,
                                z.PlateNo,
                                z.Start_ByUser,
                                z.Start_ByDate,
                                z.End_ByUser,
                                z.End_ByDate,
                                z.Status,
                                z.Name,
                                Datalist = Get_RePrintTagMcp_RePrintPlateNo(z.ID)
                            })
                            .ToList();

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        private List<object> Get_RePrintTagMcp_RePrintPlateNo(long item)
        {
            try
            {
                var data = (from z in db.PN_PackingTagMCP_Headers
                            join y in db.PN_PackingTagMCP_Details on z.ID equals y.PN_PackingTagMCP_Headers_ID into yy
                            from x in yy.DefaultIfEmpty()
                            join w in db.PN_PackingTagMCP_Statuses on z.Status equals w.ID
                            join v in db.PN_PackingTagMCP_Statuses on x.Status equals v.ID into vv
                            from u in vv.DefaultIfEmpty()
                            join t in db.PN_PackingTagMCP_Factorys on z.Line equals t.Line into tt
                            from s in tt.DefaultIfEmpty()
                            join r in db.PN_PackingTagMCP_AreaDetails on x.ID equals r.PD_PackingTagMCP_Details_Id into rr
                            from q in rr.DefaultIfEmpty()
                            join p in db.PN_PackingTagMCP_AreaHeaders on q.PN_PackingTagMCP_AreaHeader_Id equals p.Id into pp
                            from o in pp.DefaultIfEmpty()
                            join n in db.PN_PackingTagMCP_MatchAreaPlateNos on o.Id equals n.PN_PackingTagMCP_AreaHeader_Id into nn
                            from m in nn.DefaultIfEmpty()
                            join l in db.PN_PackingTagMCP_PlateNos on m.PN_PackingTagMCP_PlateNos_Id equals l.ID into ll
                            from k in ll.DefaultIfEmpty()
                            where !new[] { 0, 3, 5 }.Contains(z.Status) && k.ID == item
                            select new
                            {
                                z.ID,
                                z.ProductionOrderIDMCP,
                                z.Line,
                                s.Factory,
                                z.ShopName,
                                z.Seq,
                                z.ProductID,
                                z.ProductName,
                                z.ProductDetail,
                                LabelQty = x != null ? x.Qty : z.LabelQty,
                                LabelSubIndex = x != null ? x.LabelSubIndex : (int?)null,
                                z.StdPack,
                                z.ProductionOrderIDTLP,
                                z.Po,
                                z.PoItem,
                                z.DoItem,
                                z.DeliveryDate,
                                z.DeliveryTimeText,
                                z.Status,
                                RePrint = x != null ? x.RePrint : (int?)null,
                                StatusName = (z.Status == 1) ? w.Name : (z.Status == 2 && x != null && (x.Status == 4 || x.Status == 6)) ? u.Name : null,
                                CreateUser = z.Create_ByUser,
                                CreateDate = z.Create_ByDate,
                                PrintUser = z.Status == 2 ? z.Update_ByUser : null,
                                PrintDate = z.Status == 2 ? (DateTime?)z.Update_ByDate : null,
                                CheckUser = x != null && x.Status == 6 ? x.Update_ByUser : null,
                                CheckDate = x != null && x.Status == 6 ? (DateTime?)x.Update_ByDate : null,
                                AreaName = o != null ? o.Name : null,
                                PlateNo = m != null ? k.PlateNo : null,
                                PlateDate = m != null ? (DateTime?)k.Start_ByDate : null
                            }).OrderBy(r => r.ID).ThenBy(r => r.LabelSubIndex == null).ThenBy(r => r.LabelSubIndex ?? 0).ToList<object>();

                return data;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        #endregion

        #region All Page Api

        [HttpGet("Get_PackingTagMCP_User")]
        public ActionResult Get_PackingTagMCP_User(string user)
        {
            try
            {
                var data = db.Get_Employee.FromSqlRaw("EXEC Get_Biosoft_Employee_Name {0}", user).AsEnumerable().FirstOrDefault();

                if (data == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบ User นี้ในระบบ");
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        #endregion
    }
}
