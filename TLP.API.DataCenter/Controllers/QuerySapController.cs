using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsSapModels;
using TLP.API.DataCenter.clsQueryModels;
using RestSharp;
using System.Net;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using Microsoft.AspNetCore.Cors;
using TLP.API.DbModels;
using TLP.API.DataCenter.dbContext;
using System.Configuration;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace TLP.API.DataCenter.Controllers
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class QuerySapController : Controller
    {
        private readonly dbDataCenter_Context db;
        public QuerySapController(dbDataCenter_Context db)
        {
            this.db = db;
        }

        private (string Authorization, string Cookie) SapAuth(string Tanent)
        {
            var q = (from x in db.SAP_Authorization
                     where x.Tenent == Tanent
                     select new
                     {
                         Authorization = x.Authorization,
                         Cookie = x.Cookie
                     }).SingleOrDefault();

            return (q.Authorization, q.Cookie); 
        }

        [HttpGet("GetSupplyOrderRemainByDateRang/{top}/{fDate}/{tDate}")]
        public IEnumerable<clsSupplyOrderRemain> GetSupplyOrderRemainByDateRang(int top, string fDate, string tDate)
        {
            if (top < 100)
            {
                top = 100;
            }

            fDate = fDate.Replace('/', '.');
            tDate = tDate.Replace('/', '.');
            //TLP@21 - Confirm Material Supply By Order Start Date
            string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZC05EBA9A8200926EFBD3EAQueryResults?$select=CPRODUCTION_ORDER_ID,TPL_PLANNED_QTY_UOM,CSTATUS,TSTATUS,CTASK_CATEGORY,TTASK_CATEGORY,CTASK_ID,CLATEST_START,TPL_PRODUCT_ID,CPL_PRODUCT_ID,KCPL_TOT_CONF_QTY,KCPL_PLANNED_QTY&$format=json&$filter=CLATEST_START ge '{0} 00:00:00 UTC+7'  and CLATEST_START le '{1} 23:59:59 UTC+7' and CTASK_CATEGORY eq '10' &$top={2}", fDate, tDate, top);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");

            var sapConnect = SapAuth("Prod");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapSupplyOrderRemain.Rootobject));
                var p2 = (sapSupplyOrderRemain.Rootobject)ser.ReadObject(ms);

                List<clsSupplyOrderRemain> listSupplyOrderRemain = new List<clsSupplyOrderRemain>();

                foreach (var item in p2.d.results)
                {
                    clsSupplyOrderRemain x = new clsSupplyOrderRemain();

                    //x.SortStartDate = Convert.ToDateTime(item.CLATEST_START.Substring(0, 10).Replace('.', '/'));
                    x.SortStartDate = DateTime.ParseExact(item.CLATEST_START.Substring(0, 10).Replace('.', '/'), "dd/MM/yyyy", null);
                    x.OrderStartDate = item.CLATEST_START;
                    x.OrderId = item.CPRODUCTION_ORDER_ID;
                    x.TaskId = item.CTASK_ID;
                    x.MatId = item.CPL_PRODUCT_ID;
                    x.MatName = item.TPL_PRODUCT_ID;
                    x.PlanQty = Convert.ToDecimal(item.KCPL_PLANNED_QTY);
                    x.ConfirmQty = Convert.ToDecimal(item.KCPL_TOT_CONF_QTY);
                    x.Unit = item.TPL_PLANNED_QTY_UOM;

                    listSupplyOrderRemain.Add(x);
                }

                return listSupplyOrderRemain.OrderBy(x => x.SortStartDate);
            }
            else
            {
                return null;
            }
        }

        [HttpGet("GetSupplyConfirmMaterialByDateRang/{top}/{fDate}/{tDate}")]
        public IEnumerable<clsSupplyConfirmMaterial> GetSupplyConfirmMaterialByDateRang(int top, string fDate, string tDate)
        {
            if (top < 100)
            {
                top = 100;
            }

            fDate = fDate.Replace('/', '.');
            tDate = tDate.Replace('/', '.');

            string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZC05EBA9A8200926EFBD3EAQueryResults?$select=CCONF_ID,FCCONF_QUAN,TCONF_UNIT,CISTOCK_UUID,CLATEST_START,CMOVE_DIRECTION,COPERATION_TYPE,TOPERATION_TYPE,CBT_POSTING_DATE,CMATERIAL_UUID,TMATERIAL_UUID,CPRODUCTION_ORDER_ID,CSTATUS,TSTATUS,CTASK_ID,CPROD_TASK_ID&$orderby=CCONF_ID asc&$format=json&$filter=CLATEST_START ge '{0} 00:00:00 UTC+7'  and CLATEST_START le '{1} 23:59:59 UTC+7' and COPERATION_TYPE eq '10' and CMOVE_DIRECTION eq '2' &$top={2}", fDate, tDate, top);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");

            var sapConnect = SapAuth("Prod");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapSupplyConfirmMaterial.Rootobject));
                var p2 = (sapSupplyConfirmMaterial.Rootobject)ser.ReadObject(ms);

                List<clsSupplyConfirmMaterial> listSupplyConfirmMaterial = new List<clsSupplyConfirmMaterial>();

                foreach (var item in p2.d.results)
                {
                    clsSupplyConfirmMaterial x = new clsSupplyConfirmMaterial();

                    //x.SortStartDate = Convert.ToDateTime(item.CLATEST_START.Substring(0, 10).Replace('.', '/'));
                    x.SortStartDate = DateTime.ParseExact(item.CLATEST_START.Substring(0, 10).Replace('.', '/'), "dd/MM/yyyy", null);
                    x.OrderStartDate = item.CLATEST_START.Substring(0, 10).Replace('.', '/');
                    x.OrderId = item.CPRODUCTION_ORDER_ID;
                    x.TaskId = item.CPROD_TASK_ID;
                    x.ConfirmId = item.CCONF_ID;
                    x.MatPrefix = item.CMATERIAL_UUID.Substring(0, 2);
                    x.MatId = item.CMATERIAL_UUID;
                    x.MatName = item.TMATERIAL_UUID;
                    x.ConfirmQty = item.FCCONF_QUAN;
                    x.LotId = item.CISTOCK_UUID.Split('/')[1];
                    x.Status = item.TSTATUS;

                    listSupplyConfirmMaterial.Add(x);
                }

                return listSupplyConfirmMaterial.Where(x => x.MatPrefix != "03").OrderBy(x => x.SortStartDate);
            }
            else
            {
                return null;
            }
        }

        [HttpGet("GetProductCategory/{type}")]
        public IEnumerable<clsProductCategoryMaster> GetProductCategory(string type)
        {
            string filter = "";

            if (type.ToString().ToUpper() == "RM")
            {
                filter = "CPARENT_INT_ID eq 'RM-B'";// or CPARENT_INT_ID eq 'RM-N'
            }
            else if (type.ToString().ToUpper() == "FG")
            {
                filter = "CPARENT_INT_ID eq 'FG-B'";// or CPARENT_INT_ID eq 'FG-N'
            }

            string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ9EF64C125714B8EE244D34QueryResults?$select=CPARENT_INT_ID,CINTERNAL_ID,TINTERNAL_ID&$format=json&$filter={0} &$top=100", filter);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");

            var sapConnect = SapAuth("Prod");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductCategoryMaster.Rootobject));
                var p2 = (sapProductCategoryMaster.Rootobject)ser.ReadObject(ms);

                List<clsProductCategoryMaster> listProductCategoryMaster = new List<clsProductCategoryMaster>();

                foreach (var item in p2.d.results)
                {
                    clsProductCategoryMaster x = new clsProductCategoryMaster();

                    x.CategoryType = item.CPARENT_INT_ID; //FG-B
                    x.CategoryId = item.CINTERNAL_ID.Substring(0, 5); //FG-04-B
                    x.CategoryName = item.TINTERNAL_ID.Split('-')[0] + (item.CINTERNAL_ID.Substring(0, 5) == "RM-02" ? " - " + item.TINTERNAL_ID.Split('-')[1] : "");

                    listProductCategoryMaster.Add(x);
                }

                var gProductCat = listProductCategoryMaster.GroupBy(x => new { x.CategoryType, x.CategoryId, x.CategoryName })
                                  .Select(d => d.First())
                                  .ToList();

                return gProductCat.OrderBy(x => x.CategoryId);
            }
            else
            {
                return null;
            }
        }

        [HttpGet("GetProductMakerAndCustomer/{foruse}")]
        public IEnumerable<EXT_SapMakerMaster> GetProductMakerAndCustomer(string foruse)
        {
            try
            {
                if (foruse == "PD")
                {
                    string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPYT2RGAT7Y_6270BFED6C6BC8QueryResults?$select=CROOT_UUID,TROOT_UUID,TLIFE_CYCLE_STATUS,CLIFE_CYCLE_STATUS&$top=100&$format=json&$filter=CLIFE_CYCLE_STATUS eq '2'");
                    var client = new RestClient(uri);
                    client.Timeout = -1;
                    var request = new RestRequest(Method.GET);
                    request.AddHeader("Content-Type", "application/json");
                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("x-csrf-token", "fetch");

                    var sapConnect = SapAuth("Prod");

                    request.AddHeader("Authorization", sapConnect.Authorization);
                    request.AddHeader("Cookie", sapConnect.Cookie);
                    IRestResponse response = client.Execute(request);

                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        string json = response.Content;
                        var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                        var ser = new DataContractJsonSerializer(typeof(sapCustomerData.Rootobject));
                        var p2 = (sapCustomerData.Rootobject)ser.ReadObject(ms);

                        var q = p2.d.results.Select(x => new EXT_SapMakerMaster { MakerId = x.CROOT_UUID, MakerName = (x.CROOT_UUID + " - " + x.TROOT_UUID), MakerForUse = "PD" });
                        var result = q.ToList();
                        return result;
                    }
                    else
                    {
                        return null;
                    }
                }
                else if (foruse == "PC" || foruse == "EN")
                {
                    var q = db.EXT_SapMakerMasters.Select(x => new EXT_SapMakerMaster { MakerId = x.MakerId, MakerName = (x.MakerId + " - " + x.MakerName), MakerForUse = x.MakerForUse });
                    q = q.Where(x => x.MakerForUse == foruse);
                    var result = q.ToList();
                    return result;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                db.Dispose();
            }
        }

        [HttpGet("GetNewProductId/{type}/{category}/{maker}")]
        public IEnumerable<clsNewProductId> GetNewProductId(string type, string category, string maker)
        {
            string categoryNumber = category.Substring(3, 2);
            if (type != "RM" && type != "FG")
            {
                return null;
            }
            string strType = (type == "RM" ? "1" : "2");

            string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ7FF22302709CB134552238QueryResults?$select=CYT2RGAT7Y_8FCC1FB5EE,TYT2RGAT7Y_8FCC1FB5EE,TMATR_INT_ID,CMATR_INT_ID,CPROD_CAT_INT_ID&$format=json&$filter=startswith(CPROD_CAT_INT_ID, '{0}')  and substringof('0{1}-{2}-{3}-',CMATR_INT_ID)&$top=100000", category, strType, categoryNumber, maker);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");

            var sapConnect = SapAuth("Prod");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductDataMaster.Rootobject));
                var p2 = (sapProductDataMaster.Rootobject)ser.ReadObject(ms);

                List<clsNewProductId> listclsNewProductId = new List<clsNewProductId>();

                List<Int32> num = new List<int>();
                foreach (var item in p2.d.results.Where(x => x.CMATR_INT_ID.Length == 22))
                {
                    int _num = Convert.ToInt32(item.CMATR_INT_ID.Substring(13, 6));
                    num.Add(_num);
                }
                Int32 newNum;
                if (num.Count == 0)
                {
                    newNum = 1;
                }
                else
                {
                    newNum = num.Max() + 1;
                }

                for (int i = 1; i <= 2; i++)
                {
                    clsNewProductId newId = new clsNewProductId();
                    newId.ProductTypeName = (i == 1 ? "BOI" : "NON BOI");
                    newId.NewProductId = "0" + strType + "-" + categoryNumber + "-" + maker + "-" + newNum.ToString().PadLeft(6, '0') + "-0" + i.ToString();
                    listclsNewProductId.Add(newId);

                    if (strType == "2")
                    {
                        clsNewProductId newIdSemi = new clsNewProductId();
                        newIdSemi.ProductTypeName = (i == 1 ? "SEMI : BOI" : "SEMI : NON BOI");
                        newIdSemi.NewProductId = "03" + "-" + categoryNumber + "-" + maker + "-" + newNum.ToString().PadLeft(6, '0') + "-0" + i.ToString();
                        listclsNewProductId.Add(newIdSemi);

                        clsNewProductId newIdOs = new clsNewProductId();
                        newIdOs.ProductTypeName = (i == 1 ? "OS : BOI" : "OS : NON BOI");
                        newIdOs.NewProductId = "13" + "-" + categoryNumber + "-" + maker + "-" + newNum.ToString().PadLeft(6, '0') + "-0" + i.ToString();
                        listclsNewProductId.Add(newIdOs);
                    }
                }

                return listclsNewProductId;
            }
            else
            {
                return null;
            }
        }

        [HttpGet("GetProductData/{category}")]
        public IEnumerable<clsProducData> GetProductData(string category)
        {

            string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ7FF22302709CB134552238QueryResults?$select=CPROD_CAT_INT_ID,CMATR_INT_ID,TMATR_INT_ID&$format=json&$filter=startswith(CPROD_CAT_INT_ID, '{0}')&$top=100000", category);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");

            var sapConnect = SapAuth("Prod");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductDataMaster.Rootobject));
                var p2 = (sapProductDataMaster.Rootobject)ser.ReadObject(ms);

                List<clsProducData> listclsProducData = new List<clsProducData>();

                foreach (var item in p2.d.results.Where(x => x.CMATR_INT_ID.Length == 22))
                {
                    clsProducData x = new clsProducData();

                    string productXX = item.CMATR_INT_ID.Substring(0, 20) + "XX";

                    x.ProductId = item.CMATR_INT_ID;
                    x.ProductXX = productXX;
                    x.ProductName = item.TMATR_INT_ID;

                    listclsProducData.Add(x);
                }

                return listclsProducData;
            }
            else
            {
                return null;
            }
        }

        [HttpGet("GetProductDataTemplate/{category}")]
        public IEnumerable<clsProducData> GetProductDataTemplate(string category)
        {

            string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ7FF22302709CB134552238QueryResults?$select=CPROD_CAT_INT_ID,CMATR_INT_ID,TMATR_INT_ID&$format=json&$filter=startswith(CPROD_CAT_INT_ID, '{0}')&$top=100000", category);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");

            var sapConnect = SapAuth("Prod");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductDataMaster.Rootobject));
                var p2 = (sapProductDataMaster.Rootobject)ser.ReadObject(ms);

                List<clsProducData> listclsProducData = new List<clsProducData>();

                foreach (var item in p2.d.results.Where(x => x.CMATR_INT_ID.Length == 22))
                {
                    clsProducData x = new clsProducData();

                    string productXX = item.CMATR_INT_ID.Substring(0, 20) + "XX";

                    var find = listclsProducData.Where(x => x.ProductXX == productXX).Select(x => x).FirstOrDefault();

                    if (find == null)
                    {
                        x.ProductId = item.CMATR_INT_ID;
                        x.ProductXX = productXX;
                        x.ProductName = item.TMATR_INT_ID;

                        listclsProducData.Add(x);
                    }
                }

                return listclsProducData;
            }
            else
            {
                return null;
            }
        }

        [HttpGet("GetProductDataTop1_Detail/{itemid}")]
        public IEnumerable<clsProducData> GetProductDataTop1(string itemid)
        {

            string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/cust/v1/tlp_productdata/MaterialCollection?$format=json&$expand=MaterialText&$top=1&$filter=InternalID eq '{0}'", itemid);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");

            var sapConnect = SapAuth("Prod");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapProductDataMasterDetail.Rootobject));
                var p2 = (sapProductDataMasterDetail.Rootobject)ser.ReadObject(ms);

                List<clsProducData> listclsProducData = new List<clsProducData>();

                foreach (var item in p2.d.results)
                {
                    clsProducData x = new clsProducData();

                    x.ProductId = item.InternalID;
                    x.ProductName = item.Description;
                    x.ProductDetail = item.MaterialText.Where(x => x.TypeCode == "10006").Select(x => x.Text).SingleOrDefault();
                    x.ProductCust = item.InternalID.Substring(6, 6);

                    listclsProducData.Add(x);
                }

                return listclsProducData;
            }
            else
            {
                return null;
            }
        }

        [HttpGet("GetIncomingInspecByDate/{inspecType}/{fDate}/{tDate}")]
        public IEnumerable<clsInspec> GetIncomingInspecByDate(int inspecType, string fDate, string tDate)//With Odata
        {
            //inspecType 1 = incomming , 2 = Outgoing
            fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
            tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);

            string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/cust/v1/tlp_inspec/MaterialInspectionCollection?$format=json&$top=100000&$filter=PlannedEndDateTime ge datetimeoffset'{0}T00:00:00.0000000Z' and PlannedEndDateTime le datetimeoffset'{1}T23:59:59.0000000Z' and LifeCycleStatusCode eq '5' and InspectionTypeCode eq '{2}' ", fDate, tDate, inspecType);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");

            var sapConnect = SapAuth("Prod");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapInspec_Odata.Rootobject));
                var p2 = (sapInspec_Odata.Rootobject)ser.ReadObject(ms);

                List<clsInspec> listInspec = new List<clsInspec>();

                foreach (var item in p2.d.results)
                {
                    clsInspec x = new clsInspec();

                    //var lot = GetInspecLot(item.CINSPECTION_ID);

                    x.SortInspecDate = item.PlannedEndDateTime;
                    x.InspecDate = String.Format("{0:dd/MM/yyyy}", item.PlannedEndDateTime);
                    x.InspecId = item.ID;

                    x.SupplierId = item.SupplierInternalID;
                    x.SupplierName = db.DUMPDATA_SAP_Accounts.Where(y => y.AccountId == item.SupplierInternalID).Select(y => y.AccountName).FirstOrDefault();
                    x.IdentifiedStockId = item.IdentifiedStockID;
                    x.ProductId = item.ProductID;
                    x.TemplateProduct = item.ProductID.Substring(0, 20) + "XX";
                    x.ProductName = item.Description;
                    x.LotSize = Convert.ToDecimal(item.LotSizeQuantity);
                    x.InspecQty = Convert.ToDecimal(item.SampleSizeQuantity);
                    //x.IdentifiedStockId = lot.IdentifiedStockID;

                    Int64 InspecId = Convert.ToInt64(item.ID);

                    x.InspecCount = db.QA_InspecActual_Headers.Where(y => y.QA_InspecSapIdReff == InspecId).Count();

                    listInspec.Add(x);
                }

                return listInspec.OrderBy(x => x.SortInspecDate).ThenBy(x => x.InspecId).Where(x => x.InspecCount == 0);
            }
            else
            {
                return null;
            }
        }

        [HttpGet("GetIncomingInspecByIdentifiedStockId/{inspecType}/{IdentifiedStockId}")]
        public IEnumerable<clsInspec> GetIncomingInspecByIdentifiedStockId(int inspecType, string IdentifiedStockId)//With Odata
        {
            //inspecType 1 = incomming , 2 = Outgoing

            string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/cust/v1/tlp_inspec/MaterialInspectionCollection?$format=json&$top=100000&$filter=IdentifiedStockID eq '{0}' and LifeCycleStatusCode eq '5' and InspectionTypeCode eq '{1}' ", IdentifiedStockId, inspecType);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");

            var sapConnect = SapAuth("Prod");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapInspec_Odata.Rootobject));
                var p2 = (sapInspec_Odata.Rootobject)ser.ReadObject(ms);

                List<clsInspec> listInspec = new List<clsInspec>();

                foreach (var item in p2.d.results)
                {
                    clsInspec x = new clsInspec();

                    //var lot = GetInspecLot(item.CINSPECTION_ID);

                    x.SortInspecDate = item.PlannedEndDateTime;
                    x.InspecDate = String.Format("{0:dd/MM/yyyy}", item.PlannedEndDateTime);
                    x.InspecId = item.ID;

                    x.SupplierId = item.SupplierInternalID;
                    x.SupplierName = db.DUMPDATA_SAP_Accounts.Where(y => y.AccountId == item.SupplierInternalID).Select(y => y.AccountName).FirstOrDefault();
                    x.IdentifiedStockId = item.IdentifiedStockID;
                    x.ProductId = item.ProductID;
                    x.TemplateProduct = item.ProductID.Substring(0, 20) + "XX";
                    x.ProductName = item.Description;
                    x.LotSize = Convert.ToDecimal(item.LotSizeQuantity);
                    x.InspecQty = Convert.ToDecimal(item.SampleSizeQuantity);
                    //x.IdentifiedStockId = lot.IdentifiedStockID;

                    Int64 InspecId = Convert.ToInt64(item.ID);

                    x.InspecCount = db.QA_InspecActual_Headers.Where(y => y.QA_InspecSapIdReff == InspecId).Count();

                    listInspec.Add(x);
                }

                return listInspec.OrderBy(x => x.SortInspecDate).ThenBy(x => x.InspecId).Where(x => x.InspecCount == 0);
            }
            else
            {
                return null;
            }
        }

        //[HttpGet("GetIncomingInspecByDate/{inspecType}/{fDate}/{tDate}")]
        //public IEnumerable<clsInspec> GetIncomingInspecByDate(int inspecType, string fDate, string tDate)//With Report
        //{
        //    //inspecType 1 = incomming , 2 = Outgoing
        //    fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
        //    tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);

        //    string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZF7095A1AEA2E3AE486C4C8QueryResults?$select=CBTD_REF_ID,CINSP_QUANTITY,CINSP_DATE,CINSPECTION_ID,CINSP_LFC_STATUS,CPRIORITY,TPRIORITY,CPROD_CAT_UUID,CMATERIAL_UUID,TMATERIAL_UUID,CSUPPLIER_UUID,TSUPPLIER_UUID&$format=json&$top=100000&$filter=CINSP_DATE ge datetime'{0}T00:00'  and CINSP_DATE le datetime'{1}T23:59' and CINSPECTION_TYPE eq '{2}' and CINSP_LFC_STATUS eq '5'", fDate, tDate, inspecType);
        //    var client = new RestClient(uri);
        //    client.Timeout = -1;
        //    var request = new RestRequest(Method.GET);
        //    request.AddHeader("Content-Type", "application/json");
        //    request.AddHeader("Accept", "application/json");
        //    request.AddHeader("x-csrf-token", "fetch");

        //    var sapConnect = SapAuth("Prod");

        //    request.AddHeader("Authorization", sapConnect.Authorization);
        //    request.AddHeader("Cookie", sapConnect.Cookie);
        //    IRestResponse response = client.Execute(request);

        //    if (response.StatusCode == HttpStatusCode.OK)
        //    {
        //        string json = response.Content;
        //        var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
        //        var ser = new DataContractJsonSerializer(typeof(sapInspec.Rootobject));
        //        var p2 = (sapInspec.Rootobject)ser.ReadObject(ms);

        //        List<clsInspec> listInspec = new List<clsInspec>();

        //        foreach (var item in p2.d.results)
        //        {
        //            clsInspec x = new clsInspec();

        //            //var lot = GetInspecLot(item.CINSPECTION_ID);

        //            x.SortInspecDate = item.CINSP_DATE;
        //            x.InspecDate = String.Format("{0:dd/MM/yyyy}", item.CINSP_DATE);
        //            x.InspecId = item.CINSPECTION_ID;
        //            x.WarehouseOrderId = item.CBTD_REF_ID;
        //            x.PriorityId = item.CPRIORITY;
        //            x.PriorityName = item.TPRIORITY;
        //            x.SupplierId = item.CSUPPLIER_UUID;
        //            x.SupplierName = item.TSUPPLIER_UUID;
        //            x.ProductTypeId = item.CPROD_CAT_UUID.Substring(0, 5);
        //            x.ProductId = item.CMATERIAL_UUID;
        //            x.TemplateProduct = item.CMATERIAL_UUID.Substring(0, 20) + "XX";
        //            x.ProductName = item.TMATERIAL_UUID;
        //            //x.LotSize = Convert.ToDecimal(lot.LotSizeQuantity);
        //            x.InspecQty = Convert.ToDecimal(item.CINSP_QUANTITY);
        //            //x.IdentifiedStockId = lot.IdentifiedStockID;

        //            Int64 InspecId = Convert.ToInt64(item.CINSPECTION_ID);

        //            x.InspecCount = db.QA_InspecActual_Headers.Where(y => y.QA_InspecSapIdReff == InspecId).Count();

        //            listInspec.Add(x);
        //        }

        //        return listInspec.OrderBy(x => x.SortInspecDate).ThenBy(x => x.InspecId).Where(x => x.InspecCount == 0);
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}

        //[HttpGet("GetIncomingInspecByIdentifiedStockID/{IdentifiedStockID}")]
        //public IEnumerable<clsInspec> GetIncomingInspecByIdentifiedStockID(int inspecType, string IdentifiedStockID)
        //{

        //}

        //[HttpGet("GetIncomingInspecByProductId/{inspecType}/{productId}")]
        //public IEnumerable<clsInspec> GetIncomingInspecByProductId(int inspecType, string productId)
        //{
        //    //inspecType 1 = incomming , 2 = Outgoing

        //    string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZF7095A1AEA2E3AE486C4C8QueryResults?$select=CBTD_REF_ID,CINSP_QUANTITY,CINSP_DATE,CINSPECTION_ID,CINSP_LFC_STATUS,CPRIORITY,TPRIORITY,CPROD_CAT_UUID,CMATERIAL_UUID,TMATERIAL_UUID,CSUPPLIER_UUID,TSUPPLIER_UUID&$format=json&$top=100000&$filter=CMATERIAL_UUID eq '{0}' and CINSPECTION_TYPE eq '{1}' and CINSP_LFC_STATUS eq '5'", productId, inspecType);
        //    var client = new RestClient(uri);
        //    client.Timeout = -1;
        //    var request = new RestRequest(Method.GET);
        //    request.AddHeader("Content-Type", "application/json");
        //    request.AddHeader("Accept", "application/json");
        //    request.AddHeader("x-csrf-token", "fetch");

        //    var sapConnect = SapAuth("Prod");

        //    request.AddHeader("Authorization", sapConnect.Authorization);
        //    request.AddHeader("Cookie", sapConnect.Cookie);
        //    IRestResponse response = client.Execute(request);

        //    if (response.StatusCode == HttpStatusCode.OK)
        //    {
        //        string json = response.Content;
        //        var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
        //        var ser = new DataContractJsonSerializer(typeof(sapInspec.Rootobject));
        //        var p2 = (sapInspec.Rootobject)ser.ReadObject(ms);

        //        List<clsInspec> listInspec = new List<clsInspec>();

        //        foreach (var item in p2.d.results)
        //        {
        //            clsInspec x = new clsInspec();

        //            //var lot = GetInspecLot(item.CINSPECTION_ID);

        //            x.SortInspecDate = item.CINSP_DATE;
        //            x.InspecDate = String.Format("{0:dd/MM/yyyy}", item.CINSP_DATE);
        //            x.InspecId = item.CINSPECTION_ID;
        //            x.WarehouseOrderId = item.CBTD_REF_ID;
        //            x.PriorityId = item.CPRIORITY;
        //            x.PriorityName = item.TPRIORITY;
        //            x.SupplierId = item.CSUPPLIER_UUID;
        //            x.SupplierName = item.TSUPPLIER_UUID;
        //            x.ProductTypeId = item.CPROD_CAT_UUID.Substring(0, 5);
        //            x.ProductId = item.CMATERIAL_UUID;
        //            x.TemplateProduct = item.CMATERIAL_UUID.Substring(0, 20) + "XX";
        //            x.ProductName = item.TMATERIAL_UUID;
        //            //x.LotSize = Convert.ToDecimal(lot.LotSizeQuantity);
        //            x.InspecQty = Convert.ToDecimal(item.CINSP_QUANTITY);
        //            //x.IdentifiedStockId = lot.IdentifiedStockID;

        //            Int64 InspecId = Convert.ToInt64(item.CINSPECTION_ID);

        //            x.InspecCount = db.QA_InspecActual_Headers.Where(y => y.QA_InspecSapIdReff == InspecId).Count();

        //            listInspec.Add(x);
        //        }

        //        return listInspec.OrderBy(x => x.SortInspecDate).ThenBy(x => x.InspecId).Where(x => x.InspecCount == 0);
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}

        [HttpGet("GetInspecLot/{id}")]
        public IEnumerable<clsInspecLot_And_IdentifiedStock> GetInspecLot(string id)
        {
            string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/cust/v1/tlp_inspec/MaterialInspectionCollection?$format=json&$filter=ID eq '{0}'", id);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");

            var sapConnect = SapAuth("Prod");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);


            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapInspecLot_And_IdentifiedStock.Rootobject));
                var p2 = (sapInspecLot_And_IdentifiedStock.Rootobject)ser.ReadObject(ms);

                List<clsInspecLot_And_IdentifiedStock> listInspecLot = new List<clsInspecLot_And_IdentifiedStock>();
                clsInspecLot_And_IdentifiedStock InspecLot = new clsInspecLot_And_IdentifiedStock();

                foreach (var item in p2.d.results)
                {
                    InspecLot.InspecId = item.ID;
                    InspecLot.IdentifiedStockID = item.IdentifiedStockID;
                    InspecLot.LotSizeQuantity = Convert.ToDecimal(item.LotSizeQuantity);

                    listInspecLot.Add(InspecLot);
                }

                return listInspecLot;
            }
            else
            {
                return null;
            }
        }

        [HttpGet("GetInspecLotByIdentifiedStockID/{IdentifiedStockID}")]
        public IEnumerable<clsInspecLot_And_IdentifiedStock> GetInspecLotByIdentifiedStockID(string IdentifiedStockID)
        {
            string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/cust/v1/tlp_inspec/MaterialInspectionCollection?$format=json&$filter=IdentifiedStockID eq '{0}'", IdentifiedStockID);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");

            var sapConnect = SapAuth("Prod");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);


            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapInspecLot_And_IdentifiedStock.Rootobject));
                var p2 = (sapInspecLot_And_IdentifiedStock.Rootobject)ser.ReadObject(ms);

                List<clsInspecLot_And_IdentifiedStock> listInspecLot = new List<clsInspecLot_And_IdentifiedStock>();
                clsInspecLot_And_IdentifiedStock InspecLot = new clsInspecLot_And_IdentifiedStock();

                foreach (var item in p2.d.results)
                {
                    InspecLot.InspecId = item.ID;
                    InspecLot.IdentifiedStockID = item.IdentifiedStockID;
                    InspecLot.LotSizeQuantity = Convert.ToDecimal(item.LotSizeQuantity);

                    listInspecLot.Add(InspecLot);
                }

                return listInspecLot;
            }
            else
            {
                return null;
            }
        }

        [HttpGet("GetInboundByDate/{selectProductCat}/{fDate}/{tDate}")]
        public IActionResult GetInboundByDate(string selectProductCat, string fDate, string tDate)
        {
            string productCat = "";

            if (selectProductCat == "OS")
            {
                productCat = "CPRODUCT_CATEGORY eq 'SV-208'";
            }
            else if (selectProductCat == "SP")
            {
                productCat = "CPRODUCT_CATEGORY eq 'SV-218'";
            }
            else if (selectProductCat == "RM")
            {
                productCat = "(CPRODUCT_CATEGORY eq 'RM' " +
                             "or CPRODUCT_CATEGORY eq 'RM-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-01-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-01-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-02-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-02-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-03-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-03-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-04-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-04-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-05-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-05-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-06-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-06-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-07-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-07-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-08-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-08-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-09-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-09-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-10-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-10-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-11-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-11-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-12-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-12-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-13-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-13-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-14-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-14-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-15-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-15-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-16-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-16-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-17-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-17-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-18-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-18-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-19-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-19-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-20-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-20-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-21-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-21-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-22-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-22-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-23-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-23-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-24-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-24-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-25-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-25-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-26-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-26-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-27-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-27-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-28-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-28-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-29-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-29-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-30-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-30-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-31-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-31-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-32-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-32-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-33-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-33-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-34-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-34-N' " +
                             "or CPRODUCT_CATEGORY eq 'RM-35-B' " +
                             "or CPRODUCT_CATEGORY eq 'RM-35-N' " +
                             ")";
            }

            fDate = fDate.Substring(10, 4) + "-" + fDate.Substring(5, 2) + "-" + fDate.Substring(0, 2);
            tDate = tDate.Substring(10, 4) + "-" + tDate.Substring(5, 2) + "-" + tDate.Substring(0, 2);



            string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPZ9E45B5B8105AD56CB608B6QueryResults?$format=json&$top=10000&$filter=(CDELIVERY_DATE ge datetime'{0}T00:00:00' and CDELIVERY_DATE le datetime'{1}T00:00:00') and {2}&$select=CPRODUCT_CATEGORY,TQUANTITY_UNIT,CIDENTIFIED_STOCK_UUID_CONTENT,CDELIVERY_UUID,CITEM_ID,TNET_PRC_AMT_CUR,CPRODUCT_UUID,TPRODUCT_UUID,CPO_ID,CSELLER,TSELLER,Cs1ANsAB73644F0C5410B,Cs1ANs7669FD15D9310BF,KCQUAN,KCNET_PRC_AMT,KCQUANTITY,KCNET_PRC_QTY,KCs2ANsB396887BAE515D0", fDate, tDate, productCat);
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");

            var sapConnect = SapAuth("Prod");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);

            try
            {
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    string json = response.Content;
                    var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                    var ser = new DataContractJsonSerializer(typeof(sapInboundReport.Rootobject));
                    var p2 = (sapInboundReport.Rootobject)ser.ReadObject(ms);

                    //foreach (var item in p2.d.results)
                    //{
                    //    InspecLot.InspecId = item.ID;
                    //    InspecLot.IdentifiedStockID = item.IdentifiedStockID;
                    //    InspecLot.LotSizeQuantity = Convert.ToDecimal(item.LotSizeQuantity);

                    //    listInspecLot.Add(InspecLot);
                    //}

                    var data = (from x in p2.d.results
                                select new
                                {
                                    supplierId = x.CSELLER,
                                    supplierName = x.TSELLER,
                                    inboundId = x.CDELIVERY_UUID,
                                    inboundLine = x.CITEM_ID,
                                    productId = x.CPRODUCT_UUID,
                                    productName = x.TPRODUCT_UUID,
                                    IdentifiedStock = x.CIDENTIFIED_STOCK_UUID_CONTENT.Replace(x.CPRODUCT_UUID + "/", ""),
                                    Po = x.CPO_ID,
                                    Po_AX = x.Cs1ANsAB73644F0C5410B,
                                    WO = x.Cs1ANs7669FD15D9310BF,
                                    //Ordered = x.KCQUANTITY,
                                    Delivered = Convert.ToDecimal(x.KCQUAN),
                                    Unit = x.TQUANTITY_UNIT,
                                    //NetPrice = x.KCNET_PRC_AMT,
                                    //TaxAmount = x.KCs2ANsB396887BAE515D0,
                                    //PriceQuantity = x.KCNET_PRC_QTY,
                                    UnitPrice = (Convert.ToDecimal(x.KCNET_PRC_AMT) / Convert.ToDecimal(x.KCNET_PRC_QTY)),
                                    DeliveryPrice = (Convert.ToDecimal(x.KCQUAN) * (Convert.ToDecimal(x.KCNET_PRC_AMT) / Convert.ToDecimal(x.KCNET_PRC_QTY))),
                                    DeliveryTaxAmount = (Convert.ToDecimal(x.KCQUAN) * (Convert.ToDecimal(x.KCs2ANsB396887BAE515D0) / Convert.ToDecimal(x.KCQUANTITY))),
                                    Curency = x.TNET_PRC_AMT_CUR
                                }).ToList();

                    var supplier = data.GroupBy(x => new { x.supplierId, x.supplierName })
                                 .Select(d => d.Key)
                                 .ToList();

                    //var inbound = data.GroupBy(x => new { x.supplierId, x.inboundId })
                    //             .Select(d => d.Key)
                    //             .ToList();

                    var q = (from x in supplier
                             select new
                             {
                                 SupplierId = x.supplierId,
                                 SupplierName = x.supplierName,
                                 InboundList = (from y in data
                                                where y.supplierId == x.supplierId
                                                select new
                                                {
                                                    InboundId = y.inboundId,
                                                    InboundLine = Convert.ToInt32(y.inboundLine),
                                                    ProductId = y.productId,
                                                    ProductName = y.productName,
                                                    IdentifiedStock = y.IdentifiedStock,
                                                    Po = y.Po,
                                                    Po_AX = y.Po_AX,
                                                    WO = y.WO,
                                                    Delivered = y.Delivered.ToString("0.0000"),
                                                    Unit = y.Unit,
                                                    UnitPrice = y.UnitPrice.ToString("0.00"),
                                                    DeliveryPrice = y.DeliveryPrice.ToString("0.00"),
                                                    DeliveryTaxAmount = y.DeliveryTaxAmount.ToString("0.00"),
                                                    Curency = y.Curency
                                                }).OrderBy(y => y.InboundId).ThenBy(y => Convert.ToInt32(y.InboundLine))
                             }).OrderBy(x => x.SupplierId).ToList();

                    Response.StatusCode = StatusCodes.Status200OK;
                    return new JsonResult(q);
                }
                else
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return new JsonResult(null);
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex);
            }

        }

        [HttpGet("GetDeleteSpecDemand")]
        public ActionResult GetDeleteSpecDemand([FromQuery] string SaleID)
        {
            try
            {
                var x = GetSalesOrderItem(SaleID).Select(x => x.SalesObjectOrderItem).FirstOrDefault();
                if (x == null)
                {
                    Response.StatusCode = StatusCodes.Status200OK;
                    return Ok(x);
                }

                var data = GetSalesOrderItemDetail(x).ToList();
                
                Response.StatusCode = StatusCodes.Status200OK;
                return Ok(data);
            }
            catch (Exception ex)
            {
                Response.StatusCode = StatusCodes.Status500InternalServerError;
                return new JsonResult(ex.Message);
            }
        }

        [HttpGet("GetSalesOrderItem/{ObjectSaleID}")]
        public IEnumerable<clsSalesOrderItem> GetSalesOrderItem([FromRoute] string ObjectSaleID)
        {
            string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/cust/v1/sales_line/SalesOrderCollection?$format=json&$expand=SalesOrderItem&$filter=ID eq '" + ObjectSaleID + "'");
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");

            var sapConnect = SapAuth("Prod");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);


            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapInspecLot_And_IdentifiedStock.Rootobject));
                var p2 = (sapInspecLot_And_IdentifiedStock.Rootobject)ser.ReadObject(ms);

                List<clsSalesOrderItem> listSalesOrderItem = new List<clsSalesOrderItem>();

                foreach (var item in p2.d.results)
                {
                    clsSalesOrderItem x = new clsSalesOrderItem();
                    x.SalesOrderItem = item.ID;
                    x.SalesObjectOrderItem = item.ObjectID;
                    listSalesOrderItem.Add(x);
                }

                return listSalesOrderItem;
            }
            else
            {
                return null;
            }
        }

        [HttpGet("GetSalesOrderItemDetail")]
        public IEnumerable<clsSalesOrderItemDetail> GetSalesOrderItemDetail([FromQuery] string Soid)
        {

            string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/cust/v1/sales_line/SalesOrderCollection('" + Soid + "')/SalesOrderItem?$format=json");
            var client = new RestClient(uri);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("x-csrf-token", "fetch");

            var sapConnect = SapAuth("Prod");

            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);
            IRestResponse response = client.Execute(request);


            if (response.StatusCode == HttpStatusCode.OK)
            {
                string json = response.Content;
                var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
                var ser = new DataContractJsonSerializer(typeof(sapInspecLot_And_IdentifiedStock.Rootobject));
                var p2 = (sapInspecLot_And_IdentifiedStock.Rootobject)ser.ReadObject(ms);

                List<clsSalesOrderItemDetail> listSalesOrderItemDetail = new List<clsSalesOrderItemDetail>();

                foreach (var item in p2.d.results)
                {
                    clsSalesOrderItemDetail x = new clsSalesOrderItemDetail();
                    x.Id = item.ID;
                    x.ObjectId = item.ObjectID;
                    listSalesOrderItemDetail.Add(x);
                }

                return listSalesOrderItemDetail;
            }
            else
            {
                return null;
            }
        }

        [HttpPut("PutDeleteSalesOrderDetail")]
        public string PutDeleteSalesOrderDetail(clsDeleteSpecDemandLine soid, string Csrf)
        {
            string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/cust/v1/salesorderline/SalesOrderItemCollection('" + soid.objectID + "')");
            var client = new RestClient(uri);
            client.Timeout = -1;

            var sapConnect = SapAuth("Prod");

            var request = new RestRequest(Method.PUT);
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("x-csrf-token", Csrf.ToString());
            request.AddHeader("Authorization", sapConnect.Authorization);
            request.AddHeader("Cookie", sapConnect.Cookie);

            clsDeleteSalesOrderDetail item = new clsDeleteSalesOrderDetail
            {
                ObjectID = soid.objectID,
                ID = soid.line,
                RequirementSpecificationID = ""
            };

            string json = JsonConvert.SerializeObject(item, Formatting.Indented);

            request.AddParameter("application/json", json, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.NoContent)
            {
                return "OK";
            }
            else
            {
                return "Error";
            }
        }

        //[HttpPost("CreateNotification")]
        //public IEnumerable<clsInspecLot_And_IdentifiedStock> CreateNotification()
        //{
        //    string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/cust/v1/tlp_inspec/MaterialInspectionCollection?$format=json&$filter=ID eq '{0}'", id);
        //    var client = new RestClient(uri);
        //    client.Timeout = -1;
        //    var request = new RestRequest(Method.GET);
        //    request.AddHeader("Content-Type", "application/json");
        //    request.AddHeader("Accept", "application/json");
        //    request.AddHeader("x-csrf-token", "fetch");

        //    var sapConnect = SapAuth("Prod");

        //    request.AddHeader("Authorization", sapConnect.Authorization);
        //    request.AddHeader("Cookie", sapConnect.Cookie);
        //    IRestResponse response = client.Execute(request);


        //    if (response.StatusCode == HttpStatusCode.OK)
        //    {
        //        string json = response.Content;
        //        var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
        //        var ser = new DataContractJsonSerializer(typeof(sapInspecLot_And_IdentifiedStock.Rootobject));
        //        var p2 = (sapInspecLot_And_IdentifiedStock.Rootobject)ser.ReadObject(ms);

        //        List<clsInspecLot_And_IdentifiedStock> listInspecLot = new List<clsInspecLot_And_IdentifiedStock>();
        //        clsInspecLot_And_IdentifiedStock InspecLot = new clsInspecLot_And_IdentifiedStock();

        //        foreach (var item in p2.d.results)
        //        {
        //            InspecLot.InspecId = item.ID;
        //            InspecLot.IdentifiedStockID = item.IdentifiedStockID;
        //            InspecLot.LotSizeQuantity = Convert.ToDecimal(item.LotSizeQuantity);

        //            listInspecLot.Add(InspecLot);
        //        }

        //        return listInspecLot;
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}


        //private clsProductCategoryMaster GetProductCat(string type, string categoryId)
        //{
        //    string uri = string.Format("https://my352224.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPYT2RGAT7Y_3DEEEECE4F93A0QueryResults?$select=CPARENT_INT_ID,CINTERNAL_ID,TINTERNAL_ID&$format=json&$filter=CPARENT_INT_ID eq '{0}' and CINTERNAL_ID eq '{1}' &$top=100", type, categoryId);
        //    var client = new RestClient(uri);
        //    client.Timeout = -1;
        //    var request = new RestRequest(Method.GET);
        //    request.AddHeader("Content-Type", "application/json");
        //    request.AddHeader("Accept", "application/json");
        //    request.AddHeader("x-csrf-token", "fetch");
        //    request.AddHeader("Authorization", "Basic VEMwMTpMYXdzb24wMg==");
        //    request.AddHeader("Cookie", "sap-usercontext=sap-client=325; MYSAPSSO2=AjQxMDMBABhLADkAVgBWADcAMABXAFIASABNAFEAIAACAAYzADIANQADABBMAEgAMgAgACAAIAAgACAABAAYMgAwADIAMAAxADEAMQAxADEAMQAzADIABQAEAAAACAYAAlgACQACRQD%2fAPswgfgGCSqGSIb3DQEHAqCB6jCB5wIBATELMAkGBSsOAwIaBQAwCwYJKoZIhvcNAQcBMYHHMIHEAgEBMBkwDjEMMAoGA1UEAxMDTEgyAgcgFQYVCQABMAkGBSsOAwIaBQCgXTAYBgkqhkiG9w0BCQMxCwYJKoZIhvcNAQcBMBwGCSqGSIb3DQEJBTEPFw0yMDExMTExMTMyNThaMCMGCSqGSIb3DQEJBDEWBBSa0M6elTO5P6QcX9pwVeYX1ihnHDAJBgcqhkjOOAQDBC8wLQIVAJtgrFlMKGjtMCIBIsQXljKHEyNxAhRO7Tyw4UKLRBOdkjLqdiEYmmUxig%3d%3d; SAP_SESSIONID_LH2_325=s_6nHffpQSBAFBCc2yvWhaYPRmskERHrr5IAFj6oYiA%3d");
        //    IRestResponse response = client.Execute(request);

        //    if (response.StatusCode == HttpStatusCode.OK)
        //    {
        //        string json = response.Content;
        //        var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
        //        var ser = new DataContractJsonSerializer(typeof(sapProductCategoryMaster.Rootobject));
        //        var p2 = (sapProductCategoryMaster.Rootobject)ser.ReadObject(ms);

        //        List<clsProductCategoryMaster> listProductCategoryMaster = new List<clsProductCategoryMaster>();

        //        foreach (var item in p2.d.results)
        //        {
        //            clsProductCategoryMaster x = new clsProductCategoryMaster();

        //            x.CategoryType = item.CPARENT_INT_ID;
        //            x.CategoryId = item.CINTERNAL_ID.Substring(0, 5);
        //            x.CategoryName = item.TINTERNAL_ID.Split('-')[0];

        //            listProductCategoryMaster.Add(x);
        //        }

        //        //var gProductCat = listProductCategoryMaster.GroupBy(x => new { x.CategoryType, x.CategoryId, x.CategoryName })
        //        //                  .Select(d => d.First())
        //        //                  .ToList();

        //        //return gProductCat.OrderBy(x => x.CategoryId);
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}
    }
}
