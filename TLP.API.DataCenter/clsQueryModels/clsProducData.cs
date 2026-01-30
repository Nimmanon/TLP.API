using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsProducData
    {
        public string ProductCust { get; set; }
        public string ProductId { get; set; }
        public string ProductXX { get; set; }
        public string ProductName { get; set; }
        public string ProductDetail { get; set; }
        public string ProductCatId { get; set; }
        public decimal? ProductWeight { get; set; }
        public string AxPartNo { get; set; }
        public string UnitCode { get; set; }
        //public ImageType[] ImageType { get; set; }
    }

    //public class ImageType
    //{
    //    public string TypeCode { get; set; }
    //    public string TypeName { get; set; }
    //    public Image[] Image { get; set; }
    //}

    //public class Image
    //{
    //    public string Name { get; set; }
    //    public string MimeType { get; set; }
    //    public string Binary { get; set; }
    //    public string TypeCode { get; set; }
    //    public string Title { get; set; }
    //}
}