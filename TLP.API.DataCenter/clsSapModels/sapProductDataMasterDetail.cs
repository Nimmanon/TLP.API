using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapProductDataMasterDetail
    {

        public class Rootobject
        {
            public D d { get; set; }
        }

        public class D
        {
            public Result[] results { get; set; }
        }

        public class Result
        {
            public string ObjectID { get; set; }
            public string InternalID { get; set; }
            public string Description { get; set; }
            public string ProductCategoryInternalID { get; set; }
            public string UUID { get; set; }
            public string EAXPartNo_KUT { get; set; }
            public string EGroup_KUT { get; set; }
            public string ELine_KUT { get; set; }
            public string matprod_CartonSize_MOD_SDK { get; set; }
            public string PlanningMeasureUnitCode { get; set; }
            public Materialtext[] MaterialText { get; set; }
            public Materialquantitycharacteristic[] MaterialQuantityCharacteristic { get; set; }
            public MaterialSupplyPlanningProcessInformation[] MaterialSupplyPlanningProcessInformation { get; set; }
            public MaterialAttachmentFolder[] MaterialAttachmentFolder { get; set; }
        }

        public class Materialtext
        {

            public string ObjectID { get; set; }
            public string ParentObjectID { get; set; }
            public string Text { get; set; }
            public string TypeCode { get; set; }
        }

        public class Materialquantitycharacteristic
        {
            public string ObjectID { get; set; }
            public string ParentObjectID { get; set; }
            public string CharacteristicQuantity { get; set; }
            public string unitCode { get; set; }
            public string CharacteristicQuantityTypeCode { get; set; }
        }
        public class MaterialSupplyPlanningProcessInformation
        {
            public string ObjectID { get; set; }
            public string ParentObjectID { get; set; }
            public string DefaultProcurementMethodCode { get; set; }
            public string PlannedDeliveryDuration { get; set; }
            public string LotSizeRoundingQuantity { get; set; }
            public string MaximumLotSizeQuantity { get; set; }
            public string MinimumLotSizeQuantity { get; set; }
        }
        public class MaterialAttachmentFolder
        {
            public string ObjectID { get; set; }
            public string ParentObjectID { get; set; }
            public string UUID { get; set; }
            public string Name { get; set; }
            public string MimeType { get; set; }
            public string Binary { get; set; }
            public string SizeInkB { get; set; }
            public string DocumentLink { get; set; }
            public string OutputRelevanceIndicator { get; set; }
            public string LinkWebURI { get; set; }
            public string TypeCode { get; set; }
            public string CategoryCode { get; set; }
            public string Title { get; set; }
        }


    }

}
