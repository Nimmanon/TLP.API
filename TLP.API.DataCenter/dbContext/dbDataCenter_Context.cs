using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Configuration;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsBioSoftModels;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.clsShopFloor;
using TLP.API.DataCenter.clsUranusModels;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.dbContext
{
    public class dbDataCenter_Context : DbContext
    {
        public dbDataCenter_Context(DbContextOptions options) : base(options)
        {

        }

        public DbSet<EXT_SapMakerMaster> EXT_SapMakerMasters { get; set; }

        public DbSet<PN_CustomerPackingTag_ImportLog> PN_CustomerPackingTag_ImportLogs { get; set; }
        public DbSet<PN_CustomerPackingTag_Header> PN_CustomerPackingTag_Headers { get; set; }
        public DbSet<PN_CustomerPackingTag_GroupPrint> PN_CustomerPackingTag_GroupPrints { get; set; }
        public DbSet<PN_CustomerPackingTag_GroupPrintRepack> PN_CustomerPackingTag_GroupPrintRepacks { get; set; }
        public DbSet<PN_CustomerPackingTag_RunningNumberLog> PN_CustomerPackingTag_RunningNumberLogs { get; set; }
        public DbSet<PN_RouteCard_Header> PN_RouteCard_Headers { get; set; }
        public DbSet<PN_RouteCard_ConfirmationDetail> PN_RouteCard_ConfirmationDetails { get; set; }
        public DbSet<PN_RouteCard_RunningNumberLog> PN_RouteCard_RunningNumberLogs { get; set; }
        public DbSet<PN_TMP_CustomerInvoice_RinningTag> PN_TMP_CustomerInvoice_RinningTags { get; set; }
        public DbSet<PN_PackingTagMCP_Header> PN_PackingTagMCP_Headers { get; set; }
        public DbSet<PN_PackingTagMCP_Detail> PN_PackingTagMCP_Details { get; set; }
        public DbSet<PN_PackingTagMCP_Status> PN_PackingTagMCP_Statuses { get; set; }
        public DbSet<PN_PackingTagMCP_RunningNumber> PN_PackingTagMCP_RunningNumbers { get; set; }
        public DbSet<PN_PackingTagMCP_DeliveryTime> PN_PackingTagMCP_DeliveryTimes { get; set; }
        public DbSet<PN_PackingTagMCP_PlateNo> PN_PackingTagMCP_PlateNos { get; set; }

        public DbSet<PN_PackingTagMCP_AreaHeader> PN_PackingTagMCP_AreaHeaders { get; set; }
        public DbSet<PN_PackingTagMCP_AreaDetail> PN_PackingTagMCP_AreaDetails { get; set; }
        public DbSet<PN_PackingTagMCP_MatchAreaPlateNo> PN_PackingTagMCP_MatchAreaPlateNos { get; set; }

        public DbSet<PN_PackingTagMCP_Factory> PN_PackingTagMCP_Factorys { get; set; }

        public DbSet<QA_InspecMeasuring_Tool> QA_InspecMeasuring_Tools { get; set; }
        public DbSet<QA_InspecMeasuring_ResultType> QA_InspecMeasuring_ResultTypes { get; set; }
        public DbSet<QA_InspecMeasuring_ResultList> QA_InspecMeasuring_ResultLists { get; set; }
        public DbSet<QA_InspecTemplate_Header> QA_InspecTemplate_Headers { get; set; }
        public DbSet<QA_InspecTemplate_HeaderImage> QA_InspecTemplate_HeaderImages { get; set; }
        public DbSet<QA_InspecTemplate_Topic> QA_InspecTemplate_Topics { get; set; }
        public DbSet<QA_InspecActual_Header> QA_InspecActual_Headers { get; set; }
        public DbSet<QA_InspecActual_TopicData> QA_InspecActual_TopicDatas { get; set; }

        public DbSet<EXT_DoorScannerLock_Location> EXT_DoorScannerLock_Locations { get; set; }
        public DbSet<EXT_DoorScannerLock_UseLog> EXT_DoorScannerLock_UseLogs { get; set; }

        public DbSet<DUMPDATA_ProductionProposal_Model> DUMPDATA_ProductionProposal_Models { get; set; }
        public DbSet<DUMPDATA_SAP_Account> DUMPDATA_SAP_Accounts { get; set; }
        public DbSet<DUMPDATA_SAP_PurchaseOrderMonitoring> DUMPDATA_SAP_PurchaseOrderMonitorings { get; set; }
        public DbSet<DUMPDATA_SAP_ProductData> DUMPDATA_SAP_ProductDatas { get; set; }
        public DbSet<DUMPDATA_SAP_ProductData_OS> DUMPDATA_SAP_ProductData_OS { get; set; }
        public DbSet<DUMPDATA_SAP_Notification_NotReleased> DUMPDATA_SAP_Notification_NotReleaseds { get; set; }
        public DbSet<DUMPDATA_SAP_ProductionConfirmFg_To_WH06> DUMPDATA_SAP_ProductionConfirmFg_To_WH06s { get; set; }
        public DbSet<DUMPDATA_SAP_CostEstimate> DUMPDATA_SAP_CostEstimates { get; set; }
        public DbSet<DUMPDATA_SAP_TmpTaskOrder> DUMPDATA_SAP_TmpTaskOrders { get; set; }
        public DbSet<DUMPDATA_SAP_ProductionOrderHeader> DUMPDATA_SAP_ProductionOrderHeaders { get; set; }
        public DbSet<DUMPDATA_SAP_ProductionResourceReportingPoint> DUMPDATA_SAP_ProductionResourceReportingPoints { get; set; }
        public DbSet<DUMPDATA_SAP_ProductionTaskMaterialConfirm> DUMPDATA_SAP_ProductionTaskMaterialConfirms { get; set; }
        public DbSet<DUMPDATA_SAP_ProductionLogOutsourcePO> DUMPDATA_SAP_ProductionLogOutsourcePOs { get; set; }
        public DbSet<DUMPDATA_SAP_MaterialData> DUMPDATA_SAP_MaterialDatas { get; set; }
        public DbSet<DUMPDATA_SAP_TmpInboundForCal> DUMPDATA_SAP_TmpInboundForCals { get; set; }
        public DbSet<DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RM> DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RMs { get; set; }

        public DbSet<OS_Recieve_RunningNumberLog> OS_Recieve_RunningNumberLogs { get; set; }
        public DbSet<OS_Recieve_DocHeader> OS_Recieve_DocHeaders { get; set; }
        public DbSet<OS_Recieve_DocLine> OS_Recieve_DocLines { get; set; }
        public DbSet<OS_Recieve_DocLineWeigh> OS_Recieve_DocLineWeighs { get; set; }
        public DbSet<OS_Recieve_DocLineWeigh_GroupPrint> OS_Recieve_DocLineWeigh_GroupPrints { get; set; }
        public DbSet<OS_Recieve_DocLine_DocStatusChange> OS_Recieve_DocLine_DocStatusChanges { get; set; }
        public DbSet<OS_Recieve_ProcessControl_Header> OS_Recieve_ProcessControl_Header { get; set; }
        public DbSet<OS_Recieve_ProcessControl_Header_DocStatusChange> OS_Recieve_ProcessControl_Header_DocStatusChange { get; set; }
        public DbSet<OS_Recieve_ProcessControl_Line> OS_Recieve_ProcessControl_Line { get; set; }
        public DbSet<OS_ProductRelateLine> OS_ProductRelateLines { get; set; }
        public DbSet<OS_ReceiveLocation> OS_ReceiveLocations { get; set; }

        public DbSet<QA_Problem_List> QA_Problem_Lists { get; set; }
        public DbSet<QA_Problem_RunningNumberLog> QA_Problem_RunningNumberLogs { get; set; }
        public DbSet<QA_Problem_Header> QA_Problem_Headers { get; set; }
        public DbSet<QA_Problem_DocLine_Ng> QA_Problem_DocLine_Ngs { get; set; }
        public DbSet<QA_Problem_DocLine_NgLine> QA_Problem_DocLine_NgLines { get; set; }
        public DbSet<QA_Problem_DocLine_NgTask> QA_Problem_DocLine_NgTasks { get; set; }
        public DbSet<QA_Problem_DocLine_NgFine> QA_Problem_DocLine_NgFines { get; set; }
        public DbSet<QA_Problem_DocLine_Return> QA_Problem_DocLine_Returns { get; set; }
        public DbSet<QA_Problem_DocLine_LossMatPicking> QA_Problem_DocLine_LossMatPickings { get; set; }
        public DbSet<QA_Problem_DocLine_LossMatPickingLine> QA_Problem_DocLine_LossMatPickingLines { get; set; }

        public DbSet<QA_PackingWeighFG> QA_PackingWeighFGs { get; set; }
        public DbSet<QA_PackingWeighTag> QA_PackingWeighTags { get; set; }
        public DbSet<QA_PackingRefCustomer> QA_PackingRefCustomers { get; set; }

        public DbSet<AC_BillingNote_DocHeader> AC_BillingNote_DocHeaders { get; set; }
        public DbSet<AC_BillingNote_DocLine> AC_BillingNote_DocLines { get; set; }
        public DbSet<AC_BillingNote_Receipt> AC_BillingNote_Receipts { get; set; }
        public DbSet<AC_RunningNumberLog> AC_RunningNumberLogs { get; set; }

        public DbSet<AC_PhysicalInventory_Period> AC_PhysicalInventory_Periods { get; set; }
        public DbSet<AC_PhysicalInventory_TaskDetail> AC_PhysicalInventory_TaskDetails { get; set; }
        public DbSet<AC_PhysicalInventory_RelateLocation> AC_PhysicalInventory_RelateLocations { get; set; }
        public DbSet<AC_PhysicalInventory_Counter> AC_PhysicalInventory_Counters { get; set; }

        public DbSet<PN_DeliveryPlan> PN_DeliveryPlans { get; set; }
        public DbSet<PN_DeliveryPlanCal> PN_DeliveryPlanCals { get; set; }
        public DbSet<PN_DeliveryPlanPairInvoice> PN_DeliveryPlanPairInvoices { get; set; }
        public DbSet<PN_DeliveryPlanPairTag> PN_DeliveryPlanPairTags { get; set; }

        public DbSet<PC_PrepareSupply_ScanTagPackingToShelf> PC_PrepareSupply_ScanTagPackingToShelfs { get; set; }
        public DbSet<PC_PrepareSupply_PrepareOrder_LineAS> PC_PrepareSupply_PrepareOrder_LineASs { get; set; }
        public DbSet<PC_PrepareSupply_Shelf> PC_PrepareSupply_Shelfs { get; set; }
        public DbSet<PC_PurchaseOrder_ConfirmDelivery> PC_PurchaseOrder_ConfirmDeliverys { get; set; }


        public DbSet<PD_CrimpingMachinePlan> PD_CrimpingMachinePlans { get; set; }
        public DbSet<PD_CrimpingMachinePlan_Log> PD_CrimpingMachinePlan_Logs { get; set; }
        public DbSet<PD_Crimping_TmpStock> PD_Crimping_TmpStocks { get; set; }
        public DbSet<PD_Crimping_TmpStock_ChangeLog> PD_Crimping_TmpStock_ChangeLogs { get; set; }
        public DbSet<PD_Crimping_TmpStock_Location> PD_Crimping_TmpStock_Locations { get; set; }
        public DbSet<PD_ProductionRequestMatSEQ> PD_ProductionRequestMatSEQs { get; set; }
        public DbSet<PD_ProductionOrder_Remark> PD_ProductionOrder_Remarks { get; set; }

        public DbSet<PD_PackingTagMCP_Header> PD_PackingTagMCP_Headers { get; set; }
        public DbSet<PD_PackingTagMCP_Details> PD_PackingTagMCP_Details { get; set; }
        public DbSet<PD_PackingTagMCP_Line> PD_PackingTagMCP_Lines { get; set; }
        public DbSet<PD_PackingTagMCP_Status> PD_PackingTagMCP_Statuses { get; set; }


        public DbSet<DATACENTER_Login> DATACENTER_Logins { get; set; }
        public DbSet<DATACENTER_PageMaster> DATACENTER_PageMasters { get; set; }
        public DbSet<DATACENTER_PageRole> DATACENTER_PageRoles { get; set; }

        public DbSet<SAP_Authorization> SAP_Authorization { get; set; }

        public DbSet<CAL_SeqProduction_Header> CAL_SeqProduction_Header { get; set; }
        public DbSet<CAL_SeqProduction_StockOnhand> CAL_SeqProduction_StockOnhand { get; set; }
        public DbSet<CAL_SeqProduction_StockAdjust> CAL_SeqProduction_StockAdjust { get; set; }
        public DbSet<CAL_SeqProduction_Order> CAL_SeqProduction_Order { get; set; }
        public DbSet<CAL_SeqProduction_SupplyOpen> CAL_SeqProduction_SupplyOpen { get; set; }

        public DbSet<PD_ConfirmNgByOrderHeader> PD_ConfirmNgByOrderHeader { get; set; }
        public DbSet<PD_ConfirmNgByOrderDetail> PD_ConfirmNgByOrderDetail { get; set; }
        public DbSet<PD_ConfirmNgByOrderReserveLot> PD_ConfirmNgByOrderReserveLot { get; set; }

        public DbSet<PD_ProductionOrderUpdateFieldHeader> PD_ProductionOrderUpdateFieldHeaders { get; set; }
        public DbSet<PD_ProductionOrderUpdateFieldDetail> PD_ProductionOrderUpdateFieldDetails { get; set; }

        public DbSet<PC_BalanceMat_Header> PC_BalanceMat_Headers { get; set; }
        public DbSet<PC_BalanceMat_Forecast> PC_BalanceMat_Forecasts { get; set; }
        public DbSet<PC_BalanceMat_Supply> PC_BalanceMat_Supplys { get; set; }
        public DbSet<PC_BalanceMat_PurchaseMonitor> PC_BalanceMat_PurchaseMonitors { get; set; }
        public DbSet<PC_BalanceMat_StockOnhand> PC_BalanceMat_StockOnhands { get; set; }
        public DbSet<PC_BalanceMat_Confirm> PC_BalanceMat_Confirms { get; set; }
        public DbSet<PC_BalanceMat_QuantityConversion> PC_BalanceMat_QuantityConversions { get; set; }

        public DbSet<PD_AutoMake_Header> PD_AutoMake_Headers { get; set; }
        public DbSet<PD_AutoMake_Detail> PD_AutoMake_Details { get; set; }


        /*  No Database   ******************************************************************************************/
        /*--SQL Stored Procedures--*/
        public DbSet<clsScanDoorLock_ByDateAndEmpid> Get_ScanDoorLock_ByDateAndEmpid { get; set; }
        public DbSet<clsScanDoorLock_Summarize> Get_ScanDoorLock_Summarize { get; set; }
        public DbSet<biosoftDepartment> Get_Department { get; set; }
        public DbSet<biosoftEmployee> Get_Employee { get; set; }
        public DbSet<biosoftEmployee_TimeSumByUnitRef> Get_Employee_TimeSumByUnitRef { get; set; }
        public DbSet<biosoftEmployee_DepartmentAttendance> Get_Employee_DepartmentAttendance { get; set; }
        public DbSet<biosoftEmployee_EmployeeTypeAttendance> Get_Employee_EmployeeTypeAttendance { get; set; }
        public DbSet<shopfloor_ProductionInspec> Get_ProductionInspec { get; set; }
        public DbSet<shopfloor_Error> Get_ShopFloorError { get; set; }
        public DbSet<shopfloor_Production_Scrap> Get_Shopfloor_Production_Scrap { get; set; }
        public DbSet<shopfloor_ProductionOrder_WorkingLog> shopfloor_ProductionOrder_WorkingLog { get; set; }
        public DbSet<shopfloor_ProductionOrderTaskOperation> shopfloor_ProductionOrderTaskOperation { get; set; }
        public DbSet<shopfloor_ProductionWorkingTrans> shopfloor_ProductionWorkingTrans { get; set; }
        public DbSet<shopfloor_ProductionSupplyReplace> shopfloor_ProductionSupplyReplace { get; set; }
        public DbSet<shopfloor_Logs_Forcast> shopfloor_Logs_Forcast { get; set; }
        public DbSet<shopfloor_SM_Bom_WireOnly> shopfloor_SM_Bom_WireOnly { get; set; }
        public DbSet<clsMachineMasterData> Get_MachineMasterData { get; set; }
        public DbSet<shopfloor_WorkingTimeDaily> shopfloor_WorkingTimeDaily { get; set; }
        public DbSet<shopfloor_ConfirmProductionTask> shopfloor_ConfirmProductionTask { get; set; }
        /***********************************************************************************************************/

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<clsScanDoorLock_ByDateAndEmpid>();
            modelBuilder.Entity<clsScanDoorLock_Summarize>();
            modelBuilder.Entity<biosoftDepartment>();
            modelBuilder.Entity<biosoftEmployee>();
            modelBuilder.Entity<biosoftEmployee_TimeSumByUnitRef>();
            modelBuilder.Entity<biosoftEmployee_DepartmentAttendance>();
            modelBuilder.Entity<biosoftEmployee_EmployeeTypeAttendance>();
            modelBuilder.Entity<shopfloor_ProductionInspec>();
            modelBuilder.Entity<shopfloor_Error>();
            modelBuilder.Entity<shopfloor_Production_Scrap>();
            modelBuilder.Entity<clsMachineMasterData>();
            modelBuilder.Entity<shopfloor_ProductionOrder_WorkingLog>();
            modelBuilder.Entity<shopfloor_ProductionOrderTaskOperation>();
            modelBuilder.Entity<shopfloor_ProductionWorkingTrans>();
            modelBuilder.Entity<shopfloor_ProductionSupplyReplace>();
            modelBuilder.Entity<shopfloor_Logs_Forcast>();
            modelBuilder.Entity<shopfloor_WorkingTimeDaily>();
            modelBuilder.Entity<shopfloor_SM_Bom_WireOnly>();
            modelBuilder.Entity<shopfloor_ConfirmProductionTask>();

            modelBuilder.Entity<PN_TMP_CustomerInvoice_RinningTag>()
           .HasIndex(x => x.GroupId);

            #region Datacenter
            modelBuilder.Entity<DATACENTER_Login>()
            .HasIndex(x => x.Username)
            .IsUnique();

            modelBuilder.Entity<DATACENTER_PageRole>()
            .HasIndex(x => new { x.DATACENTER_LoginId, x.DATACENTER_PageMasterId })
            .IsUnique();
            #endregion

            #region ConfirmNgByOrder
            modelBuilder.Entity<PD_ConfirmNgByOrderHeader>()
            .HasIndex(x => x.DocumentName)
            .IsUnique();

            modelBuilder.Entity<PD_ConfirmNgByOrderDetail>()
            .HasIndex(x => x.ReffShopFloorID)
            .IsUnique();

            modelBuilder.Entity<PD_ConfirmNgByOrderDetail>()
            .Property(x => x.ScarpQty)
            .HasColumnType("decimal(16,4)")
            .HasPrecision(16, 4);

            modelBuilder.Entity<PD_ConfirmNgByOrderReserveLot>()
            .Property(x => x.ReserveQty)
            .HasColumnType("decimal(16,4)")
            .HasPrecision(16, 4);
            #endregion

            #region AutoMake
            modelBuilder.Entity<PD_AutoMake_Header>()
            .HasIndex(x => x.DocId)
            .IsUnique();

            modelBuilder.Entity<PD_AutoMake_Header>()
            .HasIndex(x => x.DocumentName)
            .IsUnique();

            modelBuilder.Entity<PD_AutoMake_Detail>()
            .Property(x => x.Quantity)
            .HasColumnType("decimal(26,14)")
            .HasPrecision(26, 14);
            #endregion

            #region CalSEQProduction 

            modelBuilder.Entity<CAL_SeqProduction_Header>()
            .Property(x => x.BomChangeRate)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_StockOnhand>()
            .Property(x => x.OnhandStock)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_StockOnhand>()
            .HasIndex(x => new { x.MaterialID, x.StorageLocation });

            modelBuilder.Entity<CAL_SeqProduction_StockAdjust>()
            .Property(x => x.OnhandStock)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_StockAdjust>()
            .HasIndex(x => new { x.MaterialID, x.StorageLocation });

            modelBuilder.Entity<CAL_SeqProduction_Order>()
            .HasIndex(x => new { x.CAL_SeqProduction_HeaderId, x.DocID })
            .IsUnique();

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.Open)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);


            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomRegular_StockLevel1_Onhand)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomRegular_StockLevel1_UsedBefore)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomRegular_StockLevel1_Balance)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomRegular_StockLevel1_Use)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomRegular_StockLevel1_Remain)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomRegular_StockLevel2_Onhand)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomRegular_StockLevel2_UsedBefore)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomRegular_StockLevel2_Balance)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomRegular_StockLevel2_Use)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomRegular_StockLevel2_Remain)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomChange_StockLevel1_Onhand)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomChange_StockLevel1_UsedBefore)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomChange_StockLevel1_Balance)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomChange_StockLevel1_Use)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomChange_StockLevel1_Remain)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomChange_StockLevel2_Onhand)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomChange_StockLevel2_UsedBefore)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomChange_StockLevel2_Balance)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomChange_StockLevel2_Use)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.BomChange_StockLevel2_Remain)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .Property(x => x.NotEnough)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<CAL_SeqProduction_SupplyOpen>()
            .HasIndex(x => new { x.CAL_SeqProduction_HeaderId, x.DocID, x.InputMaterialID })
            .IsUnique();

            #endregion

            #region EXT_DoorScannerLock
            modelBuilder.Entity<EXT_DoorScannerLock_UseLog>()
            .HasIndex(x => x.KeyUnique)
            .IsUnique();
            #endregion

            #region PN_CustomerPackingTag
            modelBuilder.Entity<PN_CustomerPackingTag_Header>()
            .HasIndex(x => new { x.CustProductId, x.SapProductId });

            modelBuilder.Entity<PN_CustomerPackingTag_Header>()
            .HasIndex(x => x.ProdOrderId);

            modelBuilder.Entity<PN_CustomerPackingTag_Header>()
            .HasIndex(x => x.Customer);

            modelBuilder.Entity<PN_CustomerPackingTag_GroupPrint>()
            .HasIndex(x => new { x.Year, x.Month, x.RunningNumber })
            .IsUnique();

            modelBuilder.Entity<PN_CustomerPackingTag_GroupPrint>()
            .HasIndex(x => x.QrId)
            .IsUnique();

            modelBuilder.Entity<PN_CustomerPackingTag_GroupPrint>()
            .HasIndex(x => x.GroupPrintId);

            modelBuilder.Entity<PN_CustomerPackingTag_RunningNumberLog>()
            .HasIndex(x => new { x.Customer, x.Year, x.Month })
            .IsUnique();

            modelBuilder.Entity<PN_CustomerPackingTag_RunningNumberLog>()
            .HasIndex(x => new { x.Customer, x.Year, x.Month, x.RunningNumber, x.RunningNumberText })
            .IsUnique();

            modelBuilder.Entity<PN_CustomerPackingTag_GroupPrintRepack>()
            .HasIndex(x => new { x.Year, x.Month, x.RunningNumber })
            .IsUnique();

            modelBuilder.Entity<PN_CustomerPackingTag_GroupPrintRepack>()
           .HasIndex(x => x.QrId)
           .IsUnique();

            modelBuilder.Entity<PN_CustomerPackingTag_GroupPrintRepack>()
           .HasIndex(x => x.GroupPrintId);

            modelBuilder.Entity<PN_PackingTagMCP_Header>();

            modelBuilder.Entity<PN_PackingTagMCP_Detail>();

            modelBuilder.Entity<PN_PackingTagMCP_Status>()
                    .Property(p => p.ID)
                    .UseIdentityColumn(seed: 0, increment: 1);

            modelBuilder.Entity<PN_PackingTagMCP_RunningNumber>();

            modelBuilder.Entity<PN_PackingTagMCP_DeliveryTime>()
                    .Property(p => p.ID)
                    .UseIdentityColumn(seed: 0, increment: 1);

            modelBuilder.Entity<PN_PackingTagMCP_PlateNo>();

            modelBuilder.Entity<PN_PackingTagMCP_Factory>();

            modelBuilder.Entity<PN_PackingTagMCP_AreaHeader>();

            modelBuilder.Entity<PN_PackingTagMCP_AreaDetail>();

            modelBuilder.Entity<PN_PackingTagMCP_MatchAreaPlateNo>();
            #endregion

            #region PN_RoutCard
            modelBuilder.Entity<PN_RouteCard_Header>()
            .HasIndex(x => x.RouteCardID)
            .IsUnique();

            modelBuilder.Entity<PN_RouteCard_RunningNumberLog>()
            .HasIndex(x => new { x.Year, x.Month })
            .IsUnique();

            modelBuilder.Entity<PN_RouteCard_RunningNumberLog>()
            .HasIndex(x => new { x.Year, x.Month, x.RunningNumber, x.RunningNumberText })
            .IsUnique();
            #endregion

            #region QA_Inspec
            modelBuilder.Entity<QA_InspecMeasuring_Tool>()
            .HasIndex(x => new { x.MeasuringToolId })
            .IsUnique();

            modelBuilder.Entity<QA_InspecMeasuring_ResultList>()
            .HasIndex(x => new { x.QA_InspecMeasuring_ResultTypeId, x.ListSortNum })
            .IsUnique();

            modelBuilder.Entity<QA_InspecTemplate_Header>()
            .HasIndex(x => x.ItemId);

            modelBuilder.Entity<QA_InspecTemplate_Topic>()
           .HasIndex(x => new { x.QA_InspecTemplate_HeaderId, x.GroupId, x.GroupLineNumber })
           .IsUnique();

            modelBuilder.Entity<QA_InspecTemplate_Topic>()
            .Property(x => x.Max)
             .HasPrecision(14, 2);

            modelBuilder.Entity<QA_InspecTemplate_Topic>()
            .Property(x => x.Min)
            .HasPrecision(14, 2);

            modelBuilder.Entity<QA_InspecActual_Header>()
            .HasIndex(x => x.ItemId);

            modelBuilder.Entity<QA_InspecActual_Header>()
            .Property(x => x.AqlQuantity)
            .HasPrecision(14, 2);

            modelBuilder.Entity<QA_InspecActual_Header>()
            .Property(x => x.Quantity)
            .HasPrecision(14, 2);

            modelBuilder.Entity<QA_InspecActual_TopicData>()
           .HasIndex(x => new { x.QA_InspecActual_HeaderId, x.GroupId, x.GroupLineNumber })
           .IsUnique();

            modelBuilder.Entity<QA_InspecActual_TopicData>()
            .Property(x => x.Max)
            .HasPrecision(14, 2);

            modelBuilder.Entity<QA_InspecActual_TopicData>()
            .Property(x => x.Min)
            .HasPrecision(14, 2);
            #endregion

            #region DUMPDATA_SAP_ProductionOverView
            #region DUMPDATA_SAP_ProductionOrderHeader

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .HasIndex(x => new { x.ProductionOrderID, x.ProductionLotID })
            .IsUnique();

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .HasIndex(x => new { x.WO, x.ProductSpecificationID });

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .HasIndex(x => x.MainOrder);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .HasIndex(x => x.ChangedOn);

            /**********************************************************************/

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .Property(x => x.SM_Fullfill)
            .HasColumnType("decimal(16,2))")
            .HasPrecision(16, 2);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .Property(x => x.PlanedQty)
            .HasColumnType("decimal(16,2))")
            .HasPrecision(16, 2);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .Property(x => x.FullfillQty)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .Property(x => x.ScrapFactor)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .Property(x => x.OpenQty)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            /**********************************************************************/

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .Property(x => x._5000_ConfirmQty)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .Property(x => x._5500_ConfirmQty)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .Property(x => x._7000_ConfirmQty)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .Property(x => x._7100_ConfirmQty)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .Property(x => x._7200_ConfirmQty)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .Property(x => x._8000_ConfirmQty)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .Property(x => x._8900_ConfirmQty)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .Property(x => x._9000_ConfirmQty)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            /**********************************************************************/

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .Property(x => x.Stock_WH06_Common)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .Property(x => x.Stock_WH06_Customer)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            /**********************************************************************/

            modelBuilder.Entity<DUMPDATA_SAP_ProductionOrderHeader>()
            .HasIndex(x => x.DumpDateTime);
            #endregion
            #region DUMPDATA_SAP_ProductionResourceReportingPoint

            modelBuilder.Entity<DUMPDATA_SAP_ProductionResourceReportingPoint>()
            .HasIndex(x => new { x.ProductionOrderID, x.ProductionLotID });

            modelBuilder.Entity<DUMPDATA_SAP_ProductionResourceReportingPoint>()
            .HasIndex(x => new { x.WO, x.ProductSpecificationID });

            /**********************************************************************/

            modelBuilder.Entity<DUMPDATA_SAP_ProductionResourceReportingPoint>()
            .Property(x => x.NumberOfResources)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionResourceReportingPoint>()
            .Property(x => x.ActualProcessingTime)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            /**********************************************************************/

            modelBuilder.Entity<DUMPDATA_SAP_ProductionResourceReportingPoint>()
            .Property(x => x.PlannedQuantity)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionResourceReportingPoint>()
            .Property(x => x.TotalConfirmedYield)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionResourceReportingPoint>()
            .Property(x => x.TotalConfirmedScrap)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionResourceReportingPoint>()
            .Property(x => x.OpenQuantity)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            /**********************************************************************/

            modelBuilder.Entity<DUMPDATA_SAP_ProductionResourceReportingPoint>()
            .HasIndex(x => x.DumpDateTime);
            #endregion
            #region DUMPDATA_SAP_ProductionTaskMaterialConfirm

            modelBuilder.Entity<DUMPDATA_SAP_ProductionTaskMaterialConfirm>()
            .HasIndex(x => new { x.ProductionOrderID, x.ProductionLotID });

            modelBuilder.Entity<DUMPDATA_SAP_ProductionTaskMaterialConfirm>()
            .HasIndex(x => new { x.WO, x.ProductSpecificationID });

            /**********************************************************************/
            modelBuilder.Entity<DUMPDATA_SAP_ProductionTaskMaterialConfirm>()
            .Property(x => x.OpenQuantity)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionTaskMaterialConfirm>()
            .Property(x => x.PlannedQuantity)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionTaskMaterialConfirm>()
            .Property(x => x.TotalConfirmedQuantity)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);
            /**********************************************************************/

            modelBuilder.Entity<DUMPDATA_SAP_ProductionTaskMaterialConfirm>()
            .HasIndex(x => x.DumpDateTime);
            #endregion
            #region DUMPDATA_SAP_ProductionLogOutsourcePO

            modelBuilder.Entity<DUMPDATA_SAP_ProductionLogOutsourcePO>()
            .HasIndex(x => new { x.PurchaseOrderId, x.PurchaseOrderLine })
            .IsUnique();

            modelBuilder.Entity<DUMPDATA_SAP_ProductionLogOutsourcePO>()
            .HasIndex(x => x.ProductionOrderID);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionLogOutsourcePO>()
            .HasIndex(x => x.Ext_ProductionOrder);

            /**********************************************************************/

            modelBuilder.Entity<DUMPDATA_SAP_ProductionLogOutsourcePO>()
            .Property(x => x.OderQty)
            .HasColumnType("decimal(16,2))")
            .HasPrecision(16, 2);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionLogOutsourcePO>()
            .Property(x => x.RecieveBefore_Month11)
            .HasColumnType("decimal(16,2))")
            .HasPrecision(16, 2);

            modelBuilder.Entity<DUMPDATA_SAP_ProductionLogOutsourcePO>()
            .Property(x => x.UnitPrice)
            .HasColumnType("decimal(14,4))")
            .HasPrecision(14, 4);
            #endregion
            #endregion

            #region DUMPDATA_SAP
            modelBuilder.Entity<DUMPDATA_SAP_Notification_NotReleased>()
            .Property(x => x.NetPrice)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<DUMPDATA_SAP_PurchaseOrderMonitoring>()
            .Property(x => x.UnitPrice)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<DUMPDATA_SAP_MaterialData>()
            .Property(x => x.ProductWeight)
            .HasColumnType("decimal(12,6)")
            .HasPrecision(12, 6);

            modelBuilder.Entity<DUMPDATA_SAP_ProductData>()
            .Property(x => x.ProductWeight)
            .HasColumnType("decimal(12,6)")
            .HasPrecision(12, 6);

            modelBuilder.Entity<DUMPDATA_SAP_ProductData_OS>()
            .Property(x => x.ProductWeight)
            .HasColumnType("decimal(12,6)")
            .HasPrecision(12, 6);

            modelBuilder.Entity<DUMPDATA_SAP_CostEstimate>()
            .Property(x => x.MaterialCost)
            .HasColumnType("decimal(12,6)")
            .HasPrecision(12, 6);

            modelBuilder.Entity<DUMPDATA_SAP_CostEstimate>()
            .Property(x => x.ServiceCost)
            .HasColumnType("decimal(12,6)")
            .HasPrecision(12, 6);

            modelBuilder.Entity<DUMPDATA_SAP_CostEstimate>()
            .Property(x => x.OverHeadCost)
            .HasColumnType("decimal(12,6)")
            .HasPrecision(12, 6);

            modelBuilder.Entity<DUMPDATA_SAP_CostEstimate>()
            .Property(x => x.TotalCost)
            .HasColumnType("decimal(12,6)")
            .HasPrecision(12, 6);

            modelBuilder.Entity<DUMPDATA_SAP_TmpInboundForCal>()
            .Property(x => x.DeliveredQty)
            .HasColumnType("decimal(12,6)")
            .HasPrecision(12, 6);
            #endregion

            #region PC_PurchaseConfirm
            modelBuilder.Entity<PC_PurchaseOrder_ConfirmDelivery>()
            .Property(x => x.ConfirmQty)
            .HasColumnType("decimal(12,6)")
            .HasPrecision(12, 6);

            modelBuilder.Entity<PC_PurchaseOrder_ConfirmDelivery>()
            .Property(x => x.BalanceQty)
            .HasColumnType("decimal(12,6)")
            .HasPrecision(12, 6);

            modelBuilder.Entity<PC_PurchaseOrder_ConfirmDelivery>()
            .Property(x => x.RemainQty)
            .HasColumnType("decimal(12,6)")
            .HasPrecision(12, 6);
            #endregion

            #region EXT_SapMakerMaster
            modelBuilder.Entity<EXT_SapMakerMaster>()
            .HasIndex(x => x.MakerId)
            .IsUnique();
            #endregion

            #region OS_Recieve
            modelBuilder.Entity<OS_Recieve_DocHeader>()
            .HasIndex(x => x.ShortName);

            modelBuilder.Entity<OS_Recieve_DocLine>()
            .HasIndex(x => x.DocId)
            .IsUnique();

            modelBuilder.Entity<OS_Recieve_DocLine>()
            .HasIndex(x => new { x.Year, x.Month, x.RunningNumber });

            modelBuilder.Entity<OS_Recieve_DocLine>()
            .HasIndex(x => new { x.PurchaseOrderId, x.PurchaseOrderLine });

            modelBuilder.Entity<OS_Recieve_DocLine>()
            .HasIndex(x => x.DocLineStatus);

            modelBuilder.Entity<OS_Recieve_DocLineWeigh>()
            .Property(x => x.UnitWeigh)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<OS_Recieve_DocLineWeigh>()
            .Property(x => x.GrossWeigh)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<OS_Recieve_DocLineWeigh>()
            .Property(x => x.TareWeigh)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<OS_Recieve_DocLineWeigh>()
            .Property(x => x.NetWeigh)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<OS_Recieve_DocLineWeigh_GroupPrint>()
           .HasIndex(x => x.GroupPrintId);

            modelBuilder.Entity<OS_Recieve_DocLineWeigh_GroupPrint>()
           .HasIndex(x => new { x.Zone, x.Location });

            modelBuilder.Entity<OS_Recieve_DocLineWeigh_GroupPrint>()
            .HasIndex(x => x.ReceiveDate);

            modelBuilder.Entity<OS_Recieve_DocLineWeigh_GroupPrint>()
            .HasIndex(x => x.IssueDate);

            modelBuilder.Entity<OS_Recieve_RunningNumberLog>()
            .HasIndex(x => new { x.Customer, x.Year, x.Month })
            .IsUnique();

            modelBuilder.Entity<OS_Recieve_RunningNumberLog>()
            .HasIndex(x => new { x.Customer, x.Year, x.Month, x.RunningNumber, x.RunningNumberText })
            .IsUnique();

            modelBuilder.Entity<OS_Recieve_ProcessControl_Header>()
            .HasIndex(x => x.DocId)
            .IsUnique();

            modelBuilder.Entity<OS_ProductRelateLine>()
            .HasIndex(x => new { x.ProductId, x.ShortName, x.SendToLine })
            .IsUnique();

            modelBuilder.Entity<OS_ReceiveLocation>()
            .HasIndex(x => new { x.Zone, x.Location })
            .IsUnique();

            #endregion

            #region QA_Problem
            #region QA_Problem_List
            modelBuilder.Entity<QA_Problem_List>()
            .HasIndex(x => new { x.ProblemGroup, x.ProblemName })
            .IsUnique();
            #endregion
            #region QA_Problem_RunningNumberLog
            modelBuilder.Entity<QA_Problem_RunningNumberLog>()
            .HasIndex(x => new { x.Customer, x.Year, x.Month, x.RunningNumber, x.RunningNumberText })
            .IsUnique();
            #endregion
            #region QA_Problem_Header
            modelBuilder.Entity<QA_Problem_Header>()
            .HasIndex(x => x.DocId)
            .IsUnique();
            #endregion
            #region QA_Problem_DocLine_Ng
            modelBuilder.Entity<QA_Problem_DocLine_Ng>()
            .HasIndex(x => x.DocId)
            .IsUnique();

            modelBuilder.Entity<QA_Problem_DocLine_Ng>()
            .Property(x => x.NgQty)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<QA_Problem_DocLine_Ng>()
           .Property(x => x.PriceOfOverHead_Hours)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);

            modelBuilder.Entity<QA_Problem_DocLine_Ng>()
           .Property(x => x.PriceOfStartCost_Fix)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);

            modelBuilder.Entity<QA_Problem_DocLine_Ng>()
           .Property(x => x.TotalServicelCost)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);

            modelBuilder.Entity<QA_Problem_DocLine_Ng>()
           .Property(x => x.TotalMaterialCost)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);

            modelBuilder.Entity<QA_Problem_DocLine_Ng>()
           .Property(x => x.TotalfineCost)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);

            modelBuilder.Entity<QA_Problem_DocLine_Ng>()
            .Property(x => x.TotalSummarize)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);
            #endregion
            #region QA_Problem_DocLine_NgLine
            modelBuilder.Entity<QA_Problem_DocLine_NgLine>()
            .Property(x => x.DetailNgQty)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);
            #endregion
            #region QA_Problem_DocLine_NgTask
            modelBuilder.Entity<QA_Problem_DocLine_NgTask>()
            .Property(x => x.TaskQty)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);
            #endregion
            #region QA_Problem_DocLine_NgFine
            modelBuilder.Entity<QA_Problem_DocLine_NgFine>()
            .Property(x => x.FineQty)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<QA_Problem_DocLine_NgFine>()
           .Property(x => x.FineUnitPrice)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);

            modelBuilder.Entity<QA_Problem_DocLine_NgFine>()
           .Property(x => x.Total)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);
            #endregion
            #region QA_Problem_DocLine_Return
            modelBuilder.Entity<QA_Problem_DocLine_Return>()
            .HasIndex(x => x.DocId)
            .IsUnique();

            modelBuilder.Entity<QA_Problem_DocLine_Return>()
           .Property(x => x.ReturnQty)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);
            #endregion
            #region QA_Problem_DocLine_LossMatPicking
            modelBuilder.Entity<QA_Problem_DocLine_LossMatPicking>()
            .HasIndex(x => x.DocId)
            .IsUnique();

            modelBuilder.Entity<QA_Problem_DocLine_Return>()
           .Property(x => x.ReturnQty)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);
            #endregion
            #region QA_Problem_DocLine_LossMatPickingLine
            modelBuilder.Entity<QA_Problem_DocLine_LossMatPickingLine>()
            .HasIndex(x => new { x.QA_Problem_DocLine_LossMatPickingId, x.LineNum })
            .IsUnique();

            modelBuilder.Entity<QA_Problem_DocLine_LossMatPickingLine>()
           .Property(x => x.OriginPrice)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);

            modelBuilder.Entity<QA_Problem_DocLine_LossMatPickingLine>()
          .Property(x => x.EditPrice)
          .HasColumnType("decimal(14,4)")
          .HasPrecision(14, 4);

            modelBuilder.Entity<QA_Problem_DocLine_LossMatPickingLine>()
          .Property(x => x.Qty)
          .HasColumnType("decimal(14,4)")
          .HasPrecision(14, 4);

            modelBuilder.Entity<QA_Problem_DocLine_LossMatPickingLine>()
         .Property(x => x.TotalPrice)
         .HasColumnType("decimal(14,4)")
         .HasPrecision(14, 4);
            #endregion

            #endregion

            #region BillingNote
            modelBuilder.Entity<AC_BillingNote_DocHeader>()
           .HasIndex(x => x.DocId)
           .IsUnique();

            modelBuilder.Entity<AC_BillingNote_DocHeader>()
           .Property(x => x.TotalNetPrice)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);

            modelBuilder.Entity<AC_BillingNote_DocHeader>()
           .Property(x => x.TotalVatPrice)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);

            modelBuilder.Entity<AC_BillingNote_DocHeader>()
           .Property(x => x.TotalGrossPrice)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);

            modelBuilder.Entity<AC_BillingNote_DocLine>()
           .HasIndex(x => x.InvoiceId)
           .IsUnique();

            modelBuilder.Entity<AC_BillingNote_DocLine>()
           .Property(x => x.NetPrice)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);

            modelBuilder.Entity<AC_BillingNote_DocLine>()
           .Property(x => x.VatPrice)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);

            modelBuilder.Entity<AC_BillingNote_DocLine>()
           .Property(x => x.GrossPrice)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);

            modelBuilder.Entity<AC_BillingNote_Receipt>()
           .HasIndex(x => x.DocId)
           .IsUnique();

            modelBuilder.Entity<AC_BillingNote_Receipt>()
           .HasIndex(x => x.AC_BillingNote_DocHeaderId)
           .IsUnique();

            modelBuilder.Entity<AC_RunningNumberLog>()
           .HasIndex(x => new { x.Year, x.Month, x.RunningNumber, x.RunningNumberText })
           .IsUnique();
            #endregion

            #region AC_PhysicalInventory
            modelBuilder.Entity<AC_PhysicalInventory_Period>()
           .HasIndex(x => x.AuditGroupGUID)
           .IsUnique();

            modelBuilder.Entity<AC_PhysicalInventory_TaskDetail>()
           .HasIndex(x => new { x.TaskID, x.ItemID })
           .IsUnique();

            modelBuilder.Entity<AC_PhysicalInventory_TaskDetail>()
           .Property(x => x.StdPacking)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);

            modelBuilder.Entity<AC_PhysicalInventory_TaskDetail>()
           .Property(x => x.CountedQuantity)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);

            modelBuilder.Entity<AC_PhysicalInventory_TaskDetail>()
           .Property(x => x.LogisticsUnitQuantity)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);

            modelBuilder.Entity<AC_PhysicalInventory_RelateLocation>()
            .HasIndex(x => new { x.AC_PhysicalInventory_PeriodId, x.LogisticsAreaID })
            .IsUnique();

            modelBuilder.Entity<AC_PhysicalInventory_Counter>()
            .Property(x => x.CountedQuantity)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<AC_PhysicalInventory_Counter>()
           .Property(x => x.Packing)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);
            #endregion

            #region DeliveryPlan
            modelBuilder.Entity<PN_DeliveryPlan>()
            .HasIndex(x => new { x.CUST, x.DLVDATE });

            modelBuilder.Entity<PN_DeliveryPlan>()
            .HasIndex(x => new { x.CUST, x.DLVDATE, x.PERIOD });

            modelBuilder.Entity<PN_DeliveryPlan>()
            .HasIndex(x => new { x.CUST, x.DLVDATE, x.PERIOD, x.LINE });

            modelBuilder.Entity<PN_DeliveryPlan>()
            .Property(x => x.REQUEST)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<PN_DeliveryPlanPairInvoice>()
            .Property(x => x.INVOICEQTY)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);

            modelBuilder.Entity<PN_DeliveryPlanPairTag>()
            .Property(x => x.PACKQTY)
            .HasColumnType("decimal(16,2)")
            .HasPrecision(16, 2);
            #endregion

            #region PackingWeighFG
            modelBuilder.Entity<QA_PackingWeighFG>()
           .HasIndex(x => x.ProductionOrderID);

            modelBuilder.Entity<QA_PackingWeighFG>()
           .HasIndex(x => x.TaskID);

            modelBuilder.Entity<QA_PackingWeighFG>()
            .HasIndex(x => new { x.ProductionOrderID, x.TaskID });

            modelBuilder.Entity<QA_PackingWeighFG>()
            .Property(x => x.Weight_PerUnit)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<QA_PackingWeighFG>()
            .Property(x => x.Weight_Gross)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<QA_PackingWeighFG>()
            .Property(x => x.Weight_Tare)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<QA_PackingWeighFG>()
            .Property(x => x.Weight_Package)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<QA_PackingWeighFG>()
            .Property(x => x.Weight_Net)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);
            #endregion

            #region QA_PackingRefCustomer
            modelBuilder.Entity<QA_PackingRefCustomer>()
            .HasIndex(x => x.ProductId)
            .IsUnique();
            #endregion

            #region QA_PackingWeighTag
            modelBuilder.Entity<QA_PackingWeighTag>()
            .HasIndex(x => x.QA_PackingWeighFGId)
            .IsUnique();

            modelBuilder.Entity<QA_PackingWeighTag>()
            .HasIndex(x => new { x.Year, x.Month, x.RunningNumber })
            .IsUnique();

            modelBuilder.Entity<QA_PackingWeighTag>()
            .HasIndex(x => x.GroupPrintId);
            #endregion

            #region PC_PrepareSupply

            modelBuilder.Entity<PC_PrepareSupply_Shelf>()
            .HasIndex(x => new { x.Responsible, x.Shelf })
            .IsUnique();

            modelBuilder.Entity<PC_PrepareSupply_ScanTagPackingToShelf>()
            .HasIndex(x => x.ProductionOrderID);

            modelBuilder.Entity<PC_PrepareSupply_ScanTagPackingToShelf>()
            .HasIndex(x => new { x.ProductionOrderID, x.InputProduct });

            modelBuilder.Entity<PC_PrepareSupply_ScanTagPackingToShelf>()
           .Property(x => x.PackingQty)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);

            modelBuilder.Entity<PC_PrepareSupply_PrepareOrder_LineAS>()
            .HasIndex(x => x.ProductionOrderID)
            .IsUnique();

            modelBuilder.Entity<PC_PrepareSupply_PrepareOrder_LineAS>()
            .Property(x => x.PlanedQty)
            .HasColumnType("decimal(14,2)")
            .HasPrecision(14, 2);

            #endregion

            #region PD_CrimpingMachinePlan
            modelBuilder.Entity<PD_CrimpingMachinePlan>()
            .HasIndex(x => new { x.MachineID, x.PlanStatus });
            #endregion

            #region PD_Crimping_TmpStock
            modelBuilder.Entity<PD_Crimping_TmpStock>()
            .HasIndex(x => new { x.ProductionOrderID, x.TaskID });

            modelBuilder.Entity<PD_Crimping_TmpStock_ChangeLog>()
            .HasIndex(x => new { x.ProductionOrderID, x.ChangeDate });
            #endregion

            #region PD_PackingTagMCP
            modelBuilder.Entity<PD_PackingTagMCP_Details>()
                .HasOne(d => d.Header)
                .WithMany(h => h.Details)
                .HasForeignKey(d => d.PD_PackingTagMCP_Header_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PD_PackingTagMCP_Line>()
                .HasOne(l => l.Details)
                .WithMany(d => d.Lines)
                .HasForeignKey(l => l.PD_PackingTagMCP_Details_Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PD_PackingTagMCP_Status>()
                .HasIndex(x => new { x.StatusCode, x.Type })
                .IsUnique();
            #endregion

            #region PC_BalanceMat
            modelBuilder.Entity<PC_BalanceMat_Forecast>()
            .HasIndex(x => new { x.PC_BalanceMat_HeaderId, x.ProductId, x.PeriodWeek, x.UnitId });

            modelBuilder.Entity<PC_BalanceMat_Forecast>()
            .Property(x => x.UnConfirmQuantity)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<PC_BalanceMat_Supply>()
            .HasIndex(x => new { x.PC_BalanceMat_HeaderId, x.ProductId, x.PeriodWeek, x.UnitId });

            modelBuilder.Entity<PC_BalanceMat_Supply>()
            .Property(x => x.PlannedQuantity)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<PC_BalanceMat_Supply>()
            .Property(x => x.FulfilledQuantity)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<PC_BalanceMat_Supply>()
            .Property(x => x.OpenQuantity)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<PC_BalanceMat_QuantityConversion>()
           .Property(x => x.CorrespondingQuantity)
           .HasColumnType("decimal(14,4)")
           .HasPrecision(14, 4);

            modelBuilder.Entity<PC_BalanceMat_PurchaseMonitor>()
            .HasIndex(x => new { x.PC_BalanceMat_HeaderId, x.ProductId, x.PeriodWeek, x.UnitId });

            modelBuilder.Entity<PC_BalanceMat_PurchaseMonitor>()
            .HasIndex(x => new { x.PC_BalanceMat_HeaderId, x.PurchaseOrderId, x.PurchaseOrderItemId })
            .IsUnique(); ;

            modelBuilder.Entity<PC_BalanceMat_PurchaseMonitor>()
            .Property(x => x.NetPrice)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<PC_BalanceMat_PurchaseMonitor>()
            .Property(x => x.OrderedQuantity)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<PC_BalanceMat_PurchaseMonitor>()
            .Property(x => x.DeliveredQuantity)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<PC_BalanceMat_PurchaseMonitor>()
            .Property(x => x.RemainQuantity)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<PC_BalanceMat_StockOnhand>()
            .HasIndex(x => new { x.PC_BalanceMat_HeaderId, x.ProductId, x.UnitId });

            modelBuilder.Entity<PC_BalanceMat_StockOnhand>()
            .Property(x => x.OnhandQuantity)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);

            modelBuilder.Entity<PC_BalanceMat_Confirm>()
            .HasIndex(x => new { x.PC_BalanceMat_HeaderId, x.ProductId, x.PeriodWeek, x.UnitId });

            modelBuilder.Entity<PC_BalanceMat_Confirm>()
            .Property(x => x.ConfirmQuantity)
            .HasColumnType("decimal(14,4)")
            .HasPrecision(14, 4);
            #endregion
        }
    }
}
