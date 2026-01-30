using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsQueryModels
{
    public class clsProductImage
    {
        public string TypeCode { get; set; }
        public string TypeName { get; set; }
        public List<Image> Image { get; set; }
    }

    public class Image
    {
        public string Name { get; set; }
        public string MimeType { get; set; }
        public string Binary { get; set; }
        public string TypeCode { get; set; }
        public string Title { get; set; }
    }
}
