using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TLP.API.DataCenter.clsSapModels
{
    public class sapAccount_Customer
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
            public string InternalID { get; set; }
            public string LifeCycleStatusCode { get; set; }
            public string EOldSupplierCode_KUT { get; set; }
            public string BusinessPartnerFormattedName { get; set; }
            public Customeraddressinformation[] CustomerAddressInformation { get; set; }
            public Customertaxnumber[] CustomerTaxNumber { get; set; }
            public Customercommon[] CustomerCommon { get; set; }
        }

        public class Customeraddressinformation
        {
            public string CityName { get; set; }
            public string StreetName { get; set; }
            public string StreetPostalCode { get; set; }
            public string StreetSuffixName { get; set; }
            public string RegionCode { get; set; }
            public string CountryCode { get; set; }
        }

        public class Customertaxnumber
        {
            public string PartyTaxID { get; set; }
        }

        public class Customercommon
        {
            public string CusBranchName_MODcontent_SDK { get; set; }
            public string CusBranchID_MODcontent_SDK { get; set; }
        }

    }
}
