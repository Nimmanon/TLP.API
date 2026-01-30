using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.clsUranusModels;
using TLP.API.DataCenter.dbContext;

namespace TLP.API.DataCenter.Controllers.ProductionPlanCrimping
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class PlanCrimping_RequestMaterial : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnData_UranusServer fnData_UranusServer;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        public PlanCrimping_RequestMaterial(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnData_UranusServer = new fnData_UranusServer(db);
            this.fnDataSap = new fnDataSap(db);
        }

        [HttpGet("Simulate_RequestMaterialPlan/{Day}")]
        public ActionResult Simulate_RequestMaterialPlan(int Day)
        {
            try
            {
                var order = PlanDetails().Where(x=>x.PlanTime_Day < Day).GroupBy(x=>x.ProductionOrderID).Select(x=> x.Key).ToList();
                List<clsStockOverview> stock = fnDataSap.StockOverviewSumMaterialID("Prod", "(CLOG_AREA_UUID eq 'TLP1-FG/WH03-COMMON-AREA') and (CIML_UUID eq 'WH03')").ToList();
                var mat = db.DUMPDATA_SAP_MaterialDatas.Select(x => x).ToList();

                var request = db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.Where(x => order.Contains(x.ProductionOrderID) && x.OperationTypeText == "Supply" && x.OpenQuantity > 0).Select(x => x).ToList();
                var requestGroup = request.GroupBy(x => new { x.InputProductID, x.InputProductText, x.OpenQuantityUom })
                                          .Select(x =>
                                          new
                                          {
                                              InputType = (x.Key.InputProductID.EndsWith("01") ? "B" : "N"),
                                              InputProductID = x.Key.InputProductID,
                                              InputProductText = x.Key.InputProductText,
                                              SumOpenQty = x.Sum(y => y.OpenQuantity),
                                              StockQty = stock.Where(y=>y.MaterialID == x.Key.InputProductID).Sum(y=>y.OnHand),
                                              Packing = mat.Where(y => y.ProductId == x.Key.InputProductID).Sum(y => y.ProductPacking),
                                              DiffRequest = (x.Sum(y => y.OpenQuantity) <= stock.Where(y => y.MaterialID == x.Key.InputProductID).Sum(y => y.OnHand) ? 0 : (x.Sum(y => y.OpenQuantity) - stock.Where(y => y.MaterialID == x.Key.InputProductID).Sum(y => y.OnHand))),

                                              CalPack = (x.Sum(y => y.OpenQuantity) <= stock.Where(y => y.MaterialID == x.Key.InputProductID).Sum(y => y.OnHand) 
                                                        ? 0 
                                                        : Math.Ceiling(
                                                                         (x.Sum(y => y.OpenQuantity) <= stock.Where(y => y.MaterialID == x.Key.InputProductID).Sum(y => y.OnHand) ? 0 : (x.Sum(y => y.OpenQuantity) - stock.Where(y => y.MaterialID == x.Key.InputProductID).Sum(y => y.OnHand))) 
                                                                         / mat.Where(y => y.ProductId == x.Key.InputProductID).Sum(y => y.ProductPacking)
                                                                      )
                                                        ),
                                              CalTotalQty = (x.Sum(y => y.OpenQuantity) <= stock.Where(y => y.MaterialID == x.Key.InputProductID).Sum(y => y.OnHand)
                                                            ? 0
                                                            : Math.Ceiling(
                                                                             (x.Sum(y => y.OpenQuantity) <= stock.Where(y => y.MaterialID == x.Key.InputProductID).Sum(y => y.OnHand) ? 0 : (x.Sum(y => y.OpenQuantity) - stock.Where(y => y.MaterialID == x.Key.InputProductID).Sum(y => y.OnHand)))
                                                                             / mat.Where(y => y.ProductId == x.Key.InputProductID).Sum(y => y.ProductPacking)
                                                                          ) * (mat.Where(y => y.ProductId == x.Key.InputProductID).Sum(y => y.ProductPacking) == 0 ? 1 : mat.Where(y => y.ProductId == x.Key.InputProductID).Sum(y => y.ProductPacking))
                                                            ),

                                              OpenQuantityUom = x.Key.OpenQuantityUom,                                            
                                              InputOrderDetail = request.Where(y => y.InputProductID == x.Key.InputProductID)
                                                                .Select(y => 
                                                                new {
                                                                    ProductionOrderID = y.ProductionOrderID,
                                                                    TaskID = y.TaskID,
                                                                    OperationTypeText = y.OperationTypeText,
                                                                    InputProductID = y.InputProductID,
                                                                    InputProductText = y.InputProductText,
                                                                    OpenQuantity = y.OpenQuantity,
                                                                    OpenQuantityUom = y.OpenQuantityUom
                                                                }).ToList()
                                          }).ToList();

                Response.StatusCode = StatusCodes.Status200OK;
                return new JsonResult(requestGroup);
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
            public int PlanTime_Day { get; set; }
        }

        private List<TMP_PD_CrimpingMachinePlan> PlanDetails()
        {
            List<TMP_PD_CrimpingMachinePlan> listPlan = new List<TMP_PD_CrimpingMachinePlan>();

            List<int> listStatus = new List<int>() { 0, 4, 5, 6 };

            var q = db.PD_CrimpingMachinePlans.Where(x => !listStatus.Contains(x.PlanStatus)).Select(x => x).ToList();

            foreach (var item in q.OrderBy(x => x.MachineID).ThenBy(x => x.PriorityIndex))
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

                decimal timeSecond = db.DUMPDATA_SAP_ProductionResourceReportingPoints.Where(x => x.ProductionOrderID == item.ProductionOrderID && x.OperationID == item.OperationID).Sum(x => x.PlannedProcessingTime);
                plan.PlanTime_Second = timeSecond;
                plan.PlanTime_Minute = (timeSecond > 0 ? Math.Ceiling((timeSecond / 60)) : 0);

                decimal sumTimeSecond = listPlan.Where(x => x.MachineID == item.MachineID).Sum(x => x.PlanTime_Second) + timeSecond;

                plan.PlanTime_Day = KeyDay(sumTimeSecond);

                listPlan.Add(plan);
            }

            return listPlan;
        }
        private int KeyDay(decimal sumTimeSecond)
        {
            TimeSpan t = TimeSpan.FromSeconds(Convert.ToDouble(sumTimeSecond));
            string t_text = string.Format("{0:D2}",
                                            t.Days);
            return Convert.ToInt32(t_text);
        }

    }
}
