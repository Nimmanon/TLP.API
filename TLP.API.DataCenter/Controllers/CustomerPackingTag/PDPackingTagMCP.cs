using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using TLP.API.DataCenter.dbContext;
using static TLP.API.DataCenter.Controllers.CustomerPackingTag.PackingTagMCP;
using TLP.API.DbModels;
using System.Linq;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Collections;
using System.Globalization;
using System.Runtime.CompilerServices;
using TLP.API.DataCenter.clsQueryModels;

namespace TLP.API.DataCenter.Controllers.CustomerPackingTag
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class PDPackingTagMCP : Controller
    {
        private readonly dbDataCenter_Context db;
        public PDPackingTagMCP(dbDataCenter_Context db)
        {
            this.db = db;
        }

        #region class Input Output

        public class cls_Input_ImportExcel_ExcelTagMcp
        {
            public string FileName { get; set; }
            public string User { get; set; }

            public List<cls_Input_ImportExcel_ExcelTagMcp_List> Lists { get; set; }
        }

        public class cls_Input_ImportExcel_ExcelTagMcp_List
        {
            public string ProductionOrderIdMcp { get; set; }
            public string Line { get; set; }
            public string ShopName { get; set; }
            public string Seq { get; set; }
            public string ProductName { get; set; }
            public string ProductDetail { get; set; }
            public int LabelQty { get; set; }
            public string ProductionOrderIdTlp { get; set; }
        }

        public class cls_Input_ImportExcel_DataCancel
        {
            public long Id { get; set; }
            public string User { get; set; }
        }

        public class cls_Input_PrintTagMCP_TagId
        {
            public List<long> Id { get; set; }
            public string User { get; set; }
        }

        #endregion

        #region Import Excel

        [HttpPost("Post_ImportExcel_ExcelTagMcp")]
        public ActionResult Post_ImportExcel_ExcelTagMcp(cls_Input_ImportExcel_ExcelTagMcp item)
        {
            try
            {
                DateTime now = DateTime.Now;

                var addph = new PD_PackingTagMCP_Header
                {
                    FileName = item.FileName,
                    Status = 1,
                    Create_ByUser = item.User,
                    Create_ByDate = now,
                    Update_ByUser = item.User,
                    Update_ByDate = now,
                };

                db.PD_PackingTagMCP_Headers.Add(addph);
                db.SaveChanges();

                var eh = false;

                List<PD_PackingTagMCP_Details> lpd = new List<PD_PackingTagMCP_Details>();

                foreach (var rd in item.Lists)
                {
                    //var excelDate = rd.DeliveryDate;
                    //var realDate = DateTime.FromOADate(excelDate);

                    var pd = new PD_PackingTagMCP_Details
                    {
                        PD_PackingTagMCP_Header_Id = addph.Id,
                        GroupGuid = null,
                        ProductionOrderIDMCP = rd.ProductionOrderIdMcp,
                        Line = rd.Line,
                        ShopName = rd.ShopName,
                        Seq = rd.Seq,
                        ProductID = null,//ตามหลัง//
                        ProductName = rd.ProductName,
                        ProductDetail = rd.ProductDetail,
                        LabelQty = rd.LabelQty,
                        StdPack = 0,//ตามหลัง//
                        ProductionOrderIDTLP = rd.ProductionOrderIdTlp,
                        Status = 2,
                        ErrorMessage = null,//ถ้าเจอ//
                        Create_ByUser = item.User,
                        Create_ByDate = now,
                        Update_ByUser = item.User,
                        Update_ByDate = now,
                    };

                    var pohs = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(z => z.ProductionOrderID == long.Parse(pd.ProductionOrderIDTLP)).FirstOrDefault();

                    if (pohs == null)
                    {
                        eh = true;
                        pd.Status = 1;
                        pd.ErrorMessage = "ไม่พบ Production Order Id TLP";
                        lpd.Add(pd);
                        continue;
                    }
                    else if (pohs.ProductText != pd.ProductName)
                    {
                        eh = true;
                        pd.Status = 1;
                        pd.ErrorMessage = "Product Name ไม่เหมือนกัน";
                        lpd.Add(pd);
                        continue;
                    }
                    else
                    {
                        pd.ProductID = pohs.ProductID;
                    }

                    var pds = db.DUMPDATA_SAP_ProductDatas.Where(z => z.ProductId == pd.ProductID).FirstOrDefault();

                    if (pds == null)
                    {
                        eh = true;
                        pd.Status = 1;
                        pd.ErrorMessage = "ไม่พบ Product Name";
                        lpd.Add(pd);
                        continue;
                    }
                    else if (pds.ProductPacking == 0)
                    {
                        eh = true;
                        pd.Status = 1;
                        pd.ErrorMessage = "ไม่พบ Packing Standard";
                        lpd.Add(pd);
                        continue;
                    }
                    else
                    {
                        pd.StdPack = Convert.ToInt32(pds.ProductPacking);
                    }

                    lpd.Add(pd);
                }

                db.PD_PackingTagMCP_Details.AddRange(lpd);

                addph.Status = eh ? 2 : 3;
                db.PD_PackingTagMCP_Headers.Update(addph);

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(null);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("Get_ImportExcel_DataHeader")]
        public ActionResult Get_ImportExcel_DataHeader(string startDate, string endDate)
        {
            try
            {
                DateTime start = DateTime.ParseExact(startDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime end = DateTime.ParseExact(endDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).AddDays(1);

                var data = (from z in db.PD_PackingTagMCP_Headers
                            join y in db.PD_PackingTagMCP_Statuses on z.Status equals y.StatusCode
                            where y.Type == "Header" && z.Create_ByDate >= start && z.Create_ByDate < end
                            select new
                            {
                                z.Id,
                                z.FileName,
                                z.Status,
                                StatusName = y.Name,
                                ListAll = db.PD_PackingTagMCP_Details.Count(w => w.PD_PackingTagMCP_Header_Id == z.Id),
                                ListError = db.PD_PackingTagMCP_Details.Count(w => w.PD_PackingTagMCP_Header_Id == z.Id && w.Status == 1),
                                ListPrintWait = db.PD_PackingTagMCP_Details.Count(w => w.PD_PackingTagMCP_Header_Id == z.Id && w.Status == 2),
                                ListPrintFinish = db.PD_PackingTagMCP_Details.Count(w => w.PD_PackingTagMCP_Header_Id == z.Id && w.Status == 3),
                                ListPrintCancel = db.PD_PackingTagMCP_Details.Count(w => w.PD_PackingTagMCP_Header_Id == z.Id && w.Status == 0),
                                z.Create_ByUser,
                                z.Create_ByDate
                            }).OrderByDescending(x => x.Status == 2).ThenByDescending(x => x.Create_ByDate).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("Get_ImportExcel_ViewDetail")]
        public ActionResult Get_ImportExcel_ViewDetail(long headerId)
        {
            try
            {
                var data = (from z in db.PD_PackingTagMCP_Details
                            join y in db.PD_PackingTagMCP_Statuses on z.Status equals y.StatusCode
                            where y.Type == "Detail" && z.PD_PackingTagMCP_Header_Id == headerId
                            select new
                            {
                                z.Id,
                                z.ProductionOrderIDMCP,
                                z.Line,
                                z.ShopName,
                                z.Seq,
                                z.ProductID,
                                z.ProductName,
                                z.ProductDetail,
                                z.LabelQty,
                                z.StdPack,
                                z.ProductionOrderIDTLP,
                                z.Status,
                                StatusName = y.Name,
                                z.ErrorMessage,
                                z.Create_ByUser,
                                z.Create_ByDate,
                                z.Update_ByUser,
                                z.Update_ByDate
                            }).OrderBy(x => x.Status == 1 ? 1 : x.Status == 2 ? 2 : x.Status == 3 ? 3 : x.Status == 0 ? 4 : 99).ThenBy(x => x.Id).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("Post_ImportExcel_HeaderCancel")]
        public ActionResult Post_ImportExcel_HeaderCancel(cls_Input_ImportExcel_DataCancel item)
        {
            try
            {
                var hc = db.PD_PackingTagMCP_Headers.Where(x => x.Id == item.Id).FirstOrDefault();
                List<PD_PackingTagMCP_Details> dcList = db.PD_PackingTagMCP_Details.Where(x => x.PD_PackingTagMCP_Header_Id == item.Id && x.Status != 3).ToList();

                foreach (var dc in dcList)
                {
                    dc.Status = 0;
                    dc.Update_ByUser = item.User;
                    dc.Update_ByDate = DateTime.Now;
                }

                hc.Status = 0;
                hc.Update_ByUser = item.User;
                hc.Update_ByDate = DateTime.Now;

                db.PD_PackingTagMCP_Details.UpdateRange(dcList);
                db.PD_PackingTagMCP_Headers.Update(hc);

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(null);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("Post_ImportExcel_DetailCancel")]
        public ActionResult Post_ImportExcel_DetailCancel(cls_Input_ImportExcel_DataCancel item)
        {
            try
            {
                var dc = db.PD_PackingTagMCP_Details.Where(x => x.Id == item.Id && x.Status != 3).FirstOrDefault();

                if (dc == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult("ไม่สามารถยกเลิกงานนี้ได้ เนื่อจากสร้าง Tag ไปแล้ว");
                }

                dc.Status = 0;
                dc.Update_ByUser = item.User;
                dc.Update_ByDate = DateTime.Now;

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(null);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        #endregion

        #region Print Tag MCP

        [HttpGet("Get_PrintTagMCP_DataDetail")]
        public ActionResult Get_PrintTagMCP_DataDetail()
        {
            try
            {
                var data = (from z in db.PD_PackingTagMCP_Details
                            join y in db.PD_PackingTagMCP_Statuses on z.Status equals y.StatusCode
                            where y.Type == "Detail" && z.Status == 2
                            select new
                            {
                                z.Id,
                                z.ProductionOrderIDMCP,
                                z.Line,
                                z.ShopName,
                                z.Seq,
                                z.ProductID,
                                z.ProductName,
                                z.ProductDetail,
                                z.LabelQty,
                                z.StdPack,
                                z.ProductionOrderIDTLP,
                                StatusName = y.Name,
                            }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("Post_PrintTagMCP_PrintTag")]
        public ActionResult Post_PrintTagMCP_PrintTag(cls_Input_PrintTagMCP_TagId item)
        {
            try
            {
                DateTime now = DateTime.Now;

                var datadetail = db.PD_PackingTagMCP_Details.Where(z => item.Id.Contains(z.Id)).ToList();

                Guid text = Guid.NewGuid();

                foreach (var dd in datadetail)
                {
                    dd.GroupGuid = text;
                    dd.Status = 3;
                    dd.Pring_ByUser = item.User;
                    dd.Pring_ByDate = now;
                    dd.Update_ByUser = item.User;
                    dd.Update_ByDate = now;

                    int result = (int)Math.Ceiling((double)dd.LabelQty / dd.StdPack);
                    int remainingQty = dd.LabelQty;

                    List<PD_PackingTagMCP_Line> dl = new List<PD_PackingTagMCP_Line>();

                    for (var i = 0; i < result; i++)
                    {
                        int qty = remainingQty >= dd.StdPack ? dd.StdPack : remainingQty;

                        dl.Add(new PD_PackingTagMCP_Line
                        {
                            PD_PackingTagMCP_Details_Id = dd.Id,
                            GenerateDate = now.ToString("yyyyMMddHHmmss"),
                            LabelSubIndex = i + 1,
                            Qty = qty,
                            Status = 1,
                            RePrint = 0,
                            Create_ByUser = item.User,
                            Create_ByDate = now,
                            Update_ByUser = item.User,
                            Update_ByDate = now
                        });
                        remainingQty -= Math.Min(remainingQty, dd.StdPack);
                    }

                    db.PD_PackingTagMCP_Lines.AddRange(dl);
                    db.Update(dd);
                }

                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(text);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        #endregion

        #region Re Print Tag MCP

        [HttpGet("Get_RePrintTagMCP_DataRePrint")]
        public ActionResult Get_RePrintTagMCP_DataRePrint(string startDate, string endDate)
        {
            try
            {
                DateTime start = DateTime.ParseExact(startDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime end = DateTime.ParseExact(endDate, "dd/MM/yyyy", CultureInfo.InvariantCulture).AddDays(1);

                var data = (from z in db.PD_PackingTagMCP_Lines
                            join y in db.PD_PackingTagMCP_Details on z.PD_PackingTagMCP_Details_Id equals y.Id
                            join w in db.PD_PackingTagMCP_Statuses on z.Status equals w.StatusCode
                            where w.Type == "Line" && z.Status != 0 && y.Create_ByDate >= start && y.Create_ByDate < end
                            select new
                            {
                                z.Id,
                                y.ProductionOrderIDMCP,
                                y.Line,
                                y.ShopName,
                                y.Seq,
                                y.ProductID,
                                y.ProductName,
                                y.ProductDetail,
                                z.Qty,
                                z.LabelSubIndex,
                                y.StdPack,
                                y.ProductionOrderIDTLP,
                                StatusName = w.Name,
                                z.RePrint,
                                z.Update_ByUser,
                                z.Update_ByDate
                            }).ToList(); //.OrderByDescending(x => x.Status == 2).ThenByDescending(x => x.Create_ByDate).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        #endregion

        #region Report Tag MCP

        [HttpPost("Post_R_ProductionTagMCP_ShowData")]
        public ActionResult Post_R_ProductionTagMCP_ShowData(string item, bool status)
        {
            try
            {
                var data = status ? GetDataByGroup(item) : GetDataByLine(item);

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        private object GetDataByGroup(string item)
        {
            return (from z in db.PD_PackingTagMCP_Details
                    where z.GroupGuid == Guid.Parse(item)
                    select new
                    {
                        z.ProductionOrderIDMCP,
                        z.Line,
                        z.ShopName,
                        z.Seq,
                        z.ProductID,
                        z.ProductName,
                        z.ProductDetail,
                        z.StdPack,
                        z.ProductionOrderIDTLP,
                        MaxPage = db.PD_PackingTagMCP_Lines.Where(x => x.PD_PackingTagMCP_Details_Id == z.Id && x.Status != 0).Count(),
                        ListPackingTagMCPDetails = db.PD_PackingTagMCP_Lines.Where(x => x.PD_PackingTagMCP_Details_Id == z.Id && x.Status != 0).Select(x => new
                        {
                            x.PD_PackingTagMCP_Details_Id,
                            x.GenerateDate,
                            x.LabelSubIndex,
                            x.Qty,
                            x.RePrint,
                        }).ToList()
                    }).ToList();
        }

        private object GetDataByLine(string item)
        {
            var split = item.Split('|');

            var line = db.PD_PackingTagMCP_Lines.Where(z => z.Id == long.Parse(split[0])).FirstOrDefault();

            line.RePrint = int.Parse(split[2]);
            line.Update_ByUser = split[1];
            line.Update_ByDate = DateTime.Now;

            db.SaveChanges();

            return (from z in db.PD_PackingTagMCP_Lines
                    join y in db.PD_PackingTagMCP_Details on z.PD_PackingTagMCP_Details_Id equals y.Id
                    where z.Id == long.Parse(split[0])
                    select new
                    {
                        y.ProductionOrderIDMCP,
                        y.Line,
                        y.ShopName,
                        y.Seq,
                        y.ProductID,
                        y.ProductName,
                        y.ProductDetail,
                        y.StdPack,
                        y.ProductionOrderIDTLP,
                        MaxPage = db.PD_PackingTagMCP_Lines.Where(x => x.PD_PackingTagMCP_Details_Id == y.Id && x.Status != 0).Count(),
                        ListPackingTagMCPDetails = db.PD_PackingTagMCP_Lines.Where(x => x.Id == z.Id && x.Status != 0).Select(x => new
                        {
                            x.PD_PackingTagMCP_Details_Id,
                            x.GenerateDate,
                            x.LabelSubIndex,
                            x.Qty,
                            x.RePrint,
                        }).ToList()
                    }).ToList();
        }
        #endregion

        #region All Page Api

        [HttpGet("Get_RePackingTagMCP_User")]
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
