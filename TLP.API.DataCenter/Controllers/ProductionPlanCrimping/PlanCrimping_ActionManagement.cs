using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsShopFloor;
using TLP.API.DataCenter.clsUranusModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.ProductionPlanCrimping
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class PlanCrimping_ActionManagement : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnData_UranusServer fnData_UranusServer;
        private readonly TLP.API.DataCenter.fnDataShopFloor fnDataShopFloor;
        public PlanCrimping_ActionManagement(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnData_UranusServer = new fnData_UranusServer(db);
            this.fnDataShopFloor = new fnDataShopFloor(db);
        }

        //Status
        // 1 = Plan
        // 2 = In Machine
        // 4 = Finished

        [HttpGet("CheckAuthorized/{code}")]
        public ActionResult CheckAuthorized(string code)
        {
            try
            {
                if (code == "VGhhaWx1c3RlciBDcmltcGluZw==")
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(null);
                }
                else
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult(null);
                }
               
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }
            
        //[HttpGet("GetManagementPlan")]
        //public ActionResult GetManagementPlan()
        //{
        //    try
        //    {
        //        List<clsMachineMasterData> mac = fnData_UranusServer.GetMachine().ToList();

        //        var q = PlanDetails();

        //        var data = (from x in mac
        //                    select new
        //                    {
        //                        Machine = x,
        //                        PlanDetail = q.Where(y => y.MachineID == x.ID).Select(y => y).OrderBy(y => y.PriorityIndex).ToList()
        //                    }).ToList();

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex);
        //    }
        //}

        [HttpGet("GetManagementPlan/{macType}")] //สำหรับการดึงข้อมูลหน้าแรก //แก้
        public ActionResult GetManagementPlan(string macType)
        {
            try
            {
                List<clsMachineMasterData> mac = fnData_UranusServer.GetMachine().Where(x => x.MacType == macType).ToList();
                if (mac == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(null);
                }

                var q = PlanDetails();

                var data = (from x in mac
                            select new
                            {
                                Machine = x,
                                SumPlanMachineTime = (q.Where(y => y.MachineID == x.ID).Select(y => y.PlanTime_Minute).DefaultIfEmpty(0).Sum() / 60),
                                SumPlanMachineTimeFormatString = SumTimeFormatString(q.Where(y => y.MachineID == x.ID).Select(y => y.PlanTime_Second).DefaultIfEmpty(0).Sum()),
                                PlanDetail = q.Where(y => y.MachineID == x.ID).Select(y => y).OrderBy(y => y.PriorityIndex).ToList()
                            }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpPost("CreateItemInListPlan/{TaskID}/{MachineID}/{MaxTask}")] // สำหรับการยิงบันทึกเข้าเครื่อง
        public IActionResult CreateItemInListPlan(Int64 TaskID,string MachineID,int MaxTask)
        {
            try
            {
                List<int> listStatus = new List<int>() { 0, 4, 5, 6 };

                var productionorderID = db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.Where(x => x.TaskID == TaskID && x.OperationTypeText == "Make").Select(x => x.ProductionOrderID).FirstOrDefault();
                if (productionorderID == 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ProductionOrderID ของ TaskID : "+ TaskID + " ยังไม่ถูกบันทึกเข้าระบบ !!!");
                }

                var productionOrderDetail = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => x.ProductionOrderID == productionorderID && x.MainOrder == false).Select(x => x).FirstOrDefault();
                if (productionOrderDetail == null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("ProductionOrderID : " + productionorderID +" ไม่ใช่ Order CP");
                }

                shopfloor_ProductionOrderTaskOperation TaskTran = fnDataShopFloor.GetProductionOrderTaskOperation(TaskID).FirstOrDefault(); /* Test */

                var macPlan = db.PD_CrimpingMachinePlans.Where(x => !listStatus.Contains(x.PlanStatus) && x.MachineID == MachineID).Select(x=> new { x.TaskID , x.PriorityIndex }).ToList();

                if (macPlan.Where(x=>x.TaskID == TaskID).Select(x=>x).FirstOrDefault() != null)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("TaskID : " + TaskID + " มีอยู่ใน Plan แล้ว " + MachineID); ;
                }
                
                var slotEmpty = (MachineID == "Plan" ? 1 : (MaxTask - macPlan.Count)); // เช็ค Slot ว่างของเครื่องจักร

                if (slotEmpty <= 0)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("Task ในเครื่อง : " + MachineID + " เต็ม");
                }

                PD_CrimpingMachinePlan p = new PD_CrimpingMachinePlan();
                p.MachineID = MachineID;
                p.PriorityIndex = macPlan.DefaultIfEmpty().Max(p => p == null ? 0 : p.PriorityIndex) + 1;
                p.PlanStatus = (MachineID == "Plan" ? 1 : 2); // Plan Status ถ้าอยู่ในฝั่งของ Plan จะมี Status = 1 , แต่ถ้าไปอยู่ใน Status ของเครื่องจักแล้วจะมี Status = 2
                p.TaskID = TaskID;
                p.ProductionOrderID = productionorderID;
                p.OperationID = TaskTran.OperationID; /* Test */
                p.Planed = productionOrderDetail.PlanedQty;
                p.ProductName = productionOrderDetail.ProductText;
                p.Cust = db.DUMPDATA_SAP_Accounts.Where(x => x.AccountId == productionOrderDetail.ProductID.Substring(6, 6)).Select(x => x.ShortName).FirstOrDefault();
                p.CreateDate = DateTime.Now;
                p.DueDate = productionOrderDetail.RequestedEnd.Value.Date;

                db.PD_CrimpingMachinePlans.Add(p);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(p);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }              
        }

        [HttpPut("UpdateItemInListPlan")]// แก้ไข Item กรณีที่ 1 ย้ายเครื่อง , กรณีที่ 2 Up & Down  //แก้
        public IActionResult UpdateItemInListPlan(PD_CrimpingMachinePlan Item)
        {
            try
            {
                var currentItem = db.PD_CrimpingMachinePlans.Where(x => x.Id == Item.Id).Select(x => x).FirstOrDefault();
                var currentMachine = currentItem.MachineID;
                var beforeChangePriorityIndex =  currentItem.PriorityIndex;

                List<int> listStatus = new List<int>() { 0, 4, 5, 6 };
                List<clsMachineMasterData> mac = fnData_UranusServer.GetMachine().ToList();

                if (Item.MachineID != currentMachine) // การย้ายเครื่องจักร
                {
                    var count = db.PD_CrimpingMachinePlans.Where(x => !listStatus.Contains(x.PlanStatus) && x.MachineID == Item.MachineID).Count();
                    var slotEmpty = (Item.MachineID == "Plan" ? 1 : (mac.Where(x => x.ID == Item.MachineID).Select(x => x.MaxTask).FirstOrDefault() - count));

                    if (slotEmpty <= 0)
                    {
                        Response.StatusCode = StatusCodes.Status400BadRequest;
                        return new JsonResult("Task ในเครื่อง : " + Item.MachineID + " เต็ม");
                    }

                    currentItem.MachineID = Item.MachineID;
                    currentItem.PriorityIndex = count+1;
                    currentItem.PlanStatus = Item.PlanStatus;
                    currentItem.DueDate = Item.DueDate;
                    currentItem.RequestPlanEND = Item.RequestPlanEND;
                    currentItem.Provoke = Item.Provoke;
                    currentItem.ProvokeRemark = Item.ProvokeRemark;
                    currentItem.Urgent = Item.Urgent;
                    currentItem.Remark = Item.Remark;
                    currentItem.PriorityIndex = Item.PriorityIndex;

                    db.PD_CrimpingMachinePlans.Update(currentItem);
                    db.SaveChanges();

                    if (currentMachine != "Plan")
                    {
                        var AfterChange = db.PD_CrimpingMachinePlans.Where(x => !listStatus.Contains(x.PlanStatus) && x.MachineID == currentMachine).Select(x => x).ToList();

                        int i = 1;
                        foreach (var item in AfterChange.OrderBy(x => x.PriorityIndex))
                        {
                            item.PriorityIndex = i;
                            i = i + 1;
                        }

                        db.PD_CrimpingMachinePlans.UpdateRange(AfterChange);
                        db.SaveChanges();
                    }
                }
                else
                {
                    currentItem.MachineID = Item.MachineID;  
                    currentItem.PlanStatus = Item.PlanStatus;
                    currentItem.DueDate = Item.DueDate;
                    currentItem.RequestPlanEND = Item.RequestPlanEND;
                    currentItem.Provoke = Item.Provoke;
                    currentItem.ProvokeRemark = Item.ProvokeRemark;
                    currentItem.Urgent = Item.Urgent;
                    currentItem.Remark = Item.Remark;
                    currentItem.PriorityIndex = Item.PriorityIndex;

                    db.PD_CrimpingMachinePlans.Update(currentItem);
                    db.SaveChanges();

                    if (beforeChangePriorityIndex > currentItem.PriorityIndex) // UP 
                    {
                        var listMachinePlan = db.PD_CrimpingMachinePlans.Where(x => !listStatus.Contains(x.PlanStatus) && x.MachineID == Item.MachineID && x.PriorityIndex >= Item.PriorityIndex && x.Id != Item.Id).Select(x => x).OrderBy(x => x.PriorityIndex).ToList();

                        int index = Item.PriorityIndex;
                        foreach (var item in listMachinePlan.OrderBy(x => x.PriorityIndex))
                        {
                            index = index + 1;
                            item.PriorityIndex = index;
                            db.PD_CrimpingMachinePlans.Update(item);
                            db.SaveChanges();
                        }
                    }
                    if (beforeChangePriorityIndex < currentItem.PriorityIndex) // Down 
                    {
                        var listMachinePlan = db.PD_CrimpingMachinePlans.Where(x => !listStatus.Contains(x.PlanStatus) && x.MachineID == Item.MachineID && (x.PriorityIndex >= beforeChangePriorityIndex && x.PriorityIndex <= currentItem.PriorityIndex) && x.Id != Item.Id).Select(x => x).OrderBy(x => x.PriorityIndex).ToList();

                        foreach (var item in listMachinePlan.OrderBy(x => x.PriorityIndex))
                        {                          
                            item.PriorityIndex = item.PriorityIndex - 1;
                            db.PD_CrimpingMachinePlans.Update(item);
                            db.SaveChanges();
                        }
                    }

                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(currentItem);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpGet("GetMachineSlotEmpty/{macType}")]// ใช้ดูว่าเครื่องใน Mactype เครื่องในมี Slot ว่างเท่าไร //แก้
        public ActionResult GetMachineSlotEmpty(string macType)
        {
            try
            {
                List<clsMachineMasterData> mac = fnData_UranusServer.GetMachine().Where(x => x.MacType == macType).ToList();

                List<int> listStatus = new List<int>() { 0, 4, 5, 6 };

                var count = db.PD_CrimpingMachinePlans.Where(x => !listStatus.Contains(x.PlanStatus) && x.MachineID != "Plan").GroupBy(x=>x.MachineID).Select(x=> new { MachineID = x.Key , UseSlot = x.Count()}).ToList();

                var data = (from x in mac
                            join y in count on x.ID equals y.MachineID into aa
                            from a1 in aa.DefaultIfEmpty()
                            select new
                            {
                                Machine = x.ID,
                                MachineName = x.MacName,
                                SlotEmpty =  x.MaxTask - (a1 == null ? 0 : a1.UseSlot)                              
                            }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpDelete("RemoveItemInListPlan/{ID}")] // ลบรายการออกจากเครื่อง
        public IActionResult RemoveItemInListPlan(Int64 ID)
        {
            try
            {
                var item = new PD_CrimpingMachinePlan { Id = ID };
                db.PD_CrimpingMachinePlans.Remove(item);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(ID);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpPut("FinishedItemInListPlan/{ID}")] // Update สถานะรายการเป็น Finished
        public IActionResult FinishedItemInListPlan(Int64 ID)
        {
            try
            {
                var item = db.PD_CrimpingMachinePlans.Where(x => x.Id == ID).Select(x => x).FirstOrDefault();
                //item.PriorityIndex = 0;
                item.PlanStatus = 4;
                item.FinishedDate = DateTime.Now;
                db.PD_CrimpingMachinePlans.Update(item);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(ID);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpPut("UpDownItemInListPlan/{ID}/{Up}/{Down}")]//แก้ //ไปด฿หน้า Fontend ว่าใช้ตรงใหน
        public IActionResult UpDownItemInListPlan(Int64 ID,bool Up,bool Down)
        {
            try
            {
                if (Up == Down)
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult("เงื่อนไขไม่ถูกต้อง !!!");
                }

                var item = db.PD_CrimpingMachinePlans.Where(x => x.Id == ID).Select(x => x).FirstOrDefault();

                Int64 currentPlanItemID = item.Id;
                Int32 currentPlanItemPriorityIndex = item.PriorityIndex;

                List<int> listStatus = new List<int>() { 0, 4, 5, 6 };
                List<clsMachineMasterData> mac = fnData_UranusServer.GetMachine().ToList();

                var listMachinePlan = db.PD_CrimpingMachinePlans.Where(x => !listStatus.Contains(x.PlanStatus) && x.MachineID == item.MachineID).Select(x => x).OrderBy(x => x.PriorityIndex).ToList();

                if (Up == true && Down == false)
                {
                    if (currentPlanItemPriorityIndex == 1)
                    {
                        //var q_1 = db.PD_CrimpingMachinePlans.Where(x => !listStatus.Contains(x.PlanStatus)).Select(x => x).ToList();
                        var q_1 = PlanDetails();
                        var data_1 = (from x in mac
                                    select new
                                    {
                                        Machine = x,
                                        PlanDetail = q_1.Where(y => y.MachineID == x.ID).Select(y => y).OrderBy(y => y.PriorityIndex).ToList()
                                    }).ToList();

                        Response.StatusCode = StatusCodes.Status200OK;
                        return new JsonResult(data_1);
                    }

                    currentPlanItemPriorityIndex = currentPlanItemPriorityIndex - 1;

                    foreach (var plan in listMachinePlan)
                    {
                        if (plan.PriorityIndex == currentPlanItemPriorityIndex)
                        {
                            plan.PriorityIndex = plan.PriorityIndex + 1;

                            db.PD_CrimpingMachinePlans.Update(plan);
                            db.SaveChanges();
                        }

                        if (plan.Id == currentPlanItemID)
                        {
                            plan.PriorityIndex = currentPlanItemPriorityIndex;

                            db.PD_CrimpingMachinePlans.Update(plan);
                            db.SaveChanges();
                        }                     
                    }
                }
                else if (Up == false && Down == true)
                {
                    if (currentPlanItemPriorityIndex == listMachinePlan.Max(x=>x.PriorityIndex))
                    {
                        //if (currentPlanItemPriorityIndex == 1)
                        //{
                            //var q_2 = db.PD_CrimpingMachinePlans.Where(x => !listStatus.Contains(x.PlanStatus)).Select(x => x).ToList();
                        var q_2 = PlanDetails();
                        var data_2 = (from x in mac
                                        select new
                                        {
                                            Machine = x,
                                            PlanDetail = q_2.Where(y => y.MachineID == x.ID).Select(y => y).OrderBy(y => y.PriorityIndex).ToList()
                                        }).ToList();

                            Response.StatusCode = StatusCodes.Status200OK;
                            return new JsonResult(data_2);
                        //}
                    }

                    currentPlanItemPriorityIndex = currentPlanItemPriorityIndex + 1;

                    foreach (var plan in listMachinePlan)
                    {
                        if (plan.PriorityIndex == currentPlanItemPriorityIndex)
                        {
                            plan.PriorityIndex = plan.PriorityIndex - 1;

                            db.PD_CrimpingMachinePlans.Update(plan);
                            db.SaveChanges();
                        }

                        if (plan.Id == currentPlanItemID)
                        {
                            plan.PriorityIndex = currentPlanItemPriorityIndex;

                            db.PD_CrimpingMachinePlans.Update(plan);
                            db.SaveChanges();
                        }
                    }
                }

                //var q = PlanDetails();

                //var data = (from x in mac
                //            select new
                //            {
                //                Machine = x,
                //                PlanDetail = q.Where(y => y.MachineID == x.ID).Select(y => y).OrderBy(y => y.PriorityIndex).ToList()
                //            }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(null);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        //[HttpPut("ChangePriorityIndexItemInListPlan/{ID}/{Index}")]
        //public IActionResult ChangePriorityIndexItemInListPlan(Int64 ID, int Index)
        //{
        //    try
        //    {
        //        var item = db.PD_CrimpingMachinePlans.Where(x => x.Id == ID).Select(x => x).FirstOrDefault();

        //        Int64 currentPlanItemID = item.Id;

        //        List<int> listStatus = new List<int>() { 0, 4, 5, 6 };
        //        List<clsMachineMasterData> mac = fnData_UranusServer.GetMachine().ToList();

        //        var listMachinePlan = db.PD_CrimpingMachinePlans.Where(x => !listStatus.Contains(x.PlanStatus) && x.MachineID == item.MachineID).Select(x => x).OrderBy(x => x.PriorityIndex).ToList();

        //        foreach (var plan in listMachinePlan)
        //        {
        //            if (plan.Id != currentPlanItemID && plan.PriorityIndex >= Index)
        //            {
        //                plan.PriorityIndex = plan.PriorityIndex + 1;

        //                db.PD_CrimpingMachinePlans.Update(plan);
        //                db.SaveChanges();
        //            }

        //            if (plan.Id == currentPlanItemID)
        //            {
        //                plan.PriorityIndex = Index;

        //                db.PD_CrimpingMachinePlans.Update(plan);
        //                db.SaveChanges();
        //            }
        //        }

        //        Response.StatusCode = StatusCodes.Status200OK;
        //        return new JsonResult(null);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.StatusCode = StatusCodes.Status500InternalServerError;
        //        return new JsonResult(ex);
        //    }
        //}

        [HttpGet("GetManagementPlan_Inprocess")] // ใช้ในหน้า Plan InProcess -> Task Only
        public ActionResult GetManagementPlan_Inprocess()
        {
            try
            {
                //List<clsMachineMasterData> mac = fnData_UranusServer.GetMachine().ToList();

                List<int> listStatus = new List<int>() { 0, 4, 5, 6 };

                var q = db.PD_CrimpingMachinePlans.Where(x => !listStatus.Contains(x.PlanStatus)).Select(x => x).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpGet("GetManagementPlan_Inprocess_ByInputProduct")]// ใช้ในหน้า Plan InProcess -> Task Only& Mat
        public ActionResult GetManagementPlan_Inprocess_ByInputProduct()
        {
            try
            {
                List<clsMachineMasterData> mac = fnData_UranusServer.GetMachine().ToList();

                List<int> listStatus = new List<int>() { 0, 4, 5, 6 };

                //var q = db.PD_CrimpingMachinePlans.Where(x => !listStatus.Contains(x.PlanStatus)).Select(x => x).ToList();

                var q = (from x in db.PD_CrimpingMachinePlans
                         join y in db.DUMPDATA_SAP_ProductionTaskMaterialConfirms on x.TaskID equals y.TaskID into aa
                         from a1 in aa.DefaultIfEmpty()
                         where !listStatus.Contains(x.PlanStatus)
                         select new
                         {
                             Id = x.Id,
                             MachineID = x.MachineID,
                             PriorityIndex = x.PriorityIndex,
                             PlanStatus = x.PlanStatus,
                             TaskID = x.TaskID,
                             ProductionOrderID = x.ProductionOrderID,
                             OperationID = x.OperationID,
                             Planed = x.Planed,
                             ProductName = x.ProductName,
                             Cust = x.Cust,
                             CreateDate = x.CreateDate,
                             ActualOn = x.ActualOn,
                             DueDate = x.DueDate,
                             RequestPlanEND = x.RequestPlanEND,
                             Provoke = x.Provoke,
                             ProvokeRemark = x.ProvokeRemark,
                             Urgent = x.Urgent,
                             Remark = x.Remark,
                             FinishedDate = x.FinishedDate,
                             FinishedAuto = x.FinishedAuto,
                             AleartMessage = x.AleartMessage,
                             PrintPlanDetail = x.PrintPlanDetail,
                             InputProductText = (a1 == null ? "" : a1.InputProductText)
                         }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpGet("GetManagementPlan_Finished/{fDate}/{tDate}")] // ใช้ในหน้า Plan Finished เอาไว้ใช้ดู Task ที่ Finish ในวัน
        public ActionResult GetManagementPlan_Finished(string fDate, string tDate)
        {
            try
            {
                string[] strfDate = fDate.Split("%2F");
                string[] strtDate = tDate.Split("%2F");

                DateTime _fDate = new DateTime(Convert.ToInt32(strfDate[2]), Convert.ToInt32(strfDate[1]), Convert.ToInt32(strfDate[0]), 0, 0, 0);
                DateTime _tDate = new DateTime(Convert.ToInt32(strtDate[2]), Convert.ToInt32(strtDate[1]), Convert.ToInt32(strtDate[0]), 23, 59, 59);

                var q = db.PD_CrimpingMachinePlans.Where(x => x.PlanStatus == 4 && (x.FinishedDate >= _fDate && x.FinishedDate <= _tDate)).Select(x => x).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        [HttpPut("GetManagementPlan_AleartMessage/{ClearData}")] // ใช้เคลียค่าที่ Aleart ไปแล้ว
        public ActionResult GetManagementPlan_AleartMessage(bool ClearData)
        {
            try
            {
                var q = db.PD_CrimpingMachinePlans.Where(x => x.AleartMessage == true).Select(x => x).ToList();

                if (ClearData == true)
                {
                    foreach (var item in q)
                    {
                        item.AleartMessage = false;
                    }

                    db.PD_CrimpingMachinePlans.UpdateRange(q);
                    db.SaveChanges();
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        class TagPlanMachine
        {
            public int TaskID { get; set; }
            public int ProductionOrderID { get; set; }
            public string ProductName { get; set; }
            public DateTime DueDate { get; set; }
            public int PriorityIndex { get; set; }
            public string Cust { get; set; }
            public decimal Planed { get; set; }
            public int TaskTime { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
        }

        [HttpPut("GetPrintTagPlanDetail/{MachineID}")] // Print ทั้งหมดในเครื่อง
        public ActionResult GetPrintTagPlanDetail(string MachineID)
        {
            try
            {
         
                List<int> listStatus = new List<int>() { 0, 4, 5, 6 };
                var q = db.PD_CrimpingMachinePlans.Where(x => x.MachineID == MachineID && !listStatus.Contains(x.PlanStatus)).Select(x => x).ToList();

                var gTask = q.GroupBy(x => x.TaskID).Select(x => x.Key).ToList();
                var taskTime = db.DUMPDATA_SAP_ProductionResourceReportingPoints.Where(x => gTask.Contains((long)x.TaskID)).Select(x => new { TaskID = x.TaskID, PlannedProcessingTime = x.PlannedProcessingTime }).ToList();

                var data = (from x in q
                            join y in taskTime on x.TaskID equals y.TaskID into g
                            from z in g.DefaultIfEmpty()
                            select new
                            {
                                TaskID = x.TaskID,
                                PrintPlanDetail = x.PrintPlanDetail,
                                ProductionOrderID = x.ProductionOrderID,
                                ProductName = x.ProductName,
                                DueDate = x.DueDate,
                                PriorityIndex = x.PriorityIndex,
                                Cust = x.Cust,
                                Planed = x.Planed,
                                TaskTime = (z == null ? 0 : Math.Ceiling((z.PlannedProcessingTime / 60)))
                            }).ToList().OrderBy(x => x.PriorityIndex);

                DateTime now = DateTime.Now;
                var tag =  (from x in data
                            where x.PrintPlanDetail == false
                            orderby x.PriorityIndex
                            select new
                            {
                                TaskID = x.TaskID,
                                ProductionOrderID = x.ProductionOrderID,
                                ProductName = x.ProductName,
                                DueDate = x.DueDate,
                                PriorityIndex = x.PriorityIndex,
                                Cust = x.Cust,
                                Planed = x.Planed,
                                TaskTime = x.TaskTime,
                                StartDate = now.AddMinutes(Convert.ToInt32(data.Where(y => y.PriorityIndex < x.PriorityIndex).Sum(y => y.TaskTime))).ToString("dd/MM/yyyy HH:mm:ss"),
                                EndDate = now.AddMinutes(Convert.ToInt32(data.Where(y => y.PriorityIndex <= x.PriorityIndex).Sum(y => y.TaskTime))).ToString("dd/MM/yyyy HH:mm:ss")
                            }).ToList().OrderBy(x => x.PriorityIndex);

                foreach (var item in q.OrderBy(x => x.PriorityIndex))
                {
                    item.PrintPlanDetail = true;
                }

                db.PD_CrimpingMachinePlans.UpdateRange(q);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(tag);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }

            ////Old Script
            //try
            //{
            //    List<int> listStatus = new List<int>() { 0, 4, 5, 6 };
            //    var q = db.PD_CrimpingMachinePlans.Where(x => x.MachineID == MachineID && !listStatus.Contains(x.PlanStatus) /*&& x.PrintPlanDetail == false*/).Select(x => x).ToList();

            //    foreach (var item in q.OrderBy(x=>x.PriorityIndex))
            //    {
            //       item.PrintPlanDetail = true;
            //    }

            //    db.PD_CrimpingMachinePlans.UpdateRange(q);
            //    db.SaveChanges();

            //    var gTask = q.GroupBy(x => x.TaskID).Select(x => x.Key).ToList();
            //    var taskTime = db.DUMPDATA_SAP_ProductionResourceReportingPoints.Where(x => gTask.Contains((long)x.TaskID)).Select(x => new { TaskID = x.TaskID , PlannedProcessingTime = x.PlannedProcessingTime}).ToList();

            //    var data = (from x in q
            //                join y in taskTime on x.TaskID equals y.TaskID into g
            //                from z in g.DefaultIfEmpty()
            //                select new
            //                {
            //                    TaskID = x.TaskID,
            //                    ProductionOrderID = x.ProductionOrderID,
            //                    ProductName = x.ProductName,
            //                    DueDate = x.DueDate,
            //                    PriorityIndex = x.PriorityIndex,
            //                    Cust = x.Cust,
            //                    Planed = x.Planed,
            //                    TaskTime = ( z == null ? 0 : Math.Ceiling((z.PlannedProcessingTime / 60)) ),

            //                }).ToList().OrderBy(x=>x.PriorityIndex);

            //    Response.StatusCode = StatusCodes.Status200OK;
            //    return new JsonResult(data);
            //}
            //catch (Exception ex)
            //{
            //    Response.StatusCode = StatusCodes.Status500InternalServerError;
            //    return new JsonResult(ex);
            //}
        }

        [HttpPut("GetPrintTagPlanDetail/{MachineID}/{fIndex}/{tIndex}")] // Print ในเครื่องจาก Index ถึง Index
        public ActionResult GetPrintTagPlanDetail_ByRang(string MachineID,int fIndex,int tIndex)
        {
            try
            {

                List<int> listStatus = new List<int>() { 0, 4, 5, 6 };
                var q = db.PD_CrimpingMachinePlans.Where(x => x.MachineID == MachineID && !listStatus.Contains(x.PlanStatus)).Select(x => x).ToList();

                var gTask = q.GroupBy(x => x.TaskID).Select(x => x.Key).ToList();
                var taskTime = db.DUMPDATA_SAP_ProductionResourceReportingPoints.Where(x => gTask.Contains((long)x.TaskID)).Select(x => new { TaskID = x.TaskID, PlannedProcessingTime = x.PlannedProcessingTime }).ToList();

                var data = (from x in q
                            join y in taskTime on x.TaskID equals y.TaskID into g
                            from z in g.DefaultIfEmpty()
                            select new
                            {
                                TaskID = x.TaskID,
                                PrintPlanDetail = x.PrintPlanDetail,
                                ProductionOrderID = x.ProductionOrderID,
                                ProductName = x.ProductName,
                                DueDate = x.DueDate,
                                PriorityIndex = x.PriorityIndex,
                                Cust = x.Cust,
                                Planed = x.Planed,
                                TaskTime = (z == null ? 0 : Math.Ceiling((z.PlannedProcessingTime / 60)))
                            }).ToList().OrderBy(x => x.PriorityIndex);

                DateTime now = DateTime.Now;
                var tag = (from x in data
                           where (x.PriorityIndex >= fIndex && x.PriorityIndex <= tIndex)
                           orderby x.PriorityIndex
                           select new
                           {
                               TaskID = x.TaskID,
                               ProductionOrderID = x.ProductionOrderID,
                               ProductName = x.ProductName,
                               DueDate = x.DueDate,
                               PriorityIndex = x.PriorityIndex,
                               Cust = x.Cust,
                               Planed = x.Planed,
                               TaskTime = x.TaskTime,
                               StartDate = now.AddMinutes(Convert.ToInt32(data.Where(y => y.PriorityIndex < x.PriorityIndex).Sum(y => y.TaskTime))).ToString("dd/MM/yyyy HH:mm:ss"),
                               EndDate = now.AddMinutes(Convert.ToInt32(data.Where(y => y.PriorityIndex <= x.PriorityIndex).Sum(y => y.TaskTime))).ToString("dd/MM/yyyy HH:mm:ss")
                           }).ToList().OrderBy(x => x.PriorityIndex);

                foreach (var item in q.Where(x => (x.PriorityIndex >= fIndex && x.PriorityIndex <= tIndex)).OrderBy(x => x.PriorityIndex))
                {
                    item.PrintPlanDetail = true;
                }

                db.PD_CrimpingMachinePlans.UpdateRange(q);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(tag);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }

            //try
            //{
            //    List<int> listStatus = new List<int>() { 0, 4, 5, 6 };
            //    var q = db.PD_CrimpingMachinePlans.Where(x => x.MachineID == MachineID && !listStatus.Contains(x.PlanStatus) && (x.PriorityIndex >= fIndex && x.PriorityIndex <= tIndex)).Select(x => x).ToList();

            //    foreach (var item in q)
            //    {
            //        item.PrintPlanDetail = true;
            //    }

            //    db.PD_CrimpingMachinePlans.UpdateRange(q);
            //    db.SaveChanges();

            //    var gTask = q.GroupBy(x => x.TaskID).Select(x => x.Key).ToList();
            //    var taskTime = db.DUMPDATA_SAP_ProductionResourceReportingPoints.Where(x => gTask.Contains((long)x.TaskID)).Select(x => new { TaskID = x.TaskID, PlannedProcessingTime = x.PlannedProcessingTime }).ToList();

            //    var data = (from x in q
            //                join y in taskTime on x.TaskID equals y.TaskID into g
            //                from z in g.DefaultIfEmpty()
            //                select new
            //                {
            //                    TaskID = x.TaskID,
            //                    ProductionOrderID = x.ProductionOrderID,
            //                    ProductName = x.ProductName,
            //                    DueDate = x.DueDate,
            //                    PriorityIndex = x.PriorityIndex,
            //                    Cust = x.Cust,
            //                    Planed = x.Planed,
            //                    TaskTime = (z == null ? 0 : Math.Ceiling((z.PlannedProcessingTime / 60)))
            //                }).ToList().OrderBy(x => x.PriorityIndex);

            //    Response.StatusCode = StatusCodes.Status200OK;
            //    return new JsonResult(data);
            //}
            //catch (Exception ex)
            //{
            //    Response.StatusCode = StatusCodes.Status500InternalServerError;
            //    return new JsonResult(ex);
            //}
        }

        [HttpPut("UpdatePrintTagPlan/{ID}")] // เลือก tag ที่จะปริ้น
        public ActionResult UpdatePrintTagPlan(Int64 ID)
        {
            try
            {
                List<int> listStatus = new List<int>() { 0, 4, 5, 6 };
                var q = db.PD_CrimpingMachinePlans.Where(x => x.Id == ID && !listStatus.Contains(x.PlanStatus)).Select(x => x).FirstOrDefault();

                q.PrintPlanDetail = (q.PrintPlanDetail == true ? false : true);

                db.PD_CrimpingMachinePlans.UpdateRange(q);
                db.SaveChanges();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(q);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }
        }

        class TMP_PD_CrimpingMachinePlan
        {
            public Int64 Id { get; set; }
            public string MachineID { get; set; }
            public int PriorityIndex { get; set; }
            public int PlanStatus { get; set; } // 0 = Cancel , 1 = In Plan , 2 = Queue , 3 = Running Task , 4 = Finished, 5 = Stop , 6 = Stop In Plan
            public Int64 TaskID { get; set; }
            public Int64 ProductionOrderID { get; set; }
            public string OperationID { get; set; }
            public decimal Planed { get; set; }
            public string ProductName { get; set; }
            public string Cust { get; set; }
            public DateTime CreateDate { get; set; }
            public DateTime? ActualOn { get; set; }
            public DateTime? DueDate { get; set; }
            public DateTime? RequestPlanEND { get; set; }
            public bool Provoke { get; set; }
            public string ProvokeRemark { get; set; }
            public bool Urgent { get; set; }
            public string Remark { get; set; }
            public DateTime? FinishedDate { get; set; }
            public bool FinishedAuto { get; set; }
            public bool AleartMessage { get; set; }
            public bool PrintPlanDetail { get; set; }

            public decimal PlanTime_Second { get; set; }
            public decimal PlanTime_Minute { get; set; }
            public string PlanTime_SumIndex { get; set; }
        }

        private  List<TMP_PD_CrimpingMachinePlan> PlanDetails()
        {
            List<TMP_PD_CrimpingMachinePlan> listPlan = new List<TMP_PD_CrimpingMachinePlan>();

            List<int> listStatus = new List<int>() { 0, 4, 5, 6 };

            var q = db.PD_CrimpingMachinePlans.Where(x => !listStatus.Contains(x.PlanStatus)).Select(x => x).ToList();

            foreach (var item in q.OrderBy(x=>x.MachineID).ThenBy(x=>x.PriorityIndex))
            {
                TMP_PD_CrimpingMachinePlan plan = new TMP_PD_CrimpingMachinePlan();

                plan.Id = item.Id;
                plan.MachineID = item.MachineID;
                plan.PriorityIndex = item.PriorityIndex;
                plan.PlanStatus = item.PlanStatus;
                plan.TaskID = item.TaskID;
                plan.ProductionOrderID = item.ProductionOrderID;
                plan.OperationID = item.OperationID;
                plan.Planed = item.Planed;
                plan.ProductName = item.ProductName;
                plan.Cust = item.Cust;
                plan.CreateDate = item.CreateDate;
                plan.ActualOn = item.ActualOn;
                plan.DueDate = item.DueDate;
                plan.RequestPlanEND = item.RequestPlanEND;
                plan.Provoke = item.Provoke;
                plan.ProvokeRemark = item.ProvokeRemark;
                plan.Urgent = item.Urgent;
                plan.Remark = item.Remark;
                plan.FinishedDate = item.FinishedDate;
                plan.FinishedAuto = item.FinishedAuto;
                plan.AleartMessage = item.AleartMessage;
                plan.PrintPlanDetail = item.PrintPlanDetail;

                decimal timeSecond = db.DUMPDATA_SAP_ProductionResourceReportingPoints.Where(x => x.ProductionOrderID == item.ProductionOrderID && x.OperationID == item.OperationID).Sum(x=>x.PlannedProcessingTime);
                plan.PlanTime_Second = timeSecond;
                plan.PlanTime_Minute = (timeSecond > 0 ? Math.Ceiling((timeSecond / 60)) : 0);

                decimal sumTimeSecond = listPlan.Where(x => x.MachineID == item.MachineID).Sum(x => x.PlanTime_Second) + timeSecond;

                plan.PlanTime_SumIndex = SumTimeFormatString(sumTimeSecond);

                listPlan.Add(plan);
            }

            return listPlan;
        }

        private string SumTimeFormatString(decimal sumTimeSecond)
        {
            TimeSpan t = TimeSpan.FromSeconds(Convert.ToDouble(sumTimeSecond));
            string t_text = string.Format("{0:D2}d:{1:D2}h:{2:D2}m:{3:D2}s",
                                            t.Days,
                                            t.Hours,
                                            t.Minutes,
                                            t.Seconds);
            return t_text;
        }
    }
}
