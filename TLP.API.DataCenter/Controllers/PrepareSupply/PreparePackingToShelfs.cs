using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsBioSoftModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.PrepareSupply
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class PreparePackingToShelfs : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        private readonly TLP.API.DataCenter.fnDataBiosoft fnDataBiosoft;
        public PreparePackingToShelfs(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
            this.fnDataBiosoft = new fnDataBiosoft(db);
        }

        [HttpGet("CheckShelfUseStatus_PC/{Shelf}")]
        public ActionResult CheckShelfUseStatus_PC(string Shelf)
        {
            try
            {
                var data = db.PC_PrepareSupply_Shelfs.Where(x => x.Shelf == Shelf && x.UseStatus == true && x.Responsible == "PC").Select(x => x).FirstOrDefault();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        private static string DecodeBase64(string value)
        {
            var valueBytes = System.Convert.FromBase64String(value);
            return Encoding.UTF8.GetString(valueBytes);
        }

        [HttpPost("ScanTag_Start/{base64QR}/{Shelf}/{EmpID}")]
        public ActionResult ScanTag_Start(string base64QR,string Shelf,string EmpID)
        {
            try
            {
                string QR = DecodeBase64(base64QR);
                if (QR.Length == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Tag ไม่ถูกต้อง !!!");
                }

                string[] splitQR = QR.Split(';');

                if (splitQR.Length == 1)
                {
                    splitQR = QR.Split('|');
                }
                if (splitQR.Length == 1)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Tag ไม่ถูกต้อง !!!");
                }

                if (splitQR.Length != 6)//5
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Tag Format ไม่ถูกต้อง !!!");
                }

                var findShelf = db.PC_PrepareSupply_Shelfs.Where(x => x.Shelf == Shelf && x.UseStatus == true && x.Responsible == "PC").Select(x => x).FirstOrDefault();
                if (findShelf == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Shelf ไม่ถูกต้อง !!!");
                }

                var findEmp = fnDataBiosoft.top1FindEmployee(EmpID);
                if (findEmp == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("EmpID ไม่ถูกต้อง !!!");
                }

                //01-04-000104-000004-01;WH04-ADJ;20211215-0102;เลขOrderID;จำนวนQTY
                //01-01-000094-000002-02;CABLE TIE 4 inch(T18R-HS)(Light Green)-N;20241217-0104;จำนวนQTY;เลขOrderID;202412-000791

                PC_PrepareSupply_ScanTagPackingToShelf tag = new PC_PrepareSupply_ScanTagPackingToShelf();
                //tag.ProductionOrderID = Convert.ToInt64(splitQR[3].ToString());//4
                tag.ProductionOrderID = Convert.ToInt64(splitQR[4].ToString());
                tag.ProductionOrderRequestedStartDate = null;
                //tag.InputProduct = splitQR[0].ToString();//0
                //tag.SourceAreaID = splitQR[1].ToString();//"WH04-COMMON-AREA"
                //tag.IdentifiedStockID = splitQR[2].ToString();//2
                //tag.PackingQty = Convert.ToDecimal(splitQR[4].ToString());//3
                tag.InputProduct = splitQR[0].ToString();
                tag.SourceAreaID = "WH04-COMMON-AREA";
                tag.IdentifiedStockID = splitQR[2].ToString();
                tag.PackingQty = Convert.ToDecimal(splitQR[3].ToString());
                tag.ToShelf = findShelf.Shelf.ToUpper();
                tag.CreateBy = findEmp.Code;
                tag.StartDateTime = DateTime.Now;

                db.PC_PrepareSupply_ScanTagPackingToShelfs.Add(tag);
                db.SaveChanges();

                var data = (from x in db.PC_PrepareSupply_ScanTagPackingToShelfs
                            join y in db.DUMPDATA_SAP_MaterialDatas on x.InputProduct equals y.ProductId into aa
                            from a1 in aa.DefaultIfEmpty()
                            where x.EndDateTime == null && x.CreateBy == EmpID
                            select new
                            {
                                Id = x.Id,
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderRequestedStartDate = x.ProductionOrderRequestedStartDate,
                                InputProduct = x.InputProduct,
                                InputProductName = (a1 == null ? "" : a1.ProductName),
                                SourceAreaID = x.SourceAreaID,
                                IdentifiedStockID = x.IdentifiedStockID,
                                PackingQty = x.PackingQty,
                                ToShelf = x.ToShelf,
                                StartDateTime = x.StartDateTime                          
                            }).OrderByDescending(x => x.StartDateTime).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut("ScanTag_End/{base64QR}/{EmpID}")]
        public ActionResult ScanTag_End(string base64QR, string EmpID)
        {
            try
            {
                string QR = DecodeBase64(base64QR);
                if (QR.Length == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Tag ไม่ถูกต้อง !!!");
                }

                string[] splitQR = QR.Split(';');

                if (splitQR.Length == 1)
                {
                    splitQR = QR.Split('|');
                }
                if (splitQR.Length == 1)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Tag ไม่ถูกต้อง !!!");
                }

                if (splitQR.Length != 6) //5
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Tag Format ไม่ถูกต้อง !!!");
                }

                var findEmp = fnDataBiosoft.top1FindEmployee(EmpID);
                if (findEmp == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("EmpID ไม่ถูกต้อง !!!");
                }

                //01-04-000104-000004-01;WH04-ADJ;20211215-0102;เลขOrderID;จำนวนQTY
                //01-01-000094-000002-02;CABLE TIE 4 inch(T18R-HS)(Light Green)-N;20241217-0104;จำนวนQTY;เลขOrderID;202412-000791

                //string InputProduct = splitQR[0].ToString();//0
                //string SourceAreaID = splitQR[1].ToString();//"WH04-COMMON-AREA"
                //string IdentifiedStockID = splitQR[2].ToString();//2
                //Int64 ProductionOrderID = Convert.ToInt64(splitQR[3].ToString());//4
                //decimal PackingQty = Convert.ToDecimal(splitQR[4].ToString());//3

                string InputProduct = splitQR[0].ToString();
                string SourceAreaID = "WH04-COMMON-AREA";
                string IdentifiedStockID = splitQR[2].ToString();
                Int64 ProductionOrderID = Convert.ToInt64(splitQR[4].ToString());
                decimal PackingQty = Convert.ToDecimal(splitQR[3].ToString());

                PC_PrepareSupply_ScanTagPackingToShelf tag = db.PC_PrepareSupply_ScanTagPackingToShelfs
                                                               .Where(x => x.InputProduct == InputProduct && x.SourceAreaID == SourceAreaID && x.IdentifiedStockID == IdentifiedStockID && x.ProductionOrderID == ProductionOrderID && x.PackingQty == PackingQty && x.CreateBy == EmpID && x.EndDateTime == null)
                                                               .Select(x => x).OrderBy(x=>x.Id).FirstOrDefault();

                if (tag == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบ Tag นี้ในระบบ !!!");
                }

                tag.EndDateTime = DateTime.Now;

                db.PC_PrepareSupply_ScanTagPackingToShelfs.Update(tag);
                db.SaveChanges();

                var data = (from x in db.PC_PrepareSupply_ScanTagPackingToShelfs
                            join y in db.DUMPDATA_SAP_MaterialDatas on x.InputProduct equals y.ProductId into aa
                            from a1 in aa.DefaultIfEmpty()
                            where x.EndDateTime == null && x.CreateBy == EmpID
                            select new
                            {
                                Id = x.Id,
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderRequestedStartDate = x.ProductionOrderRequestedStartDate,
                                InputProduct = x.InputProduct,
                                InputProductName = (a1 == null ? "" : a1.ProductName),
                                SourceAreaID = x.SourceAreaID,
                                IdentifiedStockID = x.IdentifiedStockID,
                                PackingQty = x.PackingQty,
                                ToShelf = x.ToShelf,
                                StartDateTime = x.StartDateTime
                            }).OrderByDescending(x => x.StartDateTime).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpDelete("DeleteLine/{Id}/{EmpID}")]
        public ActionResult DeleteLine(Int64 Id, string EmpID)
        {
            try
            {
                var delete = db.PC_PrepareSupply_ScanTagPackingToShelfs.Where(x => x.Id == Id && x.CreateBy == EmpID).Select(x => x).FirstOrDefault();
                if (delete == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบรายการที่ต้องการลบ !!!");
                }

                db.Remove(delete);
                db.SaveChanges();

                var data = (from x in db.PC_PrepareSupply_ScanTagPackingToShelfs
                            join y in db.DUMPDATA_SAP_MaterialDatas on x.InputProduct equals y.ProductId into aa
                            from a1 in aa.DefaultIfEmpty()
                            where x.EndDateTime == null && x.CreateBy == EmpID
                            select new
                            {
                                Id = x.Id,
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderRequestedStartDate = x.ProductionOrderRequestedStartDate,
                                InputProduct = x.InputProduct,
                                InputProductName = (a1 == null ? "" : a1.ProductName),
                                SourceAreaID = x.SourceAreaID,
                                IdentifiedStockID = x.IdentifiedStockID,
                                PackingQty = x.PackingQty,
                                ToShelf = x.ToShelf,
                                StartDateTime = x.StartDateTime
                            }).OrderByDescending(x => x.StartDateTime).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("SupplyPacking_Issue/{base64Barcode}/{EmpID}")]
        public ActionResult SupplyPacking_Issue(string base64Barcode, string EmpID)
        {
            try
            {
                Int64 Barcode = Convert.ToInt64(DecodeBase64(base64Barcode));
                if (Barcode == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Tag ไม่ถูกต้อง !!!");
                }

                var findEmp = fnDataBiosoft.top1FindEmployee(EmpID);
                if (findEmp == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("EmpID ไม่ถูกต้อง !!!");
                }

                var chk = db.PC_PrepareSupply_PrepareOrder_LineASs.Where(x => x.ProductionOrderID == Barcode).Select(x => x).FirstOrDefault();
                if (chk != null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("OrderID เลขที่ : " + Barcode.ToString() + " ได้ถูกยิงจ่ายออกไปแล้ว !!!");
                }

                var prod = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => x.ProductionOrderID == Barcode).Select(x => x).FirstOrDefault();
                if (prod == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบ OrderID เลขที่ : " + Barcode.ToString() + " ในฐานข้อมูล TLP" + Environment.NewLine + "แจ้ง IT เพื่อปรับปรุง Production Order !!!" );
                }

                PC_PrepareSupply_PrepareOrder_LineAS pp = new PC_PrepareSupply_PrepareOrder_LineAS();
                pp.ProductionOrderID = prod.ProductionOrderID;
                pp.ProductionOrderRequestedStartDate = prod.RequestedStart;
                pp.ProductID = prod.ProductID;
                pp.ProductText = prod.ProductText;
                pp.PlanedQty = prod.PlanedQty;
                pp.PC_IssueBy = EmpID;
                pp.PC_IssueDateTime = DateTime.Now;

                db.PC_PrepareSupply_PrepareOrder_LineASs.Add(pp);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(pp);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("ScanTag_InProcessByUser/{EmpID}")]
        public ActionResult ScanTag_InProcessByUser(string EmpID)
        {
            try
            {
                var data = (from x in db.PC_PrepareSupply_ScanTagPackingToShelfs
                            join y in db.DUMPDATA_SAP_MaterialDatas on x.InputProduct equals y.ProductId into aa
                            from a1 in aa.DefaultIfEmpty()
                            where x.EndDateTime == null && x.CreateBy == EmpID
                            select new
                            {
                                Id = x.Id,
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderRequestedStartDate = x.ProductionOrderRequestedStartDate,
                                InputProduct = x.InputProduct,
                                InputProductName = (a1 == null ? "" : a1.ProductName),
                                SourceAreaID = x.SourceAreaID,
                                IdentifiedStockID = x.IdentifiedStockID,
                                PackingQty = x.PackingQty,
                                ToShelf = x.ToShelf,
                                StartDateTime = x.StartDateTime                               
                            }).OrderByDescending(x => x.StartDateTime).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("ScanTag_InProcess")]
        public ActionResult ScanTag_InProcess()
        {
            try
            {
                List<biosoftEmployee> emp = fnDataBiosoft.GetEmployee();

                var data = (from x in db.PC_PrepareSupply_ScanTagPackingToShelfs
                            join y in db.DUMPDATA_SAP_MaterialDatas on x.InputProduct equals y.ProductId into aa
                            from a1 in aa.DefaultIfEmpty()
                            where x.EndDateTime == null
                            select new
                            {
                                Id = x.Id,
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderRequestedStartDate = x.ProductionOrderRequestedStartDate,
                                InputProduct = x.InputProduct,
                                InputProductName = (a1 == null ? "" : a1.ProductName),
                                SourceAreaID = x.SourceAreaID,
                                IdentifiedStockID = x.IdentifiedStockID,
                                PackingQty = x.PackingQty,
                                ToShelf = x.ToShelf,
                                CreateBy = x.CreateBy,                               
                                StartDateTime = x.StartDateTime
                            }).ToList();

                var q = (from x in data
                         join y in emp.AsEnumerable() on x.CreateBy equals y.Code into bb
                         from b1 in bb.DefaultIfEmpty()
                         select new
                            {
                                Id = x.Id,
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderRequestedStartDate = x.ProductionOrderRequestedStartDate,
                                InputProduct = x.InputProduct,
                                InputProductName = x.InputProductName,
                                SourceAreaID = x.SourceAreaID,
                                IdentifiedStockID = x.IdentifiedStockID,
                                PackingQty = x.PackingQty,
                                ToShelf = x.ToShelf,
                                CreateBy = x.CreateBy,
                                CreateName = (b1 == null ? "" : b1.Name),
                                StartDateTime = x.StartDateTime
                            }).OrderByDescending(x => x.StartDateTime).ToList();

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
