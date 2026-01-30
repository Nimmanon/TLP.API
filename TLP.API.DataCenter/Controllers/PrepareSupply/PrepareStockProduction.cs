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
    public class PrepareStockProduction : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        private readonly TLP.API.DataCenter.fnDataBiosoft fnDataBiosoft;
        public PrepareStockProduction(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
            this.fnDataBiosoft = new fnDataBiosoft(db);
        }

        [HttpGet("CheckShelfUseStatus_PP/{Shelf}")]
        public ActionResult CheckShelfUseStatus_PP(string Shelf)
        {
            try
            {
                var data = db.PC_PrepareSupply_Shelfs.Where(x => x.Shelf == Shelf && x.UseStatus == true && x.Responsible == "PP").Select(x => x).FirstOrDefault();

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
        public static string Base64Encode(string value)
        {
            var valueBytes = System.Text.Encoding.UTF8.GetBytes(value);
            return System.Convert.ToBase64String(valueBytes);
        }

        [HttpPut("ScanTag_Start/{base64Barcode}/{Shelf}/{EmpID}")]
        public ActionResult ScanTag_Start(string base64Barcode, string Shelf, string EmpID)
        {
            try
            {
                string QR = DecodeBase64(base64Barcode);
                Int64 Barcode = Convert.ToInt64(DecodeBase64(base64Barcode));
                if (Barcode == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Tag ไม่ถูกต้อง !!!");
                }

                PC_PrepareSupply_PrepareOrder_LineAS pp = db.PC_PrepareSupply_PrepareOrder_LineASs.Where(x=>x.ProductionOrderID == Barcode).Select(x=>x).FirstOrDefault();

                if (pp == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("OrderID เลขที่ : " + Barcode.ToString() + " ยังไม่ถูกจ่ายออกจาก PC !!!");
                }
                else if (pp.PP_ReceiveDateTime != null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("OrderID เลขที่ : " + Barcode.ToString() + " ถูกเก็บเข้า Location แล้ว !!!");
                }
                else if (pp.PP_IssueDateTime != null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("OrderID เลขที่ : " + Barcode.ToString() + " ถูกจ่ายออกจาก Location แล้ว !!!");
                }

                var findShelf = db.PC_PrepareSupply_Shelfs.Where(x => x.Shelf == Shelf && x.UseStatus == true && x.Responsible == "PP").Select(x => x).FirstOrDefault();
                if (findShelf == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Shelf ไม่ถูกต้อง !!!");
                }

                pp.PP_ReceiveBy = EmpID;
                pp.PP_ReceiveDateTime = DateTime.Now;
                pp.PP_ReceiveToShelf = Shelf.ToUpper();

                db.PC_PrepareSupply_PrepareOrder_LineASs.Update(pp);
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

        [HttpPut("CheckTagOrderID_BeforeEND/{base64Barcode}")] // ***
        public ActionResult CheckTagOrderID_BeforeEND(string base64Barcode)
        {
            try
            {
                Int64 Barcode = Convert.ToInt64(DecodeBase64(base64Barcode));
                if (Barcode == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Tag ไม่ถูกต้อง !!!");
                }

                PC_PrepareSupply_PrepareOrder_LineAS pp = db.PC_PrepareSupply_PrepareOrder_LineASs.Where(x => x.ProductionOrderID == Barcode).Select(x => x).FirstOrDefault();

                if (pp == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("OrderID เลขที่ : " + Barcode.ToString() + " ยังไม่ถูกจ่ายออกจาก PC !!!");
                }
                else if (pp.PP_IssueDateTime != null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("OrderID เลขที่ : " + Barcode.ToString() + " ถูกจ่ายออกจาก Location แล้ว !!!");
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Base64Encode(Barcode.ToString()));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut("CheckTagTaskID_BeforeEND/{base64Barcode}")] // ***
        public ActionResult CheckTagTaskID_BeforeEND(string base64Barcode)
        {
            try
            {
                Int64 Barcode = Convert.ToInt64(DecodeBase64(base64Barcode));
                if (Barcode == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Tag ไม่ถูกต้อง !!!");
                }

                var relation = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => x.ProductionOrderID == db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.Where(y => y.TaskID == Barcode).Select(y => y.ProductionOrderID).FirstOrDefault()).Select(x => new { x.ProductionOrderID, x.MainOrder, x.WO, x.ProductSpecificationID }).FirstOrDefault();

                Int64 orderId = 0;

                if (relation.MainOrder == true)
                {
                    orderId = relation.ProductionOrderID;
                }
                else
                {
                    orderId = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => x.WO == relation.WO || x.ProductSpecificationID == relation.ProductSpecificationID).Select(x => x.ProductionOrderID).FirstOrDefault();
                }

                if (orderId == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบ Production Order ของ TaskID นี้ : " + Barcode);
                }

                PC_PrepareSupply_PrepareOrder_LineAS pp = db.PC_PrepareSupply_PrepareOrder_LineASs.Where(x => x.ProductionOrderID == orderId).Select(x => x).FirstOrDefault();

                if (pp == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("OrderID เลขที่ : " + orderId.ToString() + " ยังไม่ถูกจ่ายออกจาก PC !!!");
                }
                else if (pp.PP_IssueDateTime != null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("OrderID เลขที่ : " + orderId.ToString() + " ถูกจ่ายออกจาก Location แล้ว !!!");
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Base64Encode(orderId.ToString()));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }             

        [HttpPut("ScanTag_End/{base64Barcode}/{EmpID}/{ToLine}/{IssueStatus}")] // ***
        public ActionResult ScanTag_End(string base64Barcode, string EmpID,string ToLine,bool IssueStatus)
        {
            try
            {
                Int64 Barcode = Convert.ToInt64(DecodeBase64(base64Barcode));
                if (Barcode == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Tag ไม่ถูกต้อง !!!");
                }

                PC_PrepareSupply_PrepareOrder_LineAS pp = db.PC_PrepareSupply_PrepareOrder_LineASs.Where(x => x.ProductionOrderID == Barcode).Select(x => x).FirstOrDefault();

                if (pp == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("OrderID เลขที่ : " + Barcode.ToString() + " ยังไม่ถูกจ่ายออกจาก PC !!!");
                }
                else if (pp.PP_ReceiveDateTime == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("OrderID เลขที่ : " + Barcode.ToString() + " ยังไม่ถูกรับเข้าระบบ PP !!!");
                }
                else if (pp.PP_IssueDateTime != null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("OrderID เลขที่ : " + Barcode.ToString() + " ถูกจ่ายออกจาก Location แล้ว !!!");
                }

                pp.PP_IssueBy = EmpID;
                pp.PP_IssueDateTime = DateTime.Now;
                pp.PP_ToLine = ToLine;
                pp.PP_IssueStatus = IssueStatus;

                db.PC_PrepareSupply_PrepareOrder_LineASs.Update(pp);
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

        [HttpGet("GetCheckProcess/{orderId}")] // ***
        public IActionResult GetCheckProcess(Int64 orderId)
        {
            try
            {
                var pp = db.PC_PrepareSupply_PrepareOrder_LineASs.Where(x => x.ProductionOrderID == orderId).Select(x => x).ToList();
                var cp = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => x.ProductionOrderID == orderId).Select(x => x).ToList();

                if (pp == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Production OrderId : " + orderId + " ไม่อยู่ในกระบวนการ !!!");
                }

                List<biosoftEmployee> emp = fnDataBiosoft.GetEmployee();

                var data = (from x in pp
                            select new
                            {
                                PackingStatusID = (x.PP_ReceiveDateTime == null && x.PP_IssueDateTime == null ? 1 :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime == null ? 2 :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime != null ? 3 : 0))),
                                PackingStatusName = (x.PP_ReceiveDateTime == null && x.PP_IssueDateTime == null ? "2.PC จ่ายออก" :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime == null ? "3.PP รับเข้าจุดเก็บ" :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime != null ? "4.PP จ่ายออก" : "?"))),
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderRequestedStartDate = x.ProductionOrderRequestedStartDate,
                                //ProductionOrderRequestedEndDate = x.
                                ProductID = x.ProductID,
                                ProductText = x.ProductText,
                                PlanedQty = x.PlanedQty,
                                PC_IssueBy = emp.Where(y => y.Code == x.PC_IssueBy).Select(y => y.Name).FirstOrDefault(),
                                PC_IssueDateTime = x.PC_IssueDateTime,
                                PP_ReceiveBy = emp.Where(y => y.Code == x.PP_ReceiveBy).Select(y => y.Name).FirstOrDefault(),
                                PP_ReceiveDateTime = x.PP_ReceiveDateTime,
                                PP_ReceiveToShelf = x.PP_ReceiveToShelf,
                                PP_IssueBy = emp.Where(y => y.Code == x.PP_IssueBy).Select(y => y.Name).FirstOrDefault(),
                                PP_IssueDateTime = x.PP_IssueDateTime,
                                SM_Fullfill = cp.Where(y => y.ProductionOrderID == x.ProductionOrderID).Select(y => y.SM_Fullfill).FirstOrDefault(),
                                IssueStatus = (x.PP_IssueDateTime == null ? "-"
                                             : x.PP_IssueDateTime != null && x.PP_IssueStatus == false ? "ขึ้นไลน์"
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 0 ? "รอพิจารณา"
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 1 ? "จ่าย OS เต็ม Lot"
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 2 ? "จ่าย OS ไม่เต็ม Lot"
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 3 ? "พิจารณาขึ้นไลน์" : "?"),
                                PP_ToLine = x.PP_ToLine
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

        [HttpGet("GetCheckProcessByTask/{taskID}")] // ***
        public IActionResult GetCheckProcessByTask(Int64 taskID)
        {
            try
            {
                var relation = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => x.ProductionOrderID == db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.Where(y => y.TaskID == taskID).Select(y => y.ProductionOrderID).FirstOrDefault()).Select(x => new {x.ProductionOrderID,x.MainOrder, x.WO, x.ProductSpecificationID }).FirstOrDefault();

                Int64 orderId = 0;

                if (relation.MainOrder == true)
                {
                    orderId = relation.ProductionOrderID;
                }
                else
                {
                    orderId = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => x.WO == relation.WO || x.ProductSpecificationID == relation.ProductSpecificationID).Select(x => x.ProductionOrderID).FirstOrDefault();
                }

                if (orderId == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ไม่พบ Production Order ของ TaskID นี้ : " + taskID);
                }

                var pp = db.PC_PrepareSupply_PrepareOrder_LineASs.Where(x => x.ProductionOrderID == orderId).Select(x => x).ToList();
                var cp = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => x.ProductionOrderID == orderId).Select(x => x).ToList();

                if (pp == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Production OrderId : " + orderId + " ไม่อยู่ในกระบวนการ !!!");
                }

                List<biosoftEmployee> emp = fnDataBiosoft.GetEmployee();

                var data = (from x in pp
                            select new
                            {
                                PackingStatusID = (x.PP_ReceiveDateTime == null && x.PP_IssueDateTime == null ? 1 :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime == null ? 2 :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime != null ? 3 : 0))),
                                PackingStatusName = (x.PP_ReceiveDateTime == null && x.PP_IssueDateTime == null ? "2.PC จ่ายออก" :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime == null ? "3.PP รับเข้าจุดเก็บ" :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime != null ? "4.PP จ่ายออก" : "?"))),
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderRequestedStartDate = x.ProductionOrderRequestedStartDate,
                                ProductID = x.ProductID,
                                ProductText = x.ProductText,
                                PlanedQty = x.PlanedQty,
                                PC_IssueBy = emp.Where(y => y.Code == x.PC_IssueBy).Select(y => y.Name).FirstOrDefault(),
                                PC_IssueDateTime = x.PC_IssueDateTime,
                                PP_ReceiveBy = emp.Where(y => y.Code == x.PP_ReceiveBy).Select(y => y.Name).FirstOrDefault(),
                                PP_ReceiveDateTime = x.PP_ReceiveDateTime,
                                PP_ReceiveToShelf = x.PP_ReceiveToShelf,
                                PP_IssueBy = emp.Where(y => y.Code == x.PP_IssueBy).Select(y => y.Name).FirstOrDefault(),
                                PP_IssueDateTime = x.PP_IssueDateTime,
                                SM_Fullfill = cp.Where(y => y.ProductionOrderID == x.ProductionOrderID).Select(y => y.SM_Fullfill).FirstOrDefault(),
                                IssueStatus = (x.PP_IssueDateTime == null ? "-" 
                                             : x.PP_IssueDateTime != null && x.PP_IssueStatus == false ? "ขึ้นไลน์" 
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 0 ? "รอพิจารณา" 
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 1 ? "จ่าย OS เต็ม Lot" 
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 2 ? "จ่าย OS ไม่เต็ม Lot" 
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 3 ? "พิจารณาขึ้นไลน์" : "?"),
                                PP_ToLine = x.PP_ToLine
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

        [HttpGet("GetCheckProcessByPcIssueDate/{fDate}/{tDate}")] // ***
        public IActionResult GetCheckProcessByPcIssueDate(string fDate, string tDate)
        {
            try
            {
                string[] strfDate = fDate.Split("%2F");
                string[] strtDate = tDate.Split("%2F");

                DateTime _fDate = new DateTime(Convert.ToInt32(strfDate[2]), Convert.ToInt32(strfDate[1]), Convert.ToInt32(strfDate[0]), 0, 0, 0);
                DateTime _tDate = new DateTime(Convert.ToInt32(strtDate[2]), Convert.ToInt32(strtDate[1]), Convert.ToInt32(strtDate[0]), 23, 59, 59);

                var pp = db.PC_PrepareSupply_PrepareOrder_LineASs.Where(x => x.PC_IssueDateTime >= _fDate && x.PC_IssueDateTime <= _tDate).Select(x => x).ToList();

                List<long> listOrderID = pp.GroupBy(x => x.ProductionOrderID).Select(x => x.Key).ToList();

                var cp = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => listOrderID.Contains(x.ProductionOrderID) ).Select(x => x).ToList();

                if (pp == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(null);
                }

                List<biosoftEmployee> emp = fnDataBiosoft.GetEmployee();

                var data = (from x in pp
                            select new
                            {
                                PackingStatusID = (x.PP_ReceiveDateTime == null && x.PP_IssueDateTime == null ? 1 :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime == null ? 2 :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime != null ? 3 : 0))),
                                PackingStatusName = (x.PP_ReceiveDateTime == null && x.PP_IssueDateTime == null ? "2.PC จ่ายออก" :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime == null ? "3.PP รับเข้าจุดเก็บ" :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime != null ? "4.PP จ่ายออก" : "?"))),
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderRequestedStartDate = x.ProductionOrderRequestedStartDate,
                                ProductID = x.ProductID,
                                ProductText = x.ProductText,
                                PlanedQty = x.PlanedQty,
                                PC_IssueBy = emp.Where(y => y.Code == x.PC_IssueBy).Select(y => y.Name).FirstOrDefault(),
                                PC_IssueDateTime = x.PC_IssueDateTime,
                                PP_ReceiveBy = emp.Where(y => y.Code == x.PP_ReceiveBy).Select(y => y.Name).FirstOrDefault(),
                                PP_ReceiveDateTime = x.PP_ReceiveDateTime,
                                PP_ReceiveToShelf = x.PP_ReceiveToShelf,
                                PP_IssueBy = emp.Where(y => y.Code == x.PP_IssueBy).Select(y => y.Name).FirstOrDefault(),
                                PP_IssueDateTime = x.PP_IssueDateTime,
                                SM_Fullfill = cp.Where(y => y.ProductionOrderID == x.ProductionOrderID).Select(y => y.SM_Fullfill).FirstOrDefault(),
                                IssueStatus = (x.PP_IssueDateTime == null ? "-"
                                             : x.PP_IssueDateTime != null && x.PP_IssueStatus == false ? "ขึ้นไลน์"
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 0 ? "รอพิจารณา"
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 1 ? "จ่าย OS เต็ม Lot"
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 2 ? "จ่าย OS ไม่เต็ม Lot"
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 3 ? "พิจารณาขึ้นไลน์" : "?"),
                                PP_ToLine = x.PP_ToLine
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

        [HttpGet("GetCheckProcessOnhand")] // ***
        public IActionResult GetCheckProcessOnhand()
        {
            try
            {
                var pp = db.PC_PrepareSupply_PrepareOrder_LineASs.Where(x => x.PP_ReceiveDateTime != null && x.PP_IssueDateTime == null).Select(x => x).ToList();

                List<long> listOrderID = pp.GroupBy(x => x.ProductionOrderID).Select(x => x.Key).ToList();

                var cp = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => listOrderID.Contains(x.ProductionOrderID)).Select(x => x).ToList();

                if (pp == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(null);
                }

                List<biosoftEmployee> emp = fnDataBiosoft.GetEmployee();

                var data = (from x in pp
                            select new
                            {
                                PackingStatusID = (x.PP_ReceiveDateTime == null && x.PP_IssueDateTime == null ? 1 :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime == null ? 2 :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime != null ? 3 : 0))),
                                PackingStatusName = (x.PP_ReceiveDateTime == null && x.PP_IssueDateTime == null ? "2.PC จ่ายออก" :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime == null ? "3.PP รับเข้าจุดเก็บ" :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime != null ? "4.PP จ่ายออก" : "?"))),
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderRequestedStartDate = x.ProductionOrderRequestedStartDate,
                                ProductID = x.ProductID,
                                ProductText = x.ProductText,
                                PlanedQty = x.PlanedQty,
                                PC_IssueBy = emp.Where(y => y.Code == x.PC_IssueBy).Select(y => y.Name).FirstOrDefault(),
                                PC_IssueDateTime = x.PC_IssueDateTime,
                                PP_ReceiveBy = emp.Where(y => y.Code == x.PP_ReceiveBy).Select(y => y.Name).FirstOrDefault(),
                                PP_ReceiveDateTime = x.PP_ReceiveDateTime,
                                PP_ReceiveToShelf = x.PP_ReceiveToShelf,
                                PP_IssueBy = emp.Where(y => y.Code == x.PP_IssueBy).Select(y => y.Name).FirstOrDefault(),
                                PP_IssueDateTime = x.PP_IssueDateTime,
                                SM_Fullfill = cp.Where(y => y.ProductionOrderID == x.ProductionOrderID).Select(y => y.SM_Fullfill).FirstOrDefault(),
                                IssueStatus = (x.PP_IssueDateTime == null ? "-"
                                             : x.PP_IssueDateTime != null && x.PP_IssueStatus == false ? "ขึ้นไลน์"
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 0 ? "รอพิจารณา"
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 1 ? "จ่าย OS เต็ม Lot"
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 2 ? "จ่าย OS ไม่เต็ม Lot"
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 3 ? "พิจารณาขึ้นไลน์" : "?"),
                                PP_ToLine = x.PP_ToLine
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

        [HttpGet("GetStockProduction_InProcess")]
        public IActionResult GetStockProduction_InProcess()
        {
            try
            {
                var pp = db.PC_PrepareSupply_PrepareOrder_LineASs.Where(x => x.PP_IssueDateTime == null).Select(x => x).ToList();

                List<Int64> listProductionID_CP = new List<Int64>();
                foreach (var item in pp)
                {
                    listProductionID_CP.Add(item.ProductionOrderID);
                }

                //var cp = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => listProductionID_CP.Contains(x.ProductionOrderID)).Select(x => x).ToList();

                List<biosoftEmployee> emp = fnDataBiosoft.GetEmployee();

                var data = (from x in pp
                            select new
                            {
                                PackingStatusID = (x.PP_ReceiveDateTime == null && x.PP_IssueDateTime == null ? 1 :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime == null ? 2 :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime != null ? 3 : 0))),
                                PackingStatusName = (x.PP_ReceiveDateTime == null && x.PP_IssueDateTime == null ? "2.PC จ่ายออก" :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime == null ? "3.PP รับเข้าจุดเก็บ" :
                                               (x.PP_ReceiveDateTime != null && x.PP_IssueDateTime != null ? "4.PP จ่ายออก" : "?"))),
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderRequestedStartDate = x.ProductionOrderRequestedStartDate,
                                ProductID = x.ProductID,
                                ProductText = x.ProductText,
                                PlanedQty = x.PlanedQty,
                                PC_IssueBy = emp.Where(y => y.Code == x.PC_IssueBy).Select(y => y.Name).FirstOrDefault(),
                                PC_IssueDateTime = x.PC_IssueDateTime,
                                PP_ReceiveBy = emp.Where(y => y.Code == x.PP_ReceiveBy).Select(y => y.Name).FirstOrDefault(),
                                PP_ReceiveDateTime = x.PP_ReceiveDateTime,
                                PP_ReceiveToShelf = x.PP_ReceiveToShelf,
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

        [HttpGet("GetPendingConsiderationOS")] // *** ให้พี่ตัวเล็กเลือกสถานะ
        public IActionResult GetPendingConsiderationOS()
        {
            try
            {
                var pp = db.PC_PrepareSupply_PrepareOrder_LineASs.Where(x => x.PP_IssueStatus == true && x.OS_PoStatus == 0).Select(x => x).ToList();

                List<Int64> listOrderID = new List<Int64>();
                foreach (var item in pp)
                {
                    listOrderID.Add(item.ProductionOrderID);
                }

                var cp = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => listOrderID.Contains(x.ProductionOrderID)).Select(x => x).ToList();

                List<biosoftEmployee> emp = fnDataBiosoft.GetEmployee();

                var data = (from x in pp
                            select new
                            {
                                ProductionOrderID = x.ProductionOrderID,
                                ProductionOrderRequestedStartDate = x.ProductionOrderRequestedStartDate,
                                ProductID = x.ProductID,
                                ProductText = x.ProductText,
                                PlanedQty = x.PlanedQty,
                                PP_IssueBy = emp.Where(y => y.Code == x.PP_IssueBy).Select(y => y.Name).FirstOrDefault(),
                                PP_IssueDateTime = x.PP_IssueDateTime,
                                SM_Fullfill = cp.Where(y=>y.ProductionOrderID == x.ProductionOrderID).Select(y=>y.SM_Fullfill).FirstOrDefault(),
                                IssueStatus = (x.PP_IssueDateTime == null ? "-"
                                             : x.PP_IssueDateTime != null && x.PP_IssueStatus == false ? "ขึ้นไลน์"
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 0 ? "รอพิจารณา"
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 1 ? "จ่าย OS เต็ม Lot"
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 2 ? "จ่าย OS ไม่เต็ม Lot"
                                             : x.PP_IssueDateTime != null && x.OS_PoStatus == 3 ? "พิจารณาขึ้นไลน์" : "?"),
                                PP_ToLine = x.PP_ToLine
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

        [HttpPut("ConsiderationOS/{orderId}/{Consideration}")] // *** ให้พี่ตัวเล็กเลือกสถานะ
        public ActionResult CheckTagTaskID_BeforeEND(Int64 orderId,int Consideration)
        {
            try
            {
                PC_PrepareSupply_PrepareOrder_LineAS pp = db.PC_PrepareSupply_PrepareOrder_LineASs.Where(x => x.ProductionOrderID == orderId && x.PP_IssueDateTime != null && x.PP_IssueStatus == true && x.OS_PoStatus == 0).Select(x => x).FirstOrDefault();

                if (pp == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("OrderID เลขที่ : " + orderId.ToString() + " ไม่อยู่ในสถานะการพิจารณา");
                }

                pp.OS_PoStatus = Consideration;

                db.PC_PrepareSupply_PrepareOrder_LineASs.Update(pp);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(orderId);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }
    }
}
