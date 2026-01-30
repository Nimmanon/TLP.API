using System;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsPackingTagMCPDetail
    {
        public long ID { get; set; }

        public long PN_PackingTagMCP_Headers_ID { get; set; }

        public string GenerateDate { get; set; }

        public int LabelSubIndex { get; set; }

        public int Qty { get; set; }

        public int StatusId { get; set; }

        public string StatusName { get; set; }

        public int RePrint { get; set; }

        public string Create_ByUser { get; set; }

        public DateTime Create_ByDate { get; set; }

        public string Update_ByUser { get; set; }

        public DateTime Update_ByDate { get; set; }

    }
}
