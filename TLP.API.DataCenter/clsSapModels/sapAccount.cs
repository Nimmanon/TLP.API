using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapAccount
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
            public string LifeCycleStatusCode { get; set; }
            public string EShortName_KUT { get; set; }
            public string EOldSupplierCode_KUT { get; set; }
            public string InternalID { get; set; }
            public string BusinessPartnerFormattedName { get; set; }
            public Supplierformattedaddressv1[] SupplierFormattedAddressV1 { get; set; }
            public CustomerFormattedAddressV1[] CustomerFormattedAddressV1 { get; set; }
        }

        public class Supplierformattedaddressv1
        {
            public string ObjectID { get; set; }
            public string ParentObjectID { get; set; }
            public string FormattedPostalAddressDescription { get; set; }
        }

        public class CustomerFormattedAddressV1
        {
            public string ObjectID { get; set; }
            public string ParentObjectID { get; set; }
            public string FormattedPostalAddressDescription { get; set; }
        }

    }
}
