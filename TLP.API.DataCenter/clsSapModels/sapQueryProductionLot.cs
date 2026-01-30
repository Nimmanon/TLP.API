using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapQueryProductionLot
    {
        public class Rootobject
        {
            public Envelope Envelope { get; set; }
        }

        public class Envelope
        {
            public string Header { get; set; }
            public Body Body { get; set; }
        }

        public class Body
        {
            public Productionlotbyelementsresponse_Sync ProductionLotByElementsResponse_sync { get; set; }
        }

        public class Productionlotbyelementsresponse_Sync
        {
            public Productionlot ProductionLot { get; set; }
            public Processingconditions ProcessingConditions { get; set; }
        }

        public class Productionlot
        {
            public int ProductionLotID { get; set; }
            public int ProductionOrderID { get; set; }
            public string ProductionOrderUUID { get; set; }
            public Productionorderstatus ProductionOrderStatus { get; set; }
            public string ProductionLotUUID { get; set; }
            public Productionlotstatus ProductionLotStatus { get; set; }
            public string MainOutputProductSiteID { get; set; }
            public string MainOutputProduct { get; set; }
            public DateTime ProductionStartDate { get; set; }
            public Confirmationgroup[] ConfirmationGroup { get; set; }
        }

        public class Productionorderstatus
        {
            public int LifeCycleStatusCode { get; set; }
            public int SchedulingStatusCode { get; set; }
        }

        public class Productionlotstatus
        {
            public int Life_Cycle_Status_Code { get; set; }
            public int Activity_porcess_Status_Code { get; set; }
            public int Rep_Point_Processing_Status_Code { get; set; }
        }

        public class Confirmationgroup
        {
            public string ConfirmationGroupUUID { get; set; }
            public int ProcessorObjectTypeCode { get; set; }
            public Productiontask ProductionTask { get; set; }
            public object Operation { get; set; }
            public Activity Activity { get; set; }
            public Materialinput[] MaterialInput { get; set; }
            public Reportingpoint ReportingPoint { get; set; }
            public Precedingproductiontask PrecedingProductionTask { get; set; }
            public Succedingproductiontask SuccedingProductionTask { get; set; }
            public object MaterialOutput { get; set; }
        }

        public class Productiontask
        {
            public int ProductionTaskID { get; set; }
            public string ProducionTaskUUID { get; set; }
            public int OperationTypeCode { get; set; }
            public string ResourceUUID { get; set; }
            public Status Status { get; set; }
            public int OperationActivityTypeCode { get; set; }
        }

        public class Status
        {
            public int ProcessingStatusCode { get; set; }
            public int StartFeasibilityStatusCode { get; set; }
        }

        public class Activity
        {
            public string ActivityID { get; set; }
            public string ActivityUUID { get; set; }
            public Activitystatus ActivityStatus { get; set; }
            public int TypeCode { get; set; }
            public int CategoryCode { get; set; }
            public object OperationID { get; set; }
            public string PlannedDuration { get; set; }
            public string OpenDuration { get; set; }
            public string TotalConfirmedDuration { get; set; }
            public string ConfirmationGroupUUID { get; set; }
            public Resourceutilization ResourceUtilization { get; set; }
            public DateTime StartDateTime { get; set; }
            public string MaterialInspectionUUID { get; set; }
        }

        public class Activitystatus
        {
            public int Activity_Status_Code { get; set; }
            public int Processing_Status_Code { get; set; }
        }

        public class Resourceutilization
        {
            public string ResourceID { get; set; }
            public int ResourceType { get; set; }
            public bool MainResource { get; set; }
            public int NumberOfResources { get; set; }
            public string TotalConfirmedCapacityConsumption { get; set; }
            public string ConfirmedDuration { get; set; }
            public bool ConfirmationFinished { get; set; }
            public string ResourceUtilisationUUID { get; set; }
        }

        public class Reportingpoint
        {
            public string ReportingPointID { get; set; }
            public string ReportingPointUUID { get; set; }
            public Reportingpointstatus ReportingPointStatus { get; set; }
            public int TotalConfirmedQuantity { get; set; }
            public int TotalConfirmedScrap { get; set; }
            public int OpenQuantity { get; set; }
            public int PlannedQuantity { get; set; }
        }

        public class Reportingpointstatus
        {
            public int LifeCycleStatusCode { get; set; }
            public int ReportingPointProcessingStatusCode { get; set; }
        }

        public class Precedingproductiontask
        {
            public int ProductionTaskID { get; set; }
            public string ProducionTaskUUID { get; set; }
            public int OperationTypeCode { get; set; }
            public int OperationActivityTypeCode { get; set; }
            public Status1 Status { get; set; }
            public string ResourceUUID { get; set; }
        }

        public class Status1
        {
            public int ProcessingStatusCode { get; set; }
            public int StartFeasibilityStatusCode { get; set; }
        }

        public class Succedingproductiontask
        {
            public int ProductionTaskID { get; set; }
            public string ProducionTaskUUID { get; set; }
            public int OperationTypeCode { get; set; }
            public string ResourceUUID { get; set; }
            public Status2 Status { get; set; }
            public int OperationActivityTypeCode { get; set; }
        }

        public class Status2
        {
            public int ProcessingStatusCode { get; set; }
            public int StartFeasibilityStatusCode { get; set; }
        }

        public class Materialinput
        {
            public string MaterialInputUUID { get; set; }
            public string ProductID { get; set; }
            public string ProductUUID { get; set; }
            public string SupplyPlanningArea { get; set; }
            public Identifiedstockdescription IdentifiedStockDescription { get; set; }
            public int IdentifiedStockType { get; set; }
            public string IdentifiedStockID { get; set; }
            public string ActivityID { get; set; }
            public int ActivityType { get; set; }
            public string ActivityUUID { get; set; }
            public string ConfirmLogisticsAreaID { get; set; }
            public int ConfirmationMethodCode { get; set; }
            public string ProductSpecificationID { get; set; }
            public Productspecificationdescription ProductSpecificationDescription { get; set; }
            public int LineItemGroupID { get; set; }
            public int PlannedQuantity { get; set; }
            public object OperationID { get; set; }
            public string SourceLogisticsAreaID { get; set; }
            public string SiteID { get; set; }
            public Sitedescription SiteDescription { get; set; }
            public int TotalConfirmedQuantity { get; set; }
            public bool PlannedIndicator { get; set; }
        }

        public class Identifiedstockdescription
        {
            public int IdentifiedStockDescription { get; set; }
        }

        public class Productspecificationdescription
        {
            public int ProductSpecificationDescription { get; set; }
        }

        public class Sitedescription
        {
            public string SiteDescription { get; set; }
        }

        public class Processingconditions
        {
            public int ReturnedQueryHitsNumberValue { get; set; }
            public bool MoreHitsAvailableIndicator { get; set; }
            public string LastReturnedObjectID { get; set; }
        }

    }
}
