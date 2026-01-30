using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.ProductionOrderWithSAP
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class ProductionOrderUpdateField : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        public ProductionOrderUpdateField(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        [HttpGet("Get_All_UpdateField")]
        public IActionResult Get_All_UpdateField()
        {
            try
            {
                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_All_UpdateFieldHeader());
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Create_Doc_ProductionOrderUpdateField")]
        public IActionResult Create_Doc_ProductionOrderUpdateField(PD_ProductionOrderUpdateFieldHeader listUpdateFieldHeader)
        {
            try
            {
                DateTime now = DateTime.Now;
                listUpdateFieldHeader.Status = 1;
                listUpdateFieldHeader.CreateDate = now;

                db.PD_ProductionOrderUpdateFieldHeaders.Add(listUpdateFieldHeader);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_All_UpdateFieldHeader());
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        private IEnumerable<object> Get_All_UpdateFieldHeader()
        {
            try
            {
                var data = (from x in db.PD_ProductionOrderUpdateFieldHeaders
                            orderby x.Id descending
                            select new
                            {
                                Id = x.Id,
                                DocumentName = x.DocumentName,                                      
                                StatusCode = x.Status,
                                StatusName = (x.Status == 0 ? "Cancel" :
                                              x.Status == 1 ? "Create" :
                                              x.Status == 2 ? "Wait For Update" :
                                              x.Status == 3 ? "Updating..." :
                                              x.Status == 4 ? "Stop" :
                                              x.Status == 5 ? "Finish But Some Record Are Wrong" :
                                              x.Status == 6 ? "Complete" :
                                              x.Status == 7 ? "Exception Error" : ""),
                                CreateDate = x.CreateDate,
                                CompleteDate = x.CompleteDate
                            }).ToList();

                return data;
            }
            catch (Exception)
            {
                return null;
                throw;
            }
        }

        /* Change Status */
        /**************************************************************/
        [HttpPut("Doc_Cancel")] // ! Status : 3 , 6
        public IActionResult Doc_Cancel(Int64 Id)
        {
            try
            {
                if (Id == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : ระบุ Id ที่ต้องการยกเลิก Doc !!");
                }
                PD_ProductionOrderUpdateFieldHeader header = db.PD_ProductionOrderUpdateFieldHeaders.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
                if (header.Status == 3 || header.Status == 6 )
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : สถานะการทำงานไม่อยู่ในขั้นตอนการยกเลิก Doc !!");
                }

                header.Status = 0;
                db.PD_ProductionOrderUpdateFieldHeaders.Update(header);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_All_UpdateFieldHeader());
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut("Doc_Stop")] // Status : 2 , 3 ( Return Details )
        public IActionResult Doc_Stop(Int64 Id)
        {
            try
            {
                if (Id == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : ระบุ Id ที่ต้องการยกเลิก Doc !!");
                }
                PD_ProductionOrderUpdateFieldHeader header = db.PD_ProductionOrderUpdateFieldHeaders.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
                if (header.Status != 2 && header.Status != 3)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : สถานะการทำงานไม่อยู่ในขั้นตอนให้ Stop !!");
                }

                header.Status = (header.Status == 2 ? 1 : 4 );
                db.PD_ProductionOrderUpdateFieldHeaders.Update(header);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_All_UpdateFieldDetail(Id));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPut("Doc_WaitForUpdate")] // Status : 1 , 4 ( Return Details )
        public IActionResult Doc_Update(Int64 Id)
        {
            try
            {
                if (Id == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : ระบุ Id ที่ต้องการยกเลิก Doc !!");
                }
                PD_ProductionOrderUpdateFieldHeader header = db.PD_ProductionOrderUpdateFieldHeaders.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
                if (header.Status != 1 && header.Status != 4)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : สถานะการทำงานไม่อยู่ในขั้นตอน Update !!");
                }

                header.Status = 2;
                db.PD_ProductionOrderUpdateFieldHeaders.Update(header);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_All_UpdateFieldDetail(Id));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }
        /**************************************************************/

        [HttpPost("Import_Detail")]
        public IActionResult Import_Detail(Int64 Id, List<PD_ProductionOrderUpdateFieldDetail> listUpdateFieldDetail)
        {
            try
            {
                if (Id == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : ระบุ Id ที่ต้องการImport !!");
                }
                PD_ProductionOrderUpdateFieldHeader header = db.PD_ProductionOrderUpdateFieldHeaders.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
                if (header.Status != 1)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : สถานะการทำงานไม่อยู่ในขั้นตอน Import รายการได้ !!");
                }

                if (db.PD_ProductionOrderUpdateFieldDetails.Where(x => x.PD_ProductionOrderUpdateFieldHeaderId == Id).Count() > 0)
                {
                    var removeList = db.PD_ProductionOrderUpdateFieldDetails.Where(x => x.PD_ProductionOrderUpdateFieldHeaderId == Id);
                    db.PD_ProductionOrderUpdateFieldDetails.RemoveRange(removeList);
                    db.SaveChanges();
                }

                db.PD_ProductionOrderUpdateFieldDetails.AddRange(listUpdateFieldDetail);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_All_UpdateFieldDetail(Id));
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
                PD_ProductionOrderUpdateFieldHeader header = db.PD_ProductionOrderUpdateFieldHeaders.Where(x => x.Id == Id).Select(x => x).FirstOrDefault();
                if (header.Status != 1)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Warning : สถานะการทำงานไม่อยู่ในขั้นตอนการลบ Import รายการได้ !!");
                }

                if (db.PD_ProductionOrderUpdateFieldDetails.Where(x => x.PD_ProductionOrderUpdateFieldHeaderId == Id).Count() > 0)
                {
                    var removeList = db.PD_ProductionOrderUpdateFieldDetails.Where(x => x.PD_ProductionOrderUpdateFieldHeaderId == Id);
                    db.PD_ProductionOrderUpdateFieldDetails.RemoveRange(removeList);
                    db.SaveChanges();
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_All_UpdateFieldDetail(Id));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("Get_Detail_UpdateField")]
        public IActionResult Get_Detail_UpdateField(Int64 Id)
        {
            try
            {
                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(Get_All_UpdateFieldDetail(Id));
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        private IEnumerable<object> Get_All_UpdateFieldDetail(Int64 Id)
        {
            try
            {
                var data = (from x in db.PD_ProductionOrderUpdateFieldHeaders
                            where x.Id == Id
                            select new
                            {
                                Id = x.Id,
                                DocumentName = x.DocumentName,
                                StatusCode = x.Status,
                                StatusName = (x.Status == 0 ? "Cancel" :
                                              x.Status == 1 ? "Create" :
                                              x.Status == 2 ? "Wait For Update" :
                                              x.Status == 3 ? "Updating..." :
                                              x.Status == 4 ? "Stop" :
                                              x.Status == 5 ? "Finish But Some Record Are Wrong" :
                                              x.Status == 6 ? "Complete" :
                                              x.Status == 7 ? "Exception Error" : ""),
                                CreateDate = x.CreateDate,
                                CompleteDate = x.CompleteDate,
                                Detail = (from y in x.PD_ProductionOrderUpdateFieldDetails
                                          select new
                                          {
                                              ProductionOrderID = y.ProductionOrderID,
                                              WO = y.WO,
                                              Remark = y.Remark,
                                              LatestEnd = y.LatestEnd,
                                              Bef_ObjectID = y.Bef_ObjectID,
                                              Bef_WO = y.Bef_WO,
                                              Bef_Remark = y.Bef_Remark,
                                              Bef_LatestEnd = y.Bef_LatestEnd,
                                              ChangeDate = y.ChangeDate,
                                              Complete = y.Complete,
                                              ErrorStep = y.ErrorStep,
                                              ErrorMessage = y.ErrorMessage
                                          })
                            }).ToList();

                return data;
            }
            catch (Exception)
            {
                return null;
                throw;
            }
        }

        /* Back End */
        /**************************************************************/
        [HttpGet("Check_Status_WaitForUpdate")]
        public ActionResult Check_Status_WaitForUpdate()
        {
            try
            {
                string str = "";

                var c = db.PD_ProductionOrderUpdateFieldHeaders.Where(x => x.Status == 3).Select(x => x).OrderBy(x => x.Id).FirstOrDefault();
                if (c != null)
                {
                    str = "Find -> Id : " + c.Id + " , DocName : " + c.DocumentName;
                    str = str + "   Process is running";
                    Response.StatusCode = StatusCodes.Status102Processing;
                    return new JsonResult(str);
                }

                var w = db.PD_ProductionOrderUpdateFieldHeaders.Where(x => x.Status == 2).Select(x => x).OrderBy(x => x.Id).FirstOrDefault();
                if (w != null)
                {
                    w.Status = 3;
                    db.PD_ProductionOrderUpdateFieldHeaders.Update(w);
                    db.SaveChanges();

                    str = "Find -> Id : " + w.Id + " , DocName : " + w.DocumentName;
                    str = str + "    Status has been change :  Updating";

                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(str);
                }
                else
                {
                    Response.StatusCode = StatusCodes.Status204NoContent;
                    return new JsonResult(null);
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpPost("Update_ProductionOrderField")]
        public ActionResult Update_ProductionOrderField()
        {
            try
            {
                Int64 DocID = 0;
                bool haveError = false;

                bool loop = true;
                do
                {
                    var pre = db.PD_ProductionOrderUpdateFieldHeaders.Where(x => x.Status == 3).Select(x => x).OrderBy(x => x.Id);
                    if (DocID > 0)
                    {
                        pre.Where(x => x.Id == DocID).Select(x => x).OrderBy(x => x.Id);
                    }

                    var data = pre.Select(x => x).OrderBy(x => x.Id).FirstOrDefault();

                    if (data == null && DocID > 0)
                    {
                        Response.StatusCode = StatusCodes.Status200OK;
                        return new JsonResult("Process Stop !!");
                    }

                    DocID = data.Id;

                    var item = db.PD_ProductionOrderUpdateFieldDetails.Where(x => x.PD_ProductionOrderUpdateFieldHeaderId == DocID && x.Complete == false && x.ErrorStep == false).OrderBy(x => x.Id).Select(x => x).FirstOrDefault();
                    if (item == null)
                    {
                        loop = false;
                        continue;
                    }

                    var currentData = fnDataSap.Query_ProductionOrder_woso_update2("Prod", item.ProductionOrderID);
                    if (currentData == null)
                    {
                        haveError = true;
                        item.ErrorStep = true;
                        item.ErrorMessage = "Get Production Order IS NULL !!";
                        db.PD_ProductionOrderUpdateFieldDetails.Update(item);
                        db.SaveChanges();
                        continue;
                    }
      
                    clsQuery_woso_update2 update = new clsQuery_woso_update2();
                    update.ObjectID = currentData.ObjectID;
                    update.ID = currentData.ID;
                    update.WO_KUT = (item.WO == null ? currentData.WO_KUT : item.WO == "" ? null : item.WO);
                    update.SO_KUT = (item.Remark == null ?  currentData.SO_KUT : item.Remark == "" ? null : item.Remark);
                    update.EndDateTime = (item.LatestEnd == null ? currentData.EndDateTime : item.LatestEnd);
                    update.LifeCycleStatusCode = currentData.LifeCycleStatusCode;

                    var afterUpdate = fnDataSap.Update_ProductionOrder_woso_update2("Prod", update, /*currentData.Csrf*/"5CcyuQMBSVm-NXAgjuLBHg==");

                    item.Bef_ObjectID = currentData.ObjectID;
                    item.Bef_WO = (currentData.WO_KUT.Length > 50 ? currentData.WO_KUT.Substring(0, 50) : currentData.WO_KUT);
                    item.Bef_Remark = (currentData.SO_KUT.Length > 50 ? currentData.SO_KUT.Substring(0, 50) : currentData.SO_KUT);
                    item.Bef_LatestEnd = currentData.EndDateTime;                                                                     
                    item.ChangeDate = DateTime.Now;
                    if (afterUpdate == "OK")
                    {
                        item.Complete = true;
                    }
                    else
                    {
                        haveError = true;
                        item.ErrorStep = true;
                        item.ErrorMessage = afterUpdate;
                    }

                    db.PD_ProductionOrderUpdateFieldDetails.Update(item);
                    db.SaveChanges();
                }
                while (loop == true);

                var header = db.PD_ProductionOrderUpdateFieldHeaders.Where(x => x.Status == 3 && x.Id == DocID).Select(x => x).FirstOrDefault();
                header.Status = (haveError == false ? 6 : 5);
                header.CompleteDate = DateTime.Now;
                db.PD_ProductionOrderUpdateFieldHeaders.Update(header);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult("Process Finished");
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        /**************************************************************/
    }
}
