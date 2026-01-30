using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class json_AfterQuery_ProductionLot
    {


        public class Rootobject
        {
            public Soapenvenvelope soapenvEnvelope { get; set; }
        }

        public class Soapenvenvelope
        {
            public string xmlnssoapenv { get; set; }
            public object soapenvHeader { get; set; }
            public Soapenvbody soapenvBody { get; set; }
        }

        public class Soapenvbody
        {
            public N0productionlotbyelementsresponse_Sync n0ProductionLotByElementsResponse_sync { get; set; }
        }

        public class N0productionlotbyelementsresponse_Sync
        {
            public string xmlnsn0 { get; set; }
            public string xmlnsprx { get; set; }
            public Productionlot ProductionLot { get; set; }
            public Processingconditions ProcessingConditions { get; set; }
        }

        public class Productionlot
        {
            public string ProductionLotID { get; set; }
            public string ProductionOrderID { get; set; }
            public string ProductionOrderUUID { get; set; }
            public Productionorderstatus ProductionOrderStatus { get; set; }
            public string ProductionLotUUID { get; set; }
            public Productionlotstatus ProductionLotStatus { get; set; }
            public string MainOutputProductSiteID { get; set; }
            public string MainOutputProduct { get; set; }
            public string ProductionStartDate { get; set; }
            public Confirmationgroup[] ConfirmationGroup { get; set; }
        }

        public class Productionorderstatus
        {
            public string LifeCycleStatusCode { get; set; }
            public string SchedulingStatusCode { get; set; }
        }

        public class Productionlotstatus
        {
            public string Life_Cycle_Status_Code { get; set; }
            public string Activity_porcess_Status_Code { get; set; }
            public string Rep_Point_Processing_Status_Code { get; set; }
        }

        public class Confirmationgroup
        {
            public string ConfirmationGroupUUID { get; set; }
            public string ProcessorObjectTypeCode { get; set; }
            public Productiontask ProductionTask { get; set; }
            public Operation Operation { get; set; }
            public Activity[] Activity { get; set; }
            public Succedingproductiontask SuccedingProductionTask { get; set; }
            public Materialinput[] MaterialInput { get; set; }
            public Reportingpoint ReportingPoint { get; set; }
            public Precedingproductiontask PrecedingProductionTask { get; set; }
            public object MaterialOutput { get; set; }
        }

        public class Productiontask
        {
            public string ProductionTaskID { get; set; }
            public string ProducionTaskUUID { get; set; }
            public Operationtypecode OperationTypeCode { get; set; }
            public string ResourceUUID { get; set; }
            public Status Status { get; set; }
            public string OperationActivityTypeCode { get; set; }
        }

        public class Operationtypecode
        {
            public string listAgencyID { get; set; }
            public string text { get; set; }
        }

        public class Status
        {
            public string ProcessingStatusCode { get; set; }
            public string StartFeasibilityStatusCode { get; set; }
        }

        public class Operation
        {
            public string OperationID { get; set; }
            public string OperationUUID { get; set; }
            public Typecode TypeCode { get; set; }
            public string CategoryCode { get; set; }
            public Operationstatus OperationStatus { get; set; }
            public string ConfirmMainResourceID { get; set; }
            public string ConfirmMainResourceUUID { get; set; }
            public string ConfirmationGroupUUID { get; set; }
            public string StartDateTime { get; set; }
        }

        public class Typecode
        {
            public string listAgencyID { get; set; }
            public string text { get; set; }
        }

        public class Operationstatus
        {
            public string Life_Cycle_Status_Code { get; set; }
            public string Release_Status_Code { get; set; }
            public string Activit_Processing_Status_Code { get; set; }
        }

        public class Succedingproductiontask
        {
            public string ProductionTaskID { get; set; }
            public string ProducionTaskUUID { get; set; }
            public Operationtypecode1 OperationTypeCode { get; set; }
            public string ResourceUUID { get; set; }
            public Status1 Status { get; set; }
            public string OperationActivityTypeCode { get; set; }
        }

        public class Operationtypecode1
        {
            public string listAgencyID { get; set; }
            public string text { get; set; }
        }

        public class Status1
        {
            public string ProcessingStatusCode { get; set; }
            public string StartFeasibilityStatusCode { get; set; }
        }

        public class Reportingpoint
        {
            public string ReportingPointID { get; set; }
            public string ReportingPointUUID { get; set; }
            public Reportingpointstatus ReportingPointStatus { get; set; }
            public Totalconfirmedquantity TotalConfirmedQuantity { get; set; }
            public Totalconfirmedscrap TotalConfirmedScrap { get; set; }
            public Openquantity OpenQuantity { get; set; }
            public Plannedquantity PlannedQuantity { get; set; }
        }

        public class Reportingpointstatus
        {
            public string LifeCycleStatusCode { get; set; }
            public string ReportingPointProcessingStatusCode { get; set; }
        }

        public class Totalconfirmedquantity
        {
            public string unitCode { get; set; }
            public string text { get; set; }
        }

        public class Totalconfirmedscrap
        {
            public string unitCode { get; set; }
            public string text { get; set; }
        }

        public class Openquantity
        {
            public string unitCode { get; set; }
            public string text { get; set; }
        }

        public class Plannedquantity
        {
            public string unitCode { get; set; }
            public string text { get; set; }
        }

        public class Precedingproductiontask
        {
            public string ProductionTaskID { get; set; }
            public string ProducionTaskUUID { get; set; }
            public Operationtypecode2 OperationTypeCode { get; set; }
            public string OperationActivityTypeCode { get; set; }
            public Status2 Status { get; set; }
            public string ResourceUUID { get; set; }
        }

        public class Operationtypecode2
        {
            public string listAgencyID { get; set; }
            public string text { get; set; }
        }

        public class Status2
        {
            public string ProcessingStatusCode { get; set; }
            public string StartFeasibilityStatusCode { get; set; }
        }

        public class Materialinput
        {
            public string MaterialInputUUID { get; set; }
            public string ProductID { get; set; }
            public string ProductUUID { get; set; }
            public string SupplyPlanningArea { get; set; }
            public Identifiedstockdescription IdentifiedStockDescription { get; set; }
            public string IdentifiedStockType { get; set; }
            public string IdentifiedStockID { get; set; }
            public string ActivityID { get; set; }
            public string ActivityType { get; set; }
            public string ActivityUUID { get; set; }
            public string ConfirmLogisticsAreaID { get; set; }
            public string ConfirmationMethodCode { get; set; }
            public string LineItemGroupID { get; set; }
            public Plannedquantity1 PlannedQuantity { get; set; }
            public string OperationID { get; set; }
            public string SourceLogisticsAreaID { get; set; }
            public string SiteID { get; set; }
            public Sitedescription SiteDescription { get; set; }
            public Totalconfirmedquantity1 TotalConfirmedQuantity { get; set; }
            public string PlannedIndicator { get; set; }
            public string ConfirmationFinished { get; set; }
        }


        public class Activity
        {
            public string ActivityID { get; set; }
            public string ActivityUUID { get; set; }
            public Activitystatus ActivityStatus { get; set; }
            public int TypeCode { get; set; }
            public int CategoryCode { get; set; }
            public int OperationID { get; set; }
            public string StartDateTime { get; set; }
            public string PlannedDuration { get; set; }
            public string OpenDuration { get; set; }
            public string TotalConfirmedDuration { get; set; }
            public string ConfirmationGroupUUID { get; set; }
            public Resourceutilization ResourceUtilization { get; set; }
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


        public class Identifiedstockdescription
        {
            public Identifiedstockdescription1 IdentifiedStockDescription { get; set; }
        }

        public class Identifiedstockdescription1
        {
            public string languageCode { get; set; }
            public string text { get; set; }
        }

        public class Plannedquantity1
        {
            public string unitCode { get; set; }
            public string text { get; set; }
        }

        public class Sitedescription
        {
            public Sitedescription1 SiteDescription { get; set; }
        }

        public class Sitedescription1
        {
            public string languageCode { get; set; }
            public string text { get; set; }
        }

        public class Totalconfirmedquantity1
        {
            public string unitCode { get; set; }
            public string text { get; set; }
        }

        public class Processingconditions
        {
            public string ReturnedQueryHitsNumberValue { get; set; }
            public string MoreHitsAvailableIndicator { get; set; }
            public string LastReturnedObjectID { get; set; }
        }




        ////////////////////////

    }
}
