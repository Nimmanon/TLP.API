using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsPackingTagMCPHeader
    {
        public long ID { get; set; }

        public string ProductionOrderIDMCP { get; set; }

        public string Line { get; set; }

        public string ShopName { get; set; }

        public string Seq { get; set; }

        public string ProductID { get; set; }

        public string ProductName { get; set; }

        public string ProductDetail { get; set; }

        public int LabelQty { get; set; }

        public int StdPack { get; set; }

        public string ProductionOrderIDTLP { get; set; }

        public string CartonSize { get; set; }

        public int StatusId { get; set; }

        public string StatusName { get; set; }

        public string RunningNumberText { get; set; }

        public string UserInput { get; set; }

        public DateTime? DeliveryDate { get; set; }

        public DateTime? DeliveryDateTrue { get; set; }

        public int? DeliveryTimeID { get; set; }

        public string DeliveryTimeText { get; set; }

        public string ErrorMessage { get; set; }
        public string Po { get; set; }
        public string PoItem { get; set; }
        public string DoItem { get; set; }

        public int MaxPage { get; set; }

        public List<clsPackingTagMCPDetail> ListPackingTagMCPDetails { get; set; }

    }
}
