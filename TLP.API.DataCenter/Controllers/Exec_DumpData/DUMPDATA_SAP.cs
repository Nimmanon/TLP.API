using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.clsSapModels;
using TLP.API.DataCenter.clsSapModels.Pre_DumpData;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;


namespace TLP.API.DataCenter.Controllers.Exec_DumpData
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class DUMPDATA_SAP : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        private readonly TLP.API.DataCenter.fnDataSap fnDataSap;
        public DUMPDATA_SAP(dbDataCenter_Context db)
        {
            this.db = db;
            this.fnDataSap = new fnDataSap(db);
        }

        [HttpPost("ProductionProposal_Models")]
        public ActionResult ProductionProposal_Models()
        {
            try
            {
                var execQuery = db.Database.ExecuteSqlRaw("TRUNCATE TABLE dbo.DUMPDATA_ProductionProposal_Models"); // Clear Data In Table

                var s1 = GetProductionPlanningOrder().ToList();
                var s2 = GetReleasedPlanningProductionModel().ToList();
                var s3 = GetMaterialCollection().ToList();

                var pre = (from x in s1
                           join y in s2 on x.SourceOfSupplyLogisticRelationshipUUID equals y.RelationshipUUID into y2
                           from _y in y2.DefaultIfEmpty()
                           join z in s3 on x.MaterialUUID equals z.ObjectID into z2
                           from _z in z2.DefaultIfEmpty()
                           select new DUMPDATA_ProductionProposal_Model
                           {
                               ProposalId = Convert.ToInt64(x.ID),
                               ProductId = (_z == null ? null : _z.InternalID),
                               PlanningQuantity = Convert.ToDecimal(x.Quantity),
                               StartDate = x.StartDateTime,
                               AvailabilityDate = x.AvailabilityDateTime,
                               AX_SO = x.SO_KUT,
                               AX_WO = x.WO_KUT,
                               RPM_Version = (_y == null ? null : _y.ProductionModelID)
                           }).ToList();

                foreach (var add in pre)
                {
                    db.DUMPDATA_ProductionProposal_Models.Add(add);
                }

                db.SaveChanges();

                return StatusCode(200);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }

        private IEnumerable<Pre_ProductionPlanningOrder.Result> GetProductionPlanningOrder()
        {
            var sapConnect = fnDataSap.SapAuth("Prod");

            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/cust/v1/process_production_proposal/ProductionPlanningOrderCollection?$format=json&$filter=LifeCycleStatusCode eq '1' and FixedIndicator eq true&$expand=ProductionPlanningOrderMainMaterialOutput&$top=100000&$inlinecount=allpages", sapConnect.TanentId);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            try
            {
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    string json = response.Content;
                    var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                    var ser = new DataContractJsonSerializer(typeof(Pre_ProductionPlanningOrder.Rootobject));
                    var p2 = (Pre_ProductionPlanningOrder.Rootobject)ser.ReadObject(ms);

                    List<Pre_ProductionPlanningOrder.Result> listProductionPlanningOrder = new List<Pre_ProductionPlanningOrder.Result>();

                    foreach (var item in p2.d.results)
                    {
                        Pre_ProductionPlanningOrder.Result x = new Pre_ProductionPlanningOrder.Result();

                        foreach (var _item in item.ProductionPlanningOrderMainMaterialOutput)
                        {
                            x.ID = item.ID;
                            x.SO_KUT = item.SO_KUT;//item.MODProPlanOr_SOcontent_SDK;
                            x.WO_KUT = item.WO_KUT;//item.MODProPlanOr_WOcontent_SDK;
                            x.StartDateTime = item.StartDateTime;
                            x.EndDateTime = item.EndDateTime;
                            x.SourceOfSupplyLogisticRelationshipUUID = item.SourceOfSupplyLogisticRelationshipUUID;
                            x.MaterialUUID = _item.MaterialUUID.ToString().Replace("-", "");
                            x.Description = _item.Description;
                            x.Quantity = _item.Quantity;
                            x.AvailabilityDateTime = _item.AvailabilityDateTime;

                            listProductionPlanningOrder.Add(x);
                        }
                    }

                    return listProductionPlanningOrder;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
        private IEnumerable<Pre_ReleasedPlanningProductionModel.Result> GetReleasedPlanningProductionModel()
        {
            var sapConnect = fnDataSap.SapAuth("Prod");

            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/cust/v1/process_production_proposal_relationmodel/ReleasedPlanningProductionModelCollection?$expand=SourceOfSupplySourceOfSupplyLogisticRelationship&$format=json&$top=1000000&$inlinecount=allpages", sapConnect.TanentId);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            try
            {
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    string json = response.Content;
                    var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                    var ser = new DataContractJsonSerializer(typeof(Pre_ReleasedPlanningProductionModel.Rootobject));
                    var p2 = (Pre_ReleasedPlanningProductionModel.Rootobject)ser.ReadObject(ms);

                    List<Pre_ReleasedPlanningProductionModel.Result> listReleasedPlanningProductionModel = new List<Pre_ReleasedPlanningProductionModel.Result>();

                    foreach (var item in p2.d.results)
                    {
                        Pre_ReleasedPlanningProductionModel.Result x = new Pre_ReleasedPlanningProductionModel.Result();

                        x.ObjectID = item.ObjectID;
                        x.ProductionModelID = item.ProductionModelID;
                        x.ProductionModelUUID = item.ProductionModelUUID;
                        x.UUID = item.UUID;
                        x.VersionID = item.VersionID;
                        x.RelationshipUUID = item.SourceOfSupplySourceOfSupplyLogisticRelationship.UUID;

                        listReleasedPlanningProductionModel.Add(x);
                    }

                    return listReleasedPlanningProductionModel;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
        private IEnumerable<Pre_Material.Result> GetMaterialCollection()
        {
            var sapConnect = fnDataSap.SapAuth("Prod");

            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/cust/v1/product_data/MaterialCollection?$format=json&$top=1000000&$inlinecount=allpages", sapConnect.TanentId);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            try
            {
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    string json = response.Content;
                    var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                    var ser = new DataContractJsonSerializer(typeof(Pre_Material.Rootobject));
                    var p2 = (Pre_Material.Rootobject)ser.ReadObject(ms);

                    List<Pre_Material.Result> listPre_MaterialCollection = new List<Pre_Material.Result>();

                    foreach (var item in p2.d.results)
                    {
                        Pre_Material.Result x = new Pre_Material.Result();

                        x.ObjectID = item.ObjectID;
                        x.InternalID = item.InternalID;
                        x.Description = item.Description;

                        listPre_MaterialCollection.Add(x);
                    }

                    return listPre_MaterialCollection;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        [HttpPost("Account")]
        public ActionResult Account()
        {
            try
            {
                var sapConnect = fnDataSap.SapAuth("Prod");

                //Odata : tlp_accountdetail
                string uri_Supplier = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/cust/v1/tlp_accountdetail/SupplierCollection?$expand=SupplierFormattedAddressV1&$format=json&$filter=startswith(InternalID, 'S')&$top=1000", sapConnect.TanentId);
                var client_Supplier = new RestClient(uri_Supplier);
                client_Supplier.Timeout = -1;
                var request_Supplier = new RestRequest(Method.GET);
                request_Supplier.AddHeader("Content-Type", "application/json");
                request_Supplier.AddHeader("Accept", "application/json");
                request_Supplier.AddHeader("x-csrf-token", "fetch");
                request_Supplier.AddHeader("Authorization", sapConnect.Authorization);
                request_Supplier.AddHeader("Cookie", sapConnect.Cookie);
                IRestResponse response_Supplier = client_Supplier.Execute(request_Supplier);

                if (response_Supplier.StatusCode == HttpStatusCode.OK)
                {
                    string json = response_Supplier.Content;
                    var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                    var ser = new DataContractJsonSerializer(typeof(sapAccount.Rootobject));
                    var p2 = (sapAccount.Rootobject)ser.ReadObject(ms);

                    if (p2.d.results.Count() > 0)
                    {
                        DateTime now = DateTime.Now;
                        var execQuery = db.Database.ExecuteSqlRaw("DELETE FROM dbo.DUMPDATA_SAP_Accounts WHERE AccountId LIKE 'S%'"); // Clear Data In Table

                        foreach (var item in p2.d.results)
                        {
                            DUMPDATA_SAP_Account x = new DUMPDATA_SAP_Account();

                            x.AccountId = item.InternalID;
                            x.ShortName = item.EShortName_KUT;
                            x.AccountName = item.BusinessPartnerFormattedName;
                            x.Address = item.SupplierFormattedAddressV1[0].FormattedPostalAddressDescription;
                            x.Active = (item.LifeCycleStatusCode == "2" ? true : false);
                            x.LastDumpUpdate = now;

                            db.DUMPDATA_SAP_Accounts.Add(x);
                        }
                    }
                }
                else
                {
                    return StatusCode(400);
                }

                //Odata : tlp_customer
                string uri_Customer = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/cust/v1/tlp_customer/CustomerCollection?$expand=CustomerAddressInformation,CustomerTaxNumber,CustomerCommon&$format=json&$filter=startswith(InternalID, 'C1') or startswith(InternalID, 'C2')&$top=1000");
                var client_Customer = new RestClient(uri_Customer);
                client_Customer.Timeout = -1;
                var request_Customer = new RestRequest(Method.GET);
                request_Customer.AddHeader("Content-Type", "application/json");
                request_Customer.AddHeader("Accept", "application/json");
                request_Customer.AddHeader("x-csrf-token", "fetch");
                request_Customer.AddHeader("Authorization", sapConnect.Authorization);
                request_Customer.AddHeader("Cookie", sapConnect.Cookie);
                IRestResponse response_Customer = client_Customer.Execute(request_Customer);

                if (response_Customer.StatusCode == HttpStatusCode.OK)
                {
                    string json = response_Customer.Content;
                    var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                    var ser = new DataContractJsonSerializer(typeof(sapAccount_Customer.Rootobject));
                    var p2 = (sapAccount_Customer.Rootobject)ser.ReadObject(ms);

                    DateTime now = DateTime.Now;
                    var execQuery = db.Database.ExecuteSqlRaw("DELETE FROM dbo.DUMPDATA_SAP_Accounts WHERE AccountId LIKE 'C%'"); // Clear Data In Table

                    foreach (var item in p2.d.results)
                    {
                        DUMPDATA_SAP_Account x = new DUMPDATA_SAP_Account();

                        x.AccountId = item.InternalID;
                        x.ShortName = item.EOldSupplierCode_KUT;
                        x.AccountName = item.BusinessPartnerFormattedName;
                        x.Address = (item.CustomerAddressInformation.Length == 0 ? null : (item.CustomerAddressInformation[0].StreetName + " " + item.CustomerAddressInformation[0].StreetSuffixName + " " + item.CustomerAddressInformation[0].CityName + " " + item.CustomerAddressInformation[0].StreetPostalCode));
                        if (item.CustomerAddressInformation.Length == 2)
                        {
                            x.Address2 = (item.CustomerAddressInformation.Length == 0 ? null : (item.CustomerAddressInformation[1].StreetName + " " + item.CustomerAddressInformation[1].StreetSuffixName + " " + item.CustomerAddressInformation[1].CityName + " " + item.CustomerAddressInformation[1].StreetPostalCode));
                        }
                        x.BranchID = (item.CustomerCommon.Length == 0 ? null : item.CustomerCommon[0].CusBranchID_MODcontent_SDK);
                        x.BranchName = (item.CustomerCommon.Length == 0 ? null : item.CustomerCommon[0].CusBranchName_MODcontent_SDK);
                        x.TaxNumber = (item.CustomerTaxNumber.Length == 0 ? null : item.CustomerTaxNumber[0].PartyTaxID);
                        x.Active = (item.LifeCycleStatusCode == "2" ? true : false);
                        x.LastDumpUpdate = now;

                        db.DUMPDATA_SAP_Accounts.Add(x);
                    }
                }
                else
                {
                    return StatusCode(400);
                }

                db.SaveChanges();
                return StatusCode(200);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }

        [HttpPost("PurchaseOrderMonitoring")]
        public ActionResult PurchaseOrderMonitoring()
        {
            try
            {
                var sapConnect = fnDataSap.SapAuth("Prod");

                //Report : TLP@21 - Purchase Order Line Status Not Finish Remain

                string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ887667597549493C69BE5CQueryResults?$select=CPRD_UUID,TPRD_UUID,CCREATION_DATE,CPO_ID,CITM_DESCRIPTION,CITM_ID,CLFCYCLE_ST,TLFCYCLE_ST,CSELLER,TSELLER,Cs1ANsAB73644F0C5410B,Cs1ANs7669FD15D9310BF,KCDLVD_QTY,KCNET_PRC_AMT,KCQUANTITY,CITM_DLV_STDT&$top=1000000&$format=json", sapConnect.TanentId);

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
                    var ser = new DataContractJsonSerializer(typeof(sapPurchaseOrderLineStatusNotFinishRemain.Rootobject));
                    var p2 = (sapPurchaseOrderLineStatusNotFinishRemain.Rootobject)ser.ReadObject(ms);

                    if (p2.d.results.Count() > 0)
                    {
                        DateTime now = DateTime.Now;

                        List<DUMPDATA_SAP_ProductionLogOutsourcePO> log = new List<DUMPDATA_SAP_ProductionLogOutsourcePO>();

                        var execQuery = db.Database.ExecuteSqlRaw("TRUNCATE TABLE dbo.DUMPDATA_SAP_PurchaseOrderMonitorings"); // Clear Data In Table                         

                        foreach (var item in p2.d.results.Where(x => (Convert.ToDecimal(x.KCQUANTITY) - Convert.ToDecimal(x.KCDLVD_QTY)) > 0))
                        {
                            DUMPDATA_SAP_PurchaseOrderMonitoring x = new DUMPDATA_SAP_PurchaseOrderMonitoring();
                            DUMPDATA_SAP_ProductionLogOutsourcePO l = new DUMPDATA_SAP_ProductionLogOutsourcePO();

                            x.AccountId = item.CSELLER;
                            l.AccountId = item.CSELLER;

                            x.StatusId = Convert.ToInt32(item.CLFCYCLE_ST);
                            x.StatusName = item.TLFCYCLE_ST;

                            x.PurchaseOrderId = item.CPO_ID;
                            l.PurchaseOrderId = item.CPO_ID;

                            x.PurchaseOrderLine = Convert.ToInt32(item.CITM_ID);
                            l.PurchaseOrderLine = Convert.ToInt32(item.CITM_ID);

                            x.ItemId = item.CPRD_UUID;
                            x.ItemDescription = item.CITM_DESCRIPTION;

                            x.CreatePurchaseDate = item.CCREATION_DATE;
                            l.CreatePurchaseDate = item.CCREATION_DATE;

                            x.Ext_SO = "";
                            x.Ext_PO = item.Cs1ANsAB73644F0C5410B;

                            x.Ext_ProductionOrder = item.Cs1ANs7669FD15D9310BF;
                            l.Ext_ProductionOrder = item.Cs1ANs7669FD15D9310BF;

                            x.OderQty = Convert.ToDecimal(item.KCQUANTITY);
                            l.OderQty = Convert.ToDecimal(item.KCQUANTITY);

                            x.DeliveredQty = Convert.ToDecimal(item.KCDLVD_QTY);
                            x.OpenQty = Convert.ToDecimal(item.KCQUANTITY) - Convert.ToDecimal(item.KCDLVD_QTY);
                            x.LastDumpUpdate = now;

                            x.UnitPrice = item.KCNET_PRC_AMT;
                            l.UnitPrice = item.KCNET_PRC_AMT;

                            x.DeliveredDate = item.CITM_DLV_STDT;
                            l.DeliveredDate = item.CITM_DLV_STDT;

                            var orderID = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(chk => (chk.WO == l.Ext_ProductionOrder || chk.ProductSpecificationID == l.Ext_ProductionOrder || chk.ProductionOrderID.ToString() == l.Ext_ProductionOrder) && chk.MainOrder == true).Select(chk => chk.ProductionOrderID).FirstOrDefault();
                            if (orderID != 0)
                            {
                                l.ProductionOrderID = orderID;
                                log.Add(l);
                            }

                            var del = db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(r => r.PurchaseOrderId == l.PurchaseOrderId && r.PurchaseOrderLine == l.PurchaseOrderLine).FirstOrDefault();
                            if (del != null)
                            {
                                db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Remove(del);
                            }

                            db.DUMPDATA_SAP_PurchaseOrderMonitorings.Add(x);
                        }

                        db.SaveChanges();

                        db.DUMPDATA_SAP_ProductionLogOutsourcePOs.AddRange(log);
                        db.SaveChanges();

                    }
                    return StatusCode(200);
                }
                else
                {
                    return StatusCode(400);
                }

            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }

        //[HttpPost("PurchaseOrderMonitoring2")]
        //public ActionResult PurchaseOrderMonitoring2()
        //{
        //    try
        //    {
        //        var sapConnect = fnDataSap.SapAuth("Prod");

        //        string uri = $"https://my{sapConnect.TanentId}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/" +
        //                     "RPZ887667597549493C69BE5CQueryResults?$select=CPRD_UUID,TPRD_UUID,CCREATION_DATE,CPO_ID,CITM_DESCRIPTION," +
        //                     "CITM_ID,CLFCYCLE_ST,TLFCYCLE_ST,CSELLER,TSELLER,Cs1ANsAB73644F0C5410B,Cs1ANs7669FD15D9310BF," +
        //                     "KCDLVD_QTY,KCNET_PRC_AMT,KCQUANTITY,CITM_DLV_STDT&$top=1000000&$format=json";

        //        var client = new RestClient(uri) { Timeout = -1 };
        //        var request = new RestRequest(Method.GET);
        //        request.AddHeader("Content-Type", "application/json");
        //        request.AddHeader("Accept", "application/json");
        //        request.AddHeader("x-csrf-token", "fetch");
        //        request.AddHeader("Authorization", sapConnect.Authorization);
        //        request.AddHeader("Cookie", sapConnect.Cookie);

        //        var response = client.Execute(request);

        //        if (response.StatusCode != HttpStatusCode.OK)
        //            return StatusCode(400, "Failed to connect SAP OData.");

        //        if (string.IsNullOrWhiteSpace(response.Content))
        //            return StatusCode(400, "SAP response is empty.");

        //        sapPurchaseOrderLineStatusNotFinishRemain.Rootobject p2;
        //        using (var ms = new MemoryStream(Encoding.UTF8.GetBytes(response.Content)))
        //        {
        //            var ser = new DataContractJsonSerializer(typeof(sapPurchaseOrderLineStatusNotFinishRemain.Rootobject));
        //            p2 = (sapPurchaseOrderLineStatusNotFinishRemain.Rootobject)ser.ReadObject(ms);
        //        }

        //        if (p2?.d?.results == null || !p2.d.results.Any())
        //            return StatusCode(204, "No data found from SAP.");

        //        var now = DateTime.Now;

        //        // ✅ เตรียมข้อมูลไว้ในหน่วยความจำก่อน
        //        var monitoringList = new List<DUMPDATA_SAP_PurchaseOrderMonitoring>();
        //        var logList = new List<DUMPDATA_SAP_ProductionLogOutsourcePO>();

        //        foreach (var item in p2.d.results.Where(x =>
        //            decimal.TryParse(x.KCQUANTITY, out var qty) &&
        //            decimal.TryParse(x.KCDLVD_QTY, out var delivered) &&
        //            (qty - delivered) > 0))
        //        {
        //            var x = new DUMPDATA_SAP_PurchaseOrderMonitoring
        //            {
        //                AccountId = item.CSELLER,
        //                StatusId = Convert.ToInt32(item.CLFCYCLE_ST),
        //                StatusName = item.TLFCYCLE_ST,
        //                PurchaseOrderId = item.CPO_ID,
        //                PurchaseOrderLine = Convert.ToInt32(item.CITM_ID),
        //                ItemId = item.CPRD_UUID,
        //                ItemDescription = item.CITM_DESCRIPTION,
        //                CreatePurchaseDate = item.CCREATION_DATE,
        //                Ext_SO = "",
        //                Ext_PO = item.Cs1ANsAB73644F0C5410B,
        //                Ext_ProductionOrder = item.Cs1ANs7669FD15D9310BF,
        //                OderQty = Convert.ToDecimal(item.KCQUANTITY),
        //                DeliveredQty = Convert.ToDecimal(item.KCDLVD_QTY),
        //                OpenQty = Convert.ToDecimal(item.KCQUANTITY) - Convert.ToDecimal(item.KCDLVD_QTY),
        //                LastDumpUpdate = now,
        //                UnitPrice = item.KCNET_PRC_AMT,
        //                DeliveredDate = item.CITM_DLV_STDT
        //            };
        //            monitoringList.Add(x);

        //            var l = new DUMPDATA_SAP_ProductionLogOutsourcePO
        //            {
        //                AccountId = item.CSELLER,
        //                PurchaseOrderId = item.CPO_ID,
        //                PurchaseOrderLine = Convert.ToInt32(item.CITM_ID),
        //                CreatePurchaseDate = item.CCREATION_DATE,
        //                Ext_ProductionOrder = item.Cs1ANs7669FD15D9310BF,
        //                OderQty = Convert.ToDecimal(item.KCQUANTITY),
        //                UnitPrice = item.KCNET_PRC_AMT,
        //                DeliveredDate = item.CITM_DLV_STDT
        //            };

        //            // หา ProductionOrderID
        //            var orderID = db.DUMPDATA_SAP_ProductionOrderHeaders
        //                .Where(chk =>
        //                    (chk.WO == l.Ext_ProductionOrder ||
        //                     chk.ProductSpecificationID == l.Ext_ProductionOrder ||
        //                     chk.ProductionOrderID.ToString() == l.Ext_ProductionOrder)
        //                    && chk.MainOrder)
        //                .Select(chk => chk.ProductionOrderID)
        //                .FirstOrDefault();

        //            if (orderID != 0)
        //            {
        //                l.ProductionOrderID = orderID;
        //                logList.Add(l);
        //            }

        //            // ลบ record เก่าใน Log
        //            var oldLog = db.DUMPDATA_SAP_ProductionLogOutsourcePOs
        //                .FirstOrDefault(r => r.PurchaseOrderId == l.PurchaseOrderId && r.PurchaseOrderLine == l.PurchaseOrderLine);

        //            if (oldLog != null)
        //                db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Remove(oldLog);
        //        }

        //        // ✅ ตอนนี้เราพร้อม insert แล้ว → truncate แล้ว add ทั้งหมดทีเดียว
        //        db.Database.ExecuteSqlRaw("TRUNCATE TABLE dbo.DUMPDATA_SAP_PurchaseOrderMonitorings");

        //        db.DUMPDATA_SAP_PurchaseOrderMonitorings.AddRange(monitoringList);
        //        db.DUMPDATA_SAP_ProductionLogOutsourcePOs.AddRange(logList);
        //        db.SaveChanges();

        //        return StatusCode(200);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(400, ex.Message);
        //    }
        //}



        [HttpPost("PurchaseOrderMonitoring/{groupOS}")]
        public ActionResult PurchaseOrderMonitoring_ByGroup(string groupOS)
        {
            try
            {
                var sapConnect = fnDataSap.SapAuth("Prod");

                string findAcc = "";
                var acc = db.DUMPDATA_SAP_Accounts.Where(x => x.Active == true && x.ShortName == groupOS).Select(x => x.AccountId).ToList();
                if (acc.Count > 0)
                {
                    foreach (var item in acc)
                    {
                        findAcc = findAcc + (findAcc.Length > 0 ? " or " : "") + "CSELLER eq '" + item + "'";
                    }
                }
                else
                {
                    return StatusCode(400, "ไม่พบ Account ID ใน DUMP TABLE");
                }

                //Report : TLP@21 - Purchase Order Line Status Not Finish Remain
                string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ887667597549493C69BE5CQueryResults?$select=CPRD_UUID,TPRD_UUID,CCREATION_DATE,CPO_ID,CITM_DESCRIPTION,CITM_ID,CLFCYCLE_ST,TLFCYCLE_ST,CSELLER,TSELLER,Cs1ANsAB73644F0C5410B,Cs1ANs7669FD15D9310BF,KCDLVD_QTY,KCNET_PRC_AMT,KCQUANTITY&$top=1000000&$format=json&$filter={1}", sapConnect.TanentId, findAcc);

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
                    var ser = new DataContractJsonSerializer(typeof(sapPurchaseOrderLineStatusNotFinishRemain.Rootobject));
                    var p2 = (sapPurchaseOrderLineStatusNotFinishRemain.Rootobject)ser.ReadObject(ms);

                    if (p2.d.results.Count() > 0)
                    {
                        DateTime now = DateTime.Now;

                        string execFind = "";
                        if (acc.Count > 0)
                        {
                            foreach (var item in acc)
                            {
                                execFind = execFind + (execFind.Length > 0 ? " , " : "") + "'" + item + "'"; ;
                            }
                        }

                        List<DUMPDATA_SAP_ProductionLogOutsourcePO> log = new List<DUMPDATA_SAP_ProductionLogOutsourcePO>();

                        string stringQuery = String.Format("DELETE FROM dbo.DUMPDATA_SAP_PurchaseOrderMonitorings WHERE AccountId In ({0})", execFind);
                        var execQuery = db.Database.ExecuteSqlRaw(stringQuery); // Clear Data In Table

                        foreach (var item in p2.d.results.Where(x => (Convert.ToDecimal(x.KCQUANTITY) - Convert.ToDecimal(x.KCDLVD_QTY)) > 0 && (x.CLFCYCLE_ST == "6" || x.CLFCYCLE_ST == "9")))
                        {
                            DUMPDATA_SAP_PurchaseOrderMonitoring x = new DUMPDATA_SAP_PurchaseOrderMonitoring();
                            DUMPDATA_SAP_ProductionLogOutsourcePO l = new DUMPDATA_SAP_ProductionLogOutsourcePO();

                            x.AccountId = item.CSELLER;
                            l.AccountId = item.CSELLER;

                            x.StatusId = Convert.ToInt32(item.CLFCYCLE_ST);
                            x.StatusName = item.TLFCYCLE_ST;

                            x.PurchaseOrderId = item.CPO_ID;
                            l.PurchaseOrderId = item.CPO_ID;

                            x.PurchaseOrderLine = Convert.ToInt32(item.CITM_ID);
                            l.PurchaseOrderLine = Convert.ToInt32(item.CITM_ID);

                            x.ItemId = item.CPRD_UUID;
                            x.ItemDescription = item.CITM_DESCRIPTION;

                            x.CreatePurchaseDate = item.CCREATION_DATE;
                            l.CreatePurchaseDate = item.CCREATION_DATE;

                            x.Ext_SO = "";
                            x.Ext_PO = item.Cs1ANsAB73644F0C5410B;

                            x.Ext_ProductionOrder = item.Cs1ANs7669FD15D9310BF;
                            l.Ext_ProductionOrder = item.Cs1ANs7669FD15D9310BF;

                            x.OderQty = Convert.ToDecimal(item.KCQUANTITY);
                            l.OderQty = Convert.ToDecimal(item.KCQUANTITY);

                            x.DeliveredQty = Convert.ToDecimal(item.KCDLVD_QTY);
                            x.OpenQty = Convert.ToDecimal(item.KCQUANTITY) - Convert.ToDecimal(item.KCDLVD_QTY);
                            x.LastDumpUpdate = now;

                            x.UnitPrice = item.KCNET_PRC_AMT;
                            l.UnitPrice = item.KCNET_PRC_AMT;


                            var orderID = db.DUMPDATA_SAP_ProductionOrderHeaders.Where(chk => (chk.WO == l.Ext_ProductionOrder || chk.ProductSpecificationID == l.Ext_ProductionOrder || chk.ProductionOrderID.ToString() == l.Ext_ProductionOrder) && chk.MainOrder == true).Select(chk => chk.ProductionOrderID).FirstOrDefault();
                            if (orderID != 0)
                            {
                                l.ProductionOrderID = orderID;
                                log.Add(l);
                            }


                            var del = db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Where(r => r.PurchaseOrderId == l.PurchaseOrderId && r.PurchaseOrderLine == l.PurchaseOrderLine).FirstOrDefault();
                            if (del != null)
                            {
                                db.DUMPDATA_SAP_ProductionLogOutsourcePOs.Remove(del);
                            }

                            db.DUMPDATA_SAP_PurchaseOrderMonitorings.Add(x);
                        }

                        db.SaveChanges();

                        db.DUMPDATA_SAP_ProductionLogOutsourcePOs.AddRange(log);
                        db.SaveChanges();

                        NotificationNotReleasedBySupplier(groupOS);
                    }

                    return StatusCode(200);
                }
                else
                {
                    return StatusCode(400);
                }

            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }
        private void NotificationNotReleasedBySupplier(string groupOS)
        {
            var sapConnect = fnDataSap.SapAuth("Prod");

            string findAcc = "";
            string sqlAcc = "";
            var acc = db.DUMPDATA_SAP_Accounts.Where(x => x.Active == true && x.ShortName == groupOS).Select(x => x.AccountId).ToList();
            if (acc.Count > 0)
            {
                foreach (var item in acc)
                {
                    findAcc = findAcc + (findAcc.Length > 0 ? " or " : "") + "CSELLER eq '" + item + "'";

                    sqlAcc = sqlAcc + (sqlAcc.Length > 0 ? " , " : "") + "'" + item + "'";
                }
            }
            else
            {
                return;
            }

            ////Test
            //string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZB732F024EA3537EC904283QueryResults?$top=10000&$format=json&$select=CDEL_CANCELLATION_STATUS,TDEL_CANCELLATION_STATUS,CDEL_NOTIF_ID,CPRODUCT_UUID,CPO_UUID,CPO_ITM_UUID,Cs1ANs909E856135CD999,KCDEL_QTY,CDEL_ITEM_ID,KCNET_PRC_AMT,CSELLER&$filter={1}", sapConnect.TanentId, findAcc);

            //Prod : TLP@21 - OS - Notification Not Released With Product Category
            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ624511589D4F04339F6560QueryResults?$top=10000&$format=json&$select=CDEL_CANCELLATION_STATUS,TDEL_CANCELLATION_STATUS,CDEL_NOTIF_ID,CPRODUCT_UUID,CPO_UUID,CPO_ITM_UUID,Cs1ANs034CC7859FC6DF5,KCDEL_QTY,CDEL_ITEM_ID,KCNET_PRC_AMT,CSELLER&$filter={1}", sapConnect.TanentId, findAcc);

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
                var ser = new DataContractJsonSerializer(typeof(sapNotificationNotReleased.Rootobject));
                var p2 = (sapNotificationNotReleased.Rootobject)ser.ReadObject(ms);

                string query = string.Format("DELETE FROM dbo.DUMPDATA_SAP_Notification_NotReleaseds WHERE SupplierId IN ( {0} )", sqlAcc);
                var execQuery = db.Database.ExecuteSqlRaw(query); // Clear Data In Table

                foreach (var item in p2.d.results)
                {
                    DUMPDATA_SAP_Notification_NotReleased x = new DUMPDATA_SAP_Notification_NotReleased();

                    x.PurchaseOrderId = item.CPO_UUID;
                    x.PurchaseOrderLine = Convert.ToInt32(item.CPO_ITM_UUID);
                    x.NotificationId = item.CDEL_NOTIF_ID;
                    x.NotificationLine = item.CDEL_ITEM_ID;
                    x.DocId = item.Cs1ANs034CC7859FC6DF5;
                    x.Cancel = Convert.ToInt32(item.CDEL_CANCELLATION_STATUS) == 4 ? true : false;
                    x.ItemId = item.CPRODUCT_UUID;
                    x.DeliveredQty = Convert.ToDecimal(item.KCDEL_QTY);
                    x.SupplierId = item.CSELLER;
                    x.NetPrice = Convert.ToDecimal(item.KCNET_PRC_AMT);

                    db.DUMPDATA_SAP_Notification_NotReleaseds.Add(x);
                }

                db.SaveChanges();
            }
        }

        [HttpPost("NotificationNotReleased")]
        public ActionResult NotificationNotReleased()
        {

            var sapConnect = fnDataSap.SapAuth("Prod");

            ////Test
            //string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZB732F024EA3537EC904283QueryResults?$top=10000&$format=json&$select=CDEL_CANCELLATION_STATUS,TDEL_CANCELLATION_STATUS,CDEL_NOTIF_ID,CPRODUCT_UUID,CPO_UUID,CPO_ITM_UUID,Cs1ANs909E856135CD999,KCDEL_QTY,CDEL_ITEM_ID,KCNET_PRC_AMT,CSELLER", sapConnect.TanentId);

            //Prod : TLP@21 - OS - Notification Not Released With Product Category
            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ624511589D4F04339F6560QueryResults?$top=10000&$format=json&$select=CDEL_CANCELLATION_STATUS,TDEL_CANCELLATION_STATUS,CDEL_NOTIF_ID,CPRODUCT_UUID,CPO_UUID,CPO_ITM_UUID,Cs1ANs034CC7859FC6DF5,KCDEL_QTY,CDEL_ITEM_ID,KCNET_PRC_AMT,CSELLER", sapConnect.TanentId);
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
                var ser = new DataContractJsonSerializer(typeof(sapNotificationNotReleased.Rootobject));
                var p2 = (sapNotificationNotReleased.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    var execQuery = db.Database.ExecuteSqlRaw("TRUNCATE TABLE dbo.DUMPDATA_SAP_Notification_NotReleaseds"); // Clear Data In Table

                    foreach (var item in p2.d.results)
                    {
                        DUMPDATA_SAP_Notification_NotReleased x = new DUMPDATA_SAP_Notification_NotReleased();

                        x.PurchaseOrderId = item.CPO_UUID;
                        x.PurchaseOrderLine = Convert.ToInt32(item.CPO_ITM_UUID);
                        x.NotificationId = item.CDEL_NOTIF_ID;
                        x.NotificationLine = item.CDEL_ITEM_ID;
                        x.DocId = item.Cs1ANs034CC7859FC6DF5;
                        x.Cancel = Convert.ToInt32(item.CDEL_CANCELLATION_STATUS) == 4 ? true : false;
                        x.ItemId = item.CPRODUCT_UUID;
                        x.DeliveredQty = Convert.ToDecimal(item.KCDEL_QTY);
                        x.SupplierId = item.CSELLER;
                        x.NetPrice = Convert.ToDecimal(item.KCNET_PRC_AMT);

                        db.DUMPDATA_SAP_Notification_NotReleaseds.Add(x);
                    }

                    db.SaveChanges();
                }

                return StatusCode(200);
            }
            else
            {
                return StatusCode(400);
            }
        }

        [HttpPost("NotificationNotReleased/{NotiId}")]
        public ActionResult NotificationNotReleased(string NotiId)
        {
            var sapConnect = fnDataSap.SapAuth("Prod");

            ////Test
            //string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZB732F024EA3537EC904283QueryResults?$top=10000&$format=json&$select=CDEL_CANCELLATION_STATUS,TDEL_CANCELLATION_STATUS,CDEL_NOTIF_ID,CPRODUCT_UUID,CPO_UUID,CPO_ITM_UUID,Cs1ANs909E856135CD999,KCDEL_QTY,CDEL_ITEM_ID,KCNET_PRC_AMT,CSELLER&$filter=CDEL_NOTIF_ID eq '{1}'", sapConnect.TanentId, NotiId);

            //Prod : TLP@21-OS-Notification Not Released With Product Category
            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ624511589D4F04339F6560QueryResults?$top=10000&$format=json&$select=CDEL_CANCELLATION_STATUS,TDEL_CANCELLATION_STATUS,CDEL_NOTIF_ID,CPRODUCT_UUID,CPO_UUID,CPO_ITM_UUID,Cs1ANs034CC7859FC6DF5,KCDEL_QTY,CDEL_ITEM_ID,KCNET_PRC_AMT,CSELLER&$filter=CDEL_NOTIF_ID eq '{1}'", sapConnect.TanentId, NotiId);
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
                var ser = new DataContractJsonSerializer(typeof(sapNotificationNotReleased.Rootobject));
                var p2 = (sapNotificationNotReleased.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    string query = string.Format("DELETE FROM dbo.DUMPDATA_SAP_Notification_NotReleaseds WHERE NotificationId ='{0}'", NotiId);
                    var execQuery = db.Database.ExecuteSqlRaw(query); // Clear Data In Table

                    foreach (var item in p2.d.results)
                    {
                        DUMPDATA_SAP_Notification_NotReleased x = new DUMPDATA_SAP_Notification_NotReleased();

                        x.PurchaseOrderId = item.CPO_UUID;
                        x.PurchaseOrderLine = Convert.ToInt32(item.CPO_ITM_UUID);
                        x.NotificationId = item.CDEL_NOTIF_ID;
                        x.NotificationLine = item.CDEL_ITEM_ID;
                        x.DocId = item.Cs1ANs034CC7859FC6DF5;
                        x.Cancel = Convert.ToInt32(item.CDEL_CANCELLATION_STATUS) == 4 ? true : false;
                        x.ItemId = item.CPRODUCT_UUID;
                        x.DeliveredQty = Convert.ToDecimal(item.KCDEL_QTY);
                        x.SupplierId = item.CSELLER;
                        x.NetPrice = Convert.ToDecimal(item.KCNET_PRC_AMT);
                        db.DUMPDATA_SAP_Notification_NotReleaseds.Add(x);
                    }

                    db.SaveChanges();
                }

                return StatusCode(200);
            }
            else
            {
                return StatusCode(400);
            }
        }

        [HttpPost("MaterialData")]
        public ActionResult MaterialData()
        {
            var sapConnect = fnDataSap.SapAuth("Prod");

            //Odata : tlp_productdata
            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/cust/v1/tlp_productdata/MaterialCollection?$format=json&$expand=MaterialText,MaterialSupplyPlanningProcessInformation&$top=100000&$filter=startswith(InternalID,'01')", sapConnect.TanentId);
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
                var ser = new DataContractJsonSerializer(typeof(sapProductDataMasterDetail.Rootobject));
                var p2 = (sapProductDataMasterDetail.Rootobject)ser.ReadObject(ms);

                // var execQuery = db.Database.ExecuteSqlRaw("TRUNCATE TABLE dbo.DUMPDATA_SAP_ProductDatas"); // Clear Data In Table

                if (p2.d.results.Count() > 0)
                {

                    var q = db.DUMPDATA_SAP_MaterialDatas.Select(x => x).ToList();

                    foreach (var item in p2.d.results)
                    {
                        string ProductId = item.InternalID;
                        string ProductName = item.Description;
                        string ProductDetail = item.MaterialText.Where(x => x.TypeCode == "10006").Select(x => x.Text == null ? null : x.Text.Substring(0, x.Text.Length > 80 ? 80 : x.Text.Length)).SingleOrDefault();
                        string ProductCust = item.InternalID.Substring(6, 6);
                        string ProductCategory = item.ProductCategoryInternalID;
                        string AxPartNo = item.EAXPartNo_KUT;
                        string UnitCode = item.PlanningMeasureUnitCode;
                        //decimal ProductWeight = Convert.ToDecimal(item.MaterialQuantityCharacteristic.Where(x => x.CharacteristicQuantityTypeCode == "NET_WT").Select(x => x == null ? "0" : x.CharacteristicQuantity).FirstOrDefault());
                        decimal ProductPacking = Convert.ToDecimal(item.MaterialSupplyPlanningProcessInformation.Where(x => x.DefaultProcurementMethodCode == "4").Select(x => x == null ? "0" : x.LotSizeRoundingQuantity).FirstOrDefault());
                        decimal PlannedDeliveryDuration = Convert.ToDecimal(item.MaterialSupplyPlanningProcessInformation.Where(x => x.DefaultProcurementMethodCode == "4").Select(x => x == null ? "0" : (x.PlannedDeliveryDuration == "" ? "0" : x.PlannedDeliveryDuration.Replace("P", "").Replace("D", ""))).FirstOrDefault());
                        decimal MinimumLotSizeQuantity = Convert.ToDecimal(item.MaterialSupplyPlanningProcessInformation.Where(x => x.DefaultProcurementMethodCode == "4").Select(x => x == null ? "0" : x.MinimumLotSizeQuantity).FirstOrDefault());
                        decimal MaximumLotSizeQuantity = Convert.ToDecimal(item.MaterialSupplyPlanningProcessInformation.Where(x => x.DefaultProcurementMethodCode == "4").Select(x => x == null ? "0" : x.MaximumLotSizeQuantity).FirstOrDefault());

                        decimal RM_ProductPacking = Convert.ToDecimal(item.MaterialSupplyPlanningProcessInformation.Where(x => x.DefaultProcurementMethodCode == "2").Select(x => x == null ? "0" : x.LotSizeRoundingQuantity).FirstOrDefault());
                        decimal RM_PlannedDeliveryDuration = Convert.ToDecimal(item.MaterialSupplyPlanningProcessInformation.Where(x => x.DefaultProcurementMethodCode == "2").Select(x => x == null ? "0" : (x.PlannedDeliveryDuration == "" ? "0" : x.PlannedDeliveryDuration.Replace("P", "").Replace("D", ""))).FirstOrDefault());
                        decimal RM_MinimumLotSizeQuantity = Convert.ToDecimal(item.MaterialSupplyPlanningProcessInformation.Where(x => x.DefaultProcurementMethodCode == "2").Select(x => x == null ? "0" : x.MinimumLotSizeQuantity).FirstOrDefault());
                        decimal RM_MaximumLotSizeQuantity = Convert.ToDecimal(item.MaterialSupplyPlanningProcessInformation.Where(x => x.DefaultProcurementMethodCode == "2").Select(x => x == null ? "0" : x.MaximumLotSizeQuantity).FirstOrDefault());

                        var tmp = q.Where(x => x.ProductId == ProductId).Select(x => x).FirstOrDefault();

                        if (tmp != null)
                        {
                            if (ProductId != tmp.ProductId
                                || ProductName != tmp.ProductName
                                || ProductDetail != tmp.ProductDetail
                                || ProductCust != tmp.ProductCust
                                || AxPartNo != tmp.AxPartNo
                                || UnitCode != tmp.UnitCode
                                //|| ProductWeight != tmp.ProductWeight
                                || ProductPacking != tmp.ProductPacking
                                || PlannedDeliveryDuration != tmp.PlannedDeliveryDuration
                                || MinimumLotSizeQuantity != tmp.MinimumLotSizeQuantity
                                || MaximumLotSizeQuantity != tmp.MaximumLotSizeQuantity
                                || RM_ProductPacking != tmp.RM_ProductPacking
                                || RM_PlannedDeliveryDuration != tmp.RM_PlannedDeliveryDuration
                                || RM_MinimumLotSizeQuantity != tmp.RM_MinimumLotSizeQuantity
                                || RM_MaximumLotSizeQuantity != tmp.RM_MaximumLotSizeQuantity)
                            {
                                try
                                {
                                    db.DUMPDATA_SAP_MaterialDatas.Remove(tmp);
                                    db.SaveChanges();
                                }
                                catch (Exception)
                                {
                                    continue;
                                }

                            }
                            else
                            {
                                continue;
                            }
                        }

                        DUMPDATA_SAP_MaterialData x = new DUMPDATA_SAP_MaterialData();

                        x.ProductId = ProductId;
                        x.ProductName = ProductName;
                        x.ProductDetail = ProductDetail;
                        x.ProductCust = ProductCust;
                        x.ProductCatId = ProductCategory;
                        x.AxPartNo = AxPartNo;
                        x.UnitCode = UnitCode;
                        //x.ProductWeight = ProductWeight;
                        x.ProductPacking = ProductPacking;
                        x.PlannedDeliveryDuration = PlannedDeliveryDuration;
                        x.MinimumLotSizeQuantity = MinimumLotSizeQuantity;
                        x.MaximumLotSizeQuantity = MaximumLotSizeQuantity;
                        x.RM_ProductPacking = RM_ProductPacking;
                        x.RM_PlannedDeliveryDuration = RM_PlannedDeliveryDuration;
                        x.RM_MinimumLotSizeQuantity = RM_MinimumLotSizeQuantity;
                        x.RM_MaximumLotSizeQuantity = RM_MaximumLotSizeQuantity;

                        try
                        {
                            db.DUMPDATA_SAP_MaterialDatas.Add(x);
                        }
                        catch (Exception)
                        {

                        }

                    }

                    db.SaveChanges();
                }

                return StatusCode(200);
            }
            else
            {
                return StatusCode(400);
            }
        }

        class CartonSize
        {
            public string matprod_CartonSize_MOD_SDK { get; set; }
            public string CartonSizeName { get; set; }
        }
        List<CartonSize> listCartonSize = new List<CartonSize>()  {
                new CartonSize(){ matprod_CartonSize_MOD_SDK = "102", CartonSizeName="BOX-A1 (Sml. Plastic Box (30x22x13 cm.)"},
                new CartonSize(){ matprod_CartonSize_MOD_SDK = "103", CartonSizeName="BOX-A2 (Med. Plastic Box (30x45.5x13 cm.)"},
                new CartonSize(){ matprod_CartonSize_MOD_SDK = "104", CartonSizeName="BOX-A3 (Big Plastic Box (30x45.5x23 cm.)"},
                new CartonSize(){ matprod_CartonSize_MOD_SDK = "105", CartonSizeName="BOX-A4 (Big Carton Box (0.70kg.))"},
                new CartonSize(){ matprod_CartonSize_MOD_SDK = "106", CartonSizeName="BOX-A5 (Med. Carton Box (0.20kg.))"},
                new CartonSize(){ matprod_CartonSize_MOD_SDK = "107", CartonSizeName="BOX-A6 (Sml. Carton Box (0.10kg.))"},
                new CartonSize(){ matprod_CartonSize_MOD_SDK = "108", CartonSizeName="Plastic bag (Plastic bag)"}
            };

        [HttpPost("ProductData")]
        public ActionResult ProductData()
        {
            var sapConnect = fnDataSap.SapAuth("Prod");

            //Odata : tlp_productdata
            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/cust/v1/tlp_productdata/MaterialCollection?$format=json&$expand=MaterialText,MaterialQuantityCharacteristic&$top=100000&$filter=startswith(InternalID,'02')", sapConnect.TanentId);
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
                var ser = new DataContractJsonSerializer(typeof(sapProductDataMasterDetail.Rootobject));
                var p2 = (sapProductDataMasterDetail.Rootobject)ser.ReadObject(ms);

                // var execQuery = db.Database.ExecuteSqlRaw("TRUNCATE TABLE dbo.DUMPDATA_SAP_ProductDatas"); // Clear Data In Table

                if (p2.d.results.Count() > 0)
                {
                    var q = db.DUMPDATA_SAP_ProductDatas.Select(x => x).ToList();

                    foreach (var item in p2.d.results)
                    {
                        string ProductId = item.InternalID;
                        string ProductName = item.Description;
                        string ProductDetail = item.MaterialText.Where(x => x.TypeCode == "10006").Select(x => x.Text).SingleOrDefault();
                        string ProductCust = item.InternalID.Substring(6, 6);
                        string ProductCategory = item.ProductCategoryInternalID;
                        string AxPartNo = item.EAXPartNo_KUT;
                        string UnitCode = item.PlanningMeasureUnitCode;
                        decimal ProductWeight = Convert.ToDecimal(item.MaterialQuantityCharacteristic.Where(x => x.CharacteristicQuantityTypeCode == "NET_WT").Select(x => x == null ? "0" : x.CharacteristicQuantity).FirstOrDefault());
                        decimal ProductPacking = Convert.ToDecimal(item.MaterialQuantityCharacteristic.Where(x => x.CharacteristicQuantityTypeCode == "GROSS_VOL" && x.unitCode == "MTQ").Select(x => x == null ? "0" : x.CharacteristicQuantity).FirstOrDefault());
                        decimal PackingWeight = Convert.ToDecimal(item.MaterialQuantityCharacteristic.Where(x => x.CharacteristicQuantityTypeCode == "GROSS_WT" && x.unitCode == "KGM").Select(x => x == null ? "0" : x.CharacteristicQuantity).FirstOrDefault());
                        string CartonSize = listCartonSize.Where(x => x.matprod_CartonSize_MOD_SDK == item.matprod_CartonSize_MOD_SDK).Select(x => x.CartonSizeName).FirstOrDefault();
                        string GroupOS = item.EGroup_KUT;
                        string Line = item.ELine_KUT;

                        var tmp = q.Where(x => x.ProductId == ProductId).Select(x => x).FirstOrDefault();

                        if (tmp != null)
                        {
                            if (ProductId != tmp.ProductId
                                || ProductName != tmp.ProductName
                                || ProductDetail != tmp.ProductDetail
                                || ProductCust != tmp.ProductCust
                                || AxPartNo != tmp.AxPartNo
                                || UnitCode != tmp.UnitCode
                                || ProductWeight != tmp.ProductWeight
                                || ProductPacking != tmp.ProductPacking
                                || PackingWeight != tmp.PackingWeight
                                || CartonSize != tmp.CartonSize
                                || GroupOS != tmp.GroupOS
                                || Line != tmp.Line)
                            {
                                try
                                {
                                    db.DUMPDATA_SAP_ProductDatas.Remove(tmp);
                                    db.SaveChanges();
                                }
                                catch (Exception)
                                {
                                    continue;
                                }

                            }
                            else
                            {
                                continue;
                            }
                        }

                        try
                        {
                            DUMPDATA_SAP_ProductData x = new DUMPDATA_SAP_ProductData();

                            x.ProductId = ProductId;
                            x.ProductName = ProductName;
                            x.ProductDetail = ProductDetail;
                            x.ProductCust = ProductCust;
                            x.ProductCatId = ProductCategory;
                            x.AxPartNo = AxPartNo;
                            x.UnitCode = UnitCode;
                            x.ProductWeight = ProductWeight;
                            x.ProductPacking = ProductPacking;
                            x.PackingWeight = PackingWeight;
                            x.CartonSize = CartonSize;
                            x.GroupOS = GroupOS;
                            x.Line = Line;

                            db.DUMPDATA_SAP_ProductDatas.Add(x);
                            db.SaveChanges();
                        }
                        catch (Exception)
                        {

                        }

                    }

                }

                return StatusCode(200);
            }
            else
            {
                return StatusCode(400);
            }
        }

        [HttpPost("ProductData2")]
        public ActionResult ProductData2()
        {
            var sapConnect = fnDataSap.SapAuth("Prod");

            string uri = $"https://my{sapConnect.TanentId}.sapbydesign.com/sap/byd/odata/cust/v1/tlp_productdata/MaterialCollection?$format=json&$expand=MaterialText,MaterialQuantityCharacteristic&$top=100000&$filter=startswith(InternalID,'02')";
            var client = new RestClient(uri) { Timeout = -1 };

            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);

            var response = client.Execute(request);
            if (response.StatusCode != HttpStatusCode.OK)
                return StatusCode(400);

            string json = response.Content;
            using var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
            var ser = new DataContractJsonSerializer(typeof(sapProductDataMasterDetail.Rootobject));
            var p2 = (sapProductDataMasterDetail.Rootobject)ser.ReadObject(ms);

            if (p2?.d?.results == null || !p2.d.results.Any())
                return StatusCode(200);

            var existingProducts = db.DUMPDATA_SAP_ProductDatas.AsTracking().ToList();
            var existingDict = existingProducts.ToDictionary(x => x.ProductId, x => x);

            var newProducts = new List<DUMPDATA_SAP_ProductData>();

            foreach (var item in p2.d.results)
            {
                try
                {
                    string ProductId = item.InternalID;
                    string ProductName = item.Description;
                    string ProductDetail = item.MaterialText
                        ?.FirstOrDefault(x => x.TypeCode == "10006")?.Text ?? string.Empty;
                    string ProductCust = (item.InternalID?.Length >= 12) ? item.InternalID.Substring(6, 6) : string.Empty;
                    string ProductCategory = item.ProductCategoryInternalID ?? string.Empty;
                    string AxPartNo = item.EAXPartNo_KUT ?? string.Empty;
                    string UnitCode = item.PlanningMeasureUnitCode ?? string.Empty;

                    decimal.TryParse(
                        item.MaterialQuantityCharacteristic
                            ?.FirstOrDefault(x => x.CharacteristicQuantityTypeCode == "NET_WT")?.CharacteristicQuantity,
                        out decimal ProductWeight);

                    decimal.TryParse(
                        item.MaterialQuantityCharacteristic
                            ?.FirstOrDefault(x => x.CharacteristicQuantityTypeCode == "GROSS_VOL" && x.unitCode == "MTQ")?.CharacteristicQuantity,
                        out decimal ProductPacking);

                    decimal.TryParse(
                        item.MaterialQuantityCharacteristic
                            ?.FirstOrDefault(x => x.CharacteristicQuantityTypeCode == "GROSS_WT" && x.unitCode == "KGM")?.CharacteristicQuantity,
                        out decimal PackingWeight);

                    string CartonSize = listCartonSize
                        ?.FirstOrDefault(x => x.matprod_CartonSize_MOD_SDK == item.matprod_CartonSize_MOD_SDK)
                        ?.CartonSizeName ?? string.Empty;

                    string GroupOS = item.EGroup_KUT ?? string.Empty;
                    string Line = item.ELine_KUT ?? string.Empty;

                    if (existingDict.TryGetValue(ProductId, out var existing))
                    {
                        bool hasChange =
                            ProductName != existing.ProductName ||
                            ProductDetail != existing.ProductDetail ||
                            ProductCust != existing.ProductCust ||
                            AxPartNo != existing.AxPartNo ||
                            UnitCode != existing.UnitCode ||
                            ProductWeight != existing.ProductWeight ||
                            ProductPacking != existing.ProductPacking ||
                            PackingWeight != existing.PackingWeight ||
                            CartonSize != existing.CartonSize ||
                            GroupOS != existing.GroupOS ||
                            Line != existing.Line;

                        if (hasChange)
                        {
                            existing.ProductName = ProductName;
                            existing.ProductDetail = ProductDetail;
                            existing.ProductCust = ProductCust;
                            existing.ProductCatId = ProductCategory;
                            existing.AxPartNo = AxPartNo;
                            existing.UnitCode = UnitCode;
                            existing.ProductWeight = ProductWeight;
                            existing.ProductPacking = ProductPacking;
                            existing.PackingWeight = PackingWeight;
                            existing.CartonSize = CartonSize;
                            existing.GroupOS = GroupOS;
                            existing.Line = Line;
                            db.DUMPDATA_SAP_ProductDatas.Update(existing);
                        }
                    }
                    else
                    {
                        newProducts.Add(new DUMPDATA_SAP_ProductData
                        {
                            ProductId = ProductId,
                            ProductName = ProductName,
                            ProductDetail = ProductDetail,
                            ProductCust = ProductCust,
                            ProductCatId = ProductCategory,
                            AxPartNo = AxPartNo,
                            UnitCode = UnitCode,
                            ProductWeight = ProductWeight,
                            ProductPacking = ProductPacking,
                            PackingWeight = PackingWeight,
                            CartonSize = CartonSize,
                            GroupOS = GroupOS,
                            Line = Line
                        });
                    }
                }
                catch (Exception ex)
                {
                    return StatusCode(400);
                }
            }

            if (newProducts.Any())
            {
                db.DUMPDATA_SAP_ProductDatas.AddRange(newProducts);
            }

            db.SaveChanges();

            return StatusCode(200);
        }

        [HttpPost("ProductData/{productId}")]
        public ActionResult ProductDataById(string productId)
        {
            try
            {
                var sapConnect = fnDataSap.SapAuth("Prod");

                productId = productId.Substring(0, 20);

                //Odata : tlp_productdata
                string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/cust/v1/tlp_productdata/MaterialCollection?$format=json&$expand=MaterialText,MaterialQuantityCharacteristic&$top=100000&$filter=startswith(InternalID,'{1}')", sapConnect.TanentId, productId);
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
                    var ser = new DataContractJsonSerializer(typeof(sapProductDataMasterDetail.Rootobject));
                    var p2 = (sapProductDataMasterDetail.Rootobject)ser.ReadObject(ms);

                    // var execQuery = db.Database.ExecuteSqlRaw("TRUNCATE TABLE dbo.DUMPDATA_SAP_ProductDatas"); // Clear Data In Table

                    if (p2.d.results.Count() > 0)
                    {
                        var q = db.DUMPDATA_SAP_ProductDatas.Select(x => x).ToList();

                        foreach (var item in p2.d.results)
                        {
                            string ProductId = item.InternalID;
                            string ProductName = item.Description;
                            string ProductDetail = item.MaterialText.Where(x => x.TypeCode == "10006").Select(x => x.Text).SingleOrDefault();
                            string ProductCust = item.InternalID.Substring(6, 6);
                            string ProductCategory = item.ProductCategoryInternalID;
                            string AxPartNo = item.EAXPartNo_KUT;
                            string UnitCode = item.PlanningMeasureUnitCode;
                            decimal ProductWeight = Convert.ToDecimal(item.MaterialQuantityCharacteristic.Where(x => x.CharacteristicQuantityTypeCode == "NET_WT" && x.unitCode == "KGM").Select(x => x == null ? "0" : x.CharacteristicQuantity).FirstOrDefault());
                            decimal ProductPacking = Convert.ToDecimal(item.MaterialQuantityCharacteristic.Where(x => x.CharacteristicQuantityTypeCode == "GROSS_VOL" && x.unitCode == "MTQ").Select(x => x == null ? "0" : x.CharacteristicQuantity).FirstOrDefault());
                            decimal PackingWeight = Convert.ToDecimal(item.MaterialQuantityCharacteristic.Where(x => x.CharacteristicQuantityTypeCode == "GROSS_WT" && x.unitCode == "KGM").Select(x => x == null ? "0" : x.CharacteristicQuantity).FirstOrDefault());
                            string CartonSize = listCartonSize.Where(x => x.matprod_CartonSize_MOD_SDK == item.matprod_CartonSize_MOD_SDK).Select(x => x.CartonSizeName).FirstOrDefault();
                            string GroupOS = item.EGroup_KUT;
                            string Line = item.ELine_KUT;

                            //"GROSS_WT"

                            var tmp = q.Where(x => x.ProductId == ProductId).Select(x => x).FirstOrDefault();

                            if (tmp != null)
                            {
                                if (ProductId != tmp.ProductId
                                    || ProductName != tmp.ProductName
                                    || ProductDetail != tmp.ProductDetail
                                    || ProductCust != tmp.ProductCust
                                    || AxPartNo != tmp.AxPartNo
                                    || UnitCode != tmp.UnitCode
                                    || ProductWeight != tmp.ProductWeight
                                    || ProductPacking != tmp.ProductPacking
                                    || PackingWeight != tmp.PackingWeight
                                    || CartonSize != tmp.CartonSize
                                    || GroupOS != tmp.GroupOS
                                    || Line != tmp.Line)
                                {
                                    db.DUMPDATA_SAP_ProductDatas.Remove(tmp);
                                    db.SaveChanges();
                                }
                                else
                                {
                                    continue;
                                }
                            }

                            try
                            {
                                DUMPDATA_SAP_ProductData x = new DUMPDATA_SAP_ProductData();

                                x.ProductId = ProductId;
                                x.ProductName = ProductName;
                                x.ProductDetail = ProductDetail;
                                x.ProductCust = ProductCust;
                                x.ProductCatId = ProductCategory;
                                x.AxPartNo = AxPartNo;
                                x.UnitCode = UnitCode;
                                x.ProductWeight = ProductWeight;
                                x.ProductPacking = ProductPacking;
                                x.PackingWeight = PackingWeight;
                                x.CartonSize = CartonSize;
                                x.GroupOS = GroupOS;
                                x.Line = Line;

                                db.DUMPDATA_SAP_ProductDatas.Add(x);
                                db.SaveChanges();
                            }
                            catch (Exception)
                            {

                            }
                        }
                    }

                    return StatusCode(200);
                }
                else
                {
                    return StatusCode(400);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500);
            }
        }

        [HttpPost("ProductDataOS")]
        public ActionResult ProductDataOS()
        {
            var sapConnect = fnDataSap.SapAuth("Prod");

            //Odata : tlp_productdata
            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/cust/v1/tlp_productdata/MaterialCollection?$format=json&$expand=MaterialText,MaterialQuantityCharacteristic&$top=100000&$filter=startswith(InternalID,'13')", sapConnect.TanentId);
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
                var ser = new DataContractJsonSerializer(typeof(sapProductDataMasterDetail.Rootobject));
                var p2 = (sapProductDataMasterDetail.Rootobject)ser.ReadObject(ms);

                // var execQuery = db.Database.ExecuteSqlRaw("TRUNCATE TABLE dbo.DUMPDATA_SAP_ProductDatas"); // Clear Data In Table

                if (p2.d.results.Count() > 0)
                {
                    var q = db.DUMPDATA_SAP_ProductData_OS.Select(x => x).ToList();

                    foreach (var item in p2.d.results)
                    {
                        string ProductId = item.InternalID;
                        string ProductName = item.Description;
                        string ProductDetail = item.MaterialText.Where(x => x.TypeCode == "10006").Select(x => x.Text).SingleOrDefault();
                        string ProductCust = item.InternalID.Substring(6, 6);
                        string ProductCategory = item.ProductCategoryInternalID;
                        string AxPartNo = item.EAXPartNo_KUT;
                        string UnitCode = item.PlanningMeasureUnitCode;
                        decimal ProductWeight = Convert.ToDecimal(item.MaterialQuantityCharacteristic.Where(x => x.CharacteristicQuantityTypeCode == "NET_WT").Select(x => x == null ? "0" : x.CharacteristicQuantity).FirstOrDefault());

                        var tmp = q.Where(x => x.ProductId == ProductId).Select(x => x).FirstOrDefault();

                        if (tmp != null)
                        {
                            if (ProductId != tmp.ProductId
                                || ProductName != tmp.ProductName
                                || ProductDetail != tmp.ProductDetail
                                || ProductCust != tmp.ProductCust
                                || AxPartNo != tmp.AxPartNo
                                || UnitCode != tmp.UnitCode
                                || ProductWeight != tmp.ProductWeight)
                            {
                                var execQuery = db.Database.ExecuteSqlRaw("DELETE FROM dbo.DUMPDATA_SAP_ProductData_OS WHERE ProductId = '" + ProductId + "'");
                            }
                            else
                            {
                                continue;
                            }
                        }

                        DUMPDATA_SAP_ProductData_OS x = new DUMPDATA_SAP_ProductData_OS();

                        x.ProductId = ProductId;
                        x.ProductName = ProductName;
                        x.ProductDetail = ProductDetail;
                        x.ProductCust = ProductCust;
                        x.ProductCatId = ProductCategory;
                        x.AxPartNo = AxPartNo;
                        x.UnitCode = UnitCode;
                        x.ProductWeight = ProductWeight;

                        try
                        {
                            db.DUMPDATA_SAP_ProductData_OS.Add(x);
                        }
                        catch (Exception)
                        {

                        }

                    }

                    db.SaveChanges();
                }

                return StatusCode(200);
            }
            else
            {
                return StatusCode(400);
            }
        }

        [HttpPost("ProductDataOS/{productId}")]
        public ActionResult ProductDataOSById(string productId)
        {
            var sapConnect = fnDataSap.SapAuth("Prod");

            //Odata : tlp_productdata
            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/cust/v1/tlp_productdata/MaterialCollection?$format=json&$expand=MaterialText,MaterialQuantityCharacteristic&$top=100000&$filter=InternalID eq '{1}'", sapConnect.TanentId, productId);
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
                var ser = new DataContractJsonSerializer(typeof(sapProductDataMasterDetail.Rootobject));
                var p2 = (sapProductDataMasterDetail.Rootobject)ser.ReadObject(ms);

                // var execQuery = db.Database.ExecuteSqlRaw("TRUNCATE TABLE dbo.DUMPDATA_SAP_ProductDatas"); // Clear Data In Table

                if (p2.d.results.Count() > 0)
                {
                    var q = db.DUMPDATA_SAP_ProductData_OS.Select(x => x).ToList();

                    foreach (var item in p2.d.results)
                    {
                        string ProductId = item.InternalID;
                        string ProductName = item.Description;
                        string ProductDetail = item.MaterialText.Where(x => x.TypeCode == "10006").Select(x => x.Text).SingleOrDefault();
                        string ProductCust = item.InternalID.Substring(6, 6);
                        string AxPartNo = item.EAXPartNo_KUT;
                        string UnitCode = item.PlanningMeasureUnitCode;
                        decimal ProductWeight = Convert.ToDecimal(item.MaterialQuantityCharacteristic.Where(x => x.CharacteristicQuantityTypeCode == "NET_WT").Select(x => x == null ? "0" : x.CharacteristicQuantity).FirstOrDefault());

                        var tmp = q.Where(x => x.ProductId == ProductId).Select(x => x).FirstOrDefault();

                        if (tmp != null)
                        {
                            if (ProductId != tmp.ProductId
                                || ProductName != tmp.ProductName
                                || ProductDetail != tmp.ProductDetail
                                || ProductCust != tmp.ProductCust
                                || AxPartNo != tmp.AxPartNo
                                || UnitCode != tmp.UnitCode
                                || ProductWeight != tmp.ProductWeight)
                            {
                                var execQuery = db.Database.ExecuteSqlRaw("DELETE FROM dbo.DUMPDATA_SAP_ProductData_OS WHERE ProductId = '" + ProductId + "'");
                            }
                            else
                            {
                                continue;
                            }
                        }

                        DUMPDATA_SAP_ProductData_OS x = new DUMPDATA_SAP_ProductData_OS();

                        x.ProductId = ProductId;
                        x.ProductName = ProductName;
                        x.ProductDetail = ProductDetail;
                        x.ProductCust = ProductCust;
                        x.AxPartNo = AxPartNo;
                        x.UnitCode = UnitCode;
                        x.ProductWeight = ProductWeight;

                        try
                        {
                            db.DUMPDATA_SAP_ProductData_OS.Add(x);
                        }
                        catch (Exception)
                        {

                        }

                    }

                    db.SaveChanges();
                }

                return StatusCode(200);
            }
            else
            {
                return StatusCode(400);
            }
        }

        //[HttpPost("ProductDataSM")]
        //public ActionResult ProductDataSM()
        //{
        //    var sapConnect = fnDataSap.SapAuth("Prod");

        //    string uri = $"https://my{sapConnect.TanentId}.sapbydesign.com/sap/byd/odata/cust/v1/tlp_productdata/MaterialCollection?$format=json&$expand=MaterialText,MaterialQuantityCharacteristic&$top=100000&$filter=startswith(InternalID,'03')";
        //    var client = new RestClient(uri) { Timeout = -1 };

        //    var request = new RestRequest(Method.GET);
        //    request.AddHeader("Content-Type", "application/json");
        //    request.AddHeader("Accept", "application/json");
        //    request.AddHeader("x-csrf-token", "fetch");
        //    request.AddHeader("Authorization", sapConnect.Authorization);
        //    request.AddHeader("Cookie", sapConnect.Cookie);

        //    var response = client.Execute(request);
        //    if (response.StatusCode != HttpStatusCode.OK)
        //        return StatusCode(400);

        //    string json = response.Content;
        //    using var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
        //    var ser = new DataContractJsonSerializer(typeof(sapProductDataMasterDetail.Rootobject));
        //    var p2 = (sapProductDataMasterDetail.Rootobject)ser.ReadObject(ms);

        //    if (p2?.d?.results == null || !p2.d.results.Any())
        //        return StatusCode(200);

        //    var existingProducts = db.DUMPDATA_SAP_ProductData_SM.AsTracking().ToList();
        //    var existingDict = existingProducts.ToDictionary(x => x.ProductId, x => x);

        //    var newProducts = new List<DUMPDATA_SAP_ProductData_SM>();

        //    foreach (var item in p2.d.results)
        //    {
        //        try
        //        {
        //            string ProductId = item.InternalID;
        //            string ProductName = item.Description;
        //            string ProductCust = (item.InternalID?.Length >= 12) ? item.InternalID.Substring(6, 6) : string.Empty;
        //            string ProductDetail = item.MaterialText
        //                ?.FirstOrDefault(x => x.TypeCode == "10006")?.Text ?? string.Empty;
        //            string ProductCategory = item.ProductCategoryInternalID ?? string.Empty;
        //            string UnitCode = item.PlanningMeasureUnitCode ?? string.Empty;
        //            string GroupOS = item.EGroup_KUT ?? string.Empty;
        //            string Line = item.ELine_KUT ?? string.Empty;

        //            if (existingDict.TryGetValue(ProductId, out var existing))
        //            {
        //                bool hasChange =
        //                    ProductName != existing.ProductName ||
        //                    ProductDetail != existing.ProductDetail ||
        //                    ProductCust != existing.ProductCust ||
        //                    UnitCode != existing.UnitCode ||
        //                    GroupOS != existing.GroupOS ||
        //                    Line != existing.Line;

        //                if (hasChange)
        //                {
        //                    existing.ProductName = ProductName;
        //                    existing.ProductDetail = ProductDetail;
        //                    existing.ProductCust = ProductCust;
        //                    existing.ProductCatId = ProductCategory;
        //                    existing.UnitCode = UnitCode;
        //                    existing.GroupOS = GroupOS;
        //                    existing.Line = Line;
        //                    db.DUMPDATA_SAP_ProductData_SM.Update(existing);
        //                }
        //            }
        //            else
        //            {
        //                newProducts.Add(new DUMPDATA_SAP_ProductData_SM
        //                {
        //                    ProductId = ProductId,
        //                    ProductName = ProductName,
        //                    ProductDetail = ProductDetail,
        //                    ProductCust = ProductCust,
        //                    ProductCatId = ProductCategory,
        //                    UnitCode = UnitCode,
        //                    GroupOS = GroupOS,
        //                    Line = Line
        //                });
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            return StatusCode(400);
        //        }
        //    }
        //    if (newProducts.Any())
        //    {
        //        db.DUMPDATA_SAP_ProductData_SM.AddRange(newProducts);
        //    }

        //    db.SaveChanges();

        //    return StatusCode(200);
        //}

        [HttpPost("ProductionConfirmFg_To_WH06")]
        public ActionResult ProductionConfirmFg_To_WH06()
        {

            var sapConnect = fnDataSap.SapAuth("Prod");

            //Int64 maxId = 348649;
            Int64 maxId = db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s.Where(x => x.AddManual == false).Select(x => x.ConfID).DefaultIfEmpty().Max();

            string uri = "";
            if (maxId == 0)
            {
                uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZFE9E7B27B3E5B424099565QueryResults?$format=json&$select=Cs1ANs09EEDBA7B562989,CTA_DATE,CCONF_ID,CLOG_CONF_TYPE,TLOG_CONF_TYPE,CCR_DATE_TIME,CISTOCK_UUID,CLOG_AREA_UUID,CCATCP_UUID,TCATCP_UUID,CMATERIAL_UUID,TMATERIAL_UUID,CREF_ID,CCANC_STATUS,TCANC_STATUS,CCANC_ID,CPROD_TASK_ID,KCCONF_QUAN,KCSCRAP_QUAN,KCINV_QUAN_NEG,KCINV_QUAN_NORM,KCINV_QUAN_POS&$top=1000&$filter=(CTA_DATE ge datetime'2022-01-01T00:00:00')", sapConnect.TanentId);
            }
            else
            {
                uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZFE9E7B27B3E5B424099565QueryResults?$format=json&$select=Cs1ANs09EEDBA7B562989,CTA_DATE,CCONF_ID,CLOG_CONF_TYPE,TLOG_CONF_TYPE,CCR_DATE_TIME,CISTOCK_UUID,CLOG_AREA_UUID,CCATCP_UUID,TCATCP_UUID,CMATERIAL_UUID,TMATERIAL_UUID,CREF_ID,CCANC_STATUS,TCANC_STATUS,CCANC_ID,CPROD_TASK_ID,KCCONF_QUAN,KCSCRAP_QUAN,KCINV_QUAN_NEG,KCINV_QUAN_NORM,KCINV_QUAN_POS&$top=1000&$filter=CCONF_ID gt '{1}'", sapConnect.TanentId, maxId);
            }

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
                    List<Int64> ListReversedConfirmationID = new List<Int64>();

                    foreach (var item in p2.d.results)
                    {
                        if (db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s.Where(q => q.ConfID == Convert.ToInt64(item.CCONF_ID)).Count() > 0)
                        {
                            continue;
                        }

                        DUMPDATA_SAP_ProductionConfirmFg_To_WH06 x = new DUMPDATA_SAP_ProductionConfirmFg_To_WH06();

                        x.ConfID = Convert.ToInt64(item.CCONF_ID);
                        x.ConfTypeID = Convert.ToInt32(item.CLOG_CONF_TYPE);
                        x.ConfTypeText = item.TLOG_CONF_TYPE;
                        x.ReversalStatusID = Convert.ToInt32(item.CCANC_STATUS);
                        x.ReversalStatusText = item.TCANC_STATUS;
                        x.ReversedConfirmationID = (item.CCANC_ID == "" ? null : Convert.ToInt64(item.CCANC_ID));

                        if (item.CCANC_ID != "")
                        {
                            ListReversedConfirmationID.Add(Convert.ToInt64(item.CCANC_ID));
                        }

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

                        db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s.Add(x);
                    }

                    var Reversal = db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s.Where(x => ListReversedConfirmationID.Contains(x.ConfID)).ToList();
                    Reversal.ForEach(x =>
                    {
                        x.ReversalStatusID = 4;
                        x.ReversalStatusText = "Canceled";
                    });

                    db.SaveChanges();
                }

                return StatusCode(200);
            }
            else
            {
                return StatusCode(400);
            }
        }

        [HttpPost("ProductionConfirmFg_To_WH06_ReUpdate_ByDate")]
        public ActionResult ProductionConfirmFg_To_WH06_ReUpdate_ByDate()
        {

            var sapConnect = fnDataSap.SapAuth("Prod");

            string uri = "";

            DateTime now = DateTime.Now;
            string strDate = now.Year.ToString() + "-" + now.Month.ToString().PadLeft(2, '0') + "-" + now.Day.ToString().PadLeft(2, '0');

            uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZFE9E7B27B3E5B424099565QueryResults?$format=json&$select=Cs1ANs09EEDBA7B562989,CTA_DATE,CCONF_ID,CLOG_CONF_TYPE,TLOG_CONF_TYPE,CCR_DATE_TIME,CISTOCK_UUID,CLOG_AREA_UUID,CCATCP_UUID,TCATCP_UUID,CMATERIAL_UUID,TMATERIAL_UUID,CREF_ID,CCANC_STATUS,TCANC_STATUS,CCANC_ID,CPROD_TASK_ID,KCCONF_QUAN,KCSCRAP_QUAN,KCINV_QUAN_NEG,KCINV_QUAN_NORM,KCINV_QUAN_POS&$top=10000&$filter=(CTA_DATE ge datetime'{1}T00:00:00')", sapConnect.TanentId, strDate);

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
                    List<Int64> ListReversedConfirmationID = new List<Int64>();

                    foreach (var item in p2.d.results)
                    {
                        if (db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s.Where(q => q.ConfID == Convert.ToInt64(item.CCONF_ID)).Count() > 0)
                        {
                            continue;
                        }

                        DUMPDATA_SAP_ProductionConfirmFg_To_WH06 x = new DUMPDATA_SAP_ProductionConfirmFg_To_WH06();

                        x.ConfID = Convert.ToInt64(item.CCONF_ID);
                        x.ConfTypeID = Convert.ToInt32(item.CLOG_CONF_TYPE);
                        x.ConfTypeText = item.TLOG_CONF_TYPE;
                        x.ReversalStatusID = Convert.ToInt32(item.CCANC_STATUS);
                        x.ReversalStatusText = item.TCANC_STATUS;
                        x.ReversedConfirmationID = (item.CCANC_ID == "" ? null : Convert.ToInt64(item.CCANC_ID));

                        if (item.CCANC_ID != "")
                        {
                            ListReversedConfirmationID.Add(Convert.ToInt64(item.CCANC_ID));
                        }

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

                        db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s.Add(x);
                    }

                    var Reversal = db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s.Where(x => ListReversedConfirmationID.Contains(x.ConfID)).ToList();
                    Reversal.ForEach(x =>
                    {
                        x.ReversalStatusID = 4;
                        x.ReversalStatusText = "Canceled";
                    });

                    db.SaveChanges();
                }

                return StatusCode(200);
            }
            else
            {
                return StatusCode(400);
            }
        }

        [HttpPost("PurchaseOrderLineStatusNotFinishRemain_RM")]
        public ActionResult PurchaseOrderLineStatusNotFinishRemain_RM()
        {
            try
            {
                List<DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RM> po = fnDataSap.PurchaseOrderRemain_RM("Prod");
                if (po.Count > 0)
                {
                    var execQuery = db.Database.ExecuteSqlRaw("TRUNCATE TABLE dbo.DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RMs"); // Clear Data In Table

                    db.DUMPDATA_SAP_PurchaseOrderLineStatusNotFinishRemain_RMs.AddRange(po);
                    db.SaveChanges();
                    return StatusCode(200);
                }
                else
                {
                    return StatusCode(400);
                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }
        }

        [HttpPost("PurchaseOrderInbound_RM")]
        public ActionResult PurchaseOrderInbound_RM()
        {
            try
            {
                DateTime now = DateTime.Now;
                DateTime currentDate = new DateTime(now.Year, now.Month, now.Day);

                List<string> listInbound = db.DUMPDATA_SAP_TmpInboundForCals.Where(x => x.DeliveryDate == currentDate).Select(x => x.InboundDeliveryID).ToList();

                List<DUMPDATA_SAP_TmpInboundForCal> ib = fnDataSap.InboundForCal("Prod", currentDate);
                //List<DUMPDATA_SAP_TmpInboundForCal> ib = new List<DUMPDATA_SAP_TmpInboundForCal> { new DUMPDATA_SAP_TmpInboundForCal { DeliveryDate = currentDate , InboundDeliveryID = "Test-2" , PurchaseOrderID = "2120675", PurchaseOrderItem = 2, DeliveredQty =40 } };

                if (ib.Count() > 0)
                {
                    foreach (var item in ib.Where(x => !listInbound.Contains(x.InboundDeliveryID)))
                    {
                        decimal delivery = item.DeliveredQty;

                        var confirm = db.PC_PurchaseOrder_ConfirmDeliverys
                                        .Where(x => (x.PurchaseOrderID == item.PurchaseOrderID && x.PurchaseOrderItem == item.PurchaseOrderItem) && x.Active == true)
                                        .Select(x => x).OrderBy(x => x.ConfirmDate).ToList();

                        foreach (var conf in confirm.OrderBy(x => x.ConfirmDate))
                        {
                            decimal balance = 0;

                            if (conf.RemainQty >= delivery && delivery > 0)
                            {
                                balance = delivery;
                            }
                            else if (conf.RemainQty < delivery && delivery > 0)
                            {
                                balance = conf.RemainQty;
                            }
                            else if (delivery == 0)
                            {
                                balance = 0;
                            }

                            delivery = delivery - balance;

                            conf.BalanceQty = conf.BalanceQty + balance;

                            if (balance > 0)
                            {
                                conf.BalanceInboundText = (conf.BalanceInboundText == null ? "" : conf.BalanceInboundText + " , ") + item.InboundDeliveryID + " (" + Math.Round(balance, 2) + ")";
                            }

                            conf.RemainQty = conf.RemainQty - balance;
                            if (conf.RemainQty == 0)
                            {
                                conf.Status = 3;
                                conf.Active = false;
                            }
                        }

                        if (confirm.Count > 0)
                        {
                            db.PC_PurchaseOrder_ConfirmDeliverys.UpdateRange(confirm);
                        }

                        db.DUMPDATA_SAP_TmpInboundForCals.Add(item);
                        db.SaveChanges();
                    }
                }

                return StatusCode(200, "Cal Inbound Success ( " + ib.Count + " )");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex);
            }
        }

        //[HttpPost("ProductionConfirmFg_To_WH06_ByConfrimID/{confrimID}")]
        //public ActionResult ProductionConfirmFg_To_WH06_ByConfrimID(Int64 confrimID)
        //{

        //    var sapConnect = fnDataSap.SapAuth("Prod");

        //    string uri = "";

        //    uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZFE9E7B27B3E5B424099565QueryResults?$format=json&$select=Cs1ANs09EEDBA7B562989,CTA_DATE,CCONF_ID,CLOG_CONF_TYPE,TLOG_CONF_TYPE,CCR_DATE_TIME,CISTOCK_UUID,CLOG_AREA_UUID,CCATCP_UUID,TCATCP_UUID,CMATERIAL_UUID,TMATERIAL_UUID,CREF_ID,CCANC_STATUS,TCANC_STATUS,CCANC_ID,CPROD_TASK_ID,KCCONF_QUAN,KCSCRAP_QUAN,KCINV_QUAN_NEG,KCINV_QUAN_NORM,KCINV_QUAN_POS&$filter=CCONF_ID eq '{1}'", sapConnect.TanentId, confrimID);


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
        //        var ser = new DataContractJsonSerializer(typeof(sapProductionConfirmFgToWH06.Rootobject));
        //        var p2 = (sapProductionConfirmFgToWH06.Rootobject)ser.ReadObject(ms);

        //        if (p2.d.results.Count() > 0)
        //        {
        //            List<Int64> ListReversedConfirmationID = new List<Int64>();

        //            foreach (var item in p2.d.results)
        //            {
        //                DUMPDATA_SAP_ProductionConfirmFg_To_WH06 x = new DUMPDATA_SAP_ProductionConfirmFg_To_WH06();

        //                x.ConfID = Convert.ToInt64(item.CCONF_ID);
        //                x.ConfTypeID = Convert.ToInt32(item.CLOG_CONF_TYPE);
        //                x.ConfTypeText = item.TLOG_CONF_TYPE;
        //                x.ReversalStatusID = Convert.ToInt32(item.CCANC_STATUS);
        //                x.ReversalStatusText = item.TCANC_STATUS;
        //                x.ReversedConfirmationID = (item.CCANC_ID == "" ? null : Convert.ToInt64(item.CCANC_ID));

        //                if (item.CCANC_ID != "")
        //                {
        //                    ListReversedConfirmationID.Add(Convert.ToInt64(item.CCANC_ID));
        //                }

        //                x.CreatedOn = item.CCR_DATE_TIME;
        //                x.ActualExecutionOnDate = item.CTA_DATE;
        //                x.SapProductionOrder = item.CREF_ID;
        //                x.AxOrderNo = item.Cs1ANs09EEDBA7B562989;
        //                x.TaskID = Convert.ToInt64(item.CPROD_TASK_ID);
        //                x.ProductID = item.CMATERIAL_UUID;
        //                x.ProductText = item.TMATERIAL_UUID;
        //                x.ProductCategoryID = item.CCATCP_UUID;
        //                x.ProductCategoryText = item.TCATCP_UUID;
        //                x.LogisticsAreaID = item.CLOG_AREA_UUID.Replace("TLP1-FG/", "");
        //                x.IdentifiedStockID = item.CISTOCK_UUID.Replace(item.CMATERIAL_UUID + "/", "");
        //                x.ConfirmedScrapQty = Convert.ToDecimal(item.KCSCRAP_QUAN);
        //                x.ConfirmedQty = Convert.ToDecimal(item.KCCONF_QUAN);
        //                x.IncreasingQty = Convert.ToDecimal(item.KCINV_QUAN_POS);
        //                x.DecreasingQty = Convert.ToDecimal(item.KCINV_QUAN_NEG);
        //                x.EffectiveQty = Convert.ToDecimal(item.KCINV_QUAN_NORM);

        //                db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s.Add(x);
        //            }

        //            var Reversal = db.DUMPDATA_SAP_ProductionConfirmFg_To_WH06s.Where(x => ListReversedConfirmationID.Contains(x.ConfID)).ToList();
        //            Reversal.ForEach(x =>
        //            {
        //                x.ReversalStatusID = 4;
        //                x.ReversalStatusText = "Canceled";
        //            });

        //            db.SaveChanges();
        //        }

        //        return StatusCode(200);
        //    }
        //    else
        //    {
        //        return StatusCode(400);
        //    }
        //}


        [HttpPost("CostEstimates")]
        public ActionResult CostEstimates()
        {
            var sapConnect = fnDataSap.SapAuth("Prod");


            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPFININVU12_Q0001QueryResults?$select=CCOST_REV_ELE,TCOST_REV_ELE,CPRODUCT,TPRODUCT,CCE_ITEM_TYPE,TCE_ITEM_TYPE,RCMATERIAL_COST,CMATERIAL,TMATERIAL,RCOVERHEAD_COST,CPRDCTGY,TPRDCTGY,RCSERVICE_COST,RCTOTAL_COST,KCMATERIAL_COST,KCOVERHEAD_COST,KCSERVICE_COST,KCTOTAL_COST,FKVALUQTY&$format=json&$top=1000000&$filter=CPRDCTGY eq 'FG-01-B' or CPRDCTGY eq 'FG-01-N' or CPRDCTGY eq 'FG-02-B' or CPRDCTGY eq 'FG-02-N' or CPRDCTGY eq 'FG-03-B' or CPRDCTGY eq 'FG-03-N' or CPRDCTGY eq 'FG-04-B' or CPRDCTGY eq 'FG-04-N' or CPRDCTGY eq 'FG-05-B' or CPRDCTGY eq 'FG-05-N' or CPRDCTGY eq 'FG-06-B' or CPRDCTGY eq 'FG-06-N' or CPRDCTGY eq 'FG-07-B' or CPRDCTGY eq 'FG-07-N' or CPRDCTGY eq 'FG-08-B' or CPRDCTGY eq 'FG-08-N' or CPRDCTGY eq 'FG-09-B' or CPRDCTGY eq 'FG-09-N' or CPRDCTGY eq 'FG-10-B' or CPRDCTGY eq 'FG-10-N' or CPRDCTGY eq 'FG-11-B' or CPRDCTGY eq 'FG-11-N' or CPRDCTGY eq 'FG-12-B' or CPRDCTGY eq 'FG-12-N' or CPRDCTGY eq 'FG-13-B' or CPRDCTGY eq 'FG-13-N' or CPRDCTGY eq 'FG-14-B' or CPRDCTGY eq 'FG-14-N' or CPRDCTGY eq 'FG-99-B' or CPRDCTGY eq 'FG-99-N' or CPRDCTGY eq 'FG-01-B' or CPRDCTGY eq 'FG-01-N' or CPRDCTGY eq 'SM-01-B' or CPRDCTGY eq 'SM-01-N' or CPRDCTGY eq 'SV-208'", sapConnect.TanentId);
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
                var ser = new DataContractJsonSerializer(typeof(sapCostEstimates.Rootobject));
                var p2 = (sapCostEstimates.Rootobject)ser.ReadObject(ms);

                if (p2.d.results.Count() > 0)
                {
                    var execQuery = db.Database.ExecuteSqlRaw("TRUNCATE TABLE dbo.DUMPDATA_SAP_CostEstimates"); // Clear Data In Table

                    DateTime now = DateTime.Now;

                    foreach (var item in p2.d.results)
                    {
                        DUMPDATA_SAP_CostEstimate x = new DUMPDATA_SAP_CostEstimate();

                        x.ProducID = item.CMATERIAL;
                        x.ProductName = item.TMATERIAL;
                        x.ProductCatID = item.CPRDCTGY;
                        x.ProductCatName = item.TPRDCTGY;
                        x.CostTypeID = item.CCE_ITEM_TYPE;
                        x.CostTypeName = item.TCE_ITEM_TYPE;
                        x.MaterialID = item.CPRODUCT;
                        x.MaterialName = (item.TPRODUCT == "Not Assigned" ? "" : item.TPRODUCT);
                        x.OriginalGLID = item.CCOST_REV_ELE;
                        x.OriginalGLName = item.TCOST_REV_ELE;
                        x.ValueQty = item.FKVALUQTY;
                        x.MaterialCost = Convert.ToDecimal(item.KCMATERIAL_COST);
                        x.MaterialCostCurrency = item.RCMATERIAL_COST;
                        x.ServiceCost = Convert.ToDecimal(item.KCSERVICE_COST);
                        x.ServiceCostCurrency = item.RCSERVICE_COST;
                        x.OverHeadCost = Convert.ToDecimal(item.KCOVERHEAD_COST);
                        x.OverHeadCostCurrency = item.RCOVERHEAD_COST;
                        x.TotalCost = Convert.ToDecimal(item.KCTOTAL_COST);
                        x.TotalCostCurrency = item.RCTOTAL_COST;
                        x.DUMP_Date = now;

                        try
                        {
                            db.DUMPDATA_SAP_CostEstimates.Add(x);
                        }
                        catch (Exception)
                        {
                            return StatusCode(500);
                        }
                    }
                }

                db.SaveChanges();

                return StatusCode(200);
            }
            else
            {
                return StatusCode(400);
            }
        }

        [HttpPost("CostEstimates/{ProducID}")]
        public string CostEstimates(string ProducID)
        {
            var sapConnect = fnDataSap.SapAuth("Prod");

            string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPFININVU12_Q0001QueryResults?$select=CCOST_REV_ELE,TCOST_REV_ELE,CPRODUCT,TPRODUCT,CCE_ITEM_TYPE,TCE_ITEM_TYPE,RCMATERIAL_COST,CMATERIAL,TMATERIAL,RCOVERHEAD_COST,CPRDCTGY,TPRDCTGY,RCSERVICE_COST,RCTOTAL_COST,KCMATERIAL_COST,KCOVERHEAD_COST,KCSERVICE_COST,KCTOTAL_COST,FKVALUQTY&$format=json&$top=1000000&$filter=CMATERIAL eq '{1}'", sapConnect.TanentId, ProducID);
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
                var ser = new DataContractJsonSerializer(typeof(sapCostEstimates.Rootobject));
                var p2 = (sapCostEstimates.Rootobject)ser.ReadObject(ms);

                string SM = "";

                if (p2.d.results.Count() > 0)
                {
                    var execQuery = db.Database.ExecuteSqlRaw("DELETE FROM dbo.DUMPDATA_SAP_CostEstimates WHERE ProducID ='" + ProducID + "'"); // Clear Data In Table

                    DateTime now = DateTime.Now;

                    foreach (var item in p2.d.results)
                    {
                        DUMPDATA_SAP_CostEstimate x = new DUMPDATA_SAP_CostEstimate();

                        if (item.CPRODUCT.Length > 0 && item.CPRODUCT.Substring(0, 2) == "03")
                        {
                            SM = item.CPRODUCT;
                        }

                        x.ProducID = item.CMATERIAL;
                        x.ProductName = item.TMATERIAL;
                        x.ProductCatID = item.CPRDCTGY;
                        x.ProductCatName = item.TPRDCTGY;
                        x.CostTypeID = item.CCE_ITEM_TYPE;
                        x.CostTypeName = item.TCE_ITEM_TYPE;
                        x.MaterialID = item.CPRODUCT;
                        x.MaterialName = (item.TPRODUCT == "Not Assigned" ? "" : item.TPRODUCT);
                        x.OriginalGLID = item.CCOST_REV_ELE;
                        x.OriginalGLName = item.TCOST_REV_ELE;
                        x.ValueQty = item.FKVALUQTY;
                        x.MaterialCost = Convert.ToDecimal(item.KCMATERIAL_COST);
                        x.MaterialCostCurrency = item.RCMATERIAL_COST;
                        x.ServiceCost = Convert.ToDecimal(item.KCSERVICE_COST);
                        x.ServiceCostCurrency = item.RCSERVICE_COST;
                        x.OverHeadCost = Convert.ToDecimal(item.KCOVERHEAD_COST);
                        x.OverHeadCostCurrency = item.RCOVERHEAD_COST;
                        x.TotalCost = Convert.ToDecimal(item.KCTOTAL_COST);
                        x.TotalCostCurrency = item.RCTOTAL_COST;
                        x.DUMP_Date = now;

                        try
                        {
                            db.DUMPDATA_SAP_CostEstimates.Add(x);

                        }
                        catch (Exception)
                        {
                            Response.StatusCode = StatusCodes.Status500InternalServerError;
                            return "";
                        }
                    }

                    db.SaveChanges();
                }

                Response.StatusCode = StatusCodes.Status200OK;
                return SM;
            }
            else
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                return "";
            }
        }

        /***********************************************************************************************/

        [HttpPost("TmpTaskOrder/{StartOrder}/{EndOrder}/{BetweenOrder}")]
        public ActionResult TmpTaskOrder(Int64 StartOrder, Int64 EndOrder, int BetweenOrder)
        {
            try
            {//48952
                var sapConnect = fnDataSap.SapAuth("Prod");

                Int64 currentStartOrder = StartOrder;
                Int64 currentEndOrder = ((StartOrder + BetweenOrder) >= EndOrder ? EndOrder : (StartOrder + BetweenOrder));

                while (currentEndOrder <= EndOrder)
                {
                    //for (int i = 0; i < 3; i++)
                    for (int i = 0; i < 2; i++)
                    {
                        string oprType = "";
                        if (i == 0)
                        {
                            oprType = " and COPERATION_TYPE eq '10'";
                        }
                        else if (i == 1)
                        {
                            oprType = " and COPERATION_TYPE eq '1'";
                        }
                        else if (i == 2)
                        {
                            oprType = " and COPERATION_TYPE eq '8'";
                        }


                        string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ17E52263220DF4BF19FF3BQueryResults?$format=json&$top={3}&$select=CPRODUCTION_ORDER_ID,TPO_STATUS,CPRODUCT_UUID,TPRODUCT_UUID,CTASK_ID,TOPERATION_TYPE,TSTATUS,CPL_PRODUCT_ID,TPL_PRODUCT_ID,CPT_RESOURCE_ID,TPT_RESOURCE_ID,KCPL_PLANNED_QTY,KCPL_TOT_CONF_QTY,KCPL_OPEN_QTY&$filter=(CPRODUCTION_ORDER_ID ge '{1}' and CPRODUCTION_ORDER_ID le '{2}') and (CPO_STATUS ge '1' and CPO_STATUS le '4') {4}", sapConnect.TanentId, currentStartOrder, currentEndOrder, (BetweenOrder * 100), oprType);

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
                            var ser = new DataContractJsonSerializer(typeof(sapTaskOrder.Rootobject));
                            var p2 = (sapTaskOrder.Rootobject)ser.ReadObject(ms);

                            string stringQuery = String.Format("DELETE FROM dbo.DUMPDATA_SAP_TmpTaskOrders WHERE ( OrderID Between {0} and {1} ) and OperationType In ({2})", currentStartOrder, currentEndOrder, (i == 0 ? "'Supply'" : i == 1 ? "'Make'" : "'Check'"));
                            var execQuery = db.Database.ExecuteSqlRaw(stringQuery); // Clear Data In Table

                            foreach (var item in p2.d.results.OrderBy(x => x.CPRODUCTION_ORDER_ID).ThenBy(x => x.CTASK_ID))
                            {
                                DUMPDATA_SAP_TmpTaskOrder x = new DUMPDATA_SAP_TmpTaskOrder();
                                x.OrderID = Convert.ToInt64(item.CPRODUCTION_ORDER_ID);
                                x.OrderStatus = item.TPO_STATUS;
                                x.OutputProductID = item.CPRODUCT_UUID;
                                x.OutputProductText = item.TPRODUCT_UUID;
                                x.TaskID = Convert.ToInt64(item.CTASK_ID);
                                x.OperationType = item.TOPERATION_TYPE;
                                x.TaskStatus = item.TSTATUS;
                                x.InputProductID = item.CPL_PRODUCT_ID;
                                x.InputProductText = item.TPL_PRODUCT_ID;
                                x.ResourceID = item.CPT_RESOURCE_ID;
                                x.ResourceText = item.TPT_RESOURCE_ID;
                                x.PlaneQty = Convert.ToDecimal(item.KCPL_PLANNED_QTY);
                                x.ConfirmQty = Convert.ToDecimal(item.KCPL_TOT_CONF_QTY);
                                x.OpenQty = Convert.ToDecimal(item.KCPL_OPEN_QTY);

                                db.DUMPDATA_SAP_TmpTaskOrders.Add(x);
                            }

                            db.SaveChanges();

                        }
                        else
                        {
                            return StatusCode(400);
                        }
                    }

                    if (currentEndOrder == EndOrder) break;

                    //Console.WriteLine("END " + currentStartOrder + " --> " + currentEndOrder);

                    currentStartOrder = currentEndOrder + 1;
                    currentEndOrder = ((currentEndOrder + BetweenOrder) >= EndOrder ? EndOrder : (currentEndOrder + BetweenOrder));
                }

                //Console.WriteLine("END Function");
                return StatusCode(200);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }

        [HttpPost("TmpTaskOrderByAnyOrder/{Filler}")]
        public ActionResult TmpTaskOrderByAnyOrder(string Filler)
        {
            try
            {//48952
                var sapConnect = fnDataSap.SapAuth("Prod");

                //for (int i = 0; i < 3; i++)
                for (int i = 0; i < 2; i++)
                {
                    string oprType = "";
                    if (i == 0)
                    {
                        oprType = " and COPERATION_TYPE eq '10'";
                    }
                    else if (i == 1)
                    {
                        oprType = " and COPERATION_TYPE eq '1'";
                    }

                    string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ17E52263220DF4BF19FF3BQueryResults?$format=json&$top=100000&$select=CPRODUCTION_ORDER_ID,TPO_STATUS,CPRODUCT_UUID,TPRODUCT_UUID,CTASK_ID,TOPERATION_TYPE,TSTATUS,CPL_PRODUCT_ID,TPL_PRODUCT_ID,CPT_RESOURCE_ID,TPT_RESOURCE_ID,KCPL_PLANNED_QTY,KCPL_TOT_CONF_QTY,KCPL_OPEN_QTY&$filter=(CPO_STATUS ge '1' and CPO_STATUS le '4' {1}) and ({2})", sapConnect.TanentId, oprType, Filler);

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
                        var ser = new DataContractJsonSerializer(typeof(sapTaskOrder.Rootobject));
                        var p2 = (sapTaskOrder.Rootobject)ser.ReadObject(ms);

                        //string stringQuery = String.Format("DELETE FROM dbo.DUMPDATA_SAP_TmpTaskOrders WHERE ( OrderID Between {0} and {1} ) and OperationType In ({2})", currentStartOrder, currentEndOrder, (i == 0 ? "'Supply'" : i == 1 ? "'Make'" : "'Check'"));
                        //var execQuery = db.Database.ExecuteSqlRaw(stringQuery); // Clear Data In Table

                        foreach (var item in p2.d.results.OrderBy(x => x.CPRODUCTION_ORDER_ID).ThenBy(x => x.CTASK_ID))
                        {
                            DUMPDATA_SAP_TmpTaskOrder x = new DUMPDATA_SAP_TmpTaskOrder();
                            x.OrderID = Convert.ToInt64(item.CPRODUCTION_ORDER_ID);
                            x.OrderStatus = item.TPO_STATUS;
                            x.OutputProductID = item.CPRODUCT_UUID;
                            x.OutputProductText = item.TPRODUCT_UUID;
                            x.TaskID = Convert.ToInt64(item.CTASK_ID);
                            x.OperationType = item.TOPERATION_TYPE;
                            x.TaskStatus = item.TSTATUS;
                            x.InputProductID = item.CPL_PRODUCT_ID;
                            x.InputProductText = item.TPL_PRODUCT_ID;
                            x.ResourceID = item.CPT_RESOURCE_ID;
                            x.ResourceText = item.TPT_RESOURCE_ID;
                            x.PlaneQty = Convert.ToDecimal(item.KCPL_PLANNED_QTY);
                            x.ConfirmQty = Convert.ToDecimal(item.KCPL_TOT_CONF_QTY);
                            x.OpenQty = Convert.ToDecimal(item.KCPL_OPEN_QTY);

                            db.DUMPDATA_SAP_TmpTaskOrders.Add(x);
                        }

                        db.SaveChanges();
                    }
                    else
                    {
                        return StatusCode(400);
                    }
                }
                //Console.WriteLine("END Function");
                return StatusCode(200);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }

        /***********************************************************************************************/
        //[HttpPost("TmpTaskOrder_Manual/{StartOrder}/{EndOrder}/{BetweenOrder}")]
        //public ActionResult TmpTaskOrder_Manual(Int64 StartOrder, Int64 EndOrder, int BetweenOrder)
        //{
        //    try
        //    {//48952
        //        var sapConnect = fnDataSap.SapAuth("Prod");

        //        Int64 currentStartOrder = StartOrder;
        //        Int64 currentEndOrder = ((StartOrder + BetweenOrder) >= EndOrder ? EndOrder : (StartOrder + BetweenOrder));

        //        while (currentEndOrder <= EndOrder)
        //        {
        //            for (int i = 0; i < 2; i++)
        //            {
        //                string oprType = "";
        //                if (i == 0)
        //                {
        //                    oprType = " and COPERATION_TYPE eq '1' and startswith(CPL_PRODUCT_ID, '13')";
        //                }
        //                else
        //                {
        //                    oprType = " and COPERATION_TYPE eq '8'";
        //                }


        //                string uri = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ17E52263220DF4BF19FF3BQueryResults?$format=json&$top={3}&$select=CPRODUCTION_ORDER_ID,TPO_STATUS,CPRODUCT_UUID,TPRODUCT_UUID,CTASK_ID,TOPERATION_TYPE,TSTATUS,CPL_PRODUCT_ID,TPL_PRODUCT_ID,CPT_RESOURCE_ID,TPT_RESOURCE_ID,KCPL_PLANNED_QTY,KCPL_TOT_CONF_QTY,KCPL_OPEN_QTY&$filter=(CPRODUCTION_ORDER_ID ge '{1}' and CPRODUCTION_ORDER_ID le '{2}') and (CPO_STATUS ge '1' and CPO_STATUS le '4') {4}", sapConnect.TanentId, currentStartOrder, currentEndOrder, (BetweenOrder * 100), oprType);

        //                var client = new RestClient(uri);
        //                client.Timeout = -1;
        //                var request = new RestRequest(Method.GET);
        //                request.AddHeader("Content-Type", "application/json");
        //                request.AddHeader("Accept", "application/json");
        //                request.AddHeader("x-csrf-token", "fetch");

        //                request.AddHeader("Authorization", sapConnect.Authorization);
        //                request.AddHeader("Cookie", sapConnect.Cookie);
        //                IRestResponse response = client.Execute(request);

        //                if (response.StatusCode == HttpStatusCode.OK)
        //                {
        //                    string json = response.Content;
        //                    var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
        //                    var ser = new DataContractJsonSerializer(typeof(sapTaskOrder.Rootobject));
        //                    var p2 = (sapTaskOrder.Rootobject)ser.ReadObject(ms);

        //                    //string stringQuery = String.Format("DELETE FROM dbo.DUMPDATA_SAP_TmpTaskOrders WHERE ( OrderID Between {0} and {1} ) and OperationType In ({2})", currentStartOrder, currentEndOrder, (i == 0 ? "'Supply'" : "'Make','Check'"));
        //                    //var execQuery = db.Database.ExecuteSqlRaw(stringQuery); // Clear Data In Table

        //                    foreach (var item in p2.d.results.OrderBy(x => x.CPRODUCTION_ORDER_ID).ThenBy(x => x.CTASK_ID))
        //                    {
        //                        DUMPDATA_SAP_TmpTaskOrder x = new DUMPDATA_SAP_TmpTaskOrder();
        //                        x.OrderID = Convert.ToInt64(item.CPRODUCTION_ORDER_ID);
        //                        x.OrderStatus = item.TPO_STATUS;
        //                        x.OutputProductID = item.CPRODUCT_UUID;
        //                        x.OutputProductText = item.TPRODUCT_UUID;
        //                        x.TaskID = Convert.ToInt64(item.CTASK_ID);
        //                        x.OperationType = item.TOPERATION_TYPE;
        //                        x.TaskStatus = item.TSTATUS;
        //                        x.InputProductID = item.CPL_PRODUCT_ID;
        //                        x.InputProductText = item.TPL_PRODUCT_ID;
        //                        x.ResourceID = item.CPT_RESOURCE_ID;
        //                        x.ResourceText = item.TPT_RESOURCE_ID;
        //                        x.PlaneQty = Convert.ToDecimal(item.KCPL_PLANNED_QTY);
        //                        x.ConfirmQty = Convert.ToDecimal(item.KCPL_TOT_CONF_QTY);
        //                        x.OpenQty = Convert.ToDecimal(item.KCPL_OPEN_QTY);

        //                        db.DUMPDATA_SAP_TmpTaskOrders.Add(x);
        //                    }

        //                    db.SaveChanges();

        //                }
        //                else
        //                {
        //                    return StatusCode(400);
        //                }
        //            }

        //            if (currentEndOrder == EndOrder) break;

        //            //Console.WriteLine("END " + currentStartOrder + " --> " + currentEndOrder);

        //            currentStartOrder = currentEndOrder + 1;
        //            currentEndOrder = ((currentEndOrder + BetweenOrder) >= EndOrder ? EndOrder : (currentEndOrder + BetweenOrder));
        //        }

        //        //Console.WriteLine("END Function");
        //        return StatusCode(200);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(400, ex.Message);
        //    }
        //}

        class KeyOrder
        {
            public Int64 ProductionOrderID { get; set; }
            public string WO { get; set; }
            public string ProductSpecificationID { get; set; }
        }

        [HttpPost("Update_ProductionOrder_ChangeOnToCurrent")]
        public ActionResult Update_ProductionOrder_ChangeOnToCurrent()
        {
            try
            {
                DateTime lastUpdate = db.DUMPDATA_SAP_ProductionOrderHeaders.Max(x => x.ChangedOn);
                List<DUMPDATA_SAP_ProductionOrderHeader> poh = fnDataSap.Get_ProductionOrder_Change("Prod", lastUpdate).ToList();

                List<Int64> orderID_All = new List<Int64>();
                List<Int64> orderID_notCancel = new List<Int64>();
                List<KeyOrder> KeyOrderID = new List<KeyOrder>();

                foreach (var item in poh)
                {
                    orderID_All.Add(item.ProductionOrderID);

                    KeyOrderID.Add(new KeyOrder { ProductionOrderID = item.ProductionOrderID, WO = item.WO, ProductSpecificationID = item.ProductSpecificationID });

                    if (item.ProductCategoryID.StartsWith("FG"))
                    {
                        item.MainOrder = true;
                    }
                    else
                    {
                        item.MainOrder = false;
                    }

                    if (item.ProductionOrderStatusID != 6)
                    {
                        //CSTATUS_LIFE_CYCLE_STATUS_CODE = 6 : Cancel เจอ Order Cancel ให้ Delete SQL 
                        orderID_notCancel.Add(item.ProductionOrderID);
                    }

                    item.SM_ConsumtionMatStatus = 0;
                    item.AS_ConsumtionMatStatus = 0;
                    item.SM_Fullfill = null;
                }
                KeyOrderID = new List<KeyOrder>(KeyOrderID.GroupBy(x => new { x.ProductionOrderID, x.WO, x.ProductSpecificationID }).Select(x => x.First()).ToList());

                db.DUMPDATA_SAP_ProductionOrderHeaders.RemoveRange(db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => orderID_All.Contains(x.ProductionOrderID)).Select(x => x));
                db.DUMPDATA_SAP_ProductionResourceReportingPoints.RemoveRange(db.DUMPDATA_SAP_ProductionResourceReportingPoints.Where(x => orderID_All.Contains(x.ProductionOrderID)).Select(x => x));
                db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.RemoveRange(db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.Where(x => orderID_All.Contains(x.ProductionOrderID)).Select(x => x));

                db.SaveChanges();

                List<DUMPDATA_SAP_ProductionResourceReportingPoint> prp = fnDataSap.Get_ProductionResourceReportingPoint("Prod", orderID_notCancel);
                List<DUMPDATA_SAP_ProductionTaskMaterialConfirm> ptc = fnDataSap.Get_ProductionTaskMaterialConfirm("Prod", orderID_notCancel);

                if (prp != null)
                {
                    foreach (var item in prp)
                    {
                        foreach (var key in KeyOrderID.Where(x => x.ProductionOrderID == item.ProductionOrderID))
                        {
                            item.WO = key.WO;
                            item.ProductSpecificationID = key.ProductSpecificationID;
                        }
                    }
                    db.DUMPDATA_SAP_ProductionResourceReportingPoints.AddRange(prp);
                }

                if (ptc != null)
                {
                    foreach (var item in ptc)
                    {
                        foreach (var key in KeyOrderID.Where(x => x.ProductionOrderID == item.ProductionOrderID))
                        {
                            item.WO = key.WO;
                            item.ProductSpecificationID = key.ProductSpecificationID;
                        }
                    }
                    db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.AddRange(ptc);
                }

                //CSTATUS_LIFE_CYCLE_STATUS_CODE = 6 : Cancel เจอ Order Cancel ให้ Delete SQL 
                db.DUMPDATA_SAP_ProductionOrderHeaders.AddRange(poh.Where(x => x.ProductionOrderStatusID != 6));
                db.SaveChanges();

                //update

                //var _poh = (from x in db.DUMPDATA_SAP_ProductionOrderHeaders.AsEnumerable()
                //            join y in KeyOrderID.Where(yy => yy.ProductSpecificationID != "" || yy.WO != "") on new { x.WO, x.ProductSpecificationID } equals new { y.WO, y.ProductSpecificationID }
                //            select x).ToList();
            
                var _poh = (from x in KeyOrderID
                            join y in db.DUMPDATA_SAP_ProductionOrderHeaders on new { x.WO, x.ProductSpecificationID } equals new { y.WO, y.ProductSpecificationID }
                            select y).ToList();


                foreach (var f in _poh.Where(f => f.MainOrder == true))
                {
                    var _prp = (from x in db.DUMPDATA_SAP_ProductionResourceReportingPoints
                                where x.WO == f.WO && x.ProductSpecificationID == f.ProductSpecificationID
                                select x).ToList();

                    var _ptc = (from x in db.DUMPDATA_SAP_ProductionTaskMaterialConfirms
                                where x.WO == f.WO && x.ProductSpecificationID == f.ProductSpecificationID
                                select x).ToList();

                    f.ProductionOrderID_SM = (_poh.Where(x => x.WO == f.WO && x.ProductSpecificationID == f.ProductSpecificationID && x.MainOrder == false).Count() == 1 ? _poh.Where(x => x.WO == f.WO && x.ProductSpecificationID == f.ProductSpecificationID && x.MainOrder == false).Select(x => x.ProductionOrderID).FirstOrDefault() : null);
                    f.SM_ConsumtionMatStatus = (_ptc.Where(x => x.ProductionOrderID != f.ProductionOrderID && x.OperationTypeText == "Supply").Count() == 0 ? 0 : _ptc.Where(x => x.ProductionOrderID != f.ProductionOrderID && x.OperationTypeText == "Supply").Count() > _ptc.Where(x => x.ProductionOrderID != f.ProductionOrderID && x.OperationTypeText == "Supply" && x.StatusID == 3).Count() ? 1 : 2);
                    f.SM_Fullfill = _prp.Where(x => x.ProductionOrderID != f.ProductionOrderID && x.ReportingPointID == "END").Select(x => x.TotalConfirmedYield).Sum();
                    f.AS_ConsumtionMatStatus = (_ptc.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationTypeText == "Supply").Count() == 0 ? 0 : _ptc.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationTypeText == "Supply").Count() > _ptc.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationTypeText == "Supply" && x.StatusID == 3).Count() ? 1 : 2);

                    #region หายอดแต่ล่ะ Operation
                    f._5000_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5000").Count() == 0 ? null : (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5000").Select(x => x.ResourceFinished).FirstOrDefault()));
                    f._5000_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5000").Select(x => x.TotalConfirmedYield).Sum());

                    f._5500_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5500").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5500").Select(x => x.ResourceFinished).FirstOrDefault());
                    f._5500_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5500").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5500").Select(x => x.TotalConfirmedYield).Sum());

                    f._7000_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7000").Select(x => x.ResourceFinished).FirstOrDefault());
                    f._7000_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7000").Select(x => x.TotalConfirmedYield).Sum());

                    f._7100_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7100").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7100").Select(x => x.ResourceFinished).FirstOrDefault());
                    f._7100_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7100").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7100").Select(x => x.TotalConfirmedYield).Sum());

                    f._7200_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7200").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7200").Select(x => x.ResourceFinished).FirstOrDefault());
                    f._7200_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7200").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7200").Select(x => x.TotalConfirmedYield).Sum());

                    f._8000_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8000").Select(x => x.ResourceFinished).FirstOrDefault());
                    f._8000_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8000").Select(x => x.TotalConfirmedYield).Sum());

                    f._8900_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8900").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8900").Select(x => x.ResourceFinished).FirstOrDefault());
                    f._8900_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8900").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8900").Select(x => x.TotalConfirmedYield).Sum());

                    f._9000_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "9000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "9000").Select(x => x.ResourceFinished).FirstOrDefault());
                    f._9000_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "9000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "9000").Select(x => x.TotalConfirmedYield).Sum());
                    #endregion
                }

                db.SaveChanges();
              
                db.Database.SetCommandTimeout(300000);
                db.Database.ExecuteSqlRaw("EXEC fxCal_UpdateTaskAndOperation");
                db.Dispose();

                return StatusCode(200, "OK");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }

        [HttpPost("Update_ProductionOrder_Filter")]
        public ActionResult Update_ProductionOrder_Filter(string Filter)
        {

            try
            {
                List<DUMPDATA_SAP_ProductionOrderHeader> poh = fnDataSap.Get_ProductionOrder_OrderFilter("Prod", Filter).ToList();

                List<Int64> orderID_All = new List<Int64>();
                List<Int64> orderID_notCancel = new List<Int64>();
                List<KeyOrder> KeyOrderID = new List<KeyOrder>();

                foreach (var item in poh)
                {
                    orderID_All.Add(item.ProductionOrderID);

                    KeyOrderID.Add(new KeyOrder { ProductionOrderID = item.ProductionOrderID, WO = item.WO, ProductSpecificationID = item.ProductSpecificationID });

                    if (item.ProductCategoryID.StartsWith("FG"))
                    {
                        item.MainOrder = true;
                    }
                    else
                    {
                        item.MainOrder = false;
                    }

                    if (item.ProductionOrderStatusID != 6)
                    {
                        //CSTATUS_LIFE_CYCLE_STATUS_CODE = 6 : Cancel เจอ Order Cancel ให้ Delete SQL 
                        orderID_notCancel.Add(item.ProductionOrderID);
                    }

                    item.SM_ConsumtionMatStatus = 0;
                    item.AS_ConsumtionMatStatus = 0;
                    item.SM_Fullfill = null;
                }

                KeyOrderID = new List<KeyOrder>(KeyOrderID.GroupBy(x => new { x.ProductionOrderID, x.WO, x.ProductSpecificationID }).Select(x => x.First()).ToList());

                List<DUMPDATA_SAP_ProductionResourceReportingPoint> prp = fnDataSap.Get_ProductionResourceReportingPoint("Prod", orderID_notCancel);
                List<DUMPDATA_SAP_ProductionTaskMaterialConfirm> ptc = fnDataSap.Get_ProductionTaskMaterialConfirm("Prod", orderID_notCancel);

                db.DUMPDATA_SAP_ProductionOrderHeaders.RemoveRange(db.DUMPDATA_SAP_ProductionOrderHeaders.Where(x => orderID_All.Contains(x.ProductionOrderID)).Select(x => x));
                db.DUMPDATA_SAP_ProductionResourceReportingPoints.RemoveRange(db.DUMPDATA_SAP_ProductionResourceReportingPoints.Where(x => orderID_All.Contains(x.ProductionOrderID)).Select(x => x));
                db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.RemoveRange(db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.Where(x => orderID_All.Contains(x.ProductionOrderID)).Select(x => x));
                db.SaveChanges();

                //var orderHeaders = db.DUMPDATA_SAP_ProductionOrderHeaders
                //    .Where(x => orderID_All.Contains(x.ProductionOrderID))
                //    .ToList();

                //db.DUMPDATA_SAP_ProductionOrderHeaders.RemoveRange(orderHeaders);

                //var resPoints = db.DUMPDATA_SAP_ProductionResourceReportingPoints
                //    .Where(x => orderID_All.Contains(x.ProductionOrderID))
                //    .ToList();

                //db.DUMPDATA_SAP_ProductionResourceReportingPoints.RemoveRange(resPoints);

                //var taskConfs = db.DUMPDATA_SAP_ProductionTaskMaterialConfirms
                //    .Where(x => orderID_All.Contains(x.ProductionOrderID))
                //    .ToList();

                //db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.RemoveRange(taskConfs);

                //db.SaveChanges();

                if (prp != null)
                {
                    foreach (var item in prp)
                    {
                        foreach (var key in KeyOrderID.Where(x => x.ProductionOrderID == item.ProductionOrderID))
                        {
                            item.WO = key.WO;
                            item.ProductSpecificationID = key.ProductSpecificationID;
                        }
                    }
                    db.DUMPDATA_SAP_ProductionResourceReportingPoints.AddRange(prp);
                }

                if (ptc != null)
                {
                    foreach (var item in ptc)
                    {
                        foreach (var key in KeyOrderID.Where(x => x.ProductionOrderID == item.ProductionOrderID))
                        {
                            item.WO = key.WO;
                            item.ProductSpecificationID = key.ProductSpecificationID;
                        }
                    }
                    db.DUMPDATA_SAP_ProductionTaskMaterialConfirms.AddRange(ptc);
                }


                //CSTATUS_LIFE_CYCLE_STATUS_CODE = 6 : Cancel เจอ Order Cancel ให้ Delete SQL 
                db.DUMPDATA_SAP_ProductionOrderHeaders.AddRange(poh.Where(x => x.ProductionOrderStatusID != 6));
                db.SaveChanges();

                ////update
                //var _poh = (from x in db.DUMPDATA_SAP_ProductionOrderHeaders.AsEnumerable()
                //            join y in KeyOrderID
                //            on new { x.WO, x.ProductSpecificationID } equals new { y.WO, y.ProductSpecificationID }
                //            where x.MainOrder == true
                //            select x).ToList();

                //_poh.ForEach(f =>
                //{
                //    var _prp = (from x in db.DUMPDATA_SAP_ProductionResourceReportingPoints
                //                where x.WO == f.WO && x.ProductSpecificationID == f.ProductSpecificationID
                //                select x).ToList();

                //    var _ptc = (from x in db.DUMPDATA_SAP_ProductionTaskMaterialConfirms
                //                where x.WO == f.WO && x.ProductSpecificationID == f.ProductSpecificationID
                //                select x).ToList();

                //    f.SM_ConsumtionMatStatus = (_ptc.Where(x => x.ProductionOrderID != f.ProductionOrderID && x.OperationTypeText == "Supply").Count() == 0 ? 0 : _ptc.Where(x => x.ProductionOrderID != f.ProductionOrderID && x.OperationTypeText == "Supply").Count() > _ptc.Where(x => x.ProductionOrderID != f.ProductionOrderID && x.OperationTypeText == "Supply" && x.StatusID == 3).Count() ? 1 : 2);
                //    f.SM_Fullfill = _prp.Where(x => x.ProductionOrderID != f.ProductionOrderID && x.ReportingPointID == "END").Select(x => x.TotalConfirmedYield).Sum();
                //    f.AS_ConsumtionMatStatus = (_ptc.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationTypeText == "Supply").Count() == 0 ? 0 : _ptc.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationTypeText == "Supply").Count() > _ptc.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationTypeText == "Supply" && x.StatusID == 3).Count() ? 1 : 2);

                //    //f.SM_ConsumtionMatStatus = (_ptc.Where(x => x.ProductionOrderID != f.ProductionOrderID ).Count() == 0 ? 0 : _ptc.Where(x => x.ProductionOrderID != f.ProductionOrderID).Count() > _ptc.Where(x => x.ProductionOrderID != f.ProductionOrderID && x.StatusID == 3).Count() ? 1 : 2);
                //    //f.SM_Fullfill = _prp.Where(x => x.ProductionOrderID != f.ProductionOrderID && x.ReportingPointID == "END").Select(x => x.TotalConfirmedYield).Sum();
                //    //f.AS_ConsumtionMatStatus = (_ptc.Where(x => x.ProductionOrderID == f.ProductionOrderID ).Count() == 0 ? 0 : _ptc.Where(x => x.ProductionOrderID == f.ProductionOrderID).Count() > _ptc.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.StatusID == 3).Count() ? 1 : 2);

                //    #region หายอดแต่ล่ะ Operation
                //    f._5000_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5000").Count() == 0 ? null : (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5000").Select(x => x.ResourceFinished).FirstOrDefault()));
                //    f._5000_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5000").Select(x => x.TotalConfirmedYield).Sum());

                //    f._5500_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5500").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5500").Select(x => x.ResourceFinished).FirstOrDefault());
                //    f._5500_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5500").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5500").Select(x => x.TotalConfirmedYield).Sum());

                //    f._7000_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7000").Select(x => x.ResourceFinished).FirstOrDefault());
                //    f._7000_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7000").Select(x => x.TotalConfirmedYield).Sum());

                //    f._7100_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7100").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7100").Select(x => x.ResourceFinished).FirstOrDefault());
                //    f._7100_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7100").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7100").Select(x => x.TotalConfirmedYield).Sum());

                //    f._7200_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7200").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7200").Select(x => x.ResourceFinished).FirstOrDefault());
                //    f._7200_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7200").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7200").Select(x => x.TotalConfirmedYield).Sum());

                //    f._8000_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8000").Select(x => x.ResourceFinished).FirstOrDefault());
                //    f._8000_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8000").Select(x => x.TotalConfirmedYield).Sum());

                //    f._8900_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8900").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8900").Select(x => x.ResourceFinished).FirstOrDefault());
                //    f._8900_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8900").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8900").Select(x => x.TotalConfirmedYield).Sum());

                //    f._9000_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "9000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "9000").Select(x => x.ResourceFinished).FirstOrDefault());
                //    f._9000_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "9000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "9000").Select(x => x.TotalConfirmedYield).Sum());
                //    #endregion
                //});

                //update

                //var _poh = (from x in db.DUMPDATA_SAP_ProductionOrderHeaders//.AsEnumerable()
                //            join y in KeyOrderID
                //            on new { x.WO, x.ProductSpecificationID } equals new { y.WO, y.ProductSpecificationID }
                //            where x.ProductionOrderStatusID != 5
                //            select x).ToList();

                var _poh = (from x in KeyOrderID
                            join y in db.DUMPDATA_SAP_ProductionOrderHeaders on new { x.WO, x.ProductSpecificationID } equals new { y.WO, y.ProductSpecificationID }
                            select y).ToList();

                foreach (var f in _poh.Where(f => f.MainOrder == true))
                {
                    var _prp = (from x in db.DUMPDATA_SAP_ProductionResourceReportingPoints
                                where x.WO == f.WO && x.ProductSpecificationID == f.ProductSpecificationID
                                select x).ToList();

                    var _ptc = (from x in db.DUMPDATA_SAP_ProductionTaskMaterialConfirms
                                where x.WO == f.WO && x.ProductSpecificationID == f.ProductSpecificationID
                                select x).ToList();

                    f.ProductionOrderID_SM = (_poh.Where(x => x.WO == f.WO && x.ProductSpecificationID == f.ProductSpecificationID && x.MainOrder == false).Count() == 1 ? _poh.Where(x => x.WO == f.WO && x.ProductSpecificationID == f.ProductSpecificationID && x.MainOrder == false).Select(x => x.ProductionOrderID).FirstOrDefault() : null);
                    f.SM_ConsumtionMatStatus = (_ptc.Where(x => x.ProductionOrderID != f.ProductionOrderID && x.OperationTypeText == "Supply").Count() == 0 ? 0 : _ptc.Where(x => x.ProductionOrderID != f.ProductionOrderID && x.OperationTypeText == "Supply").Count() > _ptc.Where(x => x.ProductionOrderID != f.ProductionOrderID && x.OperationTypeText == "Supply" && x.StatusID == 3).Count() ? 1 : 2);
                    f.SM_Fullfill = _prp.Where(x => x.ProductionOrderID != f.ProductionOrderID && x.ReportingPointID == "END").Select(x => x.TotalConfirmedYield).Sum();
                    f.AS_ConsumtionMatStatus = (_ptc.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationTypeText == "Supply").Count() == 0 ? 0 : _ptc.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationTypeText == "Supply").Count() > _ptc.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationTypeText == "Supply" && x.StatusID == 3).Count() ? 1 : 2);

                    #region หายอดแต่ล่ะ Operation
                    f._5000_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5000").Count() == 0 ? null : (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5000").Select(x => x.ResourceFinished).FirstOrDefault()));
                    f._5000_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5000").Select(x => x.TotalConfirmedYield).Sum());

                    f._5500_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5500").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5500").Select(x => x.ResourceFinished).FirstOrDefault());
                    f._5500_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5500").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "5500").Select(x => x.TotalConfirmedYield).Sum());

                    f._7000_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7000").Select(x => x.ResourceFinished).FirstOrDefault());
                    f._7000_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7000").Select(x => x.TotalConfirmedYield).Sum());

                    f._7100_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7100").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7100").Select(x => x.ResourceFinished).FirstOrDefault());
                    f._7100_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7100").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7100").Select(x => x.TotalConfirmedYield).Sum());

                    f._7200_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7200").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7200").Select(x => x.ResourceFinished).FirstOrDefault());
                    f._7200_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7200").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "7200").Select(x => x.TotalConfirmedYield).Sum());

                    f._8000_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8000").Select(x => x.ResourceFinished).FirstOrDefault());
                    f._8000_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8000").Select(x => x.TotalConfirmedYield).Sum());

                    f._8900_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8900").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8900").Select(x => x.ResourceFinished).FirstOrDefault());
                    f._8900_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8900").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "8900").Select(x => x.TotalConfirmedYield).Sum());

                    f._9000_StatusFinished = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "9000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "9000").Select(x => x.ResourceFinished).FirstOrDefault());
                    f._9000_ConfirmQty = (_prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "9000").Count() == 0 ? null : _prp.Where(x => x.ProductionOrderID == f.ProductionOrderID && x.OperationID == "9000").Select(x => x.TotalConfirmedYield).Sum());
                    #endregion
                }

                db.SaveChanges();
                db.Dispose();

                return StatusCode(200, "OK");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //[HttpPost("DUMPDATA_SAP_ProductionOrderHeader")]
        //public ActionResult Get_ProductionOrder_Change()
        //{
        //    try
        //    {
        //        //var sapConnect = SapAuth(Tanent);
        //        var sapConnect = fnDataSap.SapAuth("Prod");
        //        DateTime startDatetime = db.DUMPDATA_SAP_ProductionOrderHeaders.Max(x => x.ChangedOn);
        //        DateTime now = DateTime.Now;

        //        string filterChangeON = string.Format(" CPO_CHANGED_ON ge '{0}.{1}.{2} {3}:{4}:{5}UTC+7' and CPO_CHANGED_ON le '{6}.{7}.{8} {9}:{10}:{11}UTC+7'", startDatetime.Day.ToString().PadLeft(2, '0'), startDatetime.Month.ToString().PadLeft(2, '0'), startDatetime.Year.ToString(), startDatetime.Hour.ToString().PadLeft(2, '0'), startDatetime.Minute.ToString().PadLeft(2, '0'), startDatetime.Second.ToString().PadLeft(2, '0'), now.Day.ToString().PadLeft(2, '0'), now.Month.ToString().PadLeft(2, '0'), now.Year.ToString(), now.Hour.ToString().PadLeft(2, '0'), now.Minute.ToString().PadLeft(2, '0'), now.Second.ToString().PadLeft(2, '0'));

        //        string uri1 = string.Format("https://my{0}.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZABBAA2806C7F60F8A28033QueryResults?$select=CPO_CHANGED_ON,CPO_CREATED_ON,CEARLIEST_END_DATE_TIME,CEARLIEST_EXEC_PERIOD_START,CLATEST_EXEC_PERIOD_END,CLATEST_EXEC_PERIOD_START,CPRODUCT_CATEGORY_ID,CMATERIAL_ID,TMATERIAL_ID,CPRS_ID,CPRODUCTION_LOT_ID,CID_CONTENT,CSTATUS_LIFE_CYCLE_STATUS_CODE,TSTATUS_LIFE_CYCLE_STATUS_CODE,CPROD_REQUEST_ID,CRELEASED_EXECUTION_MODEL_ID,CREPM_VERSION_ID,CREQUESTED_EXEC_PERIOD_END,CREQUESTED_EXEC_PERIOD_START,Cs1ANs923BBCE67E40892,Cs1ANsE8572199D3A8C11,KCFULFILLED_QUANTITY,KCOPEN_QUANTITY,KCPLANNED_QUANTITY,KCSCRAP_FACTOR&$top=100000&$format=json&$filter=({1}) and CSTATUS_LIFE_CYCLE_STATUS_CODE ne '1'", sapConnect.TanentId, filterChangeON);

        //        var client1 = new RestClient(uri1);

        //        client1.Timeout = -1;
        //        var request1 = new RestRequest(Method.GET);
        //        request1.AddHeader("Authorization", sapConnect.Authorization);
        //        request1.AddHeader("Cookie", sapConnect.Cookie);
        //        IRestResponse response1 = client1.Execute(request1);

        //        List<DUMPDATA_SAP_ProductionOrderHeader> ProductionOrderHeader = new List<DUMPDATA_SAP_ProductionOrderHeader>();


        //        if (response1.StatusCode == HttpStatusCode.OK)
        //        {
        //            string json1 = response1.Content;
        //            var ms1 = new MemoryStream(Encoding.UTF8.GetBytes(json1));
        //            var ser1 = new DataContractJsonSerializer(typeof(sapDataCenter_ProductionHeader.Rootobject));
        //            var p1 = (sapDataCenter_ProductionHeader.Rootobject)ser1.ReadObject(ms1);

        //            if (p1.d.results.Length > 0)
        //            {
        //                foreach (var item in p1.d.results)
        //                {
        //                    DUMPDATA_SAP_ProductionOrderHeader x = new DUMPDATA_SAP_ProductionOrderHeader();

        //                    x.EarliestEnd = ConvertDatetime(item.CEARLIEST_END_DATE_TIME); //Earliest End
        //                    x.EarliestStart = ConvertDatetime(item.CEARLIEST_EXEC_PERIOD_START); //Earliest Start
        //                    x.ProductionOrderID = Convert.ToInt64(item.CID_CONTENT); //Production Order ID
        //                    x.LatestEnd = ConvertDatetime(item.CLATEST_EXEC_PERIOD_END); //Latest End
        //                    x.LatestStart = ConvertDatetime(item.CLATEST_EXEC_PERIOD_START); //Latest Start
        //                    x.ProductID = item.CMATERIAL_ID; //Product ID
        //                    x.ChangedOn = ConvertDatetime(item.CPO_CHANGED_ON); //Changed On
        //                    x.CreateOn = ConvertDatetime(item.CPO_CREATED_ON); //Created On
        //                    x.ProductionLotID = Convert.ToInt64(item.CPRODUCTION_LOT_ID == null ? 0 : item.CPRODUCTION_LOT_ID); //Production Lot ID ID
        //                    x.ProductCategoryID = item.CPRODUCT_CATEGORY_ID; //Product Category ID
        //                    x.ProductionRequestID = Convert.ToInt64(item.CPROD_REQUEST_ID); //Production Request ID
        //                    x.ProductSpecificationID = item.CPRS_ID; //Product Specification ID
        //                    x.ReleasedExecutionModelID = item.CRELEASED_EXECUTION_MODEL_ID; //Released Execution Model ID
        //                    x.ReleasedExecutionModelVersionID = item.CREPM_VERSION_ID; //Released Execution Model Version ID
        //                    x.RequestedEnd = ConvertDatetime(item.CREQUESTED_EXEC_PERIOD_END); //Requested End
        //                    x.RequestedStart = ConvertDatetime(item.CREQUESTED_EXEC_PERIOD_START); //Requested Start
        //                    x.ProductionOrderStatusID = Convert.ToInt32(item.CSTATUS_LIFE_CYCLE_STATUS_CODE); //Production Order Status ID
        //                    x.SO = item.Cs1ANs923BBCE67E40892; //SO
        //                    x.WO = item.Cs1ANsE8572199D3A8C11; //WO
        //                    x.FullfillQty = Convert.ToDecimal(item.KCFULFILLED_QUANTITY); //kf Fullfill
        //                    x.OpenQty = Convert.ToDecimal(item.KCOPEN_QUANTITY); //kf Open
        //                    x.PlanedQty = Convert.ToDecimal(item.KCPLANNED_QUANTITY); //kf Plane
        //                    x.ScrapFactor = Convert.ToDecimal(item.KCSCRAP_FACTOR); //kf Scrap
        //                    x.ProductText = item.TMATERIAL_ID; //Product Text
        //                    x.ProductionOrderStatusText = item.TSTATUS_LIFE_CYCLE_STATUS_CODE; //Production Order Status Text
        //                    x.DumpDateTime = now;

        //                    ProductionOrderHeader.Add(x);
        //                }


        //                return new JsonResult(ProductionOrderHeader);
        //            }
        //            else
        //            {
        //                return null;
        //            }
        //        }
        //        else
        //        {
        //            return null;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return new JsonResult(ex);
        //    }
        //}
        //private DateTime ConvertDatetime(string xDatetime)
        //{
        //    DateTime c = new DateTime();

        //    string[] strDatetime = xDatetime.Replace(" UTC+7", "").Split(" ");
        //    string[] strDate = strDatetime[0].Split(".");

        //    string cDatetime = strDate[2] + "-" + strDate[1] + "-" + strDate[0] + " " + strDatetime[1];

        //    c = Convert.ToDateTime(cDatetime);

        //    return c;
        //}
    }
}
