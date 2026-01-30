using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsBioSoftModels;
using TLP.API.DataCenter.clsShopFloor;
using TLP.API.DataCenter.dbContext;

namespace TLP.API.DataCenter.Controllers.ShopFloor
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class ProductionOrder_WorkingLog : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataBiosoft fnDataBiosoft;
        public ProductionOrder_WorkingLog(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataBiosoft = new fnDataBiosoft(db);
        }

        [HttpGet("GetWorkingLog/{OrderID}")]
        public IActionResult GetWorkingLog(Int64 OrderID)
        {
            try
            {
                var q = (from x in db.DUMPDATA_SAP_ProductionOrderHeaders
                         where x.ProductionOrderID == OrderID
                         select new
                         {
                             ProductionOrderID = x.ProductionOrderID,
                             ProductionOrderStatus = x.ProductionOrderStatusText,
                             ProductionLotID = x.ProductionLotID,
                             ProductionRequestID = x.ProductionRequestID,
                             MainOrder = x.MainOrder,
                             Ax_SO = x.SO,
                             Ax_WO = x.WO,
                             ProductSpecificationID = x.ProductSpecificationID,
                             ReleasedExecutionModelID = x.ReleasedExecutionModelID,
                             ReleasedExecutionModelVersionID = x.ReleasedExecutionModelVersionID,
                             ProductID = x.ProductID,
                             ProductText = x.ProductText,
                             ProducDetail = db.DUMPDATA_SAP_ProductDatas.Where(y => y.ProductId == x.ProductID).Select(y => new { y.ProductDetail, y.ProductWeight, y.ProductPacking, x.ProductCategoryID }).FirstOrDefault(),
                             DateDetail = new
                             {
                                 strCreateOn = x.CreateOn.Value.Day.ToString().PadLeft(2, '0') + "/" + x.CreateOn.Value.Month.ToString().PadLeft(2, '0') + "/" + x.CreateOn.Value.Year
                                                         + " " + x.CreateOn.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.CreateOn.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.CreateOn.Value.Second.ToString().PadLeft(2, '0'),
                                 strRequestedStart = x.RequestedStart.Value.Day.ToString().PadLeft(2, '0') + "/" + x.RequestedStart.Value.Month.ToString().PadLeft(2, '0') + "/" + x.RequestedStart.Value.Year
                                                         + " " + x.RequestedStart.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.RequestedStart.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.RequestedStart.Value.Second.ToString().PadLeft(2, '0'),
                                 strRequestedEnd = x.RequestedEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.RequestedEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.RequestedEnd.Value.Year
                                                         + " " + x.RequestedEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.RequestedEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.RequestedEnd.Value.Second.ToString().PadLeft(2, '0'),
                                 strEarliestStart = x.EarliestStart.Value.Day.ToString().PadLeft(2, '0') + "/" + x.EarliestStart.Value.Month.ToString().PadLeft(2, '0') + "/" + x.EarliestStart.Value.Year
                                                         + " " + x.EarliestStart.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.EarliestStart.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.EarliestStart.Value.Second.ToString().PadLeft(2, '0'),
                                 strLatestStart = x.LatestStart.Value.Day.ToString().PadLeft(2, '0') + "/" + x.LatestStart.Value.Month.ToString().PadLeft(2, '0') + "/" + x.LatestStart.Value.Year
                                                         + " " + x.LatestStart.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.LatestStart.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.LatestStart.Value.Second.ToString().PadLeft(2, '0'),
                                 strEarliestEnd = x.EarliestEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.EarliestEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.EarliestEnd.Value.Year
                                                         + " " + x.EarliestEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.EarliestEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.EarliestEnd.Value.Second.ToString().PadLeft(2, '0'),
                                 strLatestEnd = x.LatestEnd.Value.Day.ToString().PadLeft(2, '0') + "/" + x.LatestEnd.Value.Month.ToString().PadLeft(2, '0') + "/" + x.LatestEnd.Value.Year
                                                         + " " + x.LatestEnd.Value.Hour.ToString().PadLeft(2, '0') + ":" + x.LatestEnd.Value.Minute.ToString().PadLeft(2, '0') + ":" + x.LatestEnd.Value.Second.ToString().PadLeft(2, '0'),
                                 strChangedOn = x.ChangedOn.Day.ToString().PadLeft(2, '0') + "/" + x.ChangedOn.Month.ToString().PadLeft(2, '0') + "/" + x.ChangedOn.Year
                                                         + " " + x.ChangedOn.Hour.ToString().PadLeft(2, '0') + ":" + x.ChangedOn.Minute.ToString().PadLeft(2, '0') + ":" + x.ChangedOn.Second.ToString().PadLeft(2, '0'),
                             },
                             EarliestEnd = x.EarliestEnd.Value,
                             DumpDateTime = x.DumpDateTime,

                             PlanedQty = x.PlanedQty,
                             FullfillQty = x.FullfillQty,
                             OpenQty = x.OpenQty,
                         }).ToList().OrderBy(x => x.EarliestEnd);

                var log = db.shopfloor_ProductionOrder_WorkingLog.FromSqlRaw("EXEC Get_Shopfloor_ProductionOrder_WorkingLog {0}", OrderID).ToList();

                var task = log.GroupBy(x => new { x.ProductionOrderID, x.ProductionTaskID, x.MainOutputProduct, x.OperationID, x.ConfirmMainResourceID, x.PlannedQuantity, x.TotalConfirmQty, x.Remain })
                              .Select(x => new { x.Key.ProductionOrderID, x.Key.ProductionTaskID, x.Key.MainOutputProduct, x.Key.OperationID, x.Key.ConfirmMainResourceID, x.Key.PlannedQuantity, x.Key.TotalConfirmQty, x.Key.Remain }).ToList();

                List<biosoftEmployee> emp = fnDataBiosoft.GetEmployee();

                var plan = db.PD_CrimpingMachinePlans.Where(x => x.ProductionOrderID == OrderID).Select(x => x).ToList();

                List<int> listStatus_InProcess = new List<int>() { 1, 2, 3 };
           
                var taskLog = (from x in task
                               select new
                               {
                                   ProductionOrderID = x.ProductionOrderID,
                                   ProductionTaskID = x.ProductionTaskID,
                                   MainOutputProduct = x.MainOutputProduct,
                                   OperationID = x.OperationID,
                                   ConfirmMainResourceID = x.ConfirmMainResourceID,
                                   PlannedQuantity = x.PlannedQuantity,
                                   TotalConfirmQty = x.TotalConfirmQty,
                                   Remain = x.Remain,
                                   WorkingLog = (from y in log
                                                 join z in emp on y.EmployeeID equals z.Code into zz
                                                 from z1 in zz.DefaultIfEmpty()
                                                 where y.ProductionTaskID == x.ProductionTaskID && y.EmployeeID != null
                                                 select new 
                                                 {
                                                     EmployeeID = y.EmployeeID,
                                                     EmployeeName = (z1 == null ? "" : z1.Name),
                                                     StartDateTime = y.StartDateTime,
                                                     EndDateTime = y.EndDateTime,
                                                     TotalTimeText = y.TotalTimeText,
                                                     Canceled = y.Canceled,
                                                     Logs = y.Logs,
                                                     CancelReason = y.CancelReason
                                                 }).OrderBy(y=>y.StartDateTime),
                                   PlanLog_InProcess = plan.Where(y=>y.TaskID == x.ProductionTaskID && listStatus_InProcess.Contains(y.PlanStatus)).Select(y => y).ToList(),
                                   PlanLog_Finished = plan.Where(y => y.TaskID == x.ProductionTaskID && y.PlanStatus == 4).Select(y => y).ToList()
                               }).OrderBy(x=>x.ProductionTaskID);

                var data = new
                {
                    ProductionOrderHeaders = q,
                    WorkingLog = taskLog
                };

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("EmployeeWorkingTimeDaily")]
        public IActionResult EmployeeWorkingTimeDaily(string WorkDate,string Line)
        {
            try
            {
                string _Line = "";
                switch (Line)
                {
                    case "AS-CK":
                        _Line = "ASCK";
                        break;
                    case "AS-PK":
                        _Line = "ASPK";
                        break;
                    case "AS-SP":
                        _Line = "ASSP";
                        break;
                    case "QA-AS":
                        _Line = "QAAS";
                        break;
                    case "QC":
                        _Line = "QC";
                        break;
                    case "CP":
                        _Line = "CP";
                        break;
                    default:
                        return null;
                }

                List<shopfloor_WorkingTimeDaily> daily = db.shopfloor_WorkingTimeDaily.FromSqlRaw("EXEC Get_Shopfloor_Employee_WorkingTimeDaily {0},{1}", WorkDate, _Line).ToList();

                var emp = daily.GroupBy(x => x.EmployeeID).Select(x => x.Key).ToList();

                var data = (from x in emp
                            select new
                            {
                                EmployeeID = x,
                                TotalPlanTime = daily.Where(y => y.EmployeeID == x).Sum(y => y.PlanTime),
                                TotalWorkTime = daily.Where(y=>y.EmployeeID == x).Sum(y=>y.WorkTime),
                                TotalConfirmQty = daily.Where(y => y.EmployeeID == x).Sum(y => y.TransConfirmQty),
                                CountTrans = daily.Where(y => y.EmployeeID == x).Count(),
                                TransDetail = daily.Where(y => y.EmployeeID == x).Select(y=>y)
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

        [HttpGet("ResourceWorkingTimeDaily")]
        public IActionResult ResourceWorkingTimeDaily(string WorkDate)
        {
            try
            {
                List<shopfloor_WorkingTimeDaily> daily = db.shopfloor_WorkingTimeDaily.FromSqlRaw("EXEC Get_Shopfloor_Resource_WorkingTimeDaily {0}", WorkDate).ToList();

                var resource = daily.GroupBy(x => x.ResourceID).Select(x => x.Key).ToList();

                var data = (from x in resource
                            select new
                            {
                                ResourceID = x,
                                TotalWorkTime = daily.Where(y => y.ResourceID == x).Sum(y => y.WorkTime),
                                TotalConfirmQty = daily.Where(y => y.ResourceID == x).Sum(y => y.TransConfirmQty),
                                CountTrans = daily.Where(y => y.ResourceID == x).Count(),
                                TransDetail = daily.Where(y => y.ResourceID == x).Select(y => y)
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


        [HttpGet("ConfirmProductionTask")]
        public IActionResult ConfirmProductionTask(string StartDate,string EndDate)
        {
            try
            {
                db.Database.SetCommandTimeout(180);
                //EXEC [Get_Shopfloor_ConfirmProductionTask] '03','Make' ,'20/12/2023 14:00:00','20/12/2023 15:30:00'
                //List<shopfloor_ConfirmProductionTask> confirm = db.shopfloor_ConfirmProductionTask.FromSqlRaw("EXEC Get_Shopfloor_ConfirmProductionTask {0},{1},{2},{3}", ProductType, OperationType, StartDate, EndDate).ToList();                          
                List<shopfloor_ConfirmProductionTask> confirm = db.shopfloor_ConfirmProductionTask.FromSqlRaw("EXEC Get_Shopfloor_ConfirmProductionTask {0},{1}",StartDate, EndDate).ToList(); // กรองวันเปิด Tasks

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(confirm);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }
    }
}
