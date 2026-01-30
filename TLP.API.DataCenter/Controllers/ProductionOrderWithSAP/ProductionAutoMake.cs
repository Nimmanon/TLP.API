using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsSapModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.ProductionOrderWithSAP
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class ProductionAutoMake : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        public ProductionAutoMake(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        [HttpGet("Get_All_AutoMake")]
        public IActionResult Get_All_AutoMake()
        {
            try
            {
                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_All_AutoMakeHeader());
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Create_Doc_AutoMake")]
        public IActionResult Create_Doc_AutoMake(PD_AutoMake_Header listPD_AutoMake_Header)
        {
            try
            {
                DateTime now = DateTime.Now;
                listPD_AutoMake_Header.Status = 1;
                listPD_AutoMake_Header.CreateDate = now;

                int num = db.PD_AutoMake_Headers.Where(x => x.CreateDate.Year == now.Year && x.CreateDate.Month == now.Month && x.MatType == listPD_AutoMake_Header.MatType).Count() + 1;

                listPD_AutoMake_Header.DocId = "MAKE" + now.ToString("yyMM") + "-" + num.ToString().PadLeft(4, '0') + "-" + listPD_AutoMake_Header.MatType;

                List<string> errMeg = new List<string>();
                if (listPD_AutoMake_Header.PD_AutoMake_Details.Count > 0)
                {
                    foreach (var item in listPD_AutoMake_Header.PD_AutoMake_Details)
                    {
                        if (listPD_AutoMake_Header.MatType == "OS" && item.ProductID.Substring(0,2) != "13")
                        {
                            Response.StatusCode = StatusCodes.Status400BadRequest;
                            return new JsonResult("MatType กับ ProductID ของรายการไม่สัมพันธ์กัน !!");
                        }
                        else if (listPD_AutoMake_Header.MatType == "RM" && item.ProductID.Substring(0, 2) != "01")
                        {
                            Response.StatusCode = StatusCodes.Status400BadRequest;
                            return new JsonResult("MatType กับ ProductID ของรายการไม่สัมพันธ์กัน !!");
                        }
                        else if (listPD_AutoMake_Header.MatType == "SM" && item.ProductID.Substring(0, 2) != "03")
                        {
                            Response.StatusCode = StatusCodes.Status400BadRequest;
                            return new JsonResult("MatType กับ ProductID ของรายการไม่สัมพันธ์กัน !!");
                        }
                        //else if (listPD_AutoMake_Header.MatType == "ALL" )
                        //{

                        //}
                        //else
                        //{
                        //    Response.StatusCode = StatusCodes.Status400BadRequest;
                        //    return new JsonResult("MatType ไม่อยู่ในสถานะที่กำหนด !!");
                        //}

                        if (item.Quantity <= 0)
                        {
                            listPD_AutoMake_Header.PD_AutoMake_Details.Remove(item);
                            continue;
                        }

                        if (item.ProductionTaskID == 0 || item.OperationID == "" || item.ActivityID == ""
                            || item.LineItemGroupID == 0 || item.ProductID == "" || item.ProductName == ""
                            || item.IdentifiedStock == "")
                        {
                            errMeg.Add("IdentifiedStock : " + item.IdentifiedStock + "," + "ProductionOrderID : " + item.ProductionOrderID + " , ข้อมูลไม่ครบถ้วน !!!");

                            Response.StatusCode = StatusCodes.Status400BadRequest;
                            return new JsonResult(errMeg);
                        }
                    }
                }

                db.PD_AutoMake_Headers.Add(listPD_AutoMake_Header);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_All_AutoMakeHeader());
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
                PD_AutoMake_Header header = db.PD_AutoMake_Headers.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
                if (header.Status != 1 && header.Status != 2)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : สถานะการทำงานไม่อยู่ในขั้นตอนการยกเลิก Doc !!");
                }

                header.Status = 0;
                db.PD_AutoMake_Headers.Update(header);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_All_AutoMakeHeader());
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        private IEnumerable<object> Get_All_AutoMakeHeader()
        {
            try
            {
                var data = (from x in db.PD_AutoMake_Headers
                            orderby x.Id descending
                            select new
                            {
                                Id = x.Id,
                                DocId = x.DocId,
                                DocumentName = x.DocumentName,
                                ImportStatusName = (x.PD_AutoMake_Details.Count > 0 ? "มีรายการ Import" : "Not Found"),
                                ImportCount = x.PD_AutoMake_Details.Count,
                                CompleteDate = x.CompleteDate,
                                StatusCode = x.Status,
                                StatusName = (x.Status == 0 ? "Cancel" :
                                              x.Status == 1 ? "Create" :
                                              x.Status == 2 ? "รอตัดรายการ Make ตาม Order" :
                                              x.Status == 3 ? "กำลังทำรายการตัด Make ตาม Order" :
                                              x.Status == 4 ? "หยุดทำรายการตัด NG ตาม Order" :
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

        /***********************************************************************************/

        [HttpGet("Get_Doc_AutoMake")]
        public IActionResult Get_Doc_AutoMake(Int64 Id, int Tab)
        {
            try
            {
                if (Id == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : ระบุ Id ที่ต้องการค้นหา !!");
                }
                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_Doc_AutoMakeTab(Id, Tab));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Import_Detail_AutoMake")]
        public IActionResult Import_Detail_AutoMake(Int64 Id, List<PD_AutoMake_Detail> listPD_AutoMake_Detail)
        {
            try
            {
                if (Id == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : ระบุ Id ที่ต้องการImport !!");
                }

                PD_AutoMake_Header header = db.PD_AutoMake_Headers.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
                if (header.Status != 1 && header.Status != 2)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : สถานะการทำงานไม่อยู่ในขั้นตอน Import รายการได้ !!");
                }

                if (db.PD_AutoMake_Details.Where(x => x.PD_AutoMake_HeadeID == Id).Count() > 0)
                {
                    var removeList = db.PD_AutoMake_Details.Where(x => x.PD_AutoMake_HeadeID == Id);
                    db.PD_AutoMake_Details.RemoveRange(removeList);
                    db.SaveChanges();
                }

                List<string> errMeg = new List<string>();
                if (listPD_AutoMake_Detail.Count > 0)
                {
                    foreach (var item in listPD_AutoMake_Detail)
                    {
                        if (header.MatType == "OS" && item.ProductID.Substring(0, 2) != "13")
                        {
                            Response.StatusCode = StatusCodes.Status400BadRequest;
                            return new JsonResult("MatType กับ ProductID ของรายการไม่สัมพันธ์กัน !!");
                        }
                        else if (header.MatType == "RM" && item.ProductID.Substring(0, 2) != "01")
                        {
                            Response.StatusCode = StatusCodes.Status400BadRequest;
                            return new JsonResult("MatType กับ ProductID ของรายการไม่สัมพันธ์กัน !!");
                        }
                        else if (header.MatType == "SM" && item.ProductID.Substring(0, 2) != "03")
                        {
                            Response.StatusCode = StatusCodes.Status400BadRequest;
                            return new JsonResult("MatType กับ ProductID ของรายการไม่สัมพันธ์กัน !!");
                        }
                        else if (header.MatType == "ALL")
                        {

                        }
                        else
                        {
                            Response.StatusCode = StatusCodes.Status400BadRequest;
                            return new JsonResult("MatType ไม่อยู่ในสถานะที่กำหนด !!");
                        }

                        if (item.Quantity <= 0)
                        {
                            listPD_AutoMake_Detail.Remove(item);
                            continue;
                        }

                        if (item.ProductionTaskID == 0 || item.OperationID == "" || item.ActivityID == ""
                            || item.LineItemGroupID == 0 || item.ProductID == "" || item.ProductName == ""
                            || item.IdentifiedStock == "")
                        {
                            errMeg.Add("IdentifiedStock : " + item.IdentifiedStock + "," + "ProductionOrderID : " + item.ProductionOrderID + " , ข้อมูลไม่ครบถ้วน !!!");

                            Response.StatusCode = StatusCodes.Status400BadRequest;
                            return new JsonResult(errMeg);
                        }
                    }
                }

                header.Status = 1;
                db.PD_AutoMake_Headers.Update(header);
                db.PD_AutoMake_Details.AddRange(listPD_AutoMake_Detail);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_Doc_AutoMakeTab(Id, 2));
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
                PD_AutoMake_Header header = db.PD_AutoMake_Headers.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
                if (header.Status != 1 && header.Status != 2)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : สถานะการทำงานไม่อยู่ในขั้นตอนการลบ Import รายการได้ !!");
                }

                if (db.PD_AutoMake_Details.Where(x => x.PD_AutoMake_HeadeID == Id).Count() > 0)
                {
                    var removeList = db.PD_AutoMake_Details.Where(x => x.PD_AutoMake_HeadeID == Id);
                    db.PD_AutoMake_Details.RemoveRange(removeList);
                    db.SaveChanges();
                }

                header.Status = 1;
                header.CompleteDate = null;
                db.PD_AutoMake_Headers.Update(header);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_Doc_AutoMakeTab(Id, 2));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut("Change_Status_ReserveLot")]
        public IActionResult Change_Status_ReserveLot(Int64 Id, int Status)
        {
            try
            {
                if (Id == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : ระบุ Id ที่ต้องการเปลี่ยนสถานะ !!");
                }

                if (Status != 2 && Status != 4)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : ระบุสถานะไม่ถูกต้อง !!");
                }

                PD_AutoMake_Header header = db.PD_AutoMake_Headers.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
                if (Status == 2 && ( header.Status == 1 || header.Status == 4 ) )
                {
                    header.Status = Status;
                    db.PD_AutoMake_Headers.Update(header);
                    db.SaveChanges();
                }
                else if (Status == 4 && (header.Status == 2 || header.Status == 3))
                {
                    header.Status = Status;
                    db.PD_AutoMake_Headers.Update(header);
                    db.SaveChanges();
                }
                else
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : สถานะการทำงานไม่อยู่ในขั้นตอนการเปลี่ยนสถานะ รายการได้ !!");
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_Doc_AutoMakeTab(Id, 3));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        private IEnumerable<object> Get_Doc_AutoMakeTab(Int64 Id, int Tab)
        {
            try
            {
                if (Id == 0)
                {
                    return null;
                }

                if (Tab == 1)
                {
                    var data = (from x in db.PD_AutoMake_Headers
                                where x.Id == Id
                                select new
                                {
                                    Id = x.Id,
                                    DocId = x.DocId,
                                    DocumentName = x.DocumentName,
                                    ImportStatusName = (x.PD_AutoMake_Details.Count > 0 ? "มีรายการ Import" : "Not Found"),
                                    ImportCount = x.PD_AutoMake_Details.Count,
                                    CompleteDate = x.CompleteDate,
                                    StatusCode = x.Status,
                                    StatusName = (x.Status == 0 ? "Cancel" :
                                              x.Status == 1 ? "Create" :
                                              x.Status == 2 ? "กำลังทำรายการตัด Make ตาม Order" :
                                              x.Status == 3 ? "หยุดทำรายการตัด NG ตาม Order" :
                                              x.Status == 4 ? "Finish But Some Record Are Wrong" :
                                              x.Status == 5 ? "Complete" : ""),
                                    CreateDate = x.CreateDate
                                }).ToList();
                    return data;
                } // Tab 1 : ข้อมูลเอกสาร
                else if (Tab == 2)
                {
                    var data = (from x in db.PD_AutoMake_Details
                                where x.PD_AutoMake_HeadeID == Id
                                orderby x.ProductionOrderID
                                select new
                                {
                                    ProductionOrderID = x.ProductionOrderID,
                                    ProductionTaskID = x.ProductionTaskID,
                                    OperationID = x.OperationID,
                                    ActivityID = x.ActivityID,
                                    LineItemGroupID = x.LineItemGroupID,
                                    ProductID = x.ProductID,
                                    ProductName = x.ProductName,
                                    Quantity = x.Quantity,
                                    ProcessedBy = x.ProcessedBy,
                                    IdentifiedStock = x.IdentifiedStock,
                                    UnitCode = x.UnitCode,
                                    SourceLogisticsAreaID = x.SourceLogisticsAreaID,
                                    TargetLogisticsAreaID = x.TargetLogisticsAreaID
                                }).ToList();
                    return data;
                } // Tab 2 : ข้อมูลรายการ Import
                else if (Tab == 3)
                {
                    var data = (from x in db.PD_AutoMake_Headers
                                where x.Id == Id
                                select new
                                {
                                    Status = x.Status,
                                    ProgressRows = x.PD_AutoMake_Details.Where(y => y.Complete == true).Count().ToString()
                                                   + "/" + x.PD_AutoMake_Details.Count().ToString(),
                                    ProgressPercent = (Convert.ToDecimal(x.PD_AutoMake_Details.Where(y => y.Complete == true).Count()) / Convert.ToDecimal(x.PD_AutoMake_Details.Count())) * Convert.ToDecimal(100.00),
                                    PD_AutoMake_Details = (from y in x.PD_AutoMake_Details
                                                                  orderby y.ProductionOrderID
                                                                  select new
                                                                  {
                                                                      ProductionOrderID = y.ProductionOrderID,
                                                                      ProductionTaskID = y.ProductionTaskID,
                                                                      OperationID = y.OperationID,
                                                                      ActivityID = y.ActivityID,
                                                                      LineItemGroupID = y.LineItemGroupID,
                                                                      ProductID = y.ProductID,
                                                                      ProductName = y.ProductName,
                                                                      Quantity = y.Quantity,
                                                                      IdentifiedStock = y.IdentifiedStock,
                                                                      TargetLogisticsAreaID = y.TargetLogisticsAreaID,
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
                } // Tab 3 : หน้า Progress การตัด Make
                else if (Tab == 4)
                {
                    var data = (from x in db.PD_AutoMake_Headers
                                where x.Id == Id
                                select new
                                {
                                    Status = x.Status,
                                    PD_AutoMake_Details = (from y in x.PD_AutoMake_Details
                                                           where y.ErrorStep == true && y.MoveComplete == false
                                                           orderby y.ProductionOrderID
                                                           select new
                                                           {
                                                               Id = y.Id,
                                                               ProductionOrderID = y.ProductionOrderID,
                                                               ProductionTaskID = y.ProductionTaskID,
                                                               OperationID = y.OperationID,
                                                               ActivityID = y.ActivityID,
                                                               LineItemGroupID = y.LineItemGroupID,
                                                               ProductID = y.ProductID,
                                                               ProductName = y.ProductName,
                                                               Quantity = y.Quantity,
                                                               IdentifiedStock = y.IdentifiedStock,
                                                               TargetLogisticsAreaID = y.TargetLogisticsAreaID,
                                                               ErrorStep = y.ErrorStep,
                                                               MoveWait = y.MoveWait
                                                           })
                                }).ToList();
                    return data;
                } // Tab 4 : เลือกรายการ Move
                else if (Tab == 5)
                {
                    var data = (from x in db.PD_AutoMake_Headers
                                where x.Id == Id
                                select new
                                {
                                    Status = x.Status,
                                    MoveWaitCount = x.PD_AutoMake_Details.Where(y => y.MoveWait == true && y.MoveComplete == false).Count(),
                                    MoveDate = x.MoveDate,
                                    MoveConfirmationID = x.MoveConfirmationID                                    
                                }).ToList();
                    return data;
                } // Tab 5 : Move
                else if (Tab == 6)
                {
                    var data = (from x in db.PD_AutoMake_Headers
                                where x.Id == Id && x.Status == 6
                                select new
                                {
                                    Id = x.Id,
                                    DocId = x.DocId,
                                    DocName = x.DocumentName,
                                    Status = x.Status,
                                    CreateDate = x.CreateDate,
                                    CompleteDate = x.CompleteDate,
                                    MoveConfirmationID = x.MoveConfirmationID,
                                    MoveDate = x.MoveDate,
                                    Complete = (from y in x.PD_AutoMake_Details
                                                where y.Complete == true
                                                orderby y.ProductionOrderID
                                                select new
                                                {
                                                    ProductionOrderID = y.ProductionOrderID,
                                                    ProductionTaskID = y.ProductionTaskID,                                                 
                                                    ProductID = y.ProductID,
                                                    ProductName = y.ProductName,                                                    
                                                    IdentifiedStock = y.IdentifiedStock,
                                                    SourceLogisticsAreaID = y.TargetLogisticsAreaID,
                                                    Quantity = y.Quantity,
                                                }),
                                    Error = (from y in x.PD_AutoMake_Details
                                             where y.ErrorStep == true && y.MoveComplete == false
                                             orderby y.ProductionOrderID
                                             select new
                                             {
                                                 ProductionOrderID = y.ProductionOrderID,
                                                 ProductionTaskID = y.ProductionTaskID,
                                                 ProductID = y.ProductID,
                                                 ProductName = y.ProductName,
                                                 IdentifiedStock = y.IdentifiedStock,
                                                 SourceLogisticsAreaID = y.TargetLogisticsAreaID,
                                                 Quantity = y.Quantity,
                                             }),
                                    Move = (from y in x.PD_AutoMake_Details
                                             where y.MoveComplete == true
                                             orderby y.ProductionOrderID
                                             select new
                                             {
                                                 ProductionOrderID = y.ProductionOrderID,
                                                 ProductionTaskID = y.ProductionTaskID,
                                                 ProductID = y.ProductID,
                                                 ProductName = y.ProductName,
                                                 IdentifiedStock = y.IdentifiedStock,
                                                 SourceLogisticsAreaID = y.TargetLogisticsAreaID,
                                                 TargetLogisticsAreaID = "WH03-PREPARATION",
                                                 Quantity = y.Quantity,
                                             }),
                                }).ToList();
                    return data;
                } // Tab 6 : Report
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

        /***********************************************************************************/

        [HttpGet("Queue_Check_AutoMake")]
        public Int64 Queue_Check_AutoMake()
        {
            try
            {
                var doc = db.PD_AutoMake_Headers.Where(x => x.Status == 2 || x.Status == 3).Select(x => x).ToList();

                if (doc.Where(x => x.Status == 3).Count() > 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return 0;
                }

                Int64 Id = doc.Where(x => x.Status == 2).OrderBy(x => x.Id).Select(x => x.Id).FirstOrDefault();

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
            PD_AutoMake_Header header = db.PD_AutoMake_Headers.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
            if (header.Status != 2)
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return new JsonResult("Warning : สถานะการทำงานไม่อยู่ในขั้นตอน Make รายการได้ !!");
            }
            else
            {
                header.Status = 3;
                db.PD_AutoMake_Headers.Update(header);
                db.SaveChanges();
            }

            try
            {
                DateTime startNow = DateTime.Now;

                #region Group Data
                var groupDetail = db.PD_AutoMake_Details
                                .Where(x => x.PD_AutoMake_HeadeID == Id && x.Quantity > 0 && (x.ErrorStep == false && x.Complete == false))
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

                var groupReserveLot = db.PD_AutoMake_Details
                                            .Where(x => x.PD_AutoMake_HeadeID == Id && x.Quantity > 0)
                                            .GroupBy(x => new
                                            {
                                                x.ProductionOrderID,
                                                x.ProductionTaskID,
                                                x.OperationID,
                                                x.ActivityID,
                                                x.ProcessedBy,
                                                x.ProductID,
                                                x.TargetLogisticsAreaID,
                                                x.IdentifiedStock,
                                                x.UnitCode
                                            })
                                            .Select(x =>
                                            new
                                            {
                                                Key = (x.Key.ProductionOrderID.ToString() + "|" + x.Key.ProductionTaskID.ToString() + "|" + x.Key.OperationID + "|" + x.Key.ActivityID + "|" + x.Key.ProcessedBy),
                                                ProductID = x.Key.ProductID,
                                                TargetLogisticsAreaID = x.Key.TargetLogisticsAreaID,
                                                IdentifiedStockID = x.Key.IdentifiedStock,
                                                UnitCode = x.Key.UnitCode,
                                                ReserveQty = x.Sum(y => y.Quantity)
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
                //DateTime nowUTC = new DateTime(2025, 10, 31).AddHours(-7);
                string strNow = nowUTC.Year.ToString() + "-" + nowUTC.Month.ToString().PadLeft(2, '0') + "-" + nowUTC.Day.ToString().PadLeft(2, '0')
                                      + "T" + nowUTC.Hour.ToString().PadLeft(2, '0') + ":" + nowUTC.Minute.ToString().PadLeft(2, '0') + ":" + nowUTC.Second.ToString().PadLeft(2, '0');

                foreach (var grp in preData.Where(x => x.ReserveLot.Sum(y => y.ReserveQty) > 0))
                {
                    /********************************* จบสถานะหยุดทำงาน *********************************/
                    int Stop = db.PD_AutoMake_Headers.Where(x => x.Id == Id).Select(x => x.Status).First();
                    if (Stop == 4)
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult("Warning : หยุกการตัดรายการ !!");
                    }
                    /**********************************************************************************/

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
                        Step_3_Detail = Step_3_Detail + "<SourceLogisticsAreaID>" + item.TargetLogisticsAreaID + "</SourceLogisticsAreaID>\r\n";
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
                                    .Where(y => y.LineItemGroupID == "$DEFAULT" && y.ConfirmationMethodCode == "2" /*&& y.SourceLogisticsAreaID == SourceLogisticsAreaID*/ && y.ConfirmationFinished == null && (y.TotalConfirmedQuantity.text == "0.0" || y.TotalConfirmedQuantity.text == "0")))
                            {
                                List<string> usedIdentifi = new List<string>();
                                usedIdentifi.AddRange(listConfirm.Select(a => a.IdentifiedStockID).ToArray());

                                MaterialInputConfirm confirm = new MaterialInputConfirm();

                                confirm.OperationUUID = OperationUUID;
                                confirm.ActivityID = grp.ActivityID;
                                confirm.ActivityUUID = ConfirmationGroup.Activity.Where(z => z.ActivityID == grp.ActivityID).Select(z => z.ActivityUUID).FirstOrDefault();
                                confirm.MaterialInputUUID = MaterialInput.MaterialInputUUID;
                                var Lot = grp.ReserveLot.Where(z => z.ProductID == MaterialInput.ProductID && !usedIdentifi.Contains(z.IdentifiedStockID)).FirstOrDefault();
                                if (Lot == null){continue;}//ข้ามในกรณี Condition ไม่ตรงกัน
                                confirm.SourceLogisticsAreaID = Lot.TargetLogisticsAreaID;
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
                        Step_5_Detail = Step_5_Detail + "<SourceLogisticsAreaID>" + item.SourceLogisticsAreaID + "</SourceLogisticsAreaID>\r\n";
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

                    sapReturnMessageWebAPI msgWebAPI_step5_Query = fnDataSap.Confirm_MaterialInput("ProdService", Step_5_textXml, (listConfirm.Count > 1 ? true : false));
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

                    updateGroupDetail(grp.Key, 7, false, "All Step Complete", null);
                }

                DateTime endNow = DateTime.Now;

                header.Status = (db.PD_AutoMake_Details.Where(x => x.PD_AutoMake_HeadeID == Id && x.Complete == false).Count() > 0 ? 5 : 6);
                header.CompleteDate = (header.Status == 5 ? null : DateTime.Now);
                db.PD_AutoMake_Headers.Update(header);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Loop Finished" + Environment.NewLine
                                    + "Start Step : " + startNow.ToShortDateString() + " " + startNow.ToLongTimeString() + Environment.NewLine
                                    + "End Step : " + endNow.ToShortDateString() + " " + endNow.ToLongTimeString());
            }
            catch (Exception ex)
            {
                header.Status = 7;
                db.PD_AutoMake_Headers.Update(header);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        private string updateGroupDetail(string grpKey, int Step, bool Error, string Message, string LastXmlText)
        {
            try
            {
                string[] srt_grpKey = grpKey.Split("|");

                List<PD_AutoMake_Detail> detail = new List<PD_AutoMake_Detail>();
                detail.AddRange(db.PD_AutoMake_Details.Where(x => (x.ProductionOrderID == Convert.ToInt64(srt_grpKey[0]) &&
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

                db.PD_AutoMake_Details.UpdateRange(detail);
                db.SaveChanges();

                return "Pass";
            }
            catch (Exception ex)
            {
                return ex.Message;
                throw;
            }
        }

        /***********************************************************************************/

        [HttpPut("SelectErrorAllEvent")]
        public IActionResult SelectErrorAllEvent(Int64 Id , bool SelectAll)
        {
            try
            {
                var ErrorDetails = db.PD_AutoMake_Details.Where(x => x.PD_AutoMake_HeadeID == Id && x.ErrorStep == true && x.PD_AutoMake_Header.Status == 5).Select(x => x).ToList();

                if (ErrorDetails.Count == 0)
                {
                    Response.StatusCode = StatusCodes.Status500InternalServerError;
                    return new JsonResult("ไม่สามารถแก้ไขข้อมูลได้ !!");
                }

                foreach (var item in ErrorDetails)
                {
                    if (SelectAll == true)
                    {
                        item.MoveWait = true;
                    }
                    else if (SelectAll == false)
                    {
                        item.MoveWait = false;
                    }
                }
                db.PD_AutoMake_Details.UpdateRange(ErrorDetails);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_Doc_AutoMakeTab(Id,4));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut("SelectErrorRowEvent")]
        public IActionResult SelectErrorRowEvent(Int64 Id, Int64 RowId, bool SelectRow)
        {
            try
            {
                var ErrorDetail = db.PD_AutoMake_Details.Where(x => x.PD_AutoMake_HeadeID == Id && x.Id == RowId && x.ErrorStep == true && x.PD_AutoMake_Header.Status == 5).Select(x => x).FirstOrDefault();
                ErrorDetail.MoveWait = SelectRow;

                if (ErrorDetail == null)
                {
                    Response.StatusCode = StatusCodes.Status500InternalServerError;
                    return new JsonResult("ไม่สามารถแก้ไขข้อมูลได้ !!");
                }

                db.PD_AutoMake_Details.Update(ErrorDetail);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_Doc_AutoMakeTab(Id, 4));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("GoodsMovementErrorRows")]
        public IActionResult GoodsMovementErrorRows(Int64 Id)
        {
            try
            {
                var header = db.PD_AutoMake_Headers.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
                var ErrorDetail = db.PD_AutoMake_Details.Where(x => x.PD_AutoMake_HeadeID == Id && x.ErrorStep == true && x.MoveWait == true && x.PD_AutoMake_Header.Status == 5).Select(x => x).ToList();
     
                if (ErrorDetail.Count == 0)
                {
                    Response.StatusCode = StatusCodes.Status500InternalServerError;
                    return new JsonResult("ไม่มีข้อมูลให้ GoodsMovement ได้ !!");
                }

                DateTime now = DateTime.Now;
                DateTime nowUTC = now.AddHours(-7);
                string strNow = nowUTC.Year.ToString() + "-" + nowUTC.Month.ToString().PadLeft(2, '0') + "-" + nowUTC.Day.ToString().PadLeft(2, '0')
                                      + "T" + nowUTC.Hour.ToString().PadLeft(2, '0') + ":" + nowUTC.Minute.ToString().PadLeft(2, '0') + ":" + nowUTC.Second.ToString().PadLeft(2, '0');

                string strXmlDetail = "";

                int ExternalItemID = 10000;
                foreach (var item in ErrorDetail)
                {
                    item.MoveWait = false;
                    item.MoveComplete = true;

                    ExternalItemID = ExternalItemID + 1;
                    string loopXmlDetail = "";
                    loopXmlDetail = "   	    <InventoryChangeItemGoodsMovement>\r\n";
                    loopXmlDetail = loopXmlDetail + "                       <ExternalItemID>" + ExternalItemID + "</ExternalItemID>\r\n";
                    loopXmlDetail = loopXmlDetail + "                       <MaterialInternalID>" + item.ProductID + "</MaterialInternalID>\r\n";
                    loopXmlDetail = loopXmlDetail + "                       <OwnerPartyInternalID>TLP1</OwnerPartyInternalID>\r\n";
                    loopXmlDetail = loopXmlDetail + "                       <InventoryRestrictedUseIndicator>false</InventoryRestrictedUseIndicator>\r\n";
                    loopXmlDetail = loopXmlDetail + "                       <InventoryStockStatusCode></InventoryStockStatusCode>\r\n";
                    loopXmlDetail = loopXmlDetail + "                       <IdentifiedStockID>" + item.IdentifiedStock + "</IdentifiedStockID>\r\n";
                    loopXmlDetail = loopXmlDetail + "                       <SourceLogisticsAreaID>" + item.SourceLogisticsAreaID + "</SourceLogisticsAreaID>\r\n";
                    loopXmlDetail = loopXmlDetail + "                       <TargetLogisticsAreaID>WH03-PREPARATION</TargetLogisticsAreaID>\r\n";
                    loopXmlDetail = loopXmlDetail + "                       <InventoryItemChangeQuantity>\r\n";
                    loopXmlDetail = loopXmlDetail + "                           <Quantity unitCode=\"" + item.UnitCode + "\">" + item.Quantity + "</Quantity>\r\n";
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
                strXmlHeader = strXmlHeader + "                 <ExternalID>" + header.DocId + "</ExternalID>\r\n";
                strXmlHeader = strXmlHeader + "                 <SiteID>TLP1-FG</SiteID>\r\n";
                strXmlHeader = strXmlHeader + "                 <TransactionDateTime timeZoneCode=\"UTC\">" + strNow + ".000Z</TransactionDateTime>\r\n";

                strXmlHeader = strXmlHeader + strXmlDetail;

                strXmlHeader = strXmlHeader + "             </GoodsAndActivityConfirmation>\r\n";
                strXmlHeader = strXmlHeader + "        </glob:GoodsAndActivityConfirmationGoodsMovement>\r\n";
                strXmlHeader = strXmlHeader + "    </soapenv:Body>\r\n";
                strXmlHeader = strXmlHeader + "</soapenv:Envelope>";

                #region ChangeStatus
                header.Status = 8;
                db.PD_AutoMake_Headers.Update(header);
                db.SaveChanges();
                #endregion

                sapReturnMessageWebAPI msgWebAPI = fnDataSap.Post_GoodMovement("ProdService", strXmlHeader);

                if (msgWebAPI.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    Response.StatusCode = StatusCodes.Status500InternalServerError;
                    return new JsonResult(msgWebAPI.Message);
                }

                header.Status = 6;
                header.CompleteDate = DateTime.Now;
                header.MoveDate = DateTime.Now;
                header.MoveConfirmationID = Convert.ToInt64(msgWebAPI.GACID);
                db.PD_AutoMake_Headers.Update(header);
                db.PD_AutoMake_Details.UpdateRange(ErrorDetail);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_Doc_AutoMakeTab(Id, 5));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        /***********************************************************************************/
    }
}
