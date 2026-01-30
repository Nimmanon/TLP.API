using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using TLP.API.DataCenter.clsDashboard;
using TLP.API.DataCenter.clsDashboardModels;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.clsSapModels;
using TLP.API.DataCenter.clsSapModels.Dashboard;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter
{
    public class fnDataSap
    {
        private readonly dbDataCenter_Context db;
        public fnDataSap(dbDataCenter_Context db)
        {
            this.db = db;
        }
        public (string TanentId, string Authorization, string Cookie) SapAuth(string Tanent)
        {
            var q = (from x in db.SAP_Authorization
                     where x.Tenent == Tanent
                     select new
                     {
                         TanentId = x.TenentId,
                         Authorization = x.Authorization,
                         Cookie = x.Cookie
                     }).SingleOrDefault();

            return (q.TanentId.ToString(), q.Authorization, q.Cookie);
        }


        public class ProductCatagory
        {
            public string ProductCategoryID { get; set; }
            public string ProductCategoryName { get; set; }
        }
        public static String[,] arrProductCategory = new String[,] { {"FG-01-B","Air Conditioner"},
                                                        {"FG-01-N","AirConditioner"},
                                                        {"FG-02-B","Refrigerator"},
                                                        {"FG-02-N","Refrigerator"},
                                                        {"FG-03-B","WashingMachine"},
                                                        {"FG-03-N","WashingMachine"},
                                                        {"FG-04-B","Printedcircuitwiringboard(PWB)"},
                                                        {"FG-04-N","Printedcircuitwiringboard(PWB)"},
                                                        {"FG-05-B","Compressor"},
                                                        {"FG-05-N","Compressor"},
                                                        {"FG-06-B","Motor"},
                                                        {"FG-06-N","Motor"},
                                                        {"FG-07-B","FiberOpticInternet"},
                                                        {"FG-07-N","FiberOpticInternet"},
                                                        {"FG-08-B","Transformer"},
                                                        {"FG-08-N","Transformer"},
                                                        {"FG-09-B","MedicalDevice"},
                                                        {"FG-09-N","MedicalDevice"},
                                                        {"FG-10-B","SewingMachine"},
                                                        {"FG-10-N","SewingMachine"},
                                                        {"FG-11-B","ElectronicComponents"},
                                                        {"FG-11-N","ElectronicComponents"},
                                                        {"FG-12-B","AutomotiveParts"},
                                                        {"FG-12-N","AutomotiveParts"},
                                                        {"FG-13-B","MotorcycleParts"},
                                                        {"FG-13-N","MotorcycleParts"},
                                                        {"FG-14-B","VacuumMachine"},
                                                        {"FG-14-N","VacuumMachine"},
                                                        {"FG-15-B","RiceCooker"},
                                                        {"FG-15-N","RiceCooker"},
                                                        {"FG-16-B","RiceCooker"},
                                                        {"FG-16-N","RiceCooker"},
                                                        {"FG-99-B","Others"},
                                                        {"FG-99-N","Others"},
                                                        {"RM-01-B","กลุ่มสินค้าที่เป็นวัตถุดิบCableTie"},
                                                        {"RM-01-N","กลุ่มสินค้าที่เป็นวัตถุดิบCableTie"},
                                                        {"RM-02-B","กลุ่มสินค้าที่เป็นวัตถุดิบClosed-End(CE)"},
                                                        {"RM-02-N","กลุ่มสินค้าที่เป็นวัตถุดิบClosed-End(CE)"},
                                                        {"RM-03-B","กลุ่มสินค้าที่เป็นวัตถุดิบHousing"},
                                                        {"RM-03-N","กลุ่มสินค้าที่เป็นวัตถุดิบHousing"},
                                                        {"RM-04-B","กลุ่มสินค้าที่เป็นวัตถุดิบSleeve"},
                                                        {"RM-04-N","กลุ่มสินค้าที่เป็นวัตถุดิบSleeve"},
                                                        {"RM-05-B","กลุ่มสินค้าที่เป็นวัตถุดิบTerminal"},
                                                        {"RM-05-N","กลุ่มสินค้าที่เป็นวัตถุดิบTerminal"},
                                                        {"RM-06-B","กลุ่มสินค้าที่เป็นวัตถุดิบTube"},
                                                        {"RM-06-N","กลุ่มสินค้าที่เป็นวัตถุดิบTube"},
                                                        {"RM-07-B","กลุ่มสินค้าที่เป็นวัตถุดิบWire"},
                                                        {"RM-07-N","กลุ่มสินค้าที่เป็นวัตถุดิบWire"},
                                                        {"RM-08-B","กลุ่มสินค้าที่เป็นวัตถุดิบCore"},
                                                        {"RM-08-N","กลุ่มสินค้าที่เป็นวัตถุดิบCore"},
                                                        {"RM-09-B","กลุ่มสินค้าที่เป็นวัตถุดิบPlugCord"},
                                                        {"RM-09-N","กลุ่มสินค้าที่เป็นวัตถุดิบPlugCord"},
                                                        {"RM-10-B","กลุ่มสินค้าที่เป็นวัตถุดิบFuse"},
                                                        {"RM-10-N","กลุ่มสินค้าที่เป็นวัตถุดิบFuse"},
                                                        {"RM-11-B","กลุ่มสินค้าที่เป็นวัตถุดิบTape"},
                                                        {"RM-11-N","กลุ่มสินค้าที่เป็นวัตถุดิบTape"},
                                                        {"RM-12-B","กลุ่มสินค้าที่เป็นวัตถุดิบWireJack"},
                                                        {"RM-12-N","กลุ่มสินค้าที่เป็นวัตถุดิบWireJack"},
                                                        {"RM-13-B","กลุ่มสินค้าที่เป็นวัตถุดิบFuseHolder"},
                                                        {"RM-13-N","กลุ่มสินค้าที่เป็นวัตถุดิบFuseHolder"},
                                                        {"RM-14-B","กลุ่มสินค้าที่เป็นวัตถุดิบTerminalBlock"},
                                                        {"RM-14-N","กลุ่มสินค้าที่เป็นวัตถุดิบTerminalBlock"},
                                                        {"RM-15-B","กลุ่มสินค้าที่เป็นวัตถุดิบPolyBag"},
                                                        {"RM-15-N","กลุ่มสินค้าที่เป็นวัตถุดิบPolyBag"},
                                                        {"RM-16-B","กลุ่มสินค้าที่เป็นวัตถุดิบVinylTie"},
                                                        {"RM-16-N","กลุ่มสินค้าที่เป็นวัตถุดิบVinylTie"},
                                                        {"RM-17-B","กลุ่มสินค้าที่เป็นวัตถุดิบInsulation(Sponge)"},
                                                        {"RM-17-N","กลุ่มสินค้าที่เป็นวัตถุดิบInsulation(Sponge)"},
                                                        {"RM-18-B","กลุ่มสินค้าที่เป็นวัตถุดิบSticker&Label"},
                                                        {"RM-18-N","กลุ่มสินค้าที่เป็นวัตถุดิบSticker&Label"},
                                                        {"RM-19-B","กลุ่มสินค้าที่เป็นวัตถุดิบWireMark"},
                                                        {"RM-19-N","กลุ่มสินค้าที่เป็นวัตถุดิบWireMark"},
                                                        {"RM-20-B","กลุ่มสินค้าที่เป็นวัตถุดิบSolder"},
                                                        {"RM-20-N","กลุ่มสินค้าที่เป็นวัตถุดิบSolder"},
                                                        {"RM-21-B","กลุ่มสินค้าที่เป็นวัตถุดิบOther"},
                                                        {"RM-21-N","กลุ่มสินค้าที่เป็นวัตถุดิบOther"},
                                                        {"RM-22-B","กลุ่มวัตถุดิบที่ลูกค้าSupplyให้"},
                                                        {"RM-22-N","กลุ่มวัตถุดิบที่ลูกค้าSupplyให้"},
                                                        {"RM-23-B","กลุ่มวัตถุดิบทางอ้อมProduction"},
                                                        {"RM-23-N","กลุ่มวัตถุดิบทางอ้อมProduction"},
                                                        {"RM-24-B","กลุ่มสินค้าที่เป็นวัตถุดิบResistor"},
                                                        {"RM-24-N","กลุ่มสินค้าที่เป็นวัตถุดิบResistor"},
                                                        {"RM-25-B","กลุ่มสินค้าที่เป็นวัตถุดิบCapacitor"},
                                                        {"RM-25-N","กลุ่มสินค้าที่เป็นวัตถุดิบCapacitor"},
                                                        {"RM-26-B","กลุ่มสินค้าที่เป็นวัตถุดิบSwitch"},
                                                        {"RM-26-N","กลุ่มสินค้าที่เป็นวัตถุดิบSwitch"},
                                                        {"RM-27-B","กลุ่มสินค้าที่เป็นวัตถุดิบThermistor"},
                                                        {"RM-27-N","กลุ่มสินค้าที่เป็นวัตถุดิบThermistor"},
                                                        {"RM-28-B","กลุ่มสินค้าที่เป็นวัตถุดิบThermal Protector"},
                                                        {"RM-28-N","กลุ่มสินค้าที่เป็นวัตถุดิบThermal Protector"},
                                                        {"RM-29-B","กลุ่มสินค้าที่เป็นวัตถุดิบThermal Connector"},
                                                        {"RM-29-N","กลุ่มสินค้าที่เป็นวัตถุดิบThermal Connector"},
                                                        {"RM-30-B","กลุ่มสินค้าที่เป็นวัตถุดิบThermal Diode"},
                                                        {"RM-30-N","กลุ่มสินค้าที่เป็นวัตถุดิบThermal Diode"},
                                                        {"RM-31-B","กลุ่มสินค้าที่เป็นวัตถุดิบThermal LEAD BUSH"},
                                                        {"RM-31-N","กลุ่มสินค้าที่เป็นวัตถุดิบThermal LEAD BUSH"},
                                                        {"RM-32-B","กลุ่มสินค้าที่เป็นวัตถุดิบThermal O-RING"},
                                                        {"RM-32-N","กลุ่มสินค้าที่เป็นวัตถุดิบThermal O-RING"},
                                                        {"RM-33-B","กลุ่มสินค้าที่เป็นวัตถุดิบThermal Clamp Filter"},
                                                        {"RM-33-N","กลุ่มสินค้าที่เป็นวัตถุดิบThermal Clamp Filter"},
                                                        {"RM-34-B","กลุ่มสินค้าที่เป็นวัตถุดิบThermal Wire Seal"},
                                                        {"RM-34-N","กลุ่มสินค้าที่เป็นวัตถุดิบThermal Wire Seal"},
                                                        {"RM-35-B","กลุ่มสินค้าที่เป็นวัตถุดิบThermal Lead Holder"},
                                                        {"RM-35-N","กลุ่มสินค้าที่เป็นวัตถุดิบThermal Lead Holder"}
                                                        //{"SV-208","ค่าจ้างทำของ"},
                                                        };

        public class Unit
        {
            public string UnitID { get; set; }
            public string UnitName { get; set; }
        }
        public static String[,] arrUnit = new String[,] { {"DAY","d(service)"},
                                                          {"HUR","h"},
                                                          {"KGM","kg"},
                                                          {"MIN","min"},
                                                          {"MMT","mm"},
                                                          {"MTQ","m^3"},
                                                          {"MTR","m"},
                                                          {"SEC","s"},
                                                          {"ZST","SET"},
                                                          {"ZUT","Unit"},
                                                          {"EA","ea"},
                                                          {"XRO","roll"},
                                                          {"XSX","set"},
                                                          {"Z01","Kgs"},
                                                          {"Z02","Pcs"},
                                                          {"Z03","Unit"},
                                                          {"Z04","Box"},
                                                          {"Z05","Meter"},
                                                          {"Z06","kgf"},
                                                          {"Z07","g"},
                                                          {"Z08","kgf"},
                                                          {"Z09","ft"},
                                                          {"ZHO","H"}
                                                          };

        public List<ProductCatagory> Static_ProductCatagory()
        {
            List<ProductCatagory> listProductCatagory = new List<ProductCatagory>();

            for (int i = 0; i < 84; i++)
            {
                ProductCatagory addProductCatagory = new ProductCatagory();

                addProductCatagory.ProductCategoryID = arrProductCategory[i, 0].ToString();
                addProductCatagory.ProductCategoryName = arrProductCategory[i, 1].ToString();

                listProductCatagory.Add(addProductCatagory);
            }

            return listProductCatagory;

        }
        public List<Unit> Static_Unit()
        {
            List<Unit> listUnit = new List<Unit>();

            for (int i = 0; i < 23; i++)
            {
                Unit addUnit = new Unit();

                addUnit.UnitID = arrUnit[i, 0].ToString();
                addUnit.UnitName = arrUnit[i, 1].ToString();

                listUnit.Add(addUnit);
            }

            return listUnit;

        }

        public clsIdentifiedStock Get_First_IdentifiedStock(string Tanent, string IdentifiedStockId)
        {
            var sapConnect = SapAuth(Tanent);

            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/cust/v1/tlp_identifiedstock/IdentifiedStockCollection?$expand=MaterialMaterial&$format=json&$filter=ID1 eq '{1}'", sapConnect.TanentId, IdentifiedStockId);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapIdentifiedStock.Rootobject));
                var p2 = (sapIdentifiedStock.Rootobject)ser.ReadObject(ms);

                clsIdentifiedStock iden = new clsIdentifiedStock();

                if (p2.d.results.Length == 0)
                {
                    iden.ErrorMessage = "Identified Not Found";
                    return iden;
                }

                iden.IdentifiedStockId = p2.d.results[0].ID1;
                iden.ProductId = p2.d.results[0].MaterialMaterial.InternalID;
                iden.IdentifiedStockStatus = p2.d.results[0].LifeCycleStatusCode;

                return iden;
            }
            else
            {
                clsIdentifiedStock iden = new clsIdentifiedStock();

                iden.ErrorMessage = response.Content;

                return iden;
            }

        }

        public clsIdentifiedStock Post_Create_IdentifiedStock(string Tanent, string ProductId, string IdentifiedStockId)
        {
            var sapConnect = SapAuth(Tanent);

            DateTime now = DateTime.Now;
            string productionDate = now.Year.ToString() + "-" + now.Month.ToString().PadLeft(2, '0') + "-" + now.Day.ToString().PadLeft(2, '0');
            string expirationDate = (now.Year + 2).ToString() + "-" + now.Month.ToString().PadLeft(2, '0') + "-" + now.Day.ToString().PadLeft(2, '0');

            string uri = string.Format("https://my{0}.sapbydesign.com/sap/bc/srt/scs/sap/manageidentifiedstocksin", sapConnect.TanentId);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "text/xml");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);

            string strXml;
            strXml = "<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:glob=\"http://sap.com/xi/SAPGlobal20/Global\">\r\n";
            strXml = strXml + "   <soapenv:Header/>\r\n";
            strXml = strXml + "   <soapenv:Body>\r\n";
            strXml = strXml + "      <glob:IdentifiedStockMaintainRequestMessage>\r\n";
            strXml = strXml + "         <BasicMessageHeader/>\r\n";
            strXml = strXml + "         <IdentifiedStockMaintainBundle actionCode=\"01\" activateIdentifiedStockIndicator=\"true\" DescriptionListCompleteTransmissionIndicator=\"true\" >\r\n";
            strXml = strXml + "            <ObjectNodeSenderTechnicalID>1</ObjectNodeSenderTechnicalID>\r\n";
            strXml = strXml + "            <IdentifiedStockID>" + IdentifiedStockId + "</IdentifiedStockID>\r\n";
            strXml = strXml + "            <ProductID>" + ProductId + "</ProductID>\r\n";
            strXml = strXml + "            <ProductionDateTime>" + productionDate + "T00:00:00.1234567Z</ProductionDateTime>\r\n";
            strXml = strXml + "            <ExpirationDateTime>" + expirationDate + "T00:00:00.1234567Z</ExpirationDateTime>\r\n";
            strXml = strXml + "         </IdentifiedStockMaintainBundle>\r\n";
            strXml = strXml + "      </glob:IdentifiedStockMaintainRequestMessage>\r\n";
            strXml = strXml + "   </soapenv:Body>\r\n";
            strXml = strXml + "</soapenv:Envelope>";

            request.AddParameter("text/xml", strXml, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            //convert Xml String to Json String
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(response.Content);
            string json = JsonConvert.SerializeXmlNode(doc);
            json = json.Replace("soap-env:Envelope", "soapenvEnvelope")
                       .Replace("@xmlns:soap-env", "xmlnssoapenv")
                       .Replace("soap-env:Header", "soapenvHeader")
                       .Replace("soap-env:Body", "soapenvBody")
                       .Replace("n0:IdentifiedStockMaintainResponseMessage", "n0IdentifiedStockMaintainResponseMessage")
                       .Replace("@xmlns:n0", "xmlnsn0")
                       .Replace("@xmlns:prx", "xmlnsprx");


            //convert Json String To Json Type
            var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
            var ser = new DataContractJsonSerializer(typeof(json_AfterCreate_IdentifiedStock.Rootobject));
            var p2 = (json_AfterCreate_IdentifiedStock.Rootobject)ser.ReadObject(ms);

            clsIdentifiedStock iden = new clsIdentifiedStock();
            if (p2.soapenvEnvelope.soapenvBody.n0IdentifiedStockMaintainResponseMessage.Log != null)
            {
                iden.ErrorMessage = p2.soapenvEnvelope.soapenvBody.n0IdentifiedStockMaintainResponseMessage.Log.Item.Note;
                iden.IdentifiedStockId = null;
                iden.ProductId = null;
                iden.IdentifiedStockStatus = null;
            }
            else
            {
                iden.IdentifiedStockId = p2.soapenvEnvelope.soapenvBody.n0IdentifiedStockMaintainResponseMessage.IdentifiedStockResponse.IdentifiedStockID;
                iden.ProductId = ProductId;
                iden.IdentifiedStockStatus = "2";
            }

            return iden;
        }

        public clsNotification Post_Create_Notification(string Tanent, string textXml)
        {
            var sapConnect = SapAuth(Tanent);

            string uri = string.Format("https://my{0}.sapbydesign.com/sap/bc/srt/scs/sap/managestandardinbounddeliveryn", sapConnect.TanentId);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "text/xml");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);

            request.AddParameter("text/xml", textXml, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            //convert Xml String to Json String
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(response.Content);
            string json = JsonConvert.SerializeXmlNode(doc);
            json = json.Replace("soap-env:Envelope", "soapenvEnvelope")
                       .Replace("@xmlns:soap-env", "xmlnssoapenv")
                       .Replace("soap-env:Header", "soapenvHeader")
                       .Replace("soap-env:Body", "soapenvBody")
                       .Replace("n0:StandardInboundDeliveryNotificationBundleCreateConfirmation_sync", "n0StandardInboundDeliveryNotificationBundleCreateConfirmation_sync")
                       .Replace("@xmlns:n0", "xmlnsn0")
                       .Replace("@xmlns:prx", "xmlnsprx")
                       .Replace("soap-env:Fault", "soapenvFault")
                       .Replace("@xml:lang", "xmllang")
                       .Replace("#text", "text");

            //convert Json String To Json Type
            var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
            var ser = new DataContractJsonSerializer(typeof(json_AfterCreate_Notification.Rootobject));
            var p2 = (json_AfterCreate_Notification.Rootobject)ser.ReadObject(ms);

            clsNotification Noti = new clsNotification();
            if (p2.soapenvEnvelope.soapenvBody.n0StandardInboundDeliveryNotificationBundleCreateConfirmation_sync.Log == null)
            {
                Noti.DeliveryNotificationID = p2.soapenvEnvelope.soapenvBody.n0StandardInboundDeliveryNotificationBundleCreateConfirmation_sync.StandardInboundDeliveryNotificationConfirmationBody.DeliveryNotificationID;

            }
            else if (p2.soapenvEnvelope.soapenvBody.n0StandardInboundDeliveryNotificationBundleCreateConfirmation_sync.Log.MaximumLogItemSeverityCode == "1")
            {
                Noti.DeliveryNotificationID = p2.soapenvEnvelope.soapenvBody.n0StandardInboundDeliveryNotificationBundleCreateConfirmation_sync.StandardInboundDeliveryNotificationConfirmationBody.DeliveryNotificationID;
                Noti.MaxSeverityCode = p2.soapenvEnvelope.soapenvBody.n0StandardInboundDeliveryNotificationBundleCreateConfirmation_sync.Log.MaximumLogItemSeverityCode;
            }
            else if (p2.soapenvEnvelope.soapenvBody.n0StandardInboundDeliveryNotificationBundleCreateConfirmation_sync.Log.MaximumLogItemSeverityCode == "3" ||
                     p2.soapenvEnvelope.soapenvBody.n0StandardInboundDeliveryNotificationBundleCreateConfirmation_sync.Log.MaximumLogItemSeverityCode == "2")
            {
                if (p2.soapenvEnvelope.soapenvBody.n0StandardInboundDeliveryNotificationBundleCreateConfirmation_sync.Log.MaximumLogItemSeverityCode == "2")
                {
                    Noti.ErrorMessage = p2.soapenvEnvelope.soapenvBody.n0StandardInboundDeliveryNotificationBundleCreateConfirmation_sync.Log.Item.Note;
                    Noti.MaxSeverityCode = "2";

                    if (p2.soapenvEnvelope.soapenvBody.n0StandardInboundDeliveryNotificationBundleCreateConfirmation_sync.StandardInboundDeliveryNotificationConfirmationBody != null)
                    {
                        Noti.DeliveryNotificationID = p2.soapenvEnvelope.soapenvBody.n0StandardInboundDeliveryNotificationBundleCreateConfirmation_sync.StandardInboundDeliveryNotificationConfirmationBody.DeliveryNotificationID;
                    }
                }
                else if (p2.soapenvEnvelope.soapenvBody.n0StandardInboundDeliveryNotificationBundleCreateConfirmation_sync.Log.MaximumLogItemSeverityCode == "3")
                {
                    Noti.ErrorMessage = p2.soapenvEnvelope.soapenvBody.n0StandardInboundDeliveryNotificationBundleCreateConfirmation_sync.Log.Item.Note;
                    Noti.MaxSeverityCode = "3";
                }
            }

            return Noti;
        }

        public sapReturnMessageWebAPI Post_GoodMovement(string Tanent, string textXml)
        {
            var sapConnect = SapAuth(Tanent);

            //string uri = string.Format("https://my{0}.businessbydesign.cloud.sap/sap/bc/srt/scs/sap/inventoryprocessinggoodsandac2", sapConnect.TanentId);
            string uri = string.Format("https://my{0}.sapbydesign.com/sap/bc/srt/scs/sap/inventoryprocessinggoodsandac2", sapConnect.TanentId);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "text/xml");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);

            request.AddParameter("text/xml", textXml, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            //convert Xml String to Json String
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(response.Content);
            string json = JsonConvert.SerializeXmlNode(doc);

            sapReturnMessageWebAPI msg = new sapReturnMessageWebAPI();
            if (response.StatusCode == HttpStatusCode.OK)
            {
                json = json.Replace("soap-env:Envelope", "soapenvEnvelope")
                           .Replace("xmlns:soap-env", "xmlnssoapenv")
                           .Replace("soap-env:Header", "soapenvHeader")
                           .Replace("soap-env:Body", "soapenvBody")
                           .Replace("n0:GoodsAndActivityConfoirmationGoodsMovementResponse", "n0GoodsAndActivityConfoirmationGoodsMovementResponse")
                           .Replace("xmlns:n0", "xmlnsn0")
                           .Replace("xmlns:prx", "xmlnsprx");

                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(json_AfterPost_GoodMovement.Rootobject));
                var p2 = (json_AfterPost_GoodMovement.Rootobject)ser.ReadObject(ms);

                msg.StatusCode = HttpStatusCode.OK;
                msg.GACID = p2.soapenvEnvelope.soapenvBody.n0GoodsAndActivityConfoirmationGoodsMovementResponse.GACDetails.GACID.ToString();
                msg.Message = json;
            }
            else
            {
                msg.StatusCode = HttpStatusCode.InternalServerError;
                msg.Message = json;
            }

            return msg;
        }

        #region รายงาน NG เข้า Order
        public json_AfterQuery_ProductionLot.Rootobject Query_ProductionLot(string Tanent, string textXml)
        {
            var sapConnect = SapAuth(Tanent);

            //string uri = string.Format("https://my427621.businessbydesign.cloud.sap/sap/bc/srt/scs/sap/queryproductionlotisiin");

            //string uri = string.Format("https://my{0}.businessbydesign.cloud.sap/sap/bc/srt/scs/sap/queryproductionlotisiin", sapConnect.TanentId);
            string uri = string.Format("https://my{0}.sapbydesign.com/sap/bc/srt/scs/sap/queryproductionlotisiin", sapConnect.TanentId);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "text/xml");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);

            request.AddParameter("text/xml", textXml, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            //convert Xml String to Json String
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(response.Content);

            string json = JsonConvert.SerializeXmlNode(doc);
            json = json.Replace("soap-env:Envelope", "soapenvEnvelope")
                       .Replace("xmlns:soap-env", "xmlnssoapenv")
                       .Replace("soap-env:Header", "soapenvHeader")
                       .Replace("soap-env:Body", "soapenvBody")
                       .Replace("n0:ProductionLotByElementsResponse_sync", "n0ProductionLotByElementsResponse_sync")
                       .Replace("xmlns:n0", "xmlnsn0")
                       .Replace("xmlns:prx", "xmlnsprx")
                       .Replace("#text", "text")
                       .Replace("@", "");

            var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
            var ser = new DataContractJsonSerializer(typeof(json_AfterQuery_ProductionLot.Rootobject));
            var p2 = (json_AfterQuery_ProductionLot.Rootobject)ser.ReadObject(ms);

            return p2;
        }
        public sapReturnMessageWebAPI Change_TaskStatus(string Tanent, string textXml)
        {
            var sapConnect = SapAuth(Tanent);

            //string uri = string.Format("https://my427621.businessbydesign.cloud.sap/sap/bc/srt/scs/sap/manageproductionlotsin");

            //string uri = string.Format("https://my{0}.businessbydesign.cloud.sap/sap/bc/srt/scs/sap/manageproductionlotsin", sapConnect.TanentId);
            string uri = string.Format("https://my{0}.sapbydesign.com/sap/bc/srt/scs/sap/manageproductionlotsin", sapConnect.TanentId);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "text/xml");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);

            request.AddParameter("text/xml", textXml, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            //convert Xml String to Json String
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(response.Content);

            string json = JsonConvert.SerializeXmlNode(doc);

            sapReturnMessageWebAPI msg = new sapReturnMessageWebAPI();
            if (response.StatusCode == HttpStatusCode.OK)
            {
                json = json.Replace("soap-env:Envelope", "soapenvEnvelope")
                           .Replace("xmlns:soap-env", "xmlnssoapenv")
                           .Replace("soap-env:Header", "soapenvHeader")
                           .Replace("soap-env:Body", "soapenvBody")
                           .Replace("n0:ProdLotBundleMaintainConfirmation_sync_V1", "n0ProdLotBundleMaintainConfirmation_sync_V1")
                           .Replace("xmlns:n0", "xmlnsn0")
                           .Replace("xmlns:prx", "xmlnsprx");

                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(json_AfterChange_TaskStatus.Rootobject));
                var p2 = (json_AfterChange_TaskStatus.Rootobject)ser.ReadObject(ms);

                if (p2.soapenvEnvelope.soapenvBody.n0ProdLotBundleMaintainConfirmation_sync_V1.ProductionLotResponse.ProductionLotLog.SeverityCode == "E")
                {
                    msg.StatusCode = HttpStatusCode.InternalServerError;
                    msg.Message = p2.soapenvEnvelope.soapenvBody.n0ProdLotBundleMaintainConfirmation_sync_V1.ProductionLotResponse.ProductionLotLog.Note;
                }
                else
                {
                    msg.StatusCode = HttpStatusCode.OK;
                }
            }
            else
            {
                msg.StatusCode = HttpStatusCode.InternalServerError;
                msg.Message = json;
            }

            return msg;
        }
        public sapReturnMessageWebAPI Add_MaterialInput(string Tanent, string textXml, bool Multi)
        {
            var sapConnect = SapAuth(Tanent);

            //string uri = string.Format("https://my427621.businessbydesign.cloud.sap/sap/bc/srt/scs/sap/manageproductionlotsin");

            //string uri = string.Format("https://my{0}.businessbydesign.cloud.sap/sap/bc/srt/scs/sap/manageproductionlotsin", sapConnect.TanentId);
            string uri = string.Format("https://my{0}.sapbydesign.com/sap/bc/srt/scs/sap/manageproductionlotsin", sapConnect.TanentId);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "text/xml");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);

            request.AddParameter("text/xml", textXml, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            //convert Xml String to Json String
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(response.Content);

            string json = JsonConvert.SerializeXmlNode(doc);

            sapReturnMessageWebAPI msg = new sapReturnMessageWebAPI();
            if (response.StatusCode == HttpStatusCode.OK)
            {
                json = json.Replace("soap-env:Envelope", "soapenvEnvelope")
                           .Replace("xmlns:soap-env", "xmlnssoapenv")
                           .Replace("soap-env:Header", "soapenvHeader")
                           .Replace("soap-env:Body", "soapenvBody")
                           .Replace("n0:ProdLotBundleMaintainConfirmation_sync_V1", "n0ProdLotBundleMaintainConfirmation_sync_V1")
                           .Replace("xmlns:n0", "xmlnsn0")
                           .Replace("xmlns:prx", "xmlnsprx");

                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));

                if (Multi == true)
                {
                    var ser = new DataContractJsonSerializer(typeof(json_AfterAddAndConfirm_MaterialInput_M.Rootobject));
                    var p2 = (json_AfterAddAndConfirm_MaterialInput_M.Rootobject)ser.ReadObject(ms);

                    if (p2.soapenvEnvelope.soapenvBody.n0ProdLotBundleMaintainConfirmation_sync_V1.ProductionLotResponse.ProductionLotLog.Where(x => x.SeverityCode == "E").Count() > 0)
                    {
                        msg.StatusCode = HttpStatusCode.InternalServerError;

                        string err = "";
                        foreach (var item in p2.soapenvEnvelope.soapenvBody.n0ProdLotBundleMaintainConfirmation_sync_V1.ProductionLotResponse.ProductionLotLog.Where(x => x.SeverityCode == "E"))
                        {
                            err = err + "- " + item.Note + Environment.NewLine;
                        }
                        msg.Message = err;
                    }
                    else
                    {
                        msg.StatusCode = HttpStatusCode.OK;
                    }
                }
                else
                {
                    var ser = new DataContractJsonSerializer(typeof(json_AfterAddAndConfirm_MaterialInput_S.Rootobject));
                    var p2 = (json_AfterAddAndConfirm_MaterialInput_S.Rootobject)ser.ReadObject(ms);

                    if (p2.soapenvEnvelope.soapenvBody.n0ProdLotBundleMaintainConfirmation_sync_V1.ProductionLotResponse.ProductionLotLog.SeverityCode == "E")
                    {
                        msg.StatusCode = HttpStatusCode.InternalServerError;
                        msg.Message = p2.soapenvEnvelope.soapenvBody.n0ProdLotBundleMaintainConfirmation_sync_V1.ProductionLotResponse.ProductionLotLog.Note;
                    }
                    else
                    {
                        msg.StatusCode = HttpStatusCode.OK;
                    }
                }
            }
            else
            {
                msg.StatusCode = HttpStatusCode.InternalServerError;
                msg.Message = json;
            }

            return msg;
        }
        public sapReturnMessageWebAPI Confirm_MaterialInput(string Tanent, string textXml, bool Multi)
        {
            var sapConnect = SapAuth(Tanent);

            //string uri = string.Format("https://my427621.businessbydesign.cloud.sap/sap/bc/srt/scs/sap/manageproductionlotsin");

            //string uri = string.Format("https://my{0}.businessbydesign.cloud.sap/sap/bc/srt/scs/sap/manageproductionlotsin", sapConnect.TanentId);
            string uri = string.Format("https://my{0}.sapbydesign.com/sap/bc/srt/scs/sap/manageproductionlotsin", sapConnect.TanentId);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "text/xml");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);

            request.AddParameter("text/xml", textXml, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            //convert Xml String to Json String
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(response.Content);

            string json = JsonConvert.SerializeXmlNode(doc);

            sapReturnMessageWebAPI msg = new sapReturnMessageWebAPI();
            if (response.StatusCode == HttpStatusCode.OK)
            {
                json = json.Replace("soap-env:Envelope", "soapenvEnvelope")
                           .Replace("xmlns:soap-env", "xmlnssoapenv")
                           .Replace("soap-env:Header", "soapenvHeader")
                           .Replace("soap-env:Body", "soapenvBody")
                           .Replace("n0:ProdLotBundleMaintainConfirmation_sync_V1", "n0ProdLotBundleMaintainConfirmation_sync_V1")
                           .Replace("xmlns:n0", "xmlnsn0")
                           .Replace("xmlns:prx", "xmlnsprx");

                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                if (Multi == true)
                {
                    var ser = new DataContractJsonSerializer(typeof(json_AfterAddAndConfirm_MaterialInput_M.Rootobject));
                    var p2 = (json_AfterAddAndConfirm_MaterialInput_M.Rootobject)ser.ReadObject(ms);

                    if (p2.soapenvEnvelope.soapenvBody.n0ProdLotBundleMaintainConfirmation_sync_V1.ProductionLotResponse.ProductionLotLog.Where(x => x.SeverityCode == "E").Count() > 0)
                    {
                        msg.StatusCode = HttpStatusCode.InternalServerError;

                        string err = "";
                        foreach (var item in p2.soapenvEnvelope.soapenvBody.n0ProdLotBundleMaintainConfirmation_sync_V1.ProductionLotResponse.ProductionLotLog.Where(x => x.SeverityCode == "E"))
                        {
                            err = err + "- " + item.Note + Environment.NewLine;
                        }
                        msg.Message = err;
                    }
                    else
                    {
                        msg.StatusCode = HttpStatusCode.OK;
                    }
                }
                else
                {
                    var ser = new DataContractJsonSerializer(typeof(json_AfterAddAndConfirm_MaterialInput_S.Rootobject));
                    var p2 = (json_AfterAddAndConfirm_MaterialInput_S.Rootobject)ser.ReadObject(ms);

                    if (p2.soapenvEnvelope.soapenvBody.n0ProdLotBundleMaintainConfirmation_sync_V1.ProductionLotResponse.ProductionLotLog.SeverityCode == "E")
                    {
                        msg.StatusCode = HttpStatusCode.InternalServerError;
                        msg.Message = p2.soapenvEnvelope.soapenvBody.n0ProdLotBundleMaintainConfirmation_sync_V1.ProductionLotResponse.ProductionLotLog.Note;
                    }
                    else
                    {
                        msg.StatusCode = HttpStatusCode.OK;
                    }
                }
            }
            else
            {
                msg.StatusCode = HttpStatusCode.InternalServerError;
                msg.Message = json;
            }

            return msg;
        }
        #endregion

        #region แก้ไข Field Production Order
        public clsQuery_woso_update2 Query_ProductionOrder_woso_update2(string Tanent, Int64 OrderId)
        {
            var sapConnect = SapAuth(Tanent);

            //string uri = string.Format("https://my{0}.businessbydesign.cloud.sap/sap/byd/odata/cust/v1/woso_update2/ProductionOrderCollection?$filter=ID eq '{1}'", sapConnect.TanentId, OrderId);
            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/cust/v1/woso_update2/ProductionOrderCollection?$filter=ID eq '{1}'", sapConnect.TanentId, OrderId);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            var body = @"";
            request.AddParameter("text/plain", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            var csrf = response.Headers.Where(x => x.Name == "x-csrf-token").Select(x => x.Value).FirstOrDefault().ToString();

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(json_AfterQuery_woso_update2.Rootobject));
                var p2 = (json_AfterQuery_woso_update2.Rootobject)ser.ReadObject(ms);

                clsQuery_woso_update2 woso = new clsQuery_woso_update2();

                if (p2.d.results.Length == 0)
                {
                    return woso;
                }

                woso.Csrf = csrf;
                woso.ObjectID = p2.d.results[0].ObjectID;
                woso.SO_KUT = p2.d.results[0].SO_KUT;
                woso.WO_KUT = p2.d.results[0].WO_KUT;
                woso.ID = p2.d.results[0].ID;
                woso.LifeCycleStatusCode = p2.d.results[0].LifeCycleStatusCode;
                woso.EndDateTime = p2.d.results[0].EndDateTime;

                return woso;
            }
            else
            {
                //clsQuery_woso_update2 woso = new clsQuery_woso_update2();
                return null;
            }
        }

        public string Update_ProductionOrder_woso_update2(string Tanent, clsQuery_woso_update2 item, string Csrf)
        {
            //Csrf = "iywsS7qHuqrDN2MrlUuQ3Q==";
            var sapConnect = SapAuth(Tanent);

            //string uri = string.Format("https://my{0}.businessbydesign.cloud.sap/sap/byd/odata/cust/v1/woso_update2/ProductionOrderCollection('{1}')", sapConnect.TanentId, item.ObjectID);
            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/cust/v1/woso_update2/ProductionOrderCollection('{1}')", sapConnect.TanentId, item.ObjectID);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.PUT);
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("x-csrf-token", Csrf.ToString());
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);

            string json = JsonConvert.SerializeObject(item, Newtonsoft.Json.Formatting.Indented).Replace("\r\n  \"Csrf\": null,", "")
                                                                                                .Replace("\r\n  \"SO_KUT\": null,", "")
                                                                                                .Replace("\r\n  \"WO_KUT\": null,", "");

            request.AddParameter("application/json", json, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.NoContent)
            {
                return "OK";
            }
            else
            {
                return response.Content.ToString();
            }
        }
        #endregion

        public List<clsProductImage> GetProductImage(string Tanent, string ProductID)
        {
            var sapConnect = SapAuth(Tanent);

            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/cust/v1/tlp_productdata/MaterialCollection?$format=json&$top=1&$filter=InternalID eq '{1}'&$expand=MaterialAttachmentFolder", sapConnect.TanentId, ProductID);
            var client = new RestClient(uri);

            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductDataMasterDetail.Rootobject));
                var p2 = (sapProductDataMasterDetail.Rootobject)ser.ReadObject(ms);

                List<clsProductImage> listProductImage = new List<clsProductImage>();

                if (p2.d.results.Length > 0)
                {
                    var groupTypeCode = from f in p2.d.results[0].MaterialAttachmentFolder
                                        group f.TypeCode by f.TypeCode into g
                                        select new { TypeCode = g.Key };

                    foreach (var item in groupTypeCode)
                    {
                        clsProductImage productImage = new clsProductImage();

                        productImage.TypeCode = item.TypeCode;
                        productImage.TypeName = (item.TypeCode == "10001" ? "Standard Attachment" :
                                                 item.TypeCode == "10011" ? "Product Image" :
                                                 item.TypeCode == "10015" ? "Technical Drawing" :
                                                 item.TypeCode == "10018" ? "Product Specification" :
                                                 item.TypeCode == "10043" ? "Details for Supplier" :
                                                 item.TypeCode == "10998" ? "Relevant for Outbound Delivery" : "");
                        productImage.Image = new List<Image>();

                        foreach (var _image in p2.d.results[0].MaterialAttachmentFolder.Where(x => x.TypeCode == item.TypeCode))
                        {
                            Image Image = new Image();

                            Image.Name = _image.Name;
                            Image.MimeType = _image.MimeType;
                            Image.Binary = _image.Binary;
                            Image.TypeCode = _image.TypeCode;
                            Image.Title = _image.Title;

                            productImage.Image.Add(Image);
                        }

                        listProductImage.Add(productImage);
                    }

                    return listProductImage;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                clsIdentifiedStock iden = new clsIdentifiedStock();

                iden.ErrorMessage = response.Content;

                return null;
            }
        }
        public string GetProductImageTop1(string Tanent, string ProductID)
        {
            var sapConnect = SapAuth(Tanent);

            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/cust/v1/tlp_productdata/MaterialCollection?$format=json&$top=1&$filter=InternalID eq '{1}'&$expand=MaterialAttachmentFolder", sapConnect.TanentId, ProductID);
            var client = new RestClient(uri);

            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductDataMasterDetail.Rootobject));
                var p2 = (sapProductDataMasterDetail.Rootobject)ser.ReadObject(ms);

                List<clsProductImage> listProductImage = new List<clsProductImage>();

                if (p2.d.results.Length > 0)
                {
                    var strImage = p2.d.results[0].MaterialAttachmentFolder.Where(x => x.TypeCode == "10011").Select(x => x.Binary).FirstOrDefault();

                    if (strImage == null)
                    {

                        return null;
                    }

                    return "data:image/jpeg;base64," + strImage;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                clsIdentifiedStock iden = new clsIdentifiedStock();

                iden.ErrorMessage = response.Content;

                return null;
            }
        }

        public string Post_Create_Transfer(string Tanent, string textXml)
        {
            var sapConnect = SapAuth(Tanent);

            string uri = string.Format("https://my{0}.sapbydesign.com/sap/bc/srt/scs/sap/inventoryprocessinggoodsandac2", sapConnect.TanentId);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "text/xml");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);

            request.AddParameter("text/xml", textXml, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            return response.Content;
        }

        public List<clsBomByItemWithPrice> Get_BomByItem(string Tanent, string ProductID)
        {
            var sapConnect = SapAuth(Tanent);

            string splitProductId = ProductID.Substring(2, ProductID.Length - 2);

            List<clsBomByItemWithPrice> bom = new List<clsBomByItemWithPrice>();

            string uri1 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZDA02E8F9820DCBC66E25EDQueryResults?$format=json&$top=1000&$select=CINPUT_PRODUCT_ID,TINPUT_PRODUCT_ID,KCQUANTITY_CONTENT,TQUANTITY_UNIT_CODE&$filter=COUTPUT_PRODUCT_ID eq '03{1}'", sapConnect.TanentId, splitProductId);
            string uri2 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZDA02E8F9820DCBC66E25EDQueryResults?$format=json&$top=1000&$select=CINPUT_PRODUCT_ID,TINPUT_PRODUCT_ID,KCQUANTITY_CONTENT,TQUANTITY_UNIT_CODE&$filter=(COUTPUT_PRODUCT_ID eq '02{1}' and endswith(CBOM_DESCRIPTION_CONTENT,'_FG'))", sapConnect.TanentId, splitProductId);

            for (int i = 0; i < 2; i++)
            {

                var client1 = new RestClient(i == 0 ? uri1 : uri2);

                client1.Timeout = -1;
                var request1 = new RestRequest(Method.GET);
                request1.AddHeader("Authorization", sapConnect.Authorization);
                request1.AddHeader("Cookie", sapConnect.Cookie);
                IRestResponse response1 = client1.Execute(request1);

                if (response1.StatusCode == HttpStatusCode.OK)
                {
                    string json1 = response1.Content;
                    var ms1 = new MemoryStream(Encoding.UTF8.GetBytes(json1));
                    var ser1 = new DataContractJsonSerializer(typeof(sapBomByItem.Rootobject));
                    var p1 = (sapBomByItem.Rootobject)ser1.ReadObject(ms1);

                    if (p1.d.results.Length > 0)
                    {
                        foreach (var item in p1.d.results)
                        {
                            clsBomByItemWithPrice x = new clsBomByItemWithPrice();
                            x.ProductId = item.CINPUT_PRODUCT_ID;
                            x.ProductName = item.TINPUT_PRODUCT_ID;
                            x.Qty = item.KCQUANTITY_CONTENT;
                            x.Unit = item.TQUANTITY_UNIT_CODE;
                            bom.Add(x);
                        }
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }
            }
            return bom;
        }

        public List<clsBomByItemWithPrice> Get_MaterialPrice_OS(string Tanent, string strFilter)
        {

            var sapConnect = SapAuth(Tanent);

            List<clsBomByItemWithPrice> avgprice = new List<clsBomByItemWithPrice>();

            //string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPSRMPO_B02_Q0002QueryResults?$select=RCAVERAGE_PURCHASE_ORDER_PRICE,CPRD_UUID,KCAVERAGE_PURCHASE_ORDER_PRICE&$format=json&$filter={1}", sapConnect.TanentId, strFilter);

            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZE040056494C991778DC704QueryResults?$top=500&$format=json&$select=TPCH_NA,TCOMPCURR,CMATERIAL,TMATERIAL,KCVALPCOMP&$filter=(CPRICETC eq '1')  and (COEDFID ne '') and (CVALENDAT eq datetime'9999-12-31T00:00:00') and ( {1} )", sapConnect.TanentId, strFilter); //(CMATERIAL eq '01-18-000119-000008-02')
            var client = new RestClient(uri);

            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductValuation.Rootobject));
                var p = (sapProductValuation.Rootobject)ser.ReadObject(ms);

                if (p.d.results.Length > 0)
                {
                    foreach (var item in p.d.results)
                    {
                        clsBomByItemWithPrice x = new clsBomByItemWithPrice();
                        x.ProductId = item.CMATERIAL;
                        x.Price = Convert.ToDecimal(item.KCVALPCOMP);
                        x.Currency = item.TCOMPCURR;
                        avgprice.Add(x);
                    }

                    return avgprice;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public List<clsBomByItemWithPrice> Get_MaterialPrice(string Tanent)
        {

            var sapConnect = SapAuth(Tanent);

            List<clsBomByItemWithPrice> avgprice = new List<clsBomByItemWithPrice>();

            //string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPSRMPO_B02_Q0002QueryResults?$select=RCAVERAGE_PURCHASE_ORDER_PRICE,CPRD_UUID,KCAVERAGE_PURCHASE_ORDER_PRICE&$format=json&$filter={1}", sapConnect.TanentId, strFilter);

            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZE040056494C991778DC704QueryResults?$select=TCOMPCURR,TPCH_NA,CMATERIAL,TMATERIAL,KCVALPCOMP&$filter=(CPRICETC eq '1') and (CPROFITCTR eq 'TLP1-RM') and (CVALENDAT eq datetime'9999-12-31T00:00:00')&$top=100000&$format=json", sapConnect.TanentId); //(CMATERIAL eq '01-18-000119-000008-02')
            var client = new RestClient(uri);

            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductValuation.Rootobject));
                var p = (sapProductValuation.Rootobject)ser.ReadObject(ms);

                if (p.d.results.Length > 0)
                {
                    foreach (var item in p.d.results)
                    {
                        clsBomByItemWithPrice x = new clsBomByItemWithPrice();
                        x.ProductId = item.CMATERIAL;
                        x.Price = Convert.ToDecimal(item.KCVALPCOMP);
                        x.Currency = item.TCOMPCURR;
                        x.Category = item.TPCH_NA;
                        avgprice.Add(x);
                    }

                    return avgprice;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public List<clsBillingNote> Get_BillingNote(string Tanent, string AccountId, int filterDateType, string fDate, string tDate)
        {
            var sapConnect = SapAuth(Tanent);

            string filterInvDate = "";
            //fDate = fDate.Replace("%2F", "/");
            //tDate = tDate.Replace("%2F", "/");

            fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
            tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);

            if (filterDateType == 1) //Between
            {
                filterInvDate = " (CDOC_INV_DATE ge datetime'" + fDate + "T00:00:00' and CDOC_INV_DATE le datetime'" + tDate + "T00:00:00')";
            }
            else if (filterDateType == 2) //
            {
                filterInvDate = " CDOC_INV_DATE le datetime'" + tDate + "T00:00:00'";
            }

            List<clsBillingNote> billingNote = new List<clsBillingNote>();

            string uri1 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZDE090ADF52584AC4D832C6QueryResults?$select=CIM_OP_IT_STAT,TIM_OP_IT_STAT,CDOC_UUID,Cs1ANsEF033226F82FBCE,CDOC_INV_DATE,CDPY_BUYER_UUID,KCITM_NET_AM_RC,KCITM_TX_AM_RC,KCITM_GR_AM_RC&$format=json&$top=100000&$filter=CIM_OP_IT_STAT ne '2' and CDPY_BUYER_UUID eq '{1}' and {2}", sapConnect.TanentId, AccountId, filterInvDate);//
            //string uri1 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZDE090ADF52584AC4D832C6QueryResults?$select=CDOC_UUID,Cs1ANsEF033226F82FBCE,CDOC_INV_DATE,CDPY_BUYER_UUID,KCITM_NET_AM_RC,KCITM_TX_AM_RC,KCITM_GR_AM_RC&$format=json&$top=100000&$filter=CIM_OP_IT_STAT ne '2' and CDPY_BUYER_UUID eq '{1}' and {2}", sapConnect.TanentId, AccountId, filterInvDate);
            var client1 = new RestClient(uri1);

            client1.Timeout = -1;
            var request1 = new RestRequest(Method.GET);
            request1.AddHeader("Authorization", sapConnect.Authorization);
            request1.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response1 = client1.Execute(request1);

            if (response1.StatusCode == HttpStatusCode.OK)
            {
                string json1 = response1.Content;
                var ms1 = new MemoryStream(Encoding.UTF8.GetBytes(json1));
                var ser1 = new DataContractJsonSerializer(typeof(sapBillingNote.Rootobject));
                var p1 = (sapBillingNote.Rootobject)ser1.ReadObject(ms1);

                if (p1.d.results.Length > 0)
                {
                    foreach (var item in p1.d.results)
                    {
                        clsBillingNote x = new clsBillingNote();
                        x.AccountId = item.CDPY_BUYER_UUID;
                        x.InvoiceId = (item.Cs1ANsEF033226F82FBCE != "" ? item.Cs1ANsEF033226F82FBCE : item.CDOC_UUID);
                        x.InvoiceGroup = item.Cs1ANsEF033226F82FBCE;
                        x.InvoiceOriginal = item.CDOC_UUID;
                        x.InvoiceDate = item.CDOC_INV_DATE;
                        x.NetPrice = Convert.ToDecimal(item.KCITM_NET_AM_RC);
                        x.TaxPrice = Convert.ToDecimal(item.KCITM_TX_AM_RC);
                        x.TotalPrice = Convert.ToDecimal(item.KCITM_GR_AM_RC);
                        x.AR_StatusId = p1.d.results.Where(y => y.CDOC_UUID == (item.Cs1ANsEF033226F82FBCE != "" ? item.Cs1ANsEF033226F82FBCE : item.CDOC_UUID)).Select(y => y.CIM_OP_IT_STAT).FirstOrDefault(); //item.CIM_OP_IT_STAT;
                        x.AR_StatusName = p1.d.results.Where(y => y.CDOC_UUID == (item.Cs1ANsEF033226F82FBCE != "" ? item.Cs1ANsEF033226F82FBCE : item.CDOC_UUID)).Select(y => y.TIM_OP_IT_STAT).FirstOrDefault();//item.TIM_OP_IT_STAT;

                        billingNote.Add(x);
                    }

                    return billingNote;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public List<clsCustInvoice_Header> Get_CustomerInvoice_Header(string Tanent, string AccountId, string fDate, string tDate)
        {
            var sapConnect = SapAuth(Tanent);

            string filterInvDate = "";
            //fDate = fDate.Replace("%2F", "/");
            //tDate = tDate.Replace("%2F", "/");

            fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
            tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);

            filterInvDate = " (CDOC_INV_DATE ge datetime'" + fDate + "T00:00:00' and CDOC_INV_DATE le datetime'" + tDate + "T00:00:00')";

            List<clsCustInvoice_Header> custHeader = new List<clsCustInvoice_Header>();

            string uri1 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZEB9476EDD4E80A3839163AQueryResults?$format=json&$top=100000&$select=CDPY_BUYER_UUID,TDPY_BUYER_UUID,CBILL_FROM_PTY,CDOC_INV_DATE,CDOC_UUID,Cs1ANsEF033226F82FBCE,Cs1ANs6679882FECF3942,Cs1ANsA68D7CED11F58FA,TDOC_PAYMENT_TERM_CODE,CDOC_PAYMENT_DUE_DATE&$filter=CDPY_BUYER_UUID eq '{1}' and {2}", sapConnect.TanentId, AccountId, filterInvDate);//,TCASH_DSCNT_TERM,TPAY_DESC,CSP_CDT_F_DATE
            var client1 = new RestClient(uri1);

            client1.Timeout = -1;
            var request1 = new RestRequest(Method.GET);
            request1.AddHeader("Authorization", sapConnect.Authorization);
            request1.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response1 = client1.Execute(request1);

            if (response1.StatusCode == HttpStatusCode.OK)
            {
                string json1 = response1.Content;
                var ms1 = new MemoryStream(Encoding.UTF8.GetBytes(json1));
                var ser1 = new DataContractJsonSerializer(typeof(sapCustInvoice_Header.Rootobject));
                var p1 = (sapCustInvoice_Header.Rootobject)ser1.ReadObject(ms1);

                if (p1.d.results.Length > 0)
                {
                    foreach (var item in p1.d.results)
                    {
                        //int accPayment = (item.TCASH_DSCNT_TERM == "Not Assigned" ? 0 : Convert.ToInt32(item.TCASH_DSCNT_TERM.Replace(" days", "")));

                        clsCustInvoice_Header x = new clsCustInvoice_Header();
                        x.AccountID = item.CDPY_BUYER_UUID;
                        x.AccountName = item.TDPY_BUYER_UUID;
                        x.BillType = item.CBILL_FROM_PTY;
                        x.InvoiceID = item.CDOC_UUID;
                        x.InvoiceGroup = item.Cs1ANsEF033226F82FBCE;
                        x.InvoiceDate = item.CDOC_INV_DATE;
                        x.DueDate = item.CDOC_PAYMENT_DUE_DATE;
                        //x.DueDate = item.CSP_CDT_F_DATE == null ? (item.TCASH_DSCNT_TERM == "Not Assigned" ? null : item.CDOC_INV_DATE.AddDays(Convert.ToInt32(item.TCASH_DSCNT_TERM.Replace(" days", "")))) : item.CSP_CDT_F_DATE;
                        //x.PaymentTerms = (item.TPAY_DESC == "Not Assigned" ? (item.TCASH_DSCNT_TERM == "Not Assigned" ? null : item.TCASH_DSCNT_TERM) : item.TPAY_DESC);
                        //x.PaymentTerms = (item.TPAY_DESC == "Not Assigned" ? null : item.TPAY_DESC);
                        x.PaymentTerms = item.TDOC_PAYMENT_TERM_CODE;
                        x.PaymentTermsCurrentInvoice = item.TDOC_PAYMENT_TERM_CODE;
                        x.PaymentTermsByAccount = item.TDOC_PAYMENT_TERM_CODE;
                        x.AX_Reff = item.Cs1ANs6679882FECF3942;
                        x.ShowText = item.Cs1ANsA68D7CED11F58FA;

                        custHeader.Add(x);
                    }

                    return custHeader;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public List<clsCustInvoice_Item> Get_CustomerInvoice_GroupItem(string Tanent, List<string> InvoiceIDList)
        {
            var sapConnect = SapAuth(Tanent);

            string _InvoiceIDList = "";

            foreach (var item in InvoiceIDList)
            {
                if (_InvoiceIDList.Length > 0) //
                {
                    _InvoiceIDList = _InvoiceIDList + " or CDOC_UUID eq '" + item + "'";
                }
                else if (_InvoiceIDList.Length == 0) //
                {
                    _InvoiceIDList = "CDOC_UUID eq '" + item + "'";
                }
            }

            List<clsCustInvoice_Item> custItem = new List<clsCustInvoice_Item>();

            string uri1 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZED4817F96B09B2CA7BB04EQueryResults?$select=CDOC_UUID,CIPR_PROD_UUID,TIPR_PROD_UUID,KCITM_BA_QTY,KCITM_NET_AM_RC,KCITM_TX_AM_RC,KCITM_GR_AM_RC&$top=100000&$format=json&$filter={1}", sapConnect.TanentId, _InvoiceIDList);

            var client1 = new RestClient(uri1);

            client1.Timeout = -1;
            var request1 = new RestRequest(Method.GET);
            request1.AddHeader("Authorization", sapConnect.Authorization);
            request1.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response1 = client1.Execute(request1);

            if (response1.StatusCode == HttpStatusCode.OK)
            {
                string json1 = response1.Content;
                var ms1 = new MemoryStream(Encoding.UTF8.GetBytes(json1));
                var ser1 = new DataContractJsonSerializer(typeof(sapCustInvoice_Item.Rootobject));
                var p1 = (sapCustInvoice_Item.Rootobject)ser1.ReadObject(ms1);

                if (p1.d.results.Length > 0)
                {
                    foreach (var item in p1.d.results.OrderBy(x => x.CDOC_UUID))
                    {
                        clsCustInvoice_Item x = new clsCustInvoice_Item();
                        x.InvoiceID = item.CDOC_UUID;
                        x.ProductID = item.CIPR_PROD_UUID;
                        x.ProductName = item.TIPR_PROD_UUID;

                        x.Qty = Convert.ToDecimal(item.KCITM_BA_QTY);
                        x.NetPrice = Convert.ToDecimal(item.KCITM_NET_AM_RC);
                        x.TaxPrice = Convert.ToDecimal(item.KCITM_TX_AM_RC);
                        x.TotalPrice = Convert.ToDecimal(item.KCITM_GR_AM_RC);

                        custItem.Add(x);
                    }

                    return custItem;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public List<clsCustInvoice_Item> Get_CustomerInvoice_ByLine(string Tanent, List<string> InvoiceIDList)
        {
            var sapConnect = SapAuth(Tanent);

            string _InvoiceIDList = "";

            foreach (var item in InvoiceIDList)
            {
                if (_InvoiceIDList.Length > 0) //
                {
                    _InvoiceIDList = _InvoiceIDList + " or CDOC_UUID eq '" + item + "'";
                }
                else if (_InvoiceIDList.Length == 0) //
                {
                    _InvoiceIDList = "CDOC_UUID eq '" + item + "'";
                }
            }

            List<clsCustInvoice_Item> custItem = new List<clsCustInvoice_Item>();

            string uri1 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZED4817F96B09B2CA7BB04EQueryResults?$select=CDOC_UUID,CITM_UUID,CIPR_PROD_UUID,TIPR_PROD_UUID,CYT2RGAT7Y_852B7D004A,CYT2RGAT7Y_62177F76C8,CIBR_OD_UUID,KCITM_BA_QTY,KCITM_NET_AM_RC,KCITM_TX_AM_RC,KCITM_GR_AM_RC&$top=100000&$format=json&$filter={1}", sapConnect.TanentId, _InvoiceIDList);

            var client1 = new RestClient(uri1);

            client1.Timeout = -1;
            var request1 = new RestRequest(Method.GET);
            request1.AddHeader("Authorization", sapConnect.Authorization);
            request1.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response1 = client1.Execute(request1);

            if (response1.StatusCode == HttpStatusCode.OK)
            {
                string json1 = response1.Content;
                var ms1 = new MemoryStream(Encoding.UTF8.GetBytes(json1));
                var ser1 = new DataContractJsonSerializer(typeof(sapCustInvoice_Item.Rootobject));
                var p1 = (sapCustInvoice_Item.Rootobject)ser1.ReadObject(ms1);

                if (p1.d.results.Length > 0)
                {
                    foreach (var item in p1.d.results.OrderBy(x => x.CITM_UUID))
                    {
                        clsCustInvoice_Item x = new clsCustInvoice_Item();
                        x.InvoiceID = item.CDOC_UUID;
                        x.InvoiceLineID = Convert.ToInt32(item.CITM_UUID);
                        x.ProductID = item.CIPR_PROD_UUID;
                        x.ProductName = item.TIPR_PROD_UUID;
                        x.CustPO = item.CYT2RGAT7Y_852B7D004A;
                        x.OutBound = item.CIBR_OD_UUID;
                        x.ProductExtended = item.CYT2RGAT7Y_852B7D004A + " " + item.CYT2RGAT7Y_62177F76C8;
                        x.Qty = Convert.ToDecimal(item.KCITM_BA_QTY);
                        x.NetPrice = Convert.ToDecimal(item.KCITM_NET_AM_RC);
                        x.TaxPrice = Convert.ToDecimal(item.KCITM_TX_AM_RC);
                        x.TotalPrice = Convert.ToDecimal(item.KCITM_GR_AM_RC);

                        custItem.Add(x);
                    }

                    return custItem;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public List<clsCustInvoice_Item> Get_CustomerInvoice_GroupItem_ReportGroup(string Tanent, List<string> InvoiceIDList)
        {
            var sapConnect = SapAuth(Tanent);

            List<clsCustInvoice_Item> custItem = new List<clsCustInvoice_Item>();

            string uri1 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZED4817F96B09B2CA7BB04EQueryResults?$select=Cs1ANsEF033226F82FBCE,CIPR_PROD_UUID,TIPR_PROD_UUID,KCITM_BA_QTY,KCITM_NET_AM_RC,KCITM_TX_AM_RC,KCITM_GR_AM_RC&$top=100000&$format=json&$filter=Cs1ANsEF033226F82FBCE eq '{1}'", sapConnect.TanentId, InvoiceIDList[0]);

            var client1 = new RestClient(uri1);

            client1.Timeout = -1;
            var request1 = new RestRequest(Method.GET);
            request1.AddHeader("Authorization", sapConnect.Authorization);
            request1.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response1 = client1.Execute(request1);

            if (response1.StatusCode == HttpStatusCode.OK)
            {
                string json1 = response1.Content;
                var ms1 = new MemoryStream(Encoding.UTF8.GetBytes(json1));
                var ser1 = new DataContractJsonSerializer(typeof(sapCustInvoice_Item.Rootobject));
                var p1 = (sapCustInvoice_Item.Rootobject)ser1.ReadObject(ms1);

                if (p1.d.results.Length > 0)
                {
                    foreach (var item in p1.d.results.OrderBy(x => x.CDOC_UUID))
                    {
                        clsCustInvoice_Item x = new clsCustInvoice_Item();
                        x.InvoiceID = item.Cs1ANsEF033226F82FBCE;
                        x.ProductID = item.CIPR_PROD_UUID;
                        x.ProductName = item.TIPR_PROD_UUID;
                        x.Qty = Convert.ToDecimal(item.KCITM_BA_QTY);
                        x.NetPrice = Convert.ToDecimal(item.KCITM_NET_AM_RC);
                        x.TaxPrice = Convert.ToDecimal(item.KCITM_TX_AM_RC);
                        x.TotalPrice = Convert.ToDecimal(item.KCITM_GR_AM_RC);

                        custItem.Add(x);
                    }

                    return custItem;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public List<clsCustInvoice_Item> Get_CustomerInvoice_ByLine_ReportGroup(string Tanent, List<string> InvoiceIDList)
        {
            var sapConnect = SapAuth(Tanent);

            List<clsCustInvoice_Item> custItem = new List<clsCustInvoice_Item>();

            string uri1 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZED4817F96B09B2CA7BB04EQueryResults?$select=Cs1ANsEF033226F82FBCE,CDOC_UUID,CITM_UUID,CIPR_PROD_UUID,TIPR_PROD_UUID,KCITM_BA_QTY,KCITM_NET_AM_RC,KCITM_TX_AM_RC,KCITM_GR_AM_RC&$top=100000&$format=json&$filter=Cs1ANsEF033226F82FBCE eq '{1}'", sapConnect.TanentId, InvoiceIDList[0]);

            var client1 = new RestClient(uri1);

            client1.Timeout = -1;
            var request1 = new RestRequest(Method.GET);
            request1.AddHeader("Authorization", sapConnect.Authorization);
            request1.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response1 = client1.Execute(request1);

            if (response1.StatusCode == HttpStatusCode.OK)
            {
                string json1 = response1.Content;
                var ms1 = new MemoryStream(Encoding.UTF8.GetBytes(json1));
                var ser1 = new DataContractJsonSerializer(typeof(sapCustInvoice_Item.Rootobject));
                var p1 = (sapCustInvoice_Item.Rootobject)ser1.ReadObject(ms1);

                if (p1.d.results.Length > 0)
                {
                    foreach (var item in p1.d.results.OrderBy(x => x.CDOC_UUID).ThenBy(x => x.CITM_UUID))
                    {
                        clsCustInvoice_Item x = new clsCustInvoice_Item();
                        x.InvoiceID = item.Cs1ANsEF033226F82FBCE;
                        x.InvoiceLineID = Convert.ToInt32(item.CITM_UUID);
                        x.ProductID = item.CIPR_PROD_UUID;
                        x.ProductName = item.TIPR_PROD_UUID;
                        x.Qty = Convert.ToDecimal(item.KCITM_BA_QTY);
                        x.NetPrice = Convert.ToDecimal(item.KCITM_NET_AM_RC);
                        x.TaxPrice = Convert.ToDecimal(item.KCITM_TX_AM_RC);
                        x.TotalPrice = Convert.ToDecimal(item.KCITM_GR_AM_RC);

                        custItem.Add(x);
                    }

                    return custItem;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public List<clsCustInvoice_Item> Get_CustomerInvoice_ByLine_ReportGroup_FreeZone(string Tanent, List<string> InvoiceIDList)
        {
            var sapConnect = SapAuth(Tanent);

            List<clsCustInvoice_Item> custItem = new List<clsCustInvoice_Item>();

            string uri1 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZED4817F96B09B2CA7BB04EQueryResults?$select=Cs1ANsEF033226F82FBCE,CDOC_UUID,CITM_UUID,CIPR_PROD_UUID,TIPR_PROD_UUID,CYT2RGAT7Y_852B7D004A,CYT2RGAT7Y_353626896A,KCITM_BA_QTY,KCITM_NET_AM_RC,KCITM_TX_AM_RC,KCITM_GR_AM_RC&$top=100000&$format=json&$filter=Cs1ANsEF033226F82FBCE eq '{1}'", sapConnect.TanentId, InvoiceIDList[0]);

            var client1 = new RestClient(uri1);

            client1.Timeout = -1;
            var request1 = new RestRequest(Method.GET);
            request1.AddHeader("Authorization", sapConnect.Authorization);
            request1.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response1 = client1.Execute(request1);

            if (response1.StatusCode == HttpStatusCode.OK)
            {
                string json1 = response1.Content;
                var ms1 = new MemoryStream(Encoding.UTF8.GetBytes(json1));
                var ser1 = new DataContractJsonSerializer(typeof(sapCustInvoice_Item.Rootobject));
                var p1 = (sapCustInvoice_Item.Rootobject)ser1.ReadObject(ms1);

                if (p1.d.results.Length > 0)
                {
                    foreach (var item in p1.d.results.OrderBy(x => x.CDOC_UUID).ThenBy(x => x.CITM_UUID))
                    {
                        clsCustInvoice_Item x = new clsCustInvoice_Item();
                        x.InvoiceID = item.Cs1ANsEF033226F82FBCE;
                        x.InvoiceLineID = Convert.ToInt32(item.CITM_UUID);
                        x.ProductID = item.CIPR_PROD_UUID;
                        x.ProductName = item.TIPR_PROD_UUID;
                        x.CustPO = item.CYT2RGAT7Y_852B7D004A;
                        x.OrderItem = item.CYT2RGAT7Y_353626896A;
                        x.Qty = Convert.ToDecimal(item.KCITM_BA_QTY);
                        x.NetPrice = Convert.ToDecimal(item.KCITM_NET_AM_RC);
                        x.TaxPrice = Convert.ToDecimal(item.KCITM_TX_AM_RC);
                        x.TotalPrice = Convert.ToDecimal(item.KCITM_GR_AM_RC);

                        custItem.Add(x);
                    }

                    return custItem;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public List<DUMPDATA_SAP_ProductionOrderHeader> Get_ProductionOrder_Status(string Tanent, int Status)
        {
            //Int64 errror = 0;
            try
            {
                var sapConnect = SapAuth(Tanent);
                DateTime now = DateTime.Now;

                string uri1 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZABBAA2806C7F60F8A28033QueryResults?$select=CPO_CHANGED_ON,CPO_CREATED_ON,CEARLIEST_END_DATE_TIME,CEARLIEST_EXEC_PERIOD_START,CLATEST_EXEC_PERIOD_END,CLATEST_EXEC_PERIOD_START,CPRODUCT_CATEGORY_ID,CMATERIAL_ID,TMATERIAL_ID,CPRS_ID,CPRODUCTION_LOT_ID,CID_CONTENT,CSTATUS_LIFE_CYCLE_STATUS_CODE,TSTATUS_LIFE_CYCLE_STATUS_CODE,CPROD_REQUEST_ID,CRELEASED_EXECUTION_MODEL_ID,CREPM_VERSION_ID,CREQUESTED_EXEC_PERIOD_END,CREQUESTED_EXEC_PERIOD_START,Cs1ANs923BBCE67E40892,Cs1ANsE8572199D3A8C11,KCFULFILLED_QUANTITY,KCOPEN_QUANTITY,KCPLANNED_QUANTITY,KCSCRAP_FACTOR&$top=100000&$format=json&$filter=CSTATUS_LIFE_CYCLE_STATUS_CODE eq '{1}'", sapConnect.TanentId, Status);

                var client1 = new RestClient(uri1);

                client1.Timeout = -1;
                var request1 = new RestRequest(Method.GET);
                request1.AddHeader("Authorization", sapConnect.Authorization);
                request1.AddHeader("Cookie", sapConnect.Cookie);
                IRestResponse response1 = client1.Execute(request1);

                List<DUMPDATA_SAP_ProductionOrderHeader> ProductionOrderHeader = new List<DUMPDATA_SAP_ProductionOrderHeader>();



                if (response1.StatusCode == HttpStatusCode.OK)
                {
                    string json1 = response1.Content;
                    var ms1 = new MemoryStream(Encoding.UTF8.GetBytes(json1));
                    var ser1 = new DataContractJsonSerializer(typeof(sapDataCenter_ProductionHeader.Rootobject));
                    var p1 = (sapDataCenter_ProductionHeader.Rootobject)ser1.ReadObject(ms1);

                    if (p1.d.results.Length > 0)
                    {
                        foreach (var item in p1.d.results)
                        {
                            //errror = Convert.ToInt64(item.CID_CONTENT);
                            DUMPDATA_SAP_ProductionOrderHeader x = new DUMPDATA_SAP_ProductionOrderHeader();

                            //x.EarliestEnd = Convert.ToDateTime(item.CEARLIEST_END_DATE_TIME.Replace(" UTC+7", "")); //Earliest End
                            //x.EarliestStart = Convert.ToDateTime(item.CEARLIEST_EXEC_PERIOD_START.Replace(" UTC+7", "")); //Earliest Start
                            //x.ProductionOrderID = Convert.ToInt64(item.CID_CONTENT); //Production Order ID
                            //x.LatestEnd = Convert.ToDateTime(item.CLATEST_EXEC_PERIOD_END.Replace(" UTC+7", "")); //Latest End
                            //x.LatestStart = Convert.ToDateTime(item.CLATEST_EXEC_PERIOD_START.Replace(" UTC+7", "")); //Latest Start
                            //x.ProductID = item.CMATERIAL_ID; //Product ID
                            //x.ChangedOn = Convert.ToDateTime(item.CPO_CHANGED_ON.Replace(" UTC+7", "")); //Changed On
                            //x.CreateOn = Convert.ToDateTime(item.CPO_CREATED_ON.Replace(" UTC+7", "")); //Created On
                            //x.ProductionLotID = Convert.ToInt64(item.CPRODUCTION_LOT_ID == null ? 0 : item.CPRODUCTION_LOT_ID); //Production Lot ID ID
                            //x.ProductCategoryID = item.CPRODUCT_CATEGORY_ID; //Product Category ID
                            //x.ProductionRequestID = Convert.ToInt64(item.CPROD_REQUEST_ID); //Production Request ID
                            //x.ProductSpecificationID = item.CPRS_ID; //Product Specification ID
                            //x.ReleasedExecutionModelID = item.CRELEASED_EXECUTION_MODEL_ID; //Released Execution Model ID
                            //x.ReleasedExecutionModelVersionID = item.CREPM_VERSION_ID; //Released Execution Model Version ID
                            //x.RequestedEnd = Convert.ToDateTime(item.CREQUESTED_EXEC_PERIOD_END.Replace(" UTC+7", "")); //Requested End
                            //x.RequestedStart = Convert.ToDateTime(item.CREQUESTED_EXEC_PERIOD_START.Replace(" UTC+7", "")); //Requested Start
                            //x.ProductionOrderStatusID = Convert.ToInt32(item.CSTATUS_LIFE_CYCLE_STATUS_CODE); //Production Order Status ID
                            //x.SO = item.Cs1ANs923BBCE67E40892; //SO
                            //x.WO = item.Cs1ANsE8572199D3A8C11; //WO
                            //x.FullfillQty = Convert.ToDecimal(item.KCFULFILLED_QUANTITY); //kf Fullfill
                            //x.OpenQty = Convert.ToDecimal(item.KCOPEN_QUANTITY); //kf Open
                            //x.PlanedQty = Convert.ToDecimal(item.KCPLANNED_QUANTITY); //kf Plane
                            //x.ScrapFactor = Convert.ToDecimal(item.KCSCRAP_FACTOR); //kf Scrap
                            //x.ProductText = item.TMATERIAL_ID; //Product Text
                            //x.ProductionOrderStatusText = item.TSTATUS_LIFE_CYCLE_STATUS_CODE; //Production Order Status Text
                            //x.DumpDateTime = now;
                            x.EarliestEnd = ConvertDatetime(item.CEARLIEST_END_DATE_TIME); //Earliest End
                            x.EarliestStart = ConvertDatetime(item.CEARLIEST_EXEC_PERIOD_START); //Earliest Start
                            x.ProductionOrderID = Convert.ToInt64(item.CID_CONTENT); //Production Order ID
                            x.LatestEnd = ConvertDatetime(item.CLATEST_EXEC_PERIOD_END); //Latest End
                            x.LatestStart = ConvertDatetime(item.CLATEST_EXEC_PERIOD_START); //Latest Start
                            x.ProductID = item.CMATERIAL_ID; //Product ID
                            x.ChangedOn = ConvertDatetime(item.CPO_CHANGED_ON); //Changed On
                            x.CreateOn = ConvertDatetime(item.CPO_CREATED_ON); //Created On
                            x.ProductionLotID = Convert.ToInt64(item.CPRODUCTION_LOT_ID == null || item.CPRODUCTION_LOT_ID == "" ? 0 : item.CPRODUCTION_LOT_ID); //Production Lot ID ID
                            x.ProductCategoryID = item.CPRODUCT_CATEGORY_ID; //Product Category ID
                            x.ProductionRequestID = Convert.ToInt64(item.CPROD_REQUEST_ID); //Production Request ID
                            x.ProductSpecificationID = item.CPRS_ID; //Product Specification ID
                            x.ReleasedExecutionModelID = item.CRELEASED_EXECUTION_MODEL_ID; //Released Execution Model ID
                            x.ReleasedExecutionModelVersionID = item.CREPM_VERSION_ID; //Released Execution Model Version ID
                            x.RequestedEnd = ConvertDatetime(item.CREQUESTED_EXEC_PERIOD_END); //Requested End
                            x.RequestedStart = ConvertDatetime(item.CREQUESTED_EXEC_PERIOD_START); //Requested Start
                            x.ProductionOrderStatusID = Convert.ToInt32(item.CSTATUS_LIFE_CYCLE_STATUS_CODE); //Production Order Status ID
                            x.SO = item.Cs1ANs923BBCE67E40892; //SO
                            x.WO = item.Cs1ANsE8572199D3A8C11; //WO
                            x.FullfillQty = Convert.ToDecimal(item.KCFULFILLED_QUANTITY); //kf Fullfill
                            x.OpenQty = Convert.ToDecimal(item.KCOPEN_QUANTITY); //kf Open
                            x.PlanedQty = Convert.ToDecimal(item.KCPLANNED_QUANTITY); //kf Plane
                            x.ScrapFactor = Convert.ToDecimal(item.KCSCRAP_FACTOR); //kf Scrap
                            x.ProductText = item.TMATERIAL_ID; //Product Text
                            x.ProductionOrderStatusText = item.TSTATUS_LIFE_CYCLE_STATUS_CODE; //Production Order Status Text
                            x.DumpDateTime = now;

                            ProductionOrderHeader.Add(x);
                        }

                        return ProductionOrderHeader;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public List<DUMPDATA_SAP_ProductionOrderHeader> Get_ProductionOrder_Change(string Tanent, DateTime startDatetime)
        {
            //Int64 errror = 0;
            try
            {
                var sapConnect = SapAuth(Tanent);

                DateTime now = DateTime.Now;

                string filterChangeON = string.Format(" CPO_CHANGED_ON ge '{0}.{1}.{2} {3}:{4}:{5}UTC+7' and CPO_CHANGED_ON le '{6}.{7}.{8} {9}:{10}:{11}UTC+7'", startDatetime.Day.ToString().PadLeft(2, '0'), startDatetime.Month.ToString().PadLeft(2, '0'), startDatetime.Year.ToString(), startDatetime.Hour.ToString().PadLeft(2, '0'), startDatetime.Minute.ToString().PadLeft(2, '0'), startDatetime.Second.ToString().PadLeft(2, '0'), now.Day.ToString().PadLeft(2, '0'), now.Month.ToString().PadLeft(2, '0'), now.Year.ToString(), now.Hour.ToString().PadLeft(2, '0'), now.Minute.ToString().PadLeft(2, '0'), now.Second.ToString().PadLeft(2, '0'));

                string uri1 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZABBAA2806C7F60F8A28033QueryResults?$select=CPO_CHANGED_ON,CPO_CREATED_ON,CEARLIEST_END_DATE_TIME,CEARLIEST_EXEC_PERIOD_START,CLATEST_EXEC_PERIOD_END,CLATEST_EXEC_PERIOD_START,CPRODUCT_CATEGORY_ID,CMATERIAL_ID,TMATERIAL_ID,CPRS_ID,CPRODUCTION_LOT_ID,CID_CONTENT,CSTATUS_LIFE_CYCLE_STATUS_CODE,TSTATUS_LIFE_CYCLE_STATUS_CODE,CPROD_REQUEST_ID,CRELEASED_EXECUTION_MODEL_ID,CREPM_VERSION_ID,CREQUESTED_EXEC_PERIOD_END,CREQUESTED_EXEC_PERIOD_START,Cs1ANs923BBCE67E40892,Cs1ANsE8572199D3A8C11,KCFULFILLED_QUANTITY,KCOPEN_QUANTITY,KCPLANNED_QUANTITY,KCSCRAP_FACTOR&$top=100000&$format=json&$filter=({1}) and CSTATUS_LIFE_CYCLE_STATUS_CODE ne '1'", sapConnect.TanentId, filterChangeON);

                var client1 = new RestClient(uri1);

                client1.Timeout = -1;
                var request1 = new RestRequest(Method.GET);
                request1.AddHeader("Authorization", sapConnect.Authorization);
                request1.AddHeader("Cookie", sapConnect.Cookie);
                IRestResponse response1 = client1.Execute(request1);

                List<DUMPDATA_SAP_ProductionOrderHeader> ProductionOrderHeader = new List<DUMPDATA_SAP_ProductionOrderHeader>();



                if (response1.StatusCode == HttpStatusCode.OK)
                {
                    string json1 = response1.Content;
                    //var ms1 = new MemoryStream(Encoding.UTF8.GetBytes(json1));
                    //var ser1 = new DataContractJsonSerializer(typeof(sapDataCenter_ProductionHeader.Rootobject));
                    //var p1 = (sapDataCenter_ProductionHeader.Rootobject)ser1.ReadObject(ms1);

                    var p1 = JsonConvert.DeserializeObject<sapDataCenter_ProductionHeader.Rootobject>(json1);

                    if (p1.d.results.Length > 0)
                    {
                        foreach (var item in p1.d.results)
                        {
                            //errror = Convert.ToInt64(item.CID_CONTENT);
                            DUMPDATA_SAP_ProductionOrderHeader x = new DUMPDATA_SAP_ProductionOrderHeader();

                            //x.EarliestEnd = Convert.ToDateTime(item.CEARLIEST_END_DATE_TIME.Replace(" UTC+7", "")); //Earliest End
                            //x.EarliestStart = Convert.ToDateTime(item.CEARLIEST_EXEC_PERIOD_START.Replace(" UTC+7", "")); //Earliest Start
                            //x.ProductionOrderID = Convert.ToInt64(item.CID_CONTENT); //Production Order ID
                            //x.LatestEnd = Convert.ToDateTime(item.CLATEST_EXEC_PERIOD_END.Replace(" UTC+7", "")); //Latest End
                            //x.LatestStart = Convert.ToDateTime(item.CLATEST_EXEC_PERIOD_START.Replace(" UTC+7", "")); //Latest Start
                            //x.ProductID = item.CMATERIAL_ID; //Product ID
                            //x.ChangedOn = Convert.ToDateTime(item.CPO_CHANGED_ON.Replace(" UTC+7", "")); //Changed On
                            //x.CreateOn = Convert.ToDateTime(item.CPO_CREATED_ON.Replace(" UTC+7", "")); //Created On
                            //x.ProductionLotID = Convert.ToInt64(item.CPRODUCTION_LOT_ID == null ? 0 : item.CPRODUCTION_LOT_ID); //Production Lot ID ID
                            //x.ProductCategoryID = item.CPRODUCT_CATEGORY_ID; //Product Category ID
                            //x.ProductionRequestID = Convert.ToInt64(item.CPROD_REQUEST_ID); //Production Request ID
                            //x.ProductSpecificationID = item.CPRS_ID; //Product Specification ID
                            //x.ReleasedExecutionModelID = item.CRELEASED_EXECUTION_MODEL_ID; //Released Execution Model ID
                            //x.ReleasedExecutionModelVersionID = item.CREPM_VERSION_ID; //Released Execution Model Version ID
                            //x.RequestedEnd = Convert.ToDateTime(item.CREQUESTED_EXEC_PERIOD_END.Replace(" UTC+7", "")); //Requested End
                            //x.RequestedStart = Convert.ToDateTime(item.CREQUESTED_EXEC_PERIOD_START.Replace(" UTC+7", "")); //Requested Start
                            //x.ProductionOrderStatusID = Convert.ToInt32(item.CSTATUS_LIFE_CYCLE_STATUS_CODE); //Production Order Status ID
                            //x.SO = item.Cs1ANs923BBCE67E40892; //SO
                            //x.WO = item.Cs1ANsE8572199D3A8C11; //WO
                            //x.FullfillQty = Convert.ToDecimal(item.KCFULFILLED_QUANTITY); //kf Fullfill
                            //x.OpenQty = Convert.ToDecimal(item.KCOPEN_QUANTITY); //kf Open
                            //x.PlanedQty = Convert.ToDecimal(item.KCPLANNED_QUANTITY); //kf Plane
                            //x.ScrapFactor = Convert.ToDecimal(item.KCSCRAP_FACTOR); //kf Scrap
                            //x.ProductText = item.TMATERIAL_ID; //Product Text
                            //x.ProductionOrderStatusText = item.TSTATUS_LIFE_CYCLE_STATUS_CODE; //Production Order Status Text
                            //x.DumpDateTime = now;
                            x.EarliestEnd = ConvertDatetime(item.CEARLIEST_END_DATE_TIME); //Earliest End
                            x.EarliestStart = ConvertDatetime(item.CEARLIEST_EXEC_PERIOD_START); //Earliest Start
                            x.ProductionOrderID = Convert.ToInt64(item.CID_CONTENT); //Production Order ID
                            x.LatestEnd = ConvertDatetime(item.CLATEST_EXEC_PERIOD_END); //Latest End
                            x.LatestStart = ConvertDatetime(item.CLATEST_EXEC_PERIOD_START); //Latest Start
                            x.ProductID = item.CMATERIAL_ID; //Product ID
                            x.ChangedOn = ConvertDatetime(item.CPO_CHANGED_ON); //Changed On
                            x.CreateOn = ConvertDatetime(item.CPO_CREATED_ON); //Created On
                            x.ProductionLotID = Convert.ToInt64(item.CPRODUCTION_LOT_ID == null || item.CPRODUCTION_LOT_ID == "" ? 0 : item.CPRODUCTION_LOT_ID); //Production Lot ID ID
                            x.ProductCategoryID = item.CPRODUCT_CATEGORY_ID; //Product Category ID
                            x.ProductionRequestID = Convert.ToInt64(item.CPROD_REQUEST_ID); //Production Request ID
                            x.ProductSpecificationID = item.CPRS_ID; //Product Specification ID
                            x.ReleasedExecutionModelID = item.CRELEASED_EXECUTION_MODEL_ID; //Released Execution Model ID
                            x.ReleasedExecutionModelVersionID = item.CREPM_VERSION_ID; //Released Execution Model Version ID
                            x.RequestedEnd = ConvertDatetime(item.CREQUESTED_EXEC_PERIOD_END); //Requested End
                            x.RequestedStart = ConvertDatetime(item.CREQUESTED_EXEC_PERIOD_START); //Requested Start
                            x.ProductionOrderStatusID = Convert.ToInt32(item.CSTATUS_LIFE_CYCLE_STATUS_CODE); //Production Order Status ID
                            x.SO = item.Cs1ANs923BBCE67E40892; //SO
                            x.WO = item.Cs1ANsE8572199D3A8C11; //WO
                            x.FullfillQty = Convert.ToDecimal(item.KCFULFILLED_QUANTITY); //kf Fullfill
                            x.OpenQty = Convert.ToDecimal(item.KCOPEN_QUANTITY); //kf Open
                            x.PlanedQty = Convert.ToDecimal(item.KCPLANNED_QUANTITY); //kf Plane
                            x.ScrapFactor = Convert.ToDecimal(item.KCSCRAP_FACTOR); //kf Scrap
                            x.ProductText = item.TMATERIAL_ID; //Product Text
                            x.ProductionOrderStatusText = item.TSTATUS_LIFE_CYCLE_STATUS_CODE; //Production Order Status Text
                            x.DumpDateTime = now;

                            ProductionOrderHeader.Add(x);
                        }

                        return ProductionOrderHeader;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public List<DUMPDATA_SAP_ProductionOrderHeader> Get_ProductionOrder_OrderFilter(string Tanent, string Filter)
        {
            try
            {
                var sapConnect = SapAuth(Tanent);

                DateTime now = DateTime.Now;

                string uri1 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZABBAA2806C7F60F8A28033QueryResults?$select=CPO_CHANGED_ON,CPO_CREATED_ON,CEARLIEST_END_DATE_TIME,CEARLIEST_EXEC_PERIOD_START,CLATEST_EXEC_PERIOD_END,CLATEST_EXEC_PERIOD_START,CPRODUCT_CATEGORY_ID,CMATERIAL_ID,TMATERIAL_ID,CPRS_ID,CPRODUCTION_LOT_ID,CID_CONTENT,CSTATUS_LIFE_CYCLE_STATUS_CODE,TSTATUS_LIFE_CYCLE_STATUS_CODE,CPROD_REQUEST_ID,CRELEASED_EXECUTION_MODEL_ID,CREPM_VERSION_ID,CREQUESTED_EXEC_PERIOD_END,CREQUESTED_EXEC_PERIOD_START,Cs1ANs923BBCE67E40892,Cs1ANsE8572199D3A8C11,KCFULFILLED_QUANTITY,KCOPEN_QUANTITY,KCPLANNED_QUANTITY,KCSCRAP_FACTOR&$top=100000&$format=json&$filter=({1}) and CSTATUS_LIFE_CYCLE_STATUS_CODE ne '1'", sapConnect.TanentId, Filter);

                var client1 = new RestClient(uri1);

                client1.Timeout = -1;
                var request1 = new RestRequest(Method.GET);
                request1.AddHeader("Authorization", sapConnect.Authorization);
                request1.AddHeader("Cookie", sapConnect.Cookie);
                IRestResponse response1 = client1.Execute(request1);

                List<DUMPDATA_SAP_ProductionOrderHeader> ProductionOrderHeader = new List<DUMPDATA_SAP_ProductionOrderHeader>();

                if (response1.StatusCode == HttpStatusCode.OK)
                {
                    string json1 = response1.Content;
                    var ms1 = new MemoryStream(Encoding.UTF8.GetBytes(json1));
                    var ser1 = new DataContractJsonSerializer(typeof(sapDataCenter_ProductionHeader.Rootobject));
                    var p1 = (sapDataCenter_ProductionHeader.Rootobject)ser1.ReadObject(ms1);

                    if (p1.d.results.Length > 0)
                    {
                        foreach (var item in p1.d.results)
                        {
                            DUMPDATA_SAP_ProductionOrderHeader x = new DUMPDATA_SAP_ProductionOrderHeader();

                            //x.EarliestEnd = Convert.ToDateTime(item.CEARLIEST_END_DATE_TIME.Replace(" UTC+7", "")); //Earliest End
                            //x.EarliestStart = Convert.ToDateTime(item.CEARLIEST_EXEC_PERIOD_START.Replace(" UTC+7", "")); //Earliest Start
                            //x.ProductionOrderID = Convert.ToInt64(item.CID_CONTENT); //Production Order ID
                            //x.LatestEnd = Convert.ToDateTime(item.CLATEST_EXEC_PERIOD_END.Replace(" UTC+7", "")); //Latest End
                            //x.LatestStart = Convert.ToDateTime(item.CLATEST_EXEC_PERIOD_START.Replace(" UTC+7", "")); //Latest Start
                            //x.ProductID = item.CMATERIAL_ID; //Product ID
                            //x.ChangedOn = Convert.ToDateTime(item.CPO_CHANGED_ON.Replace(" UTC+7", "")); //Changed On
                            //x.CreateOn = Convert.ToDateTime(item.CPO_CREATED_ON.Replace(" UTC+7", "")); //Created On
                            //x.ProductionLotID = Convert.ToInt64(item.CPRODUCTION_LOT_ID == null ? 0 : item.CPRODUCTION_LOT_ID); //Production Lot ID ID
                            //x.ProductCategoryID = item.CPRODUCT_CATEGORY_ID; //Product Category ID
                            //x.ProductionRequestID = Convert.ToInt64(item.CPROD_REQUEST_ID); //Production Request ID
                            //x.ProductSpecificationID = item.CPRS_ID; //Product Specification ID
                            //x.ReleasedExecutionModelID = item.CRELEASED_EXECUTION_MODEL_ID; //Released Execution Model ID
                            //x.ReleasedExecutionModelVersionID = item.CREPM_VERSION_ID; //Released Execution Model Version ID
                            //x.RequestedEnd = Convert.ToDateTime(item.CREQUESTED_EXEC_PERIOD_END.Replace(" UTC+7", "")); //Requested End
                            //x.RequestedStart = Convert.ToDateTime(item.CREQUESTED_EXEC_PERIOD_START.Replace(" UTC+7", "")); //Requested Start
                            //x.ProductionOrderStatusID = Convert.ToInt32(item.CSTATUS_LIFE_CYCLE_STATUS_CODE); //Production Order Status ID
                            //x.SO = item.Cs1ANs923BBCE67E40892; //SO
                            //x.WO = item.Cs1ANsE8572199D3A8C11; //WO
                            //x.FullfillQty = Convert.ToDecimal(item.KCFULFILLED_QUANTITY); //kf Fullfill
                            //x.OpenQty = Convert.ToDecimal(item.KCOPEN_QUANTITY); //kf Open
                            //x.PlanedQty = Convert.ToDecimal(item.KCPLANNED_QUANTITY); //kf Plane
                            //x.ScrapFactor = Convert.ToDecimal(item.KCSCRAP_FACTOR); //kf Scrap
                            //x.ProductText = item.TMATERIAL_ID; //Product Text
                            //x.ProductionOrderStatusText = item.TSTATUS_LIFE_CYCLE_STATUS_CODE; //Production Order Status Text
                            //x.DumpDateTime = now;
                            x.EarliestEnd = ConvertDatetime(item.CEARLIEST_END_DATE_TIME); //Earliest End
                            x.EarliestStart = ConvertDatetime(item.CEARLIEST_EXEC_PERIOD_START); //Earliest Start
                            x.ProductionOrderID = Convert.ToInt64(item.CID_CONTENT); //Production Order ID
                            x.LatestEnd = ConvertDatetime(item.CLATEST_EXEC_PERIOD_END); //Latest End
                            x.LatestStart = ConvertDatetime(item.CLATEST_EXEC_PERIOD_START); //Latest Start
                            x.ProductID = item.CMATERIAL_ID; //Product ID
                            x.ChangedOn = ConvertDatetime(item.CPO_CHANGED_ON); //Changed On
                            x.CreateOn = ConvertDatetime(item.CPO_CREATED_ON); //Created On
                            x.ProductionLotID = Convert.ToInt64(item.CPRODUCTION_LOT_ID == null || item.CPRODUCTION_LOT_ID == "" ? 0 : item.CPRODUCTION_LOT_ID); //Production Lot ID ID
                            x.ProductCategoryID = item.CPRODUCT_CATEGORY_ID; //Product Category ID
                            x.ProductionRequestID = Convert.ToInt64(item.CPROD_REQUEST_ID); //Production Request ID
                            x.ProductSpecificationID = item.CPRS_ID; //Product Specification ID
                            x.ReleasedExecutionModelID = item.CRELEASED_EXECUTION_MODEL_ID; //Released Execution Model ID
                            x.ReleasedExecutionModelVersionID = item.CREPM_VERSION_ID; //Released Execution Model Version ID
                            x.RequestedEnd = ConvertDatetime(item.CREQUESTED_EXEC_PERIOD_END); //Requested End
                            x.RequestedStart = ConvertDatetime(item.CREQUESTED_EXEC_PERIOD_START); //Requested Start
                            x.ProductionOrderStatusID = Convert.ToInt32(item.CSTATUS_LIFE_CYCLE_STATUS_CODE); //Production Order Status ID
                            x.SO = item.Cs1ANs923BBCE67E40892.Length > 40 ? item.Cs1ANs923BBCE67E40892.Substring(0, 40) : item.Cs1ANs923BBCE67E40892; //SO
                            x.WO = item.Cs1ANsE8572199D3A8C11; //WO
                            x.FullfillQty = Convert.ToDecimal(item.KCFULFILLED_QUANTITY); //kf Fullfill
                            x.OpenQty = Convert.ToDecimal(item.KCOPEN_QUANTITY); //kf Open
                            x.PlanedQty = Convert.ToDecimal(item.KCPLANNED_QUANTITY); //kf Plane
                            x.ScrapFactor = Convert.ToDecimal(item.KCSCRAP_FACTOR); //kf Scrap
                            x.ProductText = item.TMATERIAL_ID; //Product Text
                            x.ProductionOrderStatusText = item.TSTATUS_LIFE_CYCLE_STATUS_CODE; //Production Order Status Text
                            x.DumpDateTime = now;

                            ProductionOrderHeader.Add(x);
                        }

                        return ProductionOrderHeader;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<DUMPDATA_SAP_ProductionResourceReportingPoint> Get_ProductionResourceReportingPoint(string Tanent, List<Int64> orderID)
        {
            try
            {
                var sapConnect = SapAuth(Tanent);

                DateTime now = DateTime.Now;

                string filterOrderId = "";
                List<DUMPDATA_SAP_ProductionResourceReportingPoint> ProductionResourceReportingPoint = new List<DUMPDATA_SAP_ProductionResourceReportingPoint>();

                for (int i = 0; i < orderID.Count(); i++)
                {
                    filterOrderId = filterOrderId.Length > 0 ? filterOrderId + " or CPRD_ORD_UUID eq '" + orderID[i].ToString() + "'" : " CPRD_ORD_UUID eq '" + orderID[i].ToString() + "'";

                    if (filterOrderId.Length > 1500 || i == (orderID.Count() - 1))
                    {
                        string uri1 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ2EA34AFBA5C105A963EA01QueryResults?$format=json&$top=500000&$select=COPERATION_ID,CPRD_LOT_ID,CPRD_ORD_UUID,CRP_ID,CRESOURCE_UUID,CCONFIRMATION_FIN,KCPLAN_DURATION,KCDURATION_SEC,KCNUM_OF_RES,KCOPEN_QUANTITY_CONTENT,KCPLANNED_QUANTITY,KCTOTAL_CONFIRMED_SCRAP_QUANTITY,KCTOTAL_CONFIRMED_YIELD&$filter=({1})", sapConnect.TanentId, filterOrderId);

                        var client1 = new RestClient(uri1);

                        client1.Timeout = -1;
                        var request1 = new RestRequest(Method.GET);
                        request1.AddHeader("Authorization", sapConnect.Authorization);
                        request1.AddHeader("Cookie", sapConnect.Cookie);
                        IRestResponse response1 = client1.Execute(request1);

                        if (response1.StatusCode == HttpStatusCode.OK)
                        {
                            string json1 = response1.Content;
                            //var ms1 = new MemoryStream(Encoding.UTF8.GetBytes(json1));
                            //var ser1 = new DataContractJsonSerializer(typeof(sapDataCenter_ProductionResourceReportingPoint.Rootobject));
                            //var p1 = (sapDataCenter_ProductionResourceReportingPoint.Rootobject)ser1.ReadObject(ms1);

                            var p1 = JsonConvert.DeserializeObject<sapDataCenter_ProductionResourceReportingPoint.Rootobject>(json1);

                            if (p1.d.results.Length > 0)
                            {
                                foreach (var item in p1.d.results)
                                {
                                    DUMPDATA_SAP_ProductionResourceReportingPoint x = new DUMPDATA_SAP_ProductionResourceReportingPoint();

                                    x.ProductionOrderID = Convert.ToInt64(item.CPRD_ORD_UUID); // //Production Order ID
                                    x.ProductionLotID = Convert.ToInt64(item.CPRD_LOT_ID == null ? 0 : item.CPRD_LOT_ID); // //Production Lot ID
                                    x.OperationID = item.COPERATION_ID; // //Operation ID
                                    x.ResourceID = item.CRESOURCE_UUID; // //Resource ID         
                                    x.ReportingPointID = item.CRP_ID; // //Reporting Point ID
                                    x.ResourceFinished = item.CCONFIRMATION_FIN;// //Resource Utilisation Confirmation Finished ID
                                    x.NumberOfResources = Convert.ToDecimal(item.KCNUM_OF_RES); // //Number of Resources
                                    x.PlannedProcessingTime = Convert.ToDecimal(item.KCPLAN_DURATION);
                                    x.ActualProcessingTime = Convert.ToDecimal(item.KCDURATION_SEC); // //Actual Processing Time  (Seconds)                               
                                    x.PlannedQuantity = Convert.ToDecimal(item.KCPLANNED_QUANTITY); // //Planned Quantity
                                    x.TotalConfirmedYield = Convert.ToDecimal(item.KCTOTAL_CONFIRMED_YIELD); // //Total Confirmed Yield
                                    x.TotalConfirmedScrap = Convert.ToDecimal(item.KCTOTAL_CONFIRMED_SCRAP_QUANTITY); // //Total Confirmed Scrap
                                    x.OpenQuantity = Convert.ToDecimal(item.KCOPEN_QUANTITY_CONTENT); // //Open Quantity
                                    x.DumpDateTime = now;

                                    ProductionResourceReportingPoint.Add(x);
                                }

                                filterOrderId = "";
                            }
                            else
                            {
                                return null;
                            }
                        }
                        else
                        {
                            return null;
                        }
                    }
                }

                return ProductionResourceReportingPoint;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public List<DUMPDATA_SAP_ProductionTaskMaterialConfirm> Get_ProductionTaskMaterialConfirm(string Tanent, List<Int64> orderID)
        {
            try
            {
                var sapConnect = SapAuth(Tanent);

                DateTime now = DateTime.Now;

                string filterOrderId = "";
                List<DUMPDATA_SAP_ProductionTaskMaterialConfirm> ProductionTaskMaterialConfirm = new List<DUMPDATA_SAP_ProductionTaskMaterialConfirm>();
                for (int o = 0; o < 3; o++)
                {
                    for (int i = 0; i < orderID.Count(); i++)
                    {
                        filterOrderId = filterOrderId.Length > 0 ? filterOrderId + " or CPRODUCTION_ORDER_ID eq '" + orderID[i].ToString() + "'" : " CPRODUCTION_ORDER_ID eq '" + orderID[i].ToString() + "'";

                        if (filterOrderId.Length > 1500 || i == (orderID.Count() - 1))
                        {
                            string uri1 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZA4EDD76C93327D49039C04QueryResults?$select=CPL_IDENTIFIED_STOCK_ID,CPL_PRODUCT_ID,TPL_PRODUCT_ID,TOPERATION_TYPE,CPRODUCTION_LOT_ID,CPRODUCTION_ORDER_ID,CSTATUS,TSTATUS,CTASK_ID,KCPL_OPEN_QTY,KCPL_PLANNED_QTY,KCPL_TOT_CONF_QTY,CPT_RESOURCE_ID,TPT_RESOURCE_ID,TPL_OPEN_QTY_UOM,TPL_PLANNED_QTY_UOM,TPL_TOT_CONF_QTY_UOM&$top=500000&$format=json&$filter=({1}) and COPERATION_TYPE eq '{2}'", sapConnect.TanentId, filterOrderId, (o == 0 ? 10 : (o == 1 ? 1 : 8)));// and (CPL_PRODUCT_ID ne '')

                            var client1 = new RestClient(uri1);

                            client1.Timeout = -1;
                            var request1 = new RestRequest(Method.GET);
                            request1.AddHeader("Authorization", sapConnect.Authorization);
                            request1.AddHeader("Cookie", sapConnect.Cookie);
                            IRestResponse response1 = client1.Execute(request1);

                            if (response1.StatusCode == HttpStatusCode.OK)
                            {
                                string json1 = response1.Content;
                                //var ms1 = new MemoryStream(Encoding.UTF8.GetBytes(json1));
                                //var ser1 = new DataContractJsonSerializer(typeof(sapDataCenter_ProductionTaskMaterialConfirm.Rootobject));
                                //var p1 = (sapDataCenter_ProductionTaskMaterialConfirm.Rootobject)ser1.ReadObject(ms1);
                                var p1 = JsonConvert.DeserializeObject<sapDataCenter_ProductionTaskMaterialConfirm.Rootobject>(json1);

                                if (p1.d.results.Length > 0)
                                {
                                    foreach (var item in p1.d.results)
                                    {
                                        DUMPDATA_SAP_ProductionTaskMaterialConfirm x = new DUMPDATA_SAP_ProductionTaskMaterialConfirm();

                                        x.IdentifiedStockID = item.CPL_IDENTIFIED_STOCK_ID; // //Identified Stock ID ID
                                        x.InputProductID = item.CPL_PRODUCT_ID; // //Input Product ID
                                        x.ProductionLotID = Convert.ToInt64(item.CPRODUCTION_LOT_ID == null ? 0 : item.CPRODUCTION_LOT_ID); // //Production Lot ID ID
                                        x.ProductionOrderID = Convert.ToInt64(item.CPRODUCTION_ORDER_ID); // //Production Order ID ID
                                        x.StatusID = Convert.ToInt32(item.CSTATUS); // //Status ID
                                        x.TaskID = Convert.ToInt64(item.CTASK_ID); // //Task ID ID
                                        x.OpenQuantity = Convert.ToDecimal(item.KCPL_OPEN_QTY); // //Open Quantity
                                        x.PlannedQuantity = Convert.ToDecimal(item.KCPL_PLANNED_QTY); // //Planned Quantity
                                        x.TotalConfirmedQuantity = Convert.ToDecimal(item.KCPL_TOT_CONF_QTY); // //Total Confirmed Quantity
                                        x.OperationTypeText = item.TOPERATION_TYPE; // //Operation Type Text
                                        x.ResourceID = item.CPT_RESOURCE_ID;
                                        x.ResourceText = item.TPT_RESOURCE_ID;
                                        x.InputProductText = item.TPL_PRODUCT_ID; // //Input Product Text
                                        x.StatusText = item.TSTATUS; // //Status Text
                                        x.PlannedQuantityUom = (item.TPL_PLANNED_QTY_UOM == "Not Assigned" ? null : item.TPL_PLANNED_QTY_UOM);
                                        x.TotalConfirmedQuantityUom = (item.TPL_TOT_CONF_QTY_UOM == "Not Assigned" ? null : item.TPL_TOT_CONF_QTY_UOM);
                                        x.OpenQuantityUom = (item.TPL_OPEN_QTY_UOM == "Not Assigned" ? null : item.TPL_OPEN_QTY_UOM);
                                        x.DumpDateTime = now;
                                        ProductionTaskMaterialConfirm.Add(x);
                                    }

                                    filterOrderId = "";
                                }
                                else
                                {
                                    return null;
                                }
                            }
                            else
                            {
                                return null;
                            }
                        }
                    }
                }


                return ProductionTaskMaterialConfirm;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public List<DUMPDATA_SAP_ProductionTaskMaterialConfirm> Get_ProductionTaskMaterialConfirm_ByOperationType(string Tanent, int OperationType, List<Int64> orderID)
        {
            try
            {
                var sapConnect = SapAuth(Tanent);

                DateTime now = DateTime.Now;

                string filterOrderId = "";
                List<DUMPDATA_SAP_ProductionTaskMaterialConfirm> ProductionTaskMaterialConfirm = new List<DUMPDATA_SAP_ProductionTaskMaterialConfirm>();

                for (int i = 0; i < orderID.Count(); i++)
                {
                    filterOrderId = filterOrderId.Length > 0 ? filterOrderId + " or CPRODUCTION_ORDER_ID eq '" + orderID[i].ToString() + "'" : " CPRODUCTION_ORDER_ID eq '" + orderID[i].ToString() + "'";

                    if (filterOrderId.Length > 1500 || i == (orderID.Count() - 1))
                    {
                        string uri1 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZA4EDD76C93327D49039C04QueryResults?$select=CPL_PRODUCT_ID,TPL_PRODUCT_ID,CPRODUCTION_ORDER_ID,CTASK_ID,KCPL_OPEN_QTY,KCPL_PLANNED_QTY,KCPL_TOT_CONF_QTY&$top=500000&$format=json&$filter=({1}) and COPERATION_TYPE eq '{2}'", sapConnect.TanentId, filterOrderId, OperationType);// and (CPL_PRODUCT_ID ne '')

                        var client1 = new RestClient(uri1);

                        client1.Timeout = -1;
                        var request1 = new RestRequest(Method.GET);
                        request1.AddHeader("Authorization", sapConnect.Authorization);
                        request1.AddHeader("Cookie", sapConnect.Cookie);
                        IRestResponse response1 = client1.Execute(request1);

                        if (response1.StatusCode == HttpStatusCode.OK)
                        {
                            string json1 = response1.Content;
                            var ms1 = new MemoryStream(Encoding.UTF8.GetBytes(json1));
                            var ser1 = new DataContractJsonSerializer(typeof(sapDataCenter_ProductionTaskMaterialConfirm.Rootobject));
                            var p1 = (sapDataCenter_ProductionTaskMaterialConfirm.Rootobject)ser1.ReadObject(ms1);

                            if (p1.d.results.Length > 0)
                            {
                                foreach (var item in p1.d.results)
                                {
                                    DUMPDATA_SAP_ProductionTaskMaterialConfirm x = new DUMPDATA_SAP_ProductionTaskMaterialConfirm();

                                    x.ProductionOrderID = Convert.ToInt64(item.CPRODUCTION_ORDER_ID); // //Production Order ID ID
                                    x.TaskID = Convert.ToInt64(item.CTASK_ID); // //Task ID ID
                                    x.InputProductID = item.CPL_PRODUCT_ID; // //Input Product ID
                                    x.InputProductText = item.TPL_PRODUCT_ID; // //Input Product Text
                                    x.OpenQuantity = Convert.ToDecimal(item.KCPL_OPEN_QTY); // //Open Quantity
                                    x.PlannedQuantity = Convert.ToDecimal(item.KCPL_PLANNED_QTY); // //Planned Quantity
                                    x.TotalConfirmedQuantity = Convert.ToDecimal(item.KCPL_TOT_CONF_QTY); // //Total Confirmed Quantity
                                    ProductionTaskMaterialConfirm.Add(x);
                                }

                                filterOrderId = "";
                            }
                            else
                            {
                                return null;
                            }
                        }
                        else
                        {
                            return null;
                        }
                    }
                }

                return ProductionTaskMaterialConfirm;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        private DateTime ConvertDatetime(string xDatetime)
        {
            DateTime c = new DateTime();

            string[] strDatetime = xDatetime.Replace(" UTC+7", "").Split(" ");
            string[] strDate = strDatetime[0].Split(".");

            string cDatetime = strDate[2] + "-" + strDate[1] + "-" + strDate[0] + " " + strDatetime[1];

            c = Convert.ToDateTime(cDatetime);

            return c;
        }

        public List<clsProductionSpec> GetProductionSpec(string Tanent)
        {
            var sapConnect = SapAuth(Tanent);

            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/cust/v1/production_spec/ProductionSpec_ListRootCollection?$format=json&$expand=ProductionSpec_ListAttribute&$top=1000000", sapConnect.TanentId);
            var client = new RestClient(uri);

            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductionSpec.Rootobject));
                var p2 = (sapProductionSpec.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Length > 0)
                {
                    List<clsProductionSpec> spec = new List<clsProductionSpec>();

                    foreach (var root in p2.d.results)
                    {
                        foreach (var list_att in root.ProductionSpec_ListAttribute)
                        {
                            clsProductionSpec att = new clsProductionSpec();

                            att.SpecCode = root.prodspc_Code;
                            att.SpecName = root.prodspc_Name;
                            att.Remark = root.prodspc_Remark;
                            att.ValidfromDate = root.prodspc_ValidfromDate;
                            att.ValidToDate = root.prodspc_ValidToDate;
                            att.ActiveIndicator = root.prodspc_ActiveIndicator;

                            att.Code = list_att.attrib_Code;
                            att.Quantity = list_att.attrib_Quantity;
                            att.Value = list_att.attrib_Value;
                            att.Torrance = list_att.attrib_Torrance;
                            att.unitCode = list_att.unitCodeText;

                            spec.Add(att);
                        }
                    }

                    return spec;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public List<clsProductionSpecAssignment> GetProductionSpecAssignment(string Tanent)
        {
            var sapConnect = SapAuth(Tanent);

            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/cust/v1/production_order_spec/ProductionSpecAssignmentDocument_1RootCollection?$format=json&$select=ObjectID,ProductionModelID,VersionID&$top=1000000&$filter=startswith(ProductionModelID, '03')", sapConnect.TanentId);
            var client = new RestClient(uri);

            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductionSpecAssignment.Rootobject));
                var p2 = (sapProductionSpecAssignment.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Length > 0)
                {
                    List<clsProductionSpecAssignment> model = new List<clsProductionSpecAssignment>();

                    foreach (var item in p2.d.results)
                    {
                        clsProductionSpecAssignment mod = new clsProductionSpecAssignment();
                        mod.ID = item.ObjectID;
                        mod.ProductionModelID = item.ProductionModelID;
                        mod.VersionID = item.VersionID;

                        model.Add(mod);
                    }

                    return model;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public List<clsProductionSpecAssignment_Act> GetProductionSpecAssignment_Act(string Tanent)
        {
            var sapConnect = SapAuth(Tanent);

            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/cust/v1/production_order_spec/ProductionSpecAssignmentDocument_1ItemCollection?$format=json&$select=ObjectID,ParentObjectID,OperationID,ActivityID,Prodspc1_Code,Prodspc1_Name,Prodspc2_Code,Prodspc2_Name&$top=1000000", sapConnect.TanentId);
            var client = new RestClient(uri);

            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductionSpecAssignment_Act.Rootobject));
                var p2 = (sapProductionSpecAssignment_Act.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Length > 0)
                {
                    List<clsProductionSpecAssignment_Act> model_act = new List<clsProductionSpecAssignment_Act>();

                    foreach (var item in p2.d.results)
                    {
                        clsProductionSpecAssignment_Act act = new clsProductionSpecAssignment_Act();

                        act.ID = item.ObjectID;
                        act.ProductionSpecAssignmentID = item.ParentObjectID;
                        act.OperationID = item.OperationID;
                        act.ActivityID = item.ActivityID;
                        act.Prodspc1_Code = item.Prodspc1_Code;
                        act.Prodspc1_Name = item.Prodspc1_Name;
                        act.Prodspc2_Code = item.Prodspc2_Code;
                        act.Prodspc2_Name = item.Prodspc2_Name;

                        model_act.Add(act);
                    }

                    return model_act;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public List<clsProductionSpecAssignment_Item> GetProductionSpecAssignment_Item(string Tanent)
        {
            var sapConnect = SapAuth(Tanent);

            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/cust/v1/production_order_spec/ProductionSpecAssignmentDocument_1itmCollection?$format=json&$select=ObjectID,ParentObjectID,ColumnText,ItemGroupItemChangeState_InUseProdspc1_Code,ItemGroupItemChangeState_InUseProdspc2_Code,State_MaterialProductID,State_MaterialProductDescription,State_Quantity,unitCode&$top=1000000", sapConnect.TanentId);
            var client = new RestClient(uri);

            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductionSpecAssignment_Item.Rootobject));
                var p2 = (sapProductionSpecAssignment_Item.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Length > 0)
                {
                    List<clsProductionSpecAssignment_Item> model_item = new List<clsProductionSpecAssignment_Item>();

                    foreach (var item in p2.d.results)
                    {
                        clsProductionSpecAssignment_Item mitem = new clsProductionSpecAssignment_Item();

                        mitem.ID = item.ObjectID;
                        mitem.ProductionSpecAssignment_ActID = item.ParentObjectID;
                        mitem.ColumnText = item.ColumnText;
                        mitem.InUseProdspc1_Code = item.ItemGroupItemChangeState_InUseProdspc1_Code;
                        mitem.InUseProdspc2_Code = item.ItemGroupItemChangeState_InUseProdspc2_Code;
                        mitem.State_MaterialProductID = item.State_MaterialProductID;
                        mitem.State_MaterialProductDescription = item.State_MaterialProductDescription;
                        mitem.State_Quantity = item.State_Quantity;
                        mitem.unitCode = item.unitCode;

                        model_item.Add(mitem);
                    }

                    return model_item;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public List<clsPrepareSupplyConfirmMaterial> GetPrepareSupplyConfirmMaterial_FG(string Tanent, string Filter)
        {
            var sapConnect = SapAuth(Tanent);


            //fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
            //tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);

            //Filter = " (CDOC_INV_DATE ge datetime'" + fDate + "T00:00:00' and CDOC_INV_DATE le datetime'" + tDate + "T00:00:00')";

            List<clsPrepareSupplyConfirmMaterial> ppSupply = new List<clsPrepareSupplyConfirmMaterial>();

            string uri1 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZE3D50059AF5EA26D3A878EQueryResults?$select=CPL_PRODUCT_ID,TPL_PRODUCT_ID,COPERATION_TYPE,TOPERATION_TYPE,CPRODUCT_UUID,TPRODUCT_UUID,CPRODUCTION_ORDER_UUID,CPO_REQSTART_DATE,CPO_REQEND_DATE,CPO_STATUS,TPO_STATUS,CSTATUS,TSTATUS,CTASK_ID,KCPL_PLANNED_QTY,TPL_PLANNED_QTY_UOM,CPROD_CATG_UUID,TPROD_CATG_UUID&$format=json&$top=1000000&$filter={1}", sapConnect.TanentId, Filter);//,CPL_SRC_LOG_AREA_ID
            var client1 = new RestClient(uri1);

            client1.Timeout = -1;
            var request1 = new RestRequest(Method.GET);
            request1.AddHeader("Authorization", sapConnect.Authorization);
            request1.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response1 = client1.Execute(request1);

            if (response1.StatusCode == HttpStatusCode.OK)
            {
                string json = response1.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapPrepareSupplyConfirmMaterial.Rootobject));
                var p1 = (sapPrepareSupplyConfirmMaterial.Rootobject)ser.ReadObject(ms);

                if (p1.d.results.Length > 0)
                {
                    foreach (var item in p1.d.results.Where(x => x.KCPL_PLANNED_QTY != "0.00000000000000"))
                    {
                        clsPrepareSupplyConfirmMaterial x = new clsPrepareSupplyConfirmMaterial();

                        x.Id = (item.CPRODUCTION_ORDER_UUID + item.CPL_PRODUCT_ID);
                        x.ProductionOrderID = Convert.ToInt64(item.CPRODUCTION_ORDER_UUID);
                        x.ProductionOrderStatusID = Convert.ToInt32(item.CPO_STATUS);
                        x.ProductionOrderStatus = item.TPO_STATUS;
                        x.ProductionOrderRequestedStartDate = Convert.ToDateTime(item.CPO_REQSTART_DATE).Date;
                        x.ProductionOrderRequestedEndDate = Convert.ToDateTime(item.CPO_REQEND_DATE).Date;
                        x.ProductID = item.CPRODUCT_UUID;
                        x.ProductName = item.TPRODUCT_UUID;
                        x.TaskID = Convert.ToInt64(item.CTASK_ID);
                        x.StatusID = Convert.ToInt32(item.CSTATUS);
                        x.Status = item.TSTATUS;
                        x.OperationTypeID = Convert.ToInt32(item.COPERATION_TYPE);
                        x.OperationType = item.TOPERATION_TYPE;
                        x.InputProduct = item.CPL_PRODUCT_ID;
                        x.InputProductName = item.TPL_PRODUCT_ID;
                        x.InputProductType = item.CPROD_CATG_UUID.Substring(item.CPROD_CATG_UUID.Length - 1, 1);
                        x.InputProductCategoryID = item.CPROD_CATG_UUID;
                        x.InputProductCategoryName = item.TPROD_CATG_UUID.Replace("กลุ่มสินค้าที่เป็นวัตถุดิบ", "").Replace("กลุ่มวัตถุดิบที่", "").Replace(" - NON BOI", "").Replace(" - BOI", "");
                        x.Finished = Convert.ToBoolean(item.CPL_CONF_FINISHED);
                        x.SourceAreaID = item.CPL_SRC_LOG_AREA_ID;
                        x.IdentifiedStockID = item.CPL_IDENTIFIED_STOCK_ID;
                        x.PlannedQty = Convert.ToDecimal(item.KCPL_PLANNED_QTY);
                        x.PlannedUom = item.TPL_PLANNED_QTY_UOM;
                        x.ConfQty = Convert.ToDecimal(item.KCPL_TOT_CONF_QTY);
                        x.OpenQty = Convert.ToDecimal(item.KCPL_OPEN_QTY);

                        ppSupply.Add(x);
                    }

                    return ppSupply;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public List<clsPrepareSupplyConfirmMaterial> GetPrepareSupplyConfirmMaterial_CP(string Tanent, string Filter)
        {
            var sapConnect = SapAuth(Tanent);


            //fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
            //tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);

            //Filter = " (CDOC_INV_DATE ge datetime'" + fDate + "T00:00:00' and CDOC_INV_DATE le datetime'" + tDate + "T00:00:00')";

            List<clsPrepareSupplyConfirmMaterial> ppSupply = new List<clsPrepareSupplyConfirmMaterial>();

            string uri1 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZD181C89FAE10C6C828B739QueryResults?$select=CPL_PRODUCT_ID,TPL_PRODUCT_ID,COPERATION_TYPE,TOPERATION_TYPE,CPRODUCT_UUID,TPRODUCT_UUID,CPRODUCTION_ORDER_UUID,CPO_REQSTART_DATE,CPO_REQEND_DATE,CPO_STATUS,TPO_STATUS,CSTATUS,TSTATUS,CTASK_ID,KCPL_PLANNED_QTY,TPL_PLANNED_QTY_UOM,CPROD_CATG_UUID,TPROD_CATG_UUID&$format=json&$top=1000000&$filter={1}", sapConnect.TanentId, Filter);//,CPL_SRC_LOG_AREA_ID
            var client1 = new RestClient(uri1);

            client1.Timeout = -1;
            var request1 = new RestRequest(Method.GET);
            request1.AddHeader("Authorization", sapConnect.Authorization);
            request1.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response1 = client1.Execute(request1);

            if (response1.StatusCode == HttpStatusCode.OK)
            {
                string json = response1.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapPrepareSupplyConfirmMaterial.Rootobject));
                var p1 = (sapPrepareSupplyConfirmMaterial.Rootobject)ser.ReadObject(ms);

                if (p1.d.results.Length > 0)
                {
                    foreach (var item in p1.d.results.Where(x => x.KCPL_PLANNED_QTY != "0.00000000000000"))
                    {
                        clsPrepareSupplyConfirmMaterial x = new clsPrepareSupplyConfirmMaterial();

                        x.Id = (item.CPRODUCTION_ORDER_UUID + item.CPL_PRODUCT_ID);
                        x.ProductionOrderID = Convert.ToInt64(item.CPRODUCTION_ORDER_UUID);
                        x.ProductionOrderStatusID = Convert.ToInt32(item.CPO_STATUS);
                        x.ProductionOrderStatus = item.TPO_STATUS;
                        x.ProductionOrderRequestedStartDate = Convert.ToDateTime(item.CPO_REQSTART_DATE).Date;
                        x.ProductionOrderRequestedEndDate = Convert.ToDateTime(item.CPO_REQEND_DATE).Date;
                        x.ProductID = item.CPRODUCT_UUID;
                        x.ProductName = item.TPRODUCT_UUID;
                        x.TaskID = Convert.ToInt64(item.CTASK_ID);
                        x.StatusID = Convert.ToInt32(item.CSTATUS);
                        x.Status = item.TSTATUS;
                        x.OperationTypeID = Convert.ToInt32(item.COPERATION_TYPE);
                        x.OperationType = item.TOPERATION_TYPE;
                        x.InputProduct = item.CPL_PRODUCT_ID;
                        x.InputProductName = item.TPL_PRODUCT_ID;
                        x.InputProductType = item.CPROD_CATG_UUID.Substring(item.CPROD_CATG_UUID.Length - 1, 1);
                        x.InputProductCategoryID = item.CPROD_CATG_UUID;
                        x.InputProductCategoryName = item.TPROD_CATG_UUID.Replace("กลุ่มสินค้าที่เป็นวัตถุดิบ", "").Replace("กลุ่มวัตถุดิบที่", "").Replace(" - NON BOI", "").Replace(" - BOI", "");
                        x.Finished = Convert.ToBoolean(item.CPL_CONF_FINISHED);
                        x.SourceAreaID = item.CPL_SRC_LOG_AREA_ID;
                        x.IdentifiedStockID = item.CPL_IDENTIFIED_STOCK_ID;
                        x.PlannedQty = Convert.ToDecimal(item.KCPL_PLANNED_QTY);
                        x.PlannedUom = item.TPL_PLANNED_QTY_UOM;
                        x.ConfQty = Convert.ToDecimal(item.KCPL_TOT_CONF_QTY);
                        x.OpenQty = Convert.ToDecimal(item.KCPL_OPEN_QTY);

                        ppSupply.Add(x);
                    }

                    return ppSupply;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public List<clsStockOverview> StockOverview(string Tanent, string Filter)
        {
            var sapConnect = SapAuth(Tanent);
            //string uri = string.Format("https://my{0}.businessbydesign.cloud.sap/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ31428021ED4BE5691BEEBDQueryResults?$select=CISTOCK_UUID,CLOG_AREA_UUID,CMATERIAL_UUID,TMATERIAL_UUID,TON_HAND_STOCK_UOM,CPROD_CAT_UUID,TPROD_CAT_UUID,KCON_HAND_STOCK&$top=100000&$format=json&$filter={1}", sapConnect.TanentId, Filter);
            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ31428021ED4BE5691BEEBDQueryResults?$select=CISTOCK_UUID,CLOG_AREA_UUID,CMATERIAL_UUID,TMATERIAL_UUID,TON_HAND_STOCK_UOM,CPROD_CAT_UUID,TPROD_CAT_UUID,KCON_HAND_STOCK&$top=100000&$format=json&$filter={1}", sapConnect.TanentId, Filter);
            var client = new RestClient(uri);

            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapStockOverview.Rootobject));
                var p2 = (sapStockOverview.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Length > 0)
                {
                    List<clsStockOverview> listStock = new List<clsStockOverview>();

                    foreach (var item in p2.d.results.OrderBy(x => x.CMATERIAL_UUID).ThenBy(x => x.CISTOCK_UUID))
                    {
                        clsStockOverview stock = new clsStockOverview();

                        stock.MaterialID = item.CMATERIAL_UUID;
                        stock.MaterialName = item.TMATERIAL_UUID;
                        stock.CategoryID = item.CPROD_CAT_UUID;
                        stock.CategoryName = item.TPROD_CAT_UUID.Replace("กลุ่มสินค้าที่เป็นวัตถุดิบ", "").Replace("กลุ่มวัตถุดิบที่", "").Replace(" - NON BOI", "").Replace(" - BOI", "");
                        stock.IdentifiedStockD = item.CISTOCK_UUID.Replace(item.CMATERIAL_UUID + "/", "");
                        stock.LogisticsAreaID = item.CLOG_AREA_UUID.Replace("TLP1-FG/", "").Replace("TLP1-RM/", "");
                        stock.OnHand = Convert.ToDecimal(item.KCON_HAND_STOCK);
                        stock.OnHand_Uom = item.TON_HAND_STOCK_UOM;

                        listStock.Add(stock);
                    }

                    return listStock;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public List<clsStockOverview> StockOverviewByMat(string Tanent, string Filter)
        {
            var sapConnect = SapAuth(Tanent);
            //
            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ31428021ED4BE5691BEEBDQueryResults?$select=CMATERIAL_UUID,KCON_HAND_STOCK&$top=100000&$format=json&$filter={1} and (CPROD_CAT_UUID eq 'RM-01-B' or CPROD_CAT_UUID eq 'RM-01-N' or CPROD_CAT_UUID eq 'RM-02-B' or CPROD_CAT_UUID eq 'RM-02-N' or CPROD_CAT_UUID eq 'RM-03-B' or CPROD_CAT_UUID eq 'RM-03-N' or CPROD_CAT_UUID eq 'RM-04-B' or CPROD_CAT_UUID eq 'RM-04-N' or CPROD_CAT_UUID eq 'RM-05-B' or CPROD_CAT_UUID eq 'RM-05-N' or CPROD_CAT_UUID eq 'RM-06-B' or CPROD_CAT_UUID eq 'RM-06-N' or CPROD_CAT_UUID eq 'RM-07-B' or CPROD_CAT_UUID eq 'RM-07-N' or CPROD_CAT_UUID eq 'RM-08-B' or CPROD_CAT_UUID eq 'RM-08-N' or CPROD_CAT_UUID eq 'RM-09-B' or CPROD_CAT_UUID eq 'RM-09-N' or CPROD_CAT_UUID eq 'RM-10-B' or CPROD_CAT_UUID eq 'RM-10-N' or CPROD_CAT_UUID eq 'RM-11-B' or CPROD_CAT_UUID eq 'RM-11-N' or CPROD_CAT_UUID eq 'RM-12-B' or CPROD_CAT_UUID eq 'RM-12-N' or CPROD_CAT_UUID eq 'RM-13-B' or CPROD_CAT_UUID eq 'RM-13-N' or CPROD_CAT_UUID eq 'RM-14-B' or CPROD_CAT_UUID eq 'RM-14-N' or CPROD_CAT_UUID eq 'RM-15-B' or CPROD_CAT_UUID eq 'RM-15-N' or CPROD_CAT_UUID eq 'RM-16-B' or CPROD_CAT_UUID eq 'RM-16-N' or CPROD_CAT_UUID eq 'RM-17-B' or CPROD_CAT_UUID eq 'RM-17-N' or CPROD_CAT_UUID eq 'RM-18-B' or CPROD_CAT_UUID eq 'RM-18-N' or CPROD_CAT_UUID eq 'RM-19-B' or CPROD_CAT_UUID eq 'RM-19-N' or CPROD_CAT_UUID eq 'RM-20-B' or CPROD_CAT_UUID eq 'RM-20-N' or CPROD_CAT_UUID eq 'RM-21-B' or CPROD_CAT_UUID eq 'RM-21-N' or CPROD_CAT_UUID eq 'RM-22-B' or CPROD_CAT_UUID eq 'RM-22-N' or CPROD_CAT_UUID eq 'RM-23-B' or CPROD_CAT_UUID eq 'RM-23-N' or CPROD_CAT_UUID eq 'RM-24-B' or CPROD_CAT_UUID eq 'RM-24-N' or CPROD_CAT_UUID eq 'RM-25-B' or CPROD_CAT_UUID eq 'RM-25-N' or CPROD_CAT_UUID eq 'RM-26-B' or CPROD_CAT_UUID eq 'RM-26-N' or CPROD_CAT_UUID eq 'RM-27-B' or CPROD_CAT_UUID eq 'RM-27-N' or CPROD_CAT_UUID eq 'RM-28-B' or CPROD_CAT_UUID eq 'RM-28-N' or CPROD_CAT_UUID eq 'RM-29-B' or CPROD_CAT_UUID eq 'RM-29-N' or CPROD_CAT_UUID eq 'RM-30-B' or CPROD_CAT_UUID eq 'RM-30-N' or CPROD_CAT_UUID eq 'RM-31-B' or CPROD_CAT_UUID eq 'RM-31-N' or CPROD_CAT_UUID eq 'RM-32-B' or CPROD_CAT_UUID eq 'RM-32-N' or CPROD_CAT_UUID eq 'RM-33-B' or CPROD_CAT_UUID eq 'RM-33-N' or CPROD_CAT_UUID eq 'RM-34-B' or CPROD_CAT_UUID eq 'RM-34-N' or CPROD_CAT_UUID eq 'RM-35-B' or CPROD_CAT_UUID eq 'RM-35-N')", sapConnect.TanentId, Filter);
            var client = new RestClient(uri);

            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapStockOverview.Rootobject));
                var p2 = (sapStockOverview.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Length > 0)
                {
                    List<clsStockOverview> listStock = new List<clsStockOverview>();

                    foreach (var item in p2.d.results.OrderBy(x => x.CMATERIAL_UUID).ThenBy(x => x.CISTOCK_UUID))
                    {
                        clsStockOverview stock = new clsStockOverview();

                        stock.MaterialID = item.CMATERIAL_UUID;
                        stock.OnHand = Convert.ToDecimal(item.KCON_HAND_STOCK);

                        listStock.Add(stock);
                    }

                    return listStock;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public List<clsStockOverview> StockOverviewSumMaterialID(string Tanent, string Filter)
        {
            var sapConnect = SapAuth(Tanent);
            //
            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ31428021ED4BE5691BEEBDQueryResults?$select=CIML_UUID,CLOG_AREA_UUID,CMATERIAL_UUID,TMATERIAL_UUID,TON_HAND_STOCK_UOM,CPROD_CAT_UUID,TPROD_CAT_UUID,KCON_HAND_STOCK&$top=100000&$format=json&$filter={1}", sapConnect.TanentId, Filter);
            var client = new RestClient(uri);

            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapStockOverview.Rootobject));
                var p2 = (sapStockOverview.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Length > 0)
                {
                    List<clsStockOverview> listStock = new List<clsStockOverview>();

                    foreach (var item in p2.d.results.OrderBy(x => x.CMATERIAL_UUID).ThenBy(x => x.CISTOCK_UUID))
                    {
                        clsStockOverview stock = new clsStockOverview();

                        stock.MaterialID = item.CMATERIAL_UUID;
                        stock.MaterialName = item.TMATERIAL_UUID;
                        stock.CategoryID = item.CPROD_CAT_UUID;
                        stock.CategoryName = item.TPROD_CAT_UUID.Replace("กลุ่มสินค้าที่เป็นวัตถุดิบ", "").Replace("กลุ่มวัตถุดิบที่", "").Replace(" - NON BOI", "").Replace(" - BOI", "");
                        stock.LogisticsAreaID = item.CLOG_AREA_UUID.Replace("TLP1-FG/", "").Replace("TLP1-RM/", "");
                        stock.StorageLocationID = item.CIML_UUID;
                        stock.OnHand = Convert.ToDecimal(item.KCON_HAND_STOCK);
                        stock.OnHand_Uom = item.TON_HAND_STOCK_UOM;

                        listStock.Add(stock);
                    }

                    return listStock;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public List<DUMPDATA_SAP_ProductionConfirmFg_To_WH06> ProductionConfirmFg_To_WH06_ByConfrimID(string Tanent, Int64 confrimID)
        {

            var sapConnect = SapAuth(Tanent);

            string uri = "";

            uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZFE9E7B27B3E5B424099565QueryResults?$format=json&$select=Cs1ANs09EEDBA7B562989,CTA_DATE,CCONF_ID,CLOG_CONF_TYPE,TLOG_CONF_TYPE,CCR_DATE_TIME,CISTOCK_UUID,CLOG_AREA_UUID,CCATCP_UUID,TCATCP_UUID,CMATERIAL_UUID,TMATERIAL_UUID,CREF_ID,CCANC_STATUS,TCANC_STATUS,CCANC_ID,CPROD_TASK_ID,KCCONF_QUAN,KCSCRAP_QUAN,KCINV_QUAN_NEG,KCINV_QUAN_NORM,KCINV_QUAN_POS&$filter=CCONF_ID eq '{1}'", sapConnect.TanentId, confrimID);


            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductionConfirmFgToWH06.Rootobject));
                var p2 = (sapProductionConfirmFgToWH06.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    List<DUMPDATA_SAP_ProductionConfirmFg_To_WH06> listDUMPDATA_SAP_ProductionConfirmFg_To_WH06 = new List<DUMPDATA_SAP_ProductionConfirmFg_To_WH06>();
                    foreach (var item in p2.d.results)
                    {
                        DUMPDATA_SAP_ProductionConfirmFg_To_WH06 x = new DUMPDATA_SAP_ProductionConfirmFg_To_WH06();

                        x.ConfID = Convert.ToInt64(item.CCONF_ID);
                        x.ConfTypeID = Convert.ToInt32(item.CLOG_CONF_TYPE);
                        x.ConfTypeText = item.TLOG_CONF_TYPE;
                        x.ReversalStatusID = Convert.ToInt32(item.CCANC_STATUS);
                        x.ReversalStatusText = item.TCANC_STATUS;
                        x.ReversedConfirmationID = (item.CCANC_ID == "" ? null : Convert.ToInt64(item.CCANC_ID));
                        x.CreatedOn = item.CCR_DATE_TIME;
                        x.ActualExecutionOnDate = item.CTA_DATE;
                        x.SapProductionOrder = item.CREF_ID;
                        x.AxOrderNo = item.Cs1ANs09EEDBA7B562989;
                        x.TaskID = Convert.ToInt64(item.CPROD_TASK_ID);
                        x.ProductID = item.CMATERIAL_UUID;
                        x.ProductText = item.TMATERIAL_UUID;
                        x.ProductCategoryID = item.CCATCP_UUID;
                        x.ProductCategoryText = item.TCATCP_UUID;
                        x.LogisticsAreaID = item.CLOG_AREA_UUID.Replace("TLP1-FG/", "");
                        x.IdentifiedStockID = item.CISTOCK_UUID.Replace(item.CMATERIAL_UUID + "/", "");
                        x.ConfirmedScrapQty = Convert.ToDecimal(item.KCSCRAP_QUAN);
                        x.ConfirmedQty = Convert.ToDecimal(item.KCCONF_QUAN);
                        x.IncreasingQty = Convert.ToDecimal(item.KCINV_QUAN_POS);
                        x.DecreasingQty = Convert.ToDecimal(item.KCINV_QUAN_NEG);
                        x.EffectiveQty = Convert.ToDecimal(item.KCINV_QUAN_NORM);

                        listDUMPDATA_SAP_ProductionConfirmFg_To_WH06.Add(x);
                    }

                    return listDUMPDATA_SAP_ProductionConfirmFg_To_WH06;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public List<clsBalanceStockFG> BalanceStockFG(string Tanent)
        {

            var sapConnect = SapAuth(Tanent);

            string uri = "";

            uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZC359F729F8D7AAA87F08D6QueryResults?$select=CMATR_UUID,TMATR_UUID,TPROD_CATG_UUID,Cs1ANsBA70041D0C844B6,Ts1ANsD02695D7EAE84ED,KCON_HAND_STOCK,KCOPEN_QUANTITY_CONTENT&$top=100000&$format=json", sapConnect.TanentId);


            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapBalanceStockFG.Rootobject));
                var p2 = (sapBalanceStockFG.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    List<clsBalanceStockFG> listBalanceStockFG = new List<clsBalanceStockFG>();
                    foreach (var item in p2.d.results)
                    {
                        clsBalanceStockFG x = new clsBalanceStockFG();

                        x.ProductID = item.CMATR_UUID;
                        x.ProductName = item.TMATR_UUID;
                        x.ProductCategory = item.TPROD_CATG_UUID;
                        x.Model = (item.Ts1ANsD02695D7EAE84ED == "Not Assigned" ? "" : item.Ts1ANsD02695D7EAE84ED);
                        x.OpenOrder = Convert.ToDecimal(item.KCOPEN_QUANTITY_CONTENT);
                        //x.Outsource = 0;
                        //x.Outsource_NG = 0;
                        //x.TLP_Weight = 0;
                        //x.TLP_Floor3 = 0;
                        //x.InLine = 0;
                        x.StockOnhand = Convert.ToDecimal(item.KCON_HAND_STOCK);

                        listBalanceStockFG.Add(x);
                    }

                    return listBalanceStockFG;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public List<clsCustomerDemand_Remain> CustomerDemand_Remain(string Tanent)
        {

            var sapConnect = SapAuth(Tanent);

            string uri = "";

            uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ7E6D29F96E95997EFB14BCQueryResults?$select=CPRODUCT,KCZF7E9EBFEA64F62FB8537E6&$top=100000&$format=json", sapConnect.TanentId);


            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapCustomerDemand_Remain.Rootobject));
                var p2 = (sapCustomerDemand_Remain.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    List<clsCustomerDemand_Remain> listCustomerDemand_Remain = new List<clsCustomerDemand_Remain>();
                    foreach (var item in p2.d.results)
                    {
                        clsCustomerDemand_Remain x = new clsCustomerDemand_Remain();

                        x.ProductID = item.CPRODUCT;
                        x.DemandRemain = Convert.ToDecimal(item.KCZF7E9EBFEA64F62FB8537E6);

                        listCustomerDemand_Remain.Add(x);
                    }

                    return listCustomerDemand_Remain;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public List<clsProductionOrder> ProductionOrderRemain_SM(string Tanent)
        {
            var sapConnect = SapAuth(Tanent);

            string uri = "";

            uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZC06F52F6783D236FF96589QueryResults?$select=CMATERIAL_ID,KCOPEN_QUANTITY_CONTENT&$filter=(CPRODUCTION_ORDER_STATUS eq '1' or CPRODUCTION_ORDER_STATUS eq '' or CPRODUCTION_ORDER_STATUS eq '2' or CPRODUCTION_ORDER_STATUS eq '3')&$top=100000&$format=json", sapConnect.TanentId);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductionOrder.Rootobject));
                var p2 = (sapProductionOrder.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    List<clsProductionOrder> listProductionOrder = new List<clsProductionOrder>();
                    foreach (var item in p2.d.results)
                    {
                        clsProductionOrder x = new clsProductionOrder();

                        x.ProductID = item.CMATERIAL_ID;
                        x.Open = Convert.ToDecimal(item.KCOPEN_QUANTITY_CONTENT);

                        listProductionOrder.Add(x);
                    }

                    return listProductionOrder;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public List<DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RM> PurchaseOrderRemain_RM(string Tanent)
        {
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");
            var sapConnect = SapAuth(Tanent);

            string uri = "";

            uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZE535C80D39DF405B6634C0QueryResults?$select=CITM_DLV_STDT,CITM_LAST_CHANGE_DATETIME,TPRD_CATEGORY,CPRD_UUID,TPRD_UUID,CCREATION_DATE,CPO_ID,CITM_ID,TQUANTITY_UNIT,CSELLER,TSELLER,KCDLVD_QTY,KCQUANTITY,KCZBF49E591E41450D9627C1F&$top=100000&$format=json", sapConnect.TanentId);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            DateTime now = DateTime.Now;

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapPurchaseOrderLineStatusNotFinishRemain_RM.Rootobject));
                var p2 = (sapPurchaseOrderLineStatusNotFinishRemain_RM.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    List<DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RM> listPurchaseOrder = new List<DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RM>();
                    foreach (var item in p2.d.results.Where(x => Convert.ToDecimal(x.KCZBF49E591E41450D9627C1F) > 0))
                    {
                        DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RM x = new DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RM();

                        x.SupplierID = item.CSELLER;
                        x.SupplierName = item.TSELLER;
                        x.PurchaseOrderID = item.CPO_ID;
                        x.PurchaseOrderItem = Convert.ToInt32(item.CITM_ID);
                        x.PurchaseOrderCreateDate = Convert.ToDateTime(item.CCREATION_DATE);
                        x.PurchaseOrderDueDate = Convert.ToDateTime(item.CITM_DLV_STDT);

                        List<string> LastChangeList = item.CITM_LAST_CHANGE_DATETIME.Replace(" UTC+7", "").Replace(" ", ".").Replace(":", ".").Split('.').ToList();
                        DateTime LastChange = new DateTime(Convert.ToInt32(LastChangeList[2]), Convert.ToInt32(LastChangeList[1]), Convert.ToInt32(LastChangeList[0]), Convert.ToInt32(LastChangeList[3]), Convert.ToInt32(LastChangeList[4]), Convert.ToInt32(LastChangeList[5]));

                        x.PurchaseOrderItemLastChange = LastChange;
                        x.ProductID = item.CPRD_UUID;
                        x.ProductName = item.TPRD_UUID;
                        x.CategoryName = item.TPRD_CATEGORY.Replace("กลุ่มสินค้าที่เป็นวัตถุดิบ ", "").Replace("กลุ่มวัตถุดิบที่ลูกค้า ", "").Replace("กลุ่มวัตถุดิบทางอ้อม ", "")
                                                           .Replace(" - NON BOI", "").Replace(" - BOI", "");
                        x.OrderPlan = Convert.ToDecimal(item.KCQUANTITY);
                        x.OrderDelivered = Convert.ToDecimal(item.KCDLVD_QTY);
                        x.OrderRemain = Convert.ToDecimal(item.KCZBF49E591E41450D9627C1F);
                        x.Unit = item.TQUANTITY_UNIT;
                        x.LastDumpUpdate = now;

                        listPurchaseOrder.Add(x);
                    }

                    return listPurchaseOrder;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        //public List<DUMPDATA_SAP_TmpInboundForCal> Inbound_RM(string Tanent,DateTime currentDate)
        //{
        //    System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");
        //    var sapConnect = SapAuth(Tanent);

        //    string uri = "";

        //    string date = currentDate.ToString("yyyy-MM-dd");            

        //    uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPSCMCIDB03_Q0001QueryResults?$select=CDELIVERY_DATE,CDELIVERY_UUID,CREF_PO_UUID,CREF_PO_ITEM_UUID,KCDELIVERED_QUANTITY&$filter=(CDELIVERY_DATE eq datetime'{1}T00:00:00')&$top=10000&$format=json", sapConnect.TanentId, date);

        //    var client = new RestClient(uri);
        //    client.Timeout = -1;
        //    var request = new RestRequest(Method.GET);
        //    request.AddHeader("Content-Type", "application/json");
        //    request.AddHeader("Accept", "application/json");
        //    request.AddHeader("x-csrf-token", "fetch");
        //    request.AddHeader("Authorization", sapConnect.Authorization);
        //    request.AddHeader("Cookie", sapConnect.Cookie);
        //    IRestResponse response = client.Execute(request);


        //    if (response.StatusCode == HttpStatusCode.OK)
        //    {
        //        string json = response.Content;
        //        var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
        //        var ser = new DataContractJsonSerializer(typeof(sapInboundDelivery.Rootobject));
        //        var p2 = (sapInboundDelivery.Rootobject)ser.ReadObject(ms);

        //        if (p2.d.results.Count() > 0)
        //        {
        //            List<DUMPDATA_SAP_TmpInboundForCal> listInbound = new List<DUMPDATA_SAP_TmpInboundForCal>();
        //            foreach (var item in p2.d.results)
        //            {
        //                DUMPDATA_SAP_TmpInboundForCal x = new DUMPDATA_SAP_TmpInboundForCal();

        //                x.DeliveryDate = item.CDELIVERY_DATE;
        //                x.InboundDeliveryID = item.CDELIVERY_UUID;
        //                x.PurchaseOrderID = item.CREF_PO_UUID;
        //                x.PurchaseOrderItem = Convert.ToInt32(item.CREF_PO_ITEM_UUID);
        //                x.DeliveredQty = Convert.ToDecimal(item.KCDELIVERED_QUANTITY);

        //                listInbound.Add(x);
        //            }

        //            return listInbound;
        //        }
        //        else
        //        {
        //            return null;
        //        }
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}
        public List<DUMPDATA_SAP_TmpInboundForCal> InboundForCal(string Tanent, DateTime currentDate)
        {
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");
            var sapConnect = SapAuth(Tanent);

            string uri = "";

            string nowDate = currentDate.ToString("yyyy-MM-dd");

            List<ProductCatagory> ProductCatagory = Static_ProductCatagory();
            string strProductCatagory = "";
            foreach (var item in ProductCatagory.Where(x => x.ProductCategoryID.Contains("RM-")))
            {
                if (strProductCatagory != "")
                {
                    strProductCatagory = strProductCatagory + " or ";
                }
                strProductCatagory = strProductCatagory + "CPRODUCT_CATEGORY eq '" + item.ProductCategoryID + "'";
            }

            uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPSCMCIDB03_Q0001QueryResults?$select=CDELIVERY_DATE,CDELIVERY_UUID,CREF_PO_UUID,CREF_PO_ITEM_UUID,KCDELIVERED_QUANTITY&$filter=(CDELIVERY_DATE eq datetime'{1}T00:00:00') and (CPROC_TYPE_CD eq 'SD') and (CITEM_CANCELLATION_STATUS eq '1') and (CRELEASE_STATUS eq '3') and ({2})&$top=100000&$format=json", sapConnect.TanentId, nowDate, strProductCatagory);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapTmpInboundForCal.Rootobject));
                var p2 = (sapTmpInboundForCal.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    List<DUMPDATA_SAP_TmpInboundForCal> listInboundForCal = new List<DUMPDATA_SAP_TmpInboundForCal>();
                    foreach (var item in p2.d.results)
                    {
                        DUMPDATA_SAP_TmpInboundForCal x = new DUMPDATA_SAP_TmpInboundForCal();
                        x.DeliveryDate = item.CDELIVERY_DATE;
                        x.InboundDeliveryID = item.CDELIVERY_UUID;
                        x.PurchaseOrderID = item.CREF_PO_UUID;
                        x.PurchaseOrderItem = Convert.ToInt32(item.CREF_PO_ITEM_UUID);
                        x.DeliveredQty = Convert.ToDecimal(item.KCDELIVERED_QUANTITY);
                        listInboundForCal.Add(x);
                    }
                    return listInboundForCal;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        //public List<clsCrimping2_OutPut> DashBoard_Crimping1(string Tanent,bool Spec ,int Plan)
        //{
        //    var sapConnect = SapAuth(Tanent);

        //    string uri = "";

        //    uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZC06F52F6783D236FF96589QueryResults?$select=CREQUIRED_DATE_YEAR_MONTH,CREQUIRED_DATE,KCFULFILLED_QUANTITY_CONTENT,KCOPEN_QUANTITY_CONTENT,KCPLANNED_QUANTITY_CONTENT&$format=json&$filter=(COPERATION_TYPE eq '8')", sapConnect.TanentId);

        //    var client = new RestClient(uri);
        //    client.Timeout = -1;
        //    var request = new RestRequest(Method.GET);
        //    request.AddHeader("Content-Type", "application/json");
        //    request.AddHeader("Accept", "application/json");
        //    request.AddHeader("x-csrf-token", "fetch");
        //    request.AddHeader("Authorization", sapConnect.Authorization);
        //    request.AddHeader("Cookie", sapConnect.Cookie);
        //    IRestResponse response = client.Execute(request);

        //    if (response.StatusCode == HttpStatusCode.OK)
        //    {
        //        string json = response.Content;
        //        var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
        //        var ser = new DataContractJsonSerializer(typeof(sapCrimping2_OutPut.Rootobject));
        //        var p2 = (sapCrimping2_OutPut.Rootobject)ser.ReadObject(ms);

        //        if (p2.d.results.Count() > 0)
        //        {
        //            List<clsCrimping2_OutPut> listCrimping2_OutPut10Days = new List<clsCrimping2_OutPut>();
        //            foreach (var item in p2.d.results)
        //            {
        //                clsCrimping2_OutPut x = new clsCrimping2_OutPut();

        //                x.OutPutDate = item.CBT_DATE;
        //                x.ConfirmQty = Convert.ToInt32(item.KCCONF_QUAN);

        //                listCrimping2_OutPut10Days.Add(x);
        //            }

        //            return listCrimping2_OutPut10Days;
        //        }
        //        else
        //        {
        //            return null;
        //        }
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}
        public List<clsProduction_OutPut> DashBoard_ProductionOutput(string Tanent, string AccountID, string ProductCat, string Filter)
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            string uri = "";

            string reportID = "";
            if (ProductCat == "FG")
            {
                reportID = "Z4C55C18695858BD7F41076";
            }
            else if (ProductCat == "SM")
            {
                reportID = "ZC8EC10C00BF1ADB49B1704";
            }
            else
            {
                return null;
            }

            uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RP{1}QueryResults?$select=CBT_DATE_TIME,CBT_DATE,CMATERIAL_UUID,TMATERIAL_UUID,KCCONF_QUAN&$format=json&$top=100000&$filter={2}", sapConnect.TanentId, reportID, Filter);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProduction_OutPut.Rootobject));
                var p2 = (sapProduction_OutPut.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    List<clsProduction_OutPut> listOutPut = new List<clsProduction_OutPut>();
                    if (AccountID == "ALL")
                    {
                        foreach (var item in p2.d.results)
                        {
                            clsProduction_OutPut x = new clsProduction_OutPut();
                            x.AccountID = item.CMATERIAL_UUID.Substring(6, 6);
                            x.OutPutDate = item.CBT_DATE_TIME.Substring(0, 10);
                            x.OutPutDateTime = item.CBT_DATE_TIME.Substring(0, 19);
                            x.OutPutDateTime2 = new DateTime(Convert.ToInt32(item.CBT_DATE_TIME.Substring(6, 4)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(3, 2)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(0, 2)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(11, 2)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(14, 2)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(17, 2)));
                            x.ProductID = item.CMATERIAL_UUID;
                            x.ProductText = item.TMATERIAL_UUID;
                            x.ConfirmQty = Convert.ToDecimal(item.KCCONF_QUAN);

                            listOutPut.Add(x);
                        }
                    }
                    else
                    {
                        foreach (var item in p2.d.results.Where(x => x.CMATERIAL_UUID.Substring(6, 6) == AccountID))
                        {
                            clsProduction_OutPut x = new clsProduction_OutPut();
                            x.AccountID = item.CMATERIAL_UUID.Substring(6, 6);
                            x.OutPutDate = item.CBT_DATE_TIME.Substring(0, 10);
                            x.OutPutDateTime = item.CBT_DATE_TIME.Substring(0, 19);
                            x.OutPutDateTime2 = new DateTime(Convert.ToInt32(item.CBT_DATE_TIME.Substring(6, 4)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(3, 2)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(0, 2)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(11, 2)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(14, 2)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(17, 2)));
                            x.ProductID = item.CMATERIAL_UUID;
                            x.ProductText = item.TMATERIAL_UUID;
                            x.ConfirmQty = Convert.ToDecimal(item.KCCONF_QUAN);

                            listOutPut.Add(x);
                        }
                    }
                    return listOutPut;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public List<clsProduction_OutPut> DashBoard_ProductionOutput_FG_ByLine(string Tanent, string Filter)
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            string uri = "";
            uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ4C55C18695858BD7F41076QueryResults?$select=CCONF_ID,CBT_DATE_TIME,CBT_DATE,CMATERIAL_UUID,TMATERIAL_UUID,KCCONF_QUAN&$format=json&$top=100000&$filter={1}", sapConnect.TanentId, Filter);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProduction_OutPut.Rootobject));
                var p2 = (sapProduction_OutPut.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    List<clsProduction_OutPut> listOutPut = new List<clsProduction_OutPut>();
                    foreach (var item in p2.d.results)
                    {
                        clsProduction_OutPut x = new clsProduction_OutPut();
                        x.ConfID = Convert.ToInt64(item.CCONF_ID);
                        x.AccountID = item.CMATERIAL_UUID.Substring(6, 6);
                        x.OutPutDate = item.CBT_DATE_TIME.Substring(0, 10);
                        x.OutPutDateTime = item.CBT_DATE_TIME.Substring(0, 19);
                        x.OutPutDateTime2 = new DateTime(Convert.ToInt32(item.CBT_DATE_TIME.Substring(6, 4)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(3, 2)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(0, 2)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(11, 2)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(14, 2)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(17, 2)));
                        x.ProductID = item.CMATERIAL_UUID;
                        x.ProductText = item.TMATERIAL_UUID;
                        x.ConfirmQty = Convert.ToDecimal(item.KCCONF_QUAN);

                        listOutPut.Add(x);
                    }

                    return listOutPut;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public List<clsProduction_OutPut> DashBoard_ProductionOutputWorkTime(string Tanent, string ProductCat, string Filter)
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            string uri = "";

            string reportID = "";
            if (ProductCat == "FG")
            {
                reportID = "Z6BD1C1B93558482C09F007";
            }
            else if (ProductCat == "SM")
            {
                reportID = "ZA0C34A308B5045B0AE6AC4";
            }
            else
            {
                return null;
            }

            uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RP{1}QueryResults?$select=CBT_DATE_TIME,CBT_DATE,CCONF_ID,COPERATION_ID,CMATERIAL_UUID,TMATERIAL_UUID,CREF_ID,KCCONF_QUAN,KCZCED1FC2320F4273ECF89F1,KCZA952DDB10001503A663C2A&$top=1000000&$format=json&$filter={2}", sapConnect.TanentId, reportID, Filter);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProduction_OutPut.Rootobject));
                var p2 = (sapProduction_OutPut.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    List<clsProduction_OutPut> listOutPut = new List<clsProduction_OutPut>();

                    foreach (var item in p2.d.results.Where(x => x.COPERATION_ID != "5000" && x.COPERATION_ID != "5500"))
                    {
                        clsProduction_OutPut x = new clsProduction_OutPut();

                        x.ConfID = Convert.ToInt64(item.CCONF_ID);
                        x.AccountID = item.CMATERIAL_UUID.Substring(6, 6);
                        x.OutPutDate = item.CBT_DATE_TIME.Substring(0, 10);
                        x.OutPutDateTime = item.CBT_DATE_TIME.Substring(0, 19);
                        x.OutPutDateTime2 = new DateTime(Convert.ToInt32(item.CBT_DATE_TIME.Substring(6, 4)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(3, 2)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(0, 2)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(11, 2)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(14, 2)), Convert.ToInt32(item.CBT_DATE_TIME.Substring(17, 2)));
                        x.ProductionOrderID = item.CREF_ID;
                        x.OperationID = item.COPERATION_ID;
                        x.ProductID = item.CMATERIAL_UUID;
                        x.ProductText = item.TMATERIAL_UUID;
                        x.ConfirmQty = Convert.ToDecimal(item.KCCONF_QUAN);
                        x.FixedDuration = Convert.ToDecimal(item.KCZCED1FC2320F4273ECF89F1);
                        x.VariableDuration = Convert.ToDecimal(item.KCZA952DDB10001503A663C2A);
                        x.Duration_Confirm = (Convert.ToDecimal(item.KCZCED1FC2320F4273ECF89F1) + (Convert.ToDecimal(item.KCCONF_QUAN) * Convert.ToDecimal(item.KCZA952DDB10001503A663C2A)) / 60);/*นาที*/
                        listOutPut.Add(x);
                    }

                    return listOutPut;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public List<clsProduction_ReMainOrder> DashBoard_ProductionPlanOutput(string Tanent)
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            DateTime today = DateTime.Today;

            DateTime plus6Months = today.AddMonths(6);
            DateTime minus6Months = today.AddMonths(-6);

            string plusFormatted = plus6Months.ToString("MM.yyyy");
            string minusFormatted = minus6Months.ToString("MM.yyyy");

            var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZC06F52F6783D236FF96589QueryResults?$select=CREQUIRED_DATE,CREQUIRED_DATE_YEAR_MONTH,KCFULFILLED_QUANTITY_CONTENT,KCOPEN_QUANTITY_CONTENT,KCPLANNED_QUANTITY_CONTENT,CPRS_ID&$filter=(CPRODUCTION_ORDER_STATUS eq '1' or CPRODUCTION_ORDER_STATUS eq '' or CPRODUCTION_ORDER_STATUS eq '2' or CPRODUCTION_ORDER_STATUS eq '3' or CPRODUCTION_ORDER_STATUS eq '4') and (CREQUIRED_DATE_YEAR_MONTH ge '{1}' and CREQUIRED_DATE_YEAR_MONTH le '{2}')&$top=100000&$format=json", sapConnect.TanentId, minusFormatted, plusFormatted);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProduction_ReMainOrder.Rootobject));
                var p2 = (sapProduction_ReMainOrder.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    List<clsProduction_ReMainOrder> listReMainOrder = new List<clsProduction_ReMainOrder>();

                    foreach (var item in p2.d.results)//.Where(x => Convert.ToDecimal(x.KCOPEN_QUANTITY_CONTENT) > 0)
                    {
                        clsProduction_ReMainOrder x = new clsProduction_ReMainOrder();

                        x.SpecID = item.CPRS_ID;
                        x.ProductionOrderID = 0;
                        x.RequiredDate = item.CREQUIRED_DATE;//new DateTime(Convert.ToInt32(item.CREQUIRED_DATE.Substring(6, 4)), Convert.ToInt32(item.CREQUIRED_DATE.Substring(3, 2)), Convert.ToInt32(item.CREQUIRED_DATE.Substring(0, 2)),0,0,0);
                        x.YearMonth = item.CREQUIRED_DATE_YEAR_MONTH;
                        x.PlanedQty = Convert.ToDecimal(item.KCPLANNED_QUANTITY_CONTENT);
                        x.FullfillQty = Convert.ToDecimal(item.KCFULFILLED_QUANTITY_CONTENT);
                        x.OpenQty = Convert.ToDecimal(item.KCOPEN_QUANTITY_CONTENT);

                        listReMainOrder.Add(x);
                    }

                    return listReMainOrder;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public List<clsProduction_ReMainOrder> DashBoard_ProductionPlanOutput_AS(string Tanent)
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ1C7CB9853D812ECC999990QueryResults?$select=CPRODUCTION_ORDER_ID_CONTENT,CREQUIRED_DATE,CREQUIRED_DATE_YEAR_MONTH,KCFULFILLED_QUANTITY_CONTENT,KCOPEN_QUANTITY_CONTENT,KCPLANNED_QUANTITY_CONTENT,CPRS_ID&$filter=(CPRODUCTION_ORDER_STATUS eq '1' or CPRODUCTION_ORDER_STATUS eq '' or CPRODUCTION_ORDER_STATUS eq '2' or CPRODUCTION_ORDER_STATUS eq '3' or CPRODUCTION_ORDER_STATUS eq '4')&$top=500000&$format=json", sapConnect.TanentId);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProduction_ReMainOrder.Rootobject));
                var p2 = (sapProduction_ReMainOrder.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    List<clsProduction_ReMainOrder> listReMainOrder = new List<clsProduction_ReMainOrder>();

                    foreach (var item in p2.d.results)//.Where(x => Convert.ToDecimal(x.KCOPEN_QUANTITY_CONTENT) > 0)
                    {
                        clsProduction_ReMainOrder x = new clsProduction_ReMainOrder();

                        x.SpecID = item.CPRS_ID;
                        x.ProductionOrderID = Convert.ToInt64(item.CPRODUCTION_ORDER_ID_CONTENT);
                        x.RequiredDate = item.CREQUIRED_DATE;//new DateTime(Convert.ToInt32(item.CREQUIRED_DATE.Substring(6, 4)), Convert.ToInt32(item.CREQUIRED_DATE.Substring(3, 2)), Convert.ToInt32(item.CREQUIRED_DATE.Substring(0, 2)),0,0,0);
                        x.YearMonth = item.CREQUIRED_DATE_YEAR_MONTH;
                        x.PlanedQty = Convert.ToDecimal(item.KCPLANNED_QUANTITY_CONTENT);
                        x.FullfillQty = Convert.ToDecimal(item.KCFULFILLED_QUANTITY_CONTENT);
                        x.OpenQty = Convert.ToDecimal(item.KCOPEN_QUANTITY_CONTENT);

                        listReMainOrder.Add(x);
                    }

                    return listReMainOrder;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public List<clsInvoiceReport> DashBoard_InvoiceReort(string Tanent, string Filter)
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZD2C1B2CAFAD899AD74B1DDQueryResults?$select=CDPY_BUYER_UUID,CDOC_YEAR,CDOC_YEAR_MONTH,TDOC_YEAR_MONTH,CIM_OP_IT_STAT,TIM_OP_IT_STAT,KCITM_NET_AM_RC,KCITM_TX_AM_RC,KCITM_GR_AM_RC&$filter={1}%20and%20(CIM_OP_IT_STAT%20ge%20%271%27%20and%20CIM_OP_IT_STAT%20le%20%275%27)&$top=100000&$format=json", sapConnect.TanentId, Filter);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapInvoiceReport.Rootobject));
                var p2 = (sapInvoiceReport.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    List<clsInvoiceReport> InvoiceReport = new List<clsInvoiceReport>();

                    foreach (var item in p2.d.results)
                    {
                        clsInvoiceReport x = new clsInvoiceReport();

                        x.CalendarYear = item.CDOC_YEAR;
                        x.CalendarYearMonth = item.CDOC_YEAR_MONTH;
                        x.CalendarYearMonth_Text = item.TDOC_YEAR_MONTH;
                        x.AccountID = item.CDPY_BUYER_UUID;
                        x.AR_StatusID = Convert.ToInt32(item.CIM_OP_IT_STAT);
                        x.AR_StatusText = item.TIM_OP_IT_STAT;
                        x.NetAmount = Convert.ToDecimal(item.KCITM_NET_AM_RC);
                        x.TaxAmount = Convert.ToDecimal(item.KCITM_TX_AM_RC);
                        x.TotalAmount = Convert.ToDecimal(item.KCITM_GR_AM_RC);

                        InvoiceReport.Add(x);
                    }

                    return InvoiceReport;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public List<clsPlanBudget> DashBoard_PlanBudget(string Tanent, string Filter)
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPFINCACU17_Q0001QueryResults?$format=json&$select=CFISCPER,CFISCYEAR,CGLACCT,TGLACCT,KCAMTCOMPPLAN&$filter=(CGLACCT eq '41010101')  and  {1}", sapConnect.TanentId, Filter);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapPlanBudget.Rootobject));
                var p2 = (sapPlanBudget.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    List<clsPlanBudget> listPlanBudget = new List<clsPlanBudget>();

                    foreach (var item in p2.d.results)
                    {
                        clsPlanBudget x = new clsPlanBudget();

                        x.CalendarYear = item.CFISCYEAR;
                        x.CalendarYearMonth = item.CFISCPER.PadLeft(2, '0') + "." + item.CFISCYEAR;
                        x.GlAccountID = item.CGLACCT;
                        x.GlAccountText = item.TGLACCT;
                        x.PlanAmount = Convert.ToDecimal(item.KCAMTCOMPPLAN);

                        listPlanBudget.Add(x);
                    }

                    return listPlanBudget;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public List<clsGlLineItems> DashBoard_GL(string Tanent, string Filter)
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ6EF776D209770B6B8CB446QueryResults?$select=CFISCPER,CBUS_PART_UUID,CFISCYEAR,KCAMTCOMP,CGLACCT,TGLACCT&$filter={1}&$top=100000&$format=json", sapConnect.TanentId, Filter);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapGlLineItems.Rootobject));
                var p2 = (sapGlLineItems.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    List<clsGlLineItems> listSalesCostByOutbound = new List<clsGlLineItems>();

                    foreach (var item in p2.d.results)
                    {
                        clsGlLineItems x = new clsGlLineItems();

                        x.CalendarYear = item.CFISCYEAR;
                        x.CalendarYearMonth = item.CFISCPER.PadLeft(2, '0') + "." + item.CFISCYEAR;
                        x.AccountId = item.CBUS_PART_UUID;
                        x.GL_AccountID = item.CGLACCT;
                        x.GL_AccountText = item.TGLACCT;
                        x.BalanceCost = Convert.ToDecimal(item.KCAMTCOMP);

                        listSalesCostByOutbound.Add(x);
                    }

                    return listSalesCostByOutbound;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public List<clsProductionLot> DashBoard_ProductionAgeing(string Tanent)
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ36D30A2EE60DE2AD7365D2QueryResults?$select=CPCH_NA,CPRSVERS,CMATERIAL,TMATERIAL,CACCPSTDAT,CPEL_ID,Cs1ANs923BBCE67E40892,Cs1ANsE8572199D3A8C11,KCOPEN_QUANTITY&$top=100000&$format=json", sapConnect.TanentId);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductionLot.Rootobject));
                var p2 = (sapProductionLot.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    List<clsProductionLot> listProductionAgeing = new List<clsProductionLot>();

                    foreach (var item in p2.d.results)
                    {
                        clsProductionLot x = new clsProductionLot();

                        x.ProductionLotID = item.CPEL_ID;
                        x.ProductSpecificationID = item.CPRSVERS;
                        x.WO = item.Cs1ANsE8572199D3A8C11;
                        x.SO = item.Cs1ANs923BBCE67E40892;
                        x.ProductID = item.CMATERIAL;
                        x.ProductText = item.TMATERIAL;
                        x.ProductCat = item.CPCH_NA;
                        x.PostingDate = item.CACCPSTDAT;
                        x.OpenQty = Convert.ToDecimal(item.KCOPEN_QUANTITY);

                        listProductionAgeing.Add(x);
                    }

                    return listProductionAgeing;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public List<clsProduction_ConfirmMatAndTime> DashBoard_ProductionConfirmMatAndTime(string Tanent, string Filter, string type)
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ2D0F72EB30A4EBF443C6A6QueryResults?$select=CBT_DATE,COPERATION_TYPE_CODE,TOPERATION_TYPE_CODE,CPL_PRODUCT_ID,TPL_PRODUCT_ID,COPERATION_ID,CSTATUS_LIFE_CYCLE_STATUS_CODE,TSTATUS_LIFE_CYCLE_STATUS_CODE,CREF_ID,CTASK_ID_CONTENT,KCZ4ADF18CA616C9B460822C6,KCZ6D0D9FB7061C6CC63565BA,KCZ103AB6B0627D664FD7E483,KCZD0F1EBAFDBA6525C4DDECB,KCZ1833B47EF2125202C37FB0,KCZ9172FB8384F31BF4DB7552,KCPL_OPEN_QTY,KCPL_PLANNED_QTY,KCPL_TOT_CONF_QTY&$filter={1}&$top=1000000&$format=json", sapConnect.TanentId, Filter);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProduction_ConfirmMatAndTime.Rootobject));
                var p2 = (sapProduction_ConfirmMatAndTime.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    List<clsProduction_ConfirmMatAndTime> listConfirmMatAndTime = new List<clsProduction_ConfirmMatAndTime>();

                    foreach (var item in p2.d.results.Where(x => x.KCZ103AB6B0627D664FD7E483 == "0"))
                    {
                        clsProduction_ConfirmMatAndTime x = new clsProduction_ConfirmMatAndTime();

                        x.ProductionOrderID = item.CREF_ID;
                        x.BusinessTransDate = item.CBT_DATE;
                        x.ProductionStatusID = item.CSTATUS_LIFE_CYCLE_STATUS_CODE;
                        x.ProductionStatusText = item.TSTATUS_LIFE_CYCLE_STATUS_CODE;
                        x.TaskID = item.CTASK_ID_CONTENT;
                        x.OperationTypeID = item.COPERATION_TYPE_CODE;
                        x.OperationTypeText = item.TOPERATION_TYPE_CODE;
                        x.OperationKey = (type == "FG" ? item.COPERATION_ID : (item.COPERATION_ID.Length >= 5 && item.COPERATION_ID.Substring(0, 5) == "SETUP" ? "SETUP"
                                                                             : item.COPERATION_ID.Substring(0, 2) == "PP" || item.COPERATION_ID.Substring(0, 2) == "QA" ? item.COPERATION_ID : "CP"));
                        x.OperationID = item.COPERATION_ID;
                        x.InputProductID = item.CPL_PRODUCT_ID;
                        x.InputProductText = item.TPL_PRODUCT_ID;
                        x.OrdersPlanned = Convert.ToDecimal(item.KCZD0F1EBAFDBA6525C4DDECB);
                        x.OrdersFulfilled = Convert.ToDecimal(item.KCZ6D0D9FB7061C6CC63565BA);
                        x.OrdersOpen = Convert.ToDecimal(item.KCZ103AB6B0627D664FD7E483);
                        x.TimePlanned = Convert.ToDecimal(item.KCZ1833B47EF2125202C37FB0);
                        x.TimeActual = Convert.ToDecimal(item.KCZ4ADF18CA616C9B460822C6);
                        x.ConfirmedPlanned = Convert.ToDecimal(item.KCPL_PLANNED_QTY);
                        x.ConfirmedTotal = Convert.ToDecimal(item.KCPL_TOT_CONF_QTY);
                        x.ConfirmedOpen = Convert.ToDecimal(item.KCPL_OPEN_QTY);
                        x.ConfirmedDiff = Convert.ToDecimal(item.KCZ9172FB8384F31BF4DB7552);

                        listConfirmMatAndTime.Add(x);
                    }

                    return listConfirmMatAndTime;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public List<clsPurchase_PurchaseOrderAgeing> DashBoard_PurchaseOrderAgeing(string Tanent, string Filter, string type)
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ6EBDC956A961D44B328286QueryResults?$select=CPRD_UUID,TPRD_UUID,CCREATION_DATE,CPO_ID,CITM_ID,CSELLER,TSELLER,Cs1ANs18E2284CE8D0741,KCBU_ORDER_QUAN,KCDLV_BU_QTY,KFDLV_DATE&$top=100000&$format=json&$filter={1}", sapConnect.TanentId, Filter);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapPurchase_PurchaseOrderAgeing.Rootobject));
                var p2 = (sapPurchase_PurchaseOrderAgeing.Rootobject)ser.ReadObject(ms);

                DateTime now = DateTime.Now.Date;

                if (p2.d.results.Count() > 0)
                {
                    List<clsPurchase_PurchaseOrderAgeing> listPurchaseOrderAgeing = new List<clsPurchase_PurchaseOrderAgeing>();

                    foreach (var item in p2.d.results.Where(x => (Convert.ToDecimal(x.KCBU_ORDER_QUAN) - Convert.ToDecimal(x.KCDLV_BU_QTY)) > 0))
                    {
                        clsPurchase_PurchaseOrderAgeing x = new clsPurchase_PurchaseOrderAgeing();

                        x.SupplierID = item.CSELLER;
                        x.SupplierText = item.TSELLER;
                        x.PurchaseOrderCreationDate = Convert.ToDateTime(item.CCREATION_DATE);
                        x.LastDeliveryDate = (Convert.ToInt64(item.KFDLV_DATE) == 0 ? null : new DateTime().AddDays(Convert.ToInt64(item.KFDLV_DATE)));

                        int Ageing = Convert.ToInt32((now - Convert.ToDateTime(item.CCREATION_DATE)).TotalDays);

                        x.Ageing = Ageing;

                        if (type == "OS")
                        {
                            x.AgeingRang = (Ageing >= 0 && Ageing <= 15 ? "15"
                                          : Ageing > 15 && Ageing <= 30 ? "30"
                                          : Ageing > 30 && Ageing <= 45 ? "45"
                                          : Ageing > 45 && Ageing <= 60 ? "60"
                                          : Ageing > 60 && Ageing <= 75 ? "75"
                                          : Ageing > 75 && Ageing <= 90 ? "90"
                                          : Ageing > 90 ? ">90" : "");
                        }
                        else
                        {
                            x.AgeingRang = (Ageing >= 0 && Ageing <= 30 ? "30"
                                          : Ageing > 30 && Ageing <= 60 ? "60"
                                          : Ageing > 60 && Ageing <= 90 ? "90"
                                          : Ageing > 90 && Ageing <= 120 ? "120"
                                          : Ageing > 120 && Ageing <= 150 ? "150"
                                          : Ageing > 150 && Ageing <= 180 ? "180"
                                          : Ageing > 180 ? ">180" : "");
                        }

                        x.PurchaseOrderID = item.CPO_ID;
                        x.PurchaseOrderItemID = item.CITM_ID;
                        x.ProductID = item.CPRD_UUID;
                        x.ProductText = item.TPRD_UUID;
                        x.ProductionOrderID = item.Cs1ANs18E2284CE8D0741;
                        x.OrderedQuantity = Convert.ToDecimal(item.KCBU_ORDER_QUAN);
                        x.DeliveryQuantity = Convert.ToDecimal(item.KCDLV_BU_QTY);
                        x.DiffRemain = Convert.ToDecimal(item.KCBU_ORDER_QUAN) - Convert.ToDecimal(item.KCDLV_BU_QTY);

                        listPurchaseOrderAgeing.Add(x);
                    }

                    return listPurchaseOrderAgeing;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public List<clsPlaning_SalesOrderAgeing> DashBoard_SalesOrderAgeing(string Tanent)
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ32A7EF86BBDA054F934CBFQueryResults?$select=TIPY_BUYER_PTY,CYT2RGAT7Y_62177F76C8,CYT2RGAT7Y_852B7D004A,CYT2RGAT7Y_353626896A,CDOC_UUID,CITM_UUID,CIPY_BUYER_PTY,CDOC_CREATED_DT,CITV_FSTREQ_E_DT,TIPR_PRODUCT,CIPR_PRODUCT,KCIAV_INV_QTY_BU,KCITV_NET_AMT_RC,KCITV_REQU_QTY_BU&$filter=(CDOC_S_AG_CANCEL eq '1' or CDOC_S_AG_CANCEL eq '5') and (CITM_S_CANCEL eq '1' or CITM_S_CANCEL eq '5') and (CITM_S_FULFILL eq '1' or CITM_S_FULFILL eq '2') and (CITM_S_ORDERLC eq '1' or CITM_S_ORDERLC eq '2')&$top=100000&$format=json", sapConnect.TanentId);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapPlaning_SalesOrderAgeing.Rootobject));
                var p2 = (sapPlaning_SalesOrderAgeing.Rootobject)ser.ReadObject(ms);

                DateTime now = DateTime.Now.Date;

                if (p2.d.results.Count() > 0)
                {
                    List<clsPlaning_SalesOrderAgeing> listSalesOrderAgeing = new List<clsPlaning_SalesOrderAgeing>();

                    foreach (var item in p2.d.results.Where(x => (Convert.ToDecimal(x.KCITV_REQU_QTY_BU) - Convert.ToDecimal(x.KCIAV_INV_QTY_BU)) > 0))
                    {
                        clsPlaning_SalesOrderAgeing x = new clsPlaning_SalesOrderAgeing();

                        x.AccountID = item.CIPY_BUYER_PTY;
                        x.AccountText = item.TIPY_BUYER_PTY;
                        x.CreateDate = Convert.ToDateTime(item.CDOC_CREATED_DT);
                        x.RequestDate = Convert.ToDateTime(item.CITV_FSTREQ_E_DT);

                        int Ageing = Convert.ToInt32((now - Convert.ToDateTime(item.CDOC_CREATED_DT)).TotalDays);

                        x.Ageing = Ageing;
                        x.AgeingRang = (Ageing >= 0 && Ageing <= 30 ? "30"
                                       : Ageing > 30 && Ageing <= 60 ? "60"
                                       : Ageing > 60 && Ageing <= 90 ? "90"
                                       : Ageing > 90 && Ageing <= 120 ? "120"
                                       : Ageing > 120 && Ageing <= 150 ? "150"
                                       : Ageing > 150 && Ageing <= 180 ? "180"
                                       : Ageing > 180 ? ">180" : "");

                        x.SalesOrderID = item.CDOC_UUID;
                        x.SalesOrderItemID = item.CITM_UUID;
                        x.ProductID = item.CIPR_PRODUCT;
                        x.ProductText = item.TIPR_PRODUCT;
                        x.OrderItemID = item.CYT2RGAT7Y_353626896A;
                        x.PONumberID = item.CYT2RGAT7Y_852B7D004A;
                        x.PlantID = item.CYT2RGAT7Y_62177F76C8;

                        x.RequestQuantity = Convert.ToDecimal(item.KCITV_REQU_QTY_BU);
                        x.NetValue = Convert.ToDecimal(item.KCITV_NET_AMT_RC);
                        x.InvoicedQuantity = Convert.ToDecimal(item.KCIAV_INV_QTY_BU);
                        x.DiffRemain = Convert.ToDecimal(item.KCITV_REQU_QTY_BU) - Convert.ToDecimal(item.KCIAV_INV_QTY_BU);
                        x.DiffRemainNetValue = ((Convert.ToDecimal(item.KCITV_NET_AMT_RC) / Convert.ToDecimal(item.KCITV_REQU_QTY_BU)) * (Convert.ToDecimal(item.KCITV_REQU_QTY_BU) - Convert.ToDecimal(item.KCIAV_INV_QTY_BU)));

                        listSalesOrderAgeing.Add(x);
                    }

                    return listSalesOrderAgeing;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public List<clsBomWithProductionModels> BomWithProductionModels(string Tanent)
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ35EAA56CE813C697433A8AQueryResults?$select=CQUANTITY_UNIT_CODE,CBOM_DESCRIPTION_CONTENT,CBOM_ID,CINPUT_PRODUCT_ID,TINPUT_PRODUCT_ID,COUTPUT_PRODUCT_ID,CPRODUCTION_MODEL_DESCRIPTION,CPRODUCTION_MODEL_ID,TQUANTITY_UNIT_CODE,KCQUANTITY_CONTENT&$top=1000000&$format=json", sapConnect.TanentId);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapBomWithProductionModels.Rootobject));
                var p2 = (sapBomWithProductionModels.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    List<clsBomWithProductionModels> listBomWithProductionModels = new List<clsBomWithProductionModels>();

                    foreach (var item in p2.d.results.Where(x => x.CPRODUCTION_MODEL_DESCRIPTION.EndsWith("FG") || x.CPRODUCTION_MODEL_DESCRIPTION.EndsWith("SM")))
                    {
                        clsBomWithProductionModels x = new clsBomWithProductionModels();

                        x.ProductID = "02" + item.COUTPUT_PRODUCT_ID.Substring(2, 20);
                        x.ProductType = item.COUTPUT_PRODUCT_ID.StartsWith("02") ? "FG" : "SM";
                        x.ProductionModelID = item.CPRODUCTION_MODEL_ID;
                        x.ProductionModelDescription = item.CPRODUCTION_MODEL_DESCRIPTION;
                        x.BomID = item.CBOM_ID;
                        x.BomDescription = item.CBOM_DESCRIPTION_CONTENT;
                        x.InputProductID = item.CINPUT_PRODUCT_ID;
                        x.InputProductText = item.TINPUT_PRODUCT_ID;
                        x.InputQuantity = Convert.ToDecimal(item.KCQUANTITY_CONTENT);
                        x.UnitCode = item.CQUANTITY_UNIT_CODE;
                        x.UnitText = item.TQUANTITY_UNIT_CODE;

                        listBomWithProductionModels.Add(x);
                    }

                    return listBomWithProductionModels;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public List<clsProductionOrder_SupplyOpen> ProductionOrderSupplyOpen(string Tanent, string filter)
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ17E52263220DF4BF19FF3BQueryResults?$select=CPRODUCTION_ORDER_UUID,CPL_PRODUCT_ID,KCPL_OPEN_QTY&$top=1000000&$format=json&$filter=(COPERATION_TYPE eq '10') and ({1})", sapConnect.TanentId, filter);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductionOrder_SupplyOpen.Rootobject));
                var p2 = (sapProductionOrder_SupplyOpen.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    List<clsProductionOrder_SupplyOpen> listProductionOrder_SupplyOpen = new List<clsProductionOrder_SupplyOpen>();

                    foreach (var item in p2.d.results.Where(x => x.CPL_PRODUCT_ID.ToString().Substring(0, 2) == "01"))
                    {
                        clsProductionOrder_SupplyOpen x = new clsProductionOrder_SupplyOpen();

                        x.ProductionOrderID = Convert.ToInt64(item.CPRODUCTION_ORDER_UUID);
                        x.InputProductID = item.CPL_PRODUCT_ID;
                        x.Open = Convert.ToDecimal(item.KCPL_OPEN_QTY);

                        listProductionOrder_SupplyOpen.Add(x);
                    }

                    return listProductionOrder_SupplyOpen;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public List<clsProductionProcessingTimes> ProductionProcessingTimes(string Tanent, string filter)
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPSCMPPTU01_Q0001QueryResults?$select=CPRD_ORD_UUID,CRESOURCE_UUID,TRESOURCE_UUID,KCRESOURCE_REQ_DUR&$filter=({1})&$top=100000&$format=json", sapConnect.TanentId, filter);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductionProcessingTimes.Rootobject));
                var p2 = (sapProductionProcessingTimes.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    List<clsProductionProcessingTimes> listProductionOrder_ProcessingTimes = new List<clsProductionProcessingTimes>();

                    foreach (var item in p2.d.results.OrderBy(x => x.CPRD_ORD_UUID).ThenBy(x => x.CRESOURCE_UUID))
                    {
                        clsProductionProcessingTimes x = new clsProductionProcessingTimes();

                        x.ProductionOrderID = Convert.ToInt32(item.CPRD_ORD_UUID);
                        x.ResourceID = item.CRESOURCE_UUID;
                        x.ResourceText = item.TRESOURCE_UUID;
                        x.PlannedProcessingTime = Convert.ToDecimal(item.KCRESOURCE_REQ_DUR);

                        listProductionOrder_ProcessingTimes.Add(x);
                    }

                    return listProductionOrder_ProcessingTimes;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        //public List<DUMPDATA_SAP_ProductionTaskMaterialConfirm> Get_ProductionTaskMaterialConfirm(string Tanent, List<Int64> orderID)
        //{
        //    var sapConnect = SapAuth(Tanent);

        //    DateTime now = DateTime.Now;

        //    string filterChangeON = string.Format(" CPO_CHANGED_ON ge '{0}.{1}.{2} {3}:{4}:{5}UTC+7' and CPO_CHANGED_ON le '{6}.{7}.{8} {9}:{10}:{11}UTC+7'", startDatetime.Day.ToString().PadLeft(2, '0'), startDatetime.Month.ToString().PadLeft(2, '0'), startDatetime.Year.ToString(), startDatetime.Hour.ToString().PadLeft(2, '0'), startDatetime.Minute.ToString().PadLeft(2, '0'), startDatetime.Second.ToString().PadLeft(2, '0'), now.Day.ToString().PadLeft(2, '0'), now.Month.ToString().PadLeft(2, '0'), now.Year.ToString(), now.Hour.ToString().PadLeft(2, '0'), now.Minute.ToString().PadLeft(2, '0'), now.Second.ToString().PadLeft(2, '0'));

        //    string uri1 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZABBAA2806C7F60F8A28033QueryResults?$select=CPO_CHANGED_ON,CPO_CREATED_ON,CEARLIEST_END_DATE_TIME,CEARLIEST_EXEC_PERIOD_START,CLATEST_EXEC_PERIOD_END,CLATEST_EXEC_PERIOD_START,CPRODUCT_CATEGORY_ID,CMATERIAL_ID,TMATERIAL_ID,CPRS_ID,CPRODUCTION_LOT_ID,CID_CONTENT,CSTATUS_LIFE_CYCLE_STATUS_CODE,TSTATUS_LIFE_CYCLE_STATUS_CODE,CPROD_REQUEST_ID,CRELEASED_EXECUTION_MODEL_ID,CREPM_VERSION_ID,CREQUESTED_EXEC_PERIOD_END,CREQUESTED_EXEC_PERIOD_START,Cs1ANs923BBCE67E40892,Cs1ANsE8572199D3A8C11,KCFULFILLED_QUANTITY,KCOPEN_QUANTITY,KCPLANNED_QUANTITY,KCSCRAP_FACTOR&$format=json&$filter=({1})", sapConnect.TanentId, filterChangeON);

        //    var client1 = new RestClient(uri1);

        //    client1.Timeout = -1;
        //    var request1 = new RestRequest(Method.GET);
        //    request1.AddHeader("Authorization", sapConnect.Authorization);
        //    request1.AddHeader("Cookie", sapConnect.Cookie);
        //    IRestResponse response1 = client1.Execute(request1);

        //    List<DUMPDATA_SAP_ProductionOrderHeader> ProductionOrderHeader = new List<DUMPDATA_SAP_ProductionOrderHeader>();

        //    if (response1.StatusCode == HttpStatusCode.OK)
        //    {
        //        string json1 = response1.Content;
        //        var ms1 = new MemoryStream(Encoding.UTF8.GetBytes(json1));
        //        var ser1 = new DataContractJsonSerializer(typeof(sapDataCenter_ProductionHeader.Rootobject));
        //        var p1 = (sapDataCenter_ProductionHeader.Rootobject)ser1.ReadObject(ms1);

        //        if (p1.d.results.Length > 0)
        //        {
        //            foreach (var item in p1.d.results)
        //            {
        //                DUMPDATA_SAP_ProductionOrderHeader x = new DUMPDATA_SAP_ProductionOrderHeader();

        //                x.EarliestEnd = Convert.ToDateTime(item.CEARLIEST_END_DATE_TIME.Replace(" UTC+7", "")); //Earliest End
        //                x.EarliestStart = Convert.ToDateTime(item.CEARLIEST_EXEC_PERIOD_START.Replace(" UTC+7", "")); //Earliest Start
        //                x.ProductionOrderID = Convert.ToInt64(item.CID_CONTENT); //Production Order ID
        //                x.LatestEnd = Convert.ToDateTime(item.CLATEST_EXEC_PERIOD_END.Replace(" UTC+7", "")); //Latest End
        //                x.LatestStart = Convert.ToDateTime(item.CLATEST_EXEC_PERIOD_START.Replace(" UTC+7", "")); //Latest Start
        //                x.ProductID = item.CMATERIAL_ID; //Product ID
        //                x.ChangedOn = Convert.ToDateTime(item.CPO_CHANGED_ON.Replace(" UTC+7", "")); //Changed On
        //                x.CreateOn = Convert.ToDateTime(item.CPO_CREATED_ON.Replace(" UTC+7", "")); //Created On
        //                x.ProductionLotID = Convert.ToInt64(item.CPRODUCTION_LOT_ID); //Production Lot ID ID
        //                x.ProductCategoryID = item.CPRODUCT_CATEGORY_ID; //Product Category ID
        //                x.ProductionRequestID = Convert.ToInt64(item.CPROD_REQUEST_ID); //Production Request ID
        //                x.ProductSpecificationID = item.CPRS_ID; //Product Specification ID
        //                x.ReleasedExecutionModelID = item.CRELEASED_EXECUTION_MODEL_ID; //Released Execution Model ID
        //                x.ReleasedExecutionModelVersionID = item.CREPM_VERSION_ID; //Released Execution Model Version ID
        //                x.RequestedEnd = Convert.ToDateTime(item.CREQUESTED_EXEC_PERIOD_END.Replace(" UTC+7", "")); //Requested End
        //                x.RequestedStart = Convert.ToDateTime(item.CREQUESTED_EXEC_PERIOD_START.Replace(" UTC+7", "")); //Requested Start
        //                x.ProductionOrderStatusID = Convert.ToInt32(item.CSTATUS_LIFE_CYCLE_STATUS_CODE); //Production Order Status ID
        //                x.SO = item.Cs1ANs923BBCE67E40892; //SO
        //                x.WO = item.Cs1ANsE8572199D3A8C11; //WO
        //                x.FullfillQty = Convert.ToDecimal(item.KCFULFILLED_QUANTITY); //kf Fullfill
        //                x.OpenQty = Convert.ToDecimal(item.KCOPEN_QUANTITY); //kf Open
        //                x.PlanedQty = Convert.ToDecimal(item.KCPLANNED_QUANTITY); //kf Plane
        //                x.ScrapFactor = Convert.ToDecimal(item.KCSCRAP_FACTOR); //kf Scrap
        //                x.ProductText = item.TMATERIAL_ID; //Product Text
        //                x.ProductionOrderStatusText = item.TSTATUS_LIFE_CYCLE_STATUS_CODE; //Production Order Status Text

        //                ProductionOrderHeader.Add(x);
        //            }

        //            return ProductionOrderHeader;
        //        }
        //        else
        //        {
        //            return null;
        //        }
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}

        //////public sapProductDataMasterDetail Get_First_IdentifiedStock(string Tanent, string )
        //////{
        //////    var sapConnect = SapAuth(Tanent);

        //////    string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/cust/v1/tlp_identifiedstock/IdentifiedStockCollection?$expand=MaterialMaterial&$format=json&$filter=ID1 eq '{1}'", sapConnect.TanentId, IdentifiedStockId);
        //////    var client = new RestClient(uri);
        //////    client.Timeout = -1;
        //////    var request = new RestRequest(Method.GET);
        //////    request.AddHeader("Content-Type", "application/json");
        //////    request.AddHeader("Accept", "application/json");
        //////    request.AddHeader("x-csrf-token", "fetch");
        //////    request.AddHeader("Authorization", sapConnect.Authorization);
        //////    request.AddHeader("Cookie", sapConnect.Cookie);
        //////    IRestResponse response = client.Execute(request);

        //////    if (response.StatusCode == HttpStatusCode.OK)
        //////    {
        //////        string json = response.Content;
        //////        var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
        //////        var ser = new DataContractJsonSerializer(typeof(sapIdentifiedStock.Rootobject));
        //////        var p2 = (sapIdentifiedStock.Rootobject)ser.ReadObject(ms);

        //////        clsIdentifiedStock iden = new clsIdentifiedStock();

        //////        if (p2.d.results.Length == 0)
        //////        {
        //////            iden.ErrorMessage = "Identified Not Found";
        //////            return iden;
        //////        }

        //////        iden.IdentifiedStockId = p2.d.results[0].ID1;
        //////        iden.ProductId = p2.d.results[0].MaterialMaterial.InternalID;
        //////        iden.IdentifiedStockStatus = p2.d.results[0].LifeCycleStatusCode;

        //////        return iden;
        //////    }
        //////    else
        //////    {
        //////        clsIdentifiedStock iden = new clsIdentifiedStock();

        //////        iden.ErrorMessage = response.Content;

        //////        return iden;
        //////    }

        //////}


        public List<clsProductionOrderSupplyPlaned> ProductionOrderSupplyPlaned(string Tanent, List<Int64> listProductionOrderID)
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            int index = 0;
            List<clsProductionOrderSupplyPlaned> ListProductionOrderSupplyPlaned = new List<clsProductionOrderSupplyPlaned>();

            while (index < listProductionOrderID.Count)
            {
                string filterOrderID = "";
                for (int i = index; i < listProductionOrderID.Count; i++)
                {
                    string filterStr = "CPRODUCTION_ORDER_ID_CONTENT eq " + "'" + listProductionOrderID[i] + "'";
                    if ((filterOrderID + " or " + filterStr).Length <= 1500)
                    {
                        index = i + 1;
                        filterOrderID = filterOrderID.Length > 0 ? (filterOrderID + " or " + filterStr) : filterStr;
                    }
                    else
                    {
                        index = i;
                        break;
                    }
                }

                #region ดึงข้อมูล
                var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZF835CDCD0F76C02B4A4E18QueryResults?$select=CPRODUCTION_ORDER_ID_CONTENT,CPRODUCT_ID,TPRODUCT_ID,KCPLANNED_QUANTITY_CONTENT&$filter=(COPERATION_TYPE eq '10') and ({1})&$top=100000&$format=json", sapConnect.TanentId, filterOrderID);

                var client = new RestClient(uri);
                client.Timeout = -1;
                var request = new RestRequest(Method.GET);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("x-csrf-token", "fetch");
                request.AddHeader("Authorization", sapConnect.Authorization);
                request.AddHeader("Cookie", sapConnect.Cookie);
                IRestResponse response = client.Execute(request);

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    string json = response.Content;
                    var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                    var ser = new DataContractJsonSerializer(typeof(sapProductionOrderSupplyPlaned.Rootobject));
                    var p2 = (sapProductionOrderSupplyPlaned.Rootobject)ser.ReadObject(ms);

                    if (p2.d.results.Count() > 0)
                    {
                        //List<clsProductionOrder_SupplyOpen> listProductionOrder_SupplyOpen = new List<clsProductionOrder_SupplyOpen>();

                        foreach (var item in p2.d.results.Where(x => x.CPRODUCT_ID.ToString().Substring(0, 2) != "02"))
                        {
                            clsProductionOrderSupplyPlaned x = new clsProductionOrderSupplyPlaned();

                            x.ProductionOrderID = Convert.ToInt64(item.CPRODUCTION_ORDER_ID_CONTENT);
                            x.ProductID = item.CPRODUCT_ID;
                            x.ProductName = item.TPRODUCT_ID;
                            x.PlanedQuantity = Convert.ToDecimal(item.KCPLANNED_QUANTITY_CONTENT);

                            ListProductionOrderSupplyPlaned.Add(x);
                        }

                        //return listProductionOrder_SupplyOpen;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }
                #endregion
            }

            return ListProductionOrderSupplyPlaned;
        }

        public List<clsProductionOrderInputPlanedByTask> ProductionOrderInputPlanedByTask(string Tanent, string OperationTypeID, List<Int64> listProductionOrderID)
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            int index = 0;
            List<clsProductionOrderInputPlanedByTask> ListProductionOrderInputPlanedByTask = new List<clsProductionOrderInputPlanedByTask>();

            while (index < listProductionOrderID.Count)
            {
                string filterOrderID = "";
                for (int i = index; i < listProductionOrderID.Count; i++)
                {
                    string filterStr = "CPRODUCTION_ORDER_ID eq " + "'" + listProductionOrderID[i] + "'";
                    if ((filterOrderID + " or " + filterStr).Length <= 1500)
                    {
                        index = i + 1;
                        filterOrderID = filterOrderID.Length > 0 ? (filterOrderID + " or " + filterStr) : filterStr;
                    }
                    else
                    {
                        index = i;
                        break;
                    }
                }

                #region ดึงข้อมูล
                var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ17E52263220DF4BF19FF3BQueryResults?$select=COPERATION_TYPE,TPL_PRODUCT_ID,CPL_PRODUCT_ID,CPRODUCTION_ORDER_ID,CTASK_ID,KCPL_PLANNED_QTY&$filter=(COPERATION_TYPE eq '{1}') and ({2})&$top=100000&$format=json", sapConnect.TanentId, OperationTypeID, filterOrderID);

                var client = new RestClient(uri);
                client.Timeout = -1;
                var request = new RestRequest(Method.GET);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("x-csrf-token", "fetch");
                request.AddHeader("Authorization", sapConnect.Authorization);
                request.AddHeader("Cookie", sapConnect.Cookie);
                IRestResponse response = client.Execute(request);

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    string json = response.Content;
                    var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                    var ser = new DataContractJsonSerializer(typeof(sapProductionOrderInputPlanedByTask.Rootobject));
                    var p2 = (sapProductionOrderInputPlanedByTask.Rootobject)ser.ReadObject(ms);

                    if (p2.d.results.Count() > 0)
                    {
                        //List<clsProductionOrder_SupplyOpen> listProductionOrder_SupplyOpen = new List<clsProductionOrder_SupplyOpen>();

                        foreach (var item in p2.d.results.Where(x => x.CPL_PRODUCT_ID != "" && x.CPL_PRODUCT_ID.ToString().Substring(0, 2) != "02"))
                        {
                            clsProductionOrderInputPlanedByTask x = new clsProductionOrderInputPlanedByTask();

                            x.ProductionOrderID = Convert.ToInt64(item.CPRODUCTION_ORDER_ID);
                            x.TaskID = Convert.ToInt64(item.CTASK_ID);
                            x.OperationTypeID = item.COPERATION_TYPE;
                            x.ProductID = item.CPL_PRODUCT_ID;
                            x.ProductName = item.TPL_PRODUCT_ID;
                            x.PlanedQuantity = Convert.ToDecimal(item.KCPL_PLANNED_QTY);

                            ListProductionOrderInputPlanedByTask.Add(x);
                        }

                        //return listProductionOrder_SupplyOpen;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }
                #endregion
            }

            return ListProductionOrderInputPlanedByTask;
        }

        public List<clsProductionOrderConfirmation> ProductionOrderConfirmation(string Tanent, List<Int64> listProductionOrderID)
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            int index = 0;
            List<clsProductionOrderConfirmation> listProductionOrderConfirmation = new List<clsProductionOrderConfirmation>();

            while (index < listProductionOrderID.Count)
            {
                string filterOrderID = "";
                for (int i = index; i < listProductionOrderID.Count; i++)
                {
                    string filterStr = "CREF_ID eq " + "'" + listProductionOrderID[i] + "'";
                    if ((filterOrderID + " or " + filterStr).Length <= 1500)
                    {
                        index = i + 1;
                        filterOrderID = filterOrderID.Length > 0 ? (filterOrderID + " or " + filterStr) : filterStr;
                    }
                    else
                    {
                        index = i;
                        break;
                    }
                }

                #region ดึงข้อมูล
                var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ8A70E52620A97CB3C3CF7DQueryResults?$select=CPROD_TASK_ID,CISTOCK_UUID,CLOG_AREA_UUID,COPERATION_TYPE,CMATERIAL_UUID,TMATERIAL_UUID,CREF_ID,KCINV_QUAN_NORM&$filter=({1})&$top=100000&$format=json", sapConnect.TanentId, filterOrderID);

                var client = new RestClient(uri);
                client.Timeout = -1;
                var request = new RestRequest(Method.GET);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "application/json");
                request.AddHeader("x-csrf-token", "fetch");
                request.AddHeader("Authorization", sapConnect.Authorization);
                request.AddHeader("Cookie", sapConnect.Cookie);
                IRestResponse response = client.Execute(request);

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    string json = response.Content;
                    var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                    var ser = new DataContractJsonSerializer(typeof(sapProductionOrderConfirmation.Rootobject));
                    var p2 = (sapProductionOrderConfirmation.Rootobject)ser.ReadObject(ms);

                    if (p2.d.results.Count() > 0)
                    {
                        //List<clsProductionOrder_SupplyOpen> listProductionOrder_SupplyOpen = new List<clsProductionOrder_SupplyOpen>();

                        foreach (var item in p2.d.results/*.Where(x => x.CMATERIAL_UUID.ToString().Substring(0, 2) == "01")*/)
                        {
                            clsProductionOrderConfirmation x = new clsProductionOrderConfirmation();

                            x.ProductionOrderID = Convert.ToInt64(item.CREF_ID);
                            x.OperationTypeID = item.COPERATION_TYPE;
                            x.TaskID = Convert.ToInt64(item.CPROD_TASK_ID);
                            x.ProductID = item.CMATERIAL_UUID;
                            x.ProductName = item.TMATERIAL_UUID;
                            x.LogisticArea = item.CLOG_AREA_UUID.Replace("TLP1-FG/", "");
                            x.IdentifiedStockID = item.CISTOCK_UUID.Replace(item.CMATERIAL_UUID + "/", "");
                            x.ConfirmQuantity = Convert.ToDecimal(item.KCINV_QUAN_NORM);

                            listProductionOrderConfirmation.Add(x);
                        }

                        //return listProductionOrder_SupplyOpen;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }
                #endregion
            }

            return listProductionOrderConfirmation;
        }

        public List<clsMatForecastDemand> MatForecastDemand(string Tanent)/* TLP@23 - Material Supply and Demand List */
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            List<clsMatForecastDemand> listMatForecastDemand = new List<clsMatForecastDemand>();

            #region ดึงข้อมูล
            var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZBD406BB883B021000E020DQueryResults?$select=CDATE_TIME,CPRODUCT_ID,UCQUANTITY,KCQUANTITY&$filter=(CCATEGORY eq '17') and (CSTATUS eq '') and startswith(CPRODUCT_ID, '01-')&$top=1000000&$format=json", sapConnect.TanentId);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapMatForecastDemand.Rootobject));
                var p2 = (sapMatForecastDemand.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    foreach (var item in p2.d.results)
                    {
                        clsMatForecastDemand x = new clsMatForecastDemand();

                        x.ProductId = item.CPRODUCT_ID;
                        x.PlanDate = DateTime.ParseExact(item.CDATE_TIME, "dd.MM.yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                        //x.PlanDate = Convert.ToDateTime(item.CDATE_TIME);
                        x.UnitId = item.UCQUANTITY;
                        x.Quantity = Convert.ToDecimal(item.KCQUANTITY);

                        listMatForecastDemand.Add(x);
                    }

                    //return listProductionOrder_SupplyOpen;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
            #endregion

            return listMatForecastDemand;
        }
        public List<clsProductionSupply> ProductionSupply(string Tanent)/* TLP@23-PD-Production Orders By Header Input Products */
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            List<clsProductionSupply> listProductionSupply = new List<clsProductionSupply>();

            #region ดึงข้อมูล
            var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ1671C582C68EF0FE23E3FAQueryResults?$select=CPRODUCT_ID,CPRODUCTION_ORDER_ID_CONTENT,COPEN_QUANTITY_UNIT_CODE,KCFULFILLED_QUANTITY_CONTENT,KCOPEN_QUANTITY_CONTENT,KCPLANNED_QUANTITY_CONTENT&$filter=(CSTATUS_LIFE_CYCLE_STATUS_CODE eq '1' or CSTATUS_LIFE_CYCLE_STATUS_CODE eq '' or CSTATUS_LIFE_CYCLE_STATUS_CODE eq '2' or CSTATUS_LIFE_CYCLE_STATUS_CODE eq '3') and startswith(CPRODUCT_ID, '01-') and startswith(COPERATION_ID, 'SUPPLY')&$top=1000000&$format=json", sapConnect.TanentId);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductionSupply.Rootobject));
                var p2 = (sapProductionSupply.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    foreach (var item in p2.d.results)
                    {
                        clsProductionSupply x = new clsProductionSupply();

                        x.ProductionOrderId = Convert.ToInt64(item.CPRODUCTION_ORDER_ID_CONTENT);
                        x.ProductId = item.CPRODUCT_ID;
                        x.PlanQuantity = Convert.ToDecimal(item.KCPLANNED_QUANTITY_CONTENT);
                        x.FullfillQuantity = Convert.ToDecimal(item.KCFULFILLED_QUANTITY_CONTENT);
                        x.OpenQuantity = Convert.ToDecimal(item.KCOPEN_QUANTITY_CONTENT);
                        x.UnitId = item.COPEN_QUANTITY_UNIT_CODE;

                        listProductionSupply.Add(x);
                    }

                    //return listProductionOrder_SupplyOpen;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
            #endregion

            return listProductionSupply;
        }
        public List<clsProductionOrderHeaderLatestEnd> ProductionOrderHeaderLatestEnd(string Tanent)/* TLP@21-DataCenter-Production Order Header */
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            List<clsProductionOrderHeaderLatestEnd> listProductionOrderHeaderLatestEnd = new List<clsProductionOrderHeaderLatestEnd>();

            #region ดึงข้อมูล
            var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZABBAA2806C7F60F8A28033QueryResults?$select=CMATERIAL_ID,CLATEST_EXEC_PERIOD_END,CPRS_ID,CID_CONTENT,Cs1ANsE8572199D3A8C11&$filter=(CSTATUS_LIFE_CYCLE_STATUS_CODE eq '1' or CSTATUS_LIFE_CYCLE_STATUS_CODE eq '' or CSTATUS_LIFE_CYCLE_STATUS_CODE eq '2' or CSTATUS_LIFE_CYCLE_STATUS_CODE eq '3')&$top=1000000&$format=json", sapConnect.TanentId);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductionOrderHeaderLatestEnd.Rootobject));
                var p2 = (sapProductionOrderHeaderLatestEnd.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    foreach (var item in p2.d.results)
                    {
                        clsProductionOrderHeaderLatestEnd x = new clsProductionOrderHeaderLatestEnd();

                        x.ProductionOrderId = Convert.ToInt64(item.CID_CONTENT);
                        x.ProductId = item.CMATERIAL_ID;
                        x.LatestEndDate = ConvertDatetime(item.CLATEST_EXEC_PERIOD_END);
                        x.SpecId = item.CPRS_ID;
                        x.Wo = item.Cs1ANsE8572199D3A8C11;

                        listProductionOrderHeaderLatestEnd.Add(x);
                    }
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
            #endregion

            return listProductionOrderHeaderLatestEnd;
        }
        public List<clsPurchaseOrderLineStatusNotFinishRM> PurchaseOrderLineStatusNotFinishRM(string Tanent)/* TLP@21-RM-Purchase Order Line Status Not Finish Remain */
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            List<clsPurchaseOrderLineStatusNotFinishRM> lisPurchaseOrderLineStatusNotFinishRM = new List<clsPurchaseOrderLineStatusNotFinishRM>();

            #region ดึงข้อมูล
            var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZE535C80D39DF405B6634C0QueryResults?$select=CITM_DLV_STDT,CPRD_UUID,CCREATION_DATE,CPO_ID,CITM_ID,CQUANTITY_UNIT,CSELLER,KCDLVD_QTY,KCNET_PRC_AMT,KCQUANTITY,KCZBF49E591E41450D9627C1F&$filter=(CITM_LFCYCLE_ST eq '6' or CITM_LFCYCLE_ST eq '7' or CITM_LFCYCLE_ST eq '9') and (CLFCYCLE_ST eq '6' or CLFCYCLE_ST eq '9') and (CPRD_CATEGORY eq 'RM' or CPRD_CATEGORY eq 'RM-01-B' or CPRD_CATEGORY eq 'RM-01-N' or CPRD_CATEGORY eq 'RM-02-B' or CPRD_CATEGORY eq 'RM-02-N' or CPRD_CATEGORY eq 'RM-03-B' or CPRD_CATEGORY eq 'RM-03-N' or CPRD_CATEGORY eq 'RM-04-B' or CPRD_CATEGORY eq 'RM-04-N' or CPRD_CATEGORY eq 'RM-05-B' or CPRD_CATEGORY eq 'RM-05-N' or CPRD_CATEGORY eq 'RM-06-B' or CPRD_CATEGORY eq 'RM-06-N' or CPRD_CATEGORY eq 'RM-07-B' or CPRD_CATEGORY eq 'RM-07-N' or CPRD_CATEGORY eq 'RM-08-B' or CPRD_CATEGORY eq 'RM-08-N' or CPRD_CATEGORY eq 'RM-09-B' or CPRD_CATEGORY eq 'RM-09-N' or CPRD_CATEGORY eq 'RM-10-B' or CPRD_CATEGORY eq 'RM-10-N' or CPRD_CATEGORY eq 'RM-11-B' or CPRD_CATEGORY eq 'RM-11-N' or CPRD_CATEGORY eq 'RM-12-B' or CPRD_CATEGORY eq 'RM-12-N' or CPRD_CATEGORY eq 'RM-13-B' or CPRD_CATEGORY eq 'RM-13-N' or CPRD_CATEGORY eq 'RM-14-B' or CPRD_CATEGORY eq 'RM-14-N' or CPRD_CATEGORY eq 'RM-15-B' or CPRD_CATEGORY eq 'RM-15-N' or CPRD_CATEGORY eq 'RM-16-B' or CPRD_CATEGORY eq 'RM-16-N' or CPRD_CATEGORY eq 'RM-17-B' or CPRD_CATEGORY eq 'RM-17-N' or CPRD_CATEGORY eq 'RM-18-B' or CPRD_CATEGORY eq 'RM-18-N' or CPRD_CATEGORY eq 'RM-19-B' or CPRD_CATEGORY eq 'RM-19-N' or CPRD_CATEGORY eq 'RM-20-B' or CPRD_CATEGORY eq 'RM-20-N' or CPRD_CATEGORY eq 'RM-21-B' or CPRD_CATEGORY eq 'RM-21-N' or CPRD_CATEGORY eq 'RM-22-B' or CPRD_CATEGORY eq 'RM-22-N' or CPRD_CATEGORY eq 'RM-23-B' or CPRD_CATEGORY eq 'RM-23-N' or CPRD_CATEGORY eq 'RM-24-B' or CPRD_CATEGORY eq 'RM-24-N' or CPRD_CATEGORY eq 'RM-25-B' or CPRD_CATEGORY eq 'RM-25-N' or CPRD_CATEGORY eq 'RM-26-B' or CPRD_CATEGORY eq 'RM-26-N' or CPRD_CATEGORY eq 'RM-27-B' or CPRD_CATEGORY eq 'RM-27-N' or CPRD_CATEGORY eq 'RM-28-B' or CPRD_CATEGORY eq 'RM-28-N' or CPRD_CATEGORY eq 'RM-29-B' or CPRD_CATEGORY eq 'RM-29-N' or CPRD_CATEGORY eq 'RM-30-B' or CPRD_CATEGORY eq 'RM-30-N' or CPRD_CATEGORY eq 'RM-31-B' or CPRD_CATEGORY eq 'RM-31-N' or CPRD_CATEGORY eq 'RM-32-B' or CPRD_CATEGORY eq 'RM-32-N' or CPRD_CATEGORY eq 'RM-33-B' or CPRD_CATEGORY eq 'RM-33-N' or CPRD_CATEGORY eq 'RM-34-B' or CPRD_CATEGORY eq 'RM-35-N' or CPRD_CATEGORY eq 'RM-35-B' or CPRD_CATEGORY eq 'RM-33-N' or CPRD_CATEGORY eq 'RM-B' or CPRD_CATEGORY eq 'RM-N') &$top=1000000&$format=json", sapConnect.TanentId);
           

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapPurchaseOrderLineStatusNotFinishRM.Rootobject));
                var p2 = (sapPurchaseOrderLineStatusNotFinishRM.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    foreach (var item in p2.d.results)
                    {
                        clsPurchaseOrderLineStatusNotFinishRM x = new clsPurchaseOrderLineStatusNotFinishRM();

                        x.Supplier = item.CSELLER;
                        x.CreateDate = item.CCREATION_DATE;
                        x.DeliveryDate = item.CITM_DLV_STDT;
                        x.PurchaseOrderId = item.CPO_ID;
                        x.PurchaseOrderItemId = Convert.ToInt32(item.CITM_ID);
                        x.ProductId = item.CPRD_UUID;
                        x.UnitId = item.CQUANTITY_UNIT;
                        x.NetPrice = Convert.ToDecimal(item.KCNET_PRC_AMT);
                        x.OrderedQuantity = Convert.ToDecimal(item.KCQUANTITY);
                        x.DeliveredQuantity = Convert.ToDecimal(item.KCDLVD_QTY);
                        x.RemainQuantity = Convert.ToDecimal(item.KCZBF49E591E41450D9627C1F);

                        lisPurchaseOrderLineStatusNotFinishRM.Add(x);
                    }

                    //return listProductionOrder_SupplyOpen;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
            #endregion
            return lisPurchaseOrderLineStatusNotFinishRM;
        }
        public List<clsStockOverview2> StockOverviewByLocation(string Tanent)/* TLP@21-TLP-Stock Overview By Location */ //, string Dept
        {

            //if (Dept != "PD" && Dept != "PC" && Dept != "TF")
            //{
            //    return null;
            //}
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            List<clsStockOverview2> lisStockOverview = new List<clsStockOverview2>();

            string find = "";
            //if (Dept == "PD")
            //{
            //    find = "(CLOG_AREA_UUID eq 'TLP1-FG/WH03-COMMON-AREA' or CLOG_AREA_UUID eq 'TLP1-FG/WH04-COMMON-AREA') and ";
            //}
            //if (Dept == "PC")
            //{
            //    find = "(CIML_UUID eq 'WH01' or CIML_UUID eq 'WH02') and ";
            //}

            #region ดึงข้อมูล
            var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ31428021ED4BE5691BEEBDQueryResults?$select=CLOG_AREA_UUID,CON_HAND_STOCK_UOM,CMATERIAL_UUID,CIML_UUID,KCON_HAND_STOCK&$filter={1}(CPROD_CAT_UUID eq 'RM' or CPROD_CAT_UUID eq 'RM-01-B' or CPROD_CAT_UUID eq 'RM-01-N' or CPROD_CAT_UUID eq 'RM-02-B' or CPROD_CAT_UUID eq 'RM-02-N' or CPROD_CAT_UUID eq 'RM-03-B' or CPROD_CAT_UUID eq 'RM-03-N' or CPROD_CAT_UUID eq 'RM-04-B' or CPROD_CAT_UUID eq 'RM-04-N' or CPROD_CAT_UUID eq 'RM-05-B' or CPROD_CAT_UUID eq 'RM-05-N' or CPROD_CAT_UUID eq 'RM-06-B' or CPROD_CAT_UUID eq 'RM-06-N' or CPROD_CAT_UUID eq 'RM-07-B' or CPROD_CAT_UUID eq 'RM-07-N' or CPROD_CAT_UUID eq 'RM-08-B' or CPROD_CAT_UUID eq 'RM-08-N' or CPROD_CAT_UUID eq 'RM-09-B' or CPROD_CAT_UUID eq 'RM-09-N' or CPROD_CAT_UUID eq 'RM-10-B' or CPROD_CAT_UUID eq 'RM-10-N' or CPROD_CAT_UUID eq 'RM-11-B' or CPROD_CAT_UUID eq 'RM-11-N' or CPROD_CAT_UUID eq 'RM-12-B' or CPROD_CAT_UUID eq 'RM-12-N' or CPROD_CAT_UUID eq 'RM-13-B' or CPROD_CAT_UUID eq 'RM-13-N' or CPROD_CAT_UUID eq 'RM-14-B' or CPROD_CAT_UUID eq 'RM-14-N' or CPROD_CAT_UUID eq 'RM-15-B' or CPROD_CAT_UUID eq 'RM-15-N' or CPROD_CAT_UUID eq 'RM-16-B' or CPROD_CAT_UUID eq 'RM-16-N' or CPROD_CAT_UUID eq 'RM-17-B' or CPROD_CAT_UUID eq 'RM-17-N' or CPROD_CAT_UUID eq 'RM-18-B' or CPROD_CAT_UUID eq 'RM-18-N' or CPROD_CAT_UUID eq 'RM-19-B' or CPROD_CAT_UUID eq 'RM-19-N' or CPROD_CAT_UUID eq 'RM-20-B' or CPROD_CAT_UUID eq 'RM-20-N' or CPROD_CAT_UUID eq 'RM-21-B' or CPROD_CAT_UUID eq 'RM-21-N' or CPROD_CAT_UUID eq 'RM-22-B' or CPROD_CAT_UUID eq 'RM-22-N' or CPROD_CAT_UUID eq 'RM-23-B' or CPROD_CAT_UUID eq 'RM-23-N' or CPROD_CAT_UUID eq 'RM-24-B' or CPROD_CAT_UUID eq 'RM-24-N' or CPROD_CAT_UUID eq 'RM-25-B' or CPROD_CAT_UUID eq 'RM-25-N' or CPROD_CAT_UUID eq 'RM-26-B' or CPROD_CAT_UUID eq 'RM-26-N' or CPROD_CAT_UUID eq 'RM-27-B' or CPROD_CAT_UUID eq 'RM-27-N' or CPROD_CAT_UUID eq 'RM-28-B' or CPROD_CAT_UUID eq 'RM-28-N' or CPROD_CAT_UUID eq 'RM-29-B' or CPROD_CAT_UUID eq 'RM-29-N' or CPROD_CAT_UUID eq 'RM-30-B' or CPROD_CAT_UUID eq 'RM-30-N' or CPROD_CAT_UUID eq 'RM-31-B' or CPROD_CAT_UUID eq 'RM-31-N' or CPROD_CAT_UUID eq 'RM-32-B' or CPROD_CAT_UUID eq 'RM-32-N' or CPROD_CAT_UUID eq 'RM-33-B' or CPROD_CAT_UUID eq 'RM-33-N' or CPROD_CAT_UUID eq 'RM-34-B' or CPROD_CAT_UUID eq 'RM-34-N' or CPROD_CAT_UUID eq 'RM-35-B' or CPROD_CAT_UUID eq 'RM-35-N' or CPROD_CAT_UUID eq 'RM-B' or CPROD_CAT_UUID eq 'RM-N')&$top=1000000&$format=json", sapConnect.TanentId, find);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapStockOverview2.Rootobject));
                var p2 = (sapStockOverview2.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    var stockPD = p2.d.results.Where(x => x.CLOG_AREA_UUID == "TLP1-FG/WH03-COMMON-AREA" || x.CLOG_AREA_UUID == "TLP1-FG/WH04-COMMON-AREA")
                                                     .GroupBy(x => new { x.CIML_UUID, x.CMATERIAL_UUID, x.CON_HAND_STOCK_UOM })
                                                     .Select(x => new { x.Key.CMATERIAL_UUID, x.Key.CIML_UUID, x.Key.CON_HAND_STOCK_UOM, KCON_HAND_STOCK = x.Sum(y => Convert.ToDecimal(y.KCON_HAND_STOCK)) });
                    foreach (var item in stockPD)
                    {
                        clsStockOverview2 x = new clsStockOverview2();

                        x.MaterialID = item.CMATERIAL_UUID;
                        x.StorageLocationID = item.CIML_UUID;
                        x.OnHand = Convert.ToDecimal(item.KCON_HAND_STOCK);
                        x.OnHand_Uom = item.CON_HAND_STOCK_UOM;

                        lisStockOverview.Add(x);
                    }
                    stockPD = null;

                    var stockPC = p2.d.results.Where(x => x.CIML_UUID == "WH01" || x.CIML_UUID == "WH02" || x.CIML_UUID == "")
                                              .GroupBy(x => new { x.CIML_UUID, x.CMATERIAL_UUID, x.CON_HAND_STOCK_UOM })
                                              .Select(x => new { x.Key.CMATERIAL_UUID, x.Key.CIML_UUID, x.Key.CON_HAND_STOCK_UOM, KCON_HAND_STOCK = x.Sum(y => Convert.ToDecimal(y.KCON_HAND_STOCK)) });
                    foreach (var item in stockPC)
                    {
                        clsStockOverview2 x = new clsStockOverview2();

                        x.MaterialID = item.CMATERIAL_UUID;
                        x.StorageLocationID = item.CIML_UUID;
                        x.OnHand = Convert.ToDecimal(item.KCON_HAND_STOCK);
                        x.OnHand_Uom = item.CON_HAND_STOCK_UOM;

                        lisStockOverview.Add(x);
                    }
                    stockPC = null;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
            #endregion

            return lisStockOverview;
        }
        public List<clsMaterialQuantityConversions> MaterialQuantityConversions(string Tanent)/* TLP@23-PC-Material Quantity Conversions */
        {
            var sapConnect = SapAuth(Tanent);
            System.Globalization.CultureInfo _cultureEngInfo = new System.Globalization.CultureInfo("en-US");

            List<clsMaterialQuantityConversions> listMaterialQuantityConversions = new List<clsMaterialQuantityConversions>();

            #region ดึงข้อมูล
            var uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ7ACDA86D1D94BE9EC62B93QueryResults?$select=CCORRESPOND_QUANTITY_UNIT_CODE,CINTERNAL_ID_CONTENT,UCQUANTITY_CONTENT,KCCORRESPOND_QUANTITY_CONTENT,KCQUANTITY_CONTENT&$filter=startswith(CINTERNAL_ID_CONTENT, '01-')&$top=10000&$format=json", sapConnect.TanentId);

            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapMaterialQuantityConversions.Rootobject));
                var p2 = (sapMaterialQuantityConversions.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    foreach (var item in p2.d.results)
                    {
                        clsMaterialQuantityConversions x = new clsMaterialQuantityConversions();

                        x.ProductId = item.CINTERNAL_ID_CONTENT;
                        x.QuantityQuantity = Convert.ToDecimal(item.KCQUANTITY_CONTENT);
                        x.QuantityUnitId = item.UCQUANTITY_CONTENT;
                        x.CorrespondingQuantity = Convert.ToDecimal(item.KCCORRESPOND_QUANTITY_CONTENT);
                        x.CorrespondingUnitId = item.CCORRESPOND_QUANTITY_UNIT_CODE;

                        listMaterialQuantityConversions.Add(x);
                    }
                    //return listProductionOrder_SupplyOpen;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
            #endregion

            return listMaterialQuantityConversions;
        }

    }
}
