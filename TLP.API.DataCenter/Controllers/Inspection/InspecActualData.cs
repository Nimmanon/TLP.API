using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using TLP.API.DataCenter.clsQueryModels;
using TLP.API.DataCenter.clsSapModels;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.Inspection
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class InspecActualData : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public InspecActualData(dbDataCenter_Context db)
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

        //[HttpGet("FindByDocType/{Id}/{fInspecDate}/{tInspecDate}/{Itemid}/{ItemName}")]
        //public IEnumerable<QA_InspecActual_Header> GetInspec_ActualByDocTypeByDate(Int64 Id,string fInspecDate, string tInspecDate, string Itemid, string ItemName)
        //{
        //    //DateTime _fInspecDate = fInspecDate.Substring(10, 4) + "-" + fInspecDate.Substring(5, 2) + "-" + fInspecDate.Substring(0, 2);
        //    //DateTime _tInspecDate = tInspecDate.Substring(10, 4) + "-" + tInspecDate.Substring(5, 2) + "-" + tInspecDate.Substring(0, 2);

        //    DateTime _fInspecDate = new DateTime(Convert.ToInt32(fInspecDate.Substring(10, 4)), Convert.ToInt32(fInspecDate.Substring(5, 2)), Convert.ToInt32(fInspecDate.Substring(0, 2)), 0, 0, 0);
        //    DateTime _tInspecDate = new DateTime(Convert.ToInt32(tInspecDate.Substring(10, 4)), Convert.ToInt32(tInspecDate.Substring(5, 2)), Convert.ToInt32(tInspecDate.Substring(0, 2)), 23, 59, 59);

        //    var q = (from x in db.QA_InspecActual_Headers
        //             where x.DocType == Id && ( x.InspecDate >= _fInspecDate && x.InspecDate <= _tInspecDate)
        //            select new QA_InspecActual_Header
        //             {
        //                 Id = x.Id,
        //                 DocType = x.DocType,
        //                 QA_InspecTemplateReff = x.QA_InspecTemplateReff,
        //                 QA_InspecTemplate_HeaderImageId = x.QA_InspecTemplate_HeaderImageId,
        //                 SystemGen = x.SystemGen,
        //                 QA_InspecSapIdReff =x.QA_InspecSapIdReff,
        //                 SupplierId = x.SupplierId,
        //                 SupplierName =x.SupplierName,
        //                 ItemId = x.ItemId,
        //                 ItemName = x.ItemName,
        //                 ItemType = x.ItemType,
        //                 RoHS_Version = x.RoHS_Version,
        //                 IdentifiStockId = x.IdentifiStockId,
        //                 Quantity = x.Quantity,
        //                 AqlQuantity = x.AqlQuantity,
        //                 InspecDate =x.InspecDate,
        //                 CreateBy = x.CreateBy,
        //                 CreateDate = x.CreateDate
        //             });

        //    //if (!string.IsNullOrEmpty(fInspecDate))
        //    //{
        //    //    //string[] _f = fInspecDate.Split('/');
        //    //    //string[] _t = tInspecDate.Split('/');
        //    //    //DateTime _fInspecDate = new DateTime(Convert.ToInt32(_f[2]), Convert.ToInt32(_f[1]), Convert.ToInt32(_f[0]), 0, 0, 0);
        //    //    //DateTime _tInspecDate = new DateTime(Convert.ToInt32(_t[2]), Convert.ToInt32(_t[1]), Convert.ToInt32(_t[0]), 23, 59, 59);

        //    //    q = q.Where(x => x.InspecDate >= _fInspecDate && x.InspecDate <= _tInspecDate);
        //    //}
        //    if (!string.IsNullOrEmpty(Itemid) && Itemid != "?")
        //    {
        //        q = q.Where(x => Itemid.Contains(x.ItemId));
        //    }
        //    if (!string.IsNullOrEmpty(ItemName) && ItemName != "?")
        //    {
        //        q = q.Where(x => ItemName.Contains(x.ItemName));
        //    }

        //    return q.ToList().OrderBy(x => x.QA_InspecSapIdReff);
        //}

        [HttpGet("GetInspec_ActualByDocTypeByDate/{Id}/{fInspecDate}/{tInspecDate}")]
        public IEnumerable<QA_InspecActual_Header> GetInspec_ActualByDocTypeByDate(Int64 Id, string fInspecDate, string tInspecDate)
        {
          
            DateTime _fInspecDate = new DateTime(Convert.ToInt32(fInspecDate.Substring(10, 4)), Convert.ToInt32(fInspecDate.Substring(5, 2)), Convert.ToInt32(fInspecDate.Substring(0, 2)), 0, 0, 0);
            DateTime _tInspecDate = new DateTime(Convert.ToInt32(tInspecDate.Substring(10, 4)), Convert.ToInt32(tInspecDate.Substring(5, 2)), Convert.ToInt32(tInspecDate.Substring(0, 2)), 23, 59, 59);

            var q = (from x in db.QA_InspecActual_Headers
                     where x.DocType == Id && (x.InspecDate >= _fInspecDate && x.InspecDate <= _tInspecDate)
                     select new QA_InspecActual_Header
                     {
                         Id = x.Id,
                         DocType = x.DocType,
                         QA_InspecTemplateReff = x.QA_InspecTemplateReff,
                         QA_InspecTemplate_HeaderImageId = x.QA_InspecTemplate_HeaderImageId,
                         SystemGen = x.SystemGen,
                         QA_InspecSapIdReff = x.QA_InspecSapIdReff,
                         SupplierId = x.SupplierId,
                         SupplierName = x.SupplierName,
                         ItemId = x.ItemId,
                         ItemName = x.ItemName,
                         ItemType = x.ItemType,
                         RoHS_Version = x.RoHS_Version,
                         IdentifiStockId = x.IdentifiStockId,
                         Quantity = x.Quantity,
                         AqlQuantity = x.AqlQuantity,
                         InspecDate = x.InspecDate,
                         CreateBy = x.CreateBy,
                         CreateDate = x.CreateDate
                     });

            //if (!string.IsNullOrEmpty(fInspecDate))
            //{
            //    //string[] _f = fInspecDate.Split('/');
            //    //string[] _t = tInspecDate.Split('/');
            //    //DateTime _fInspecDate = new DateTime(Convert.ToInt32(_f[2]), Convert.ToInt32(_f[1]), Convert.ToInt32(_f[0]), 0, 0, 0);
            //    //DateTime _tInspecDate = new DateTime(Convert.ToInt32(_t[2]), Convert.ToInt32(_t[1]), Convert.ToInt32(_t[0]), 23, 59, 59);

            //    q = q.Where(x => x.InspecDate >= _fInspecDate && x.InspecDate <= _tInspecDate);
            //}        

            return q.ToList().OrderBy(x => x.QA_InspecSapIdReff);
        }

        [HttpGet("GetInspec_ActualByDocTypeByItemId/{Id}/{Itemid}")]
        public IEnumerable<QA_InspecActual_Header> GetInspec_ActualByDocTypeByItemId(Int64 Id, string Itemid)
        {

            var q = (from x in db.QA_InspecActual_Headers
                     where x.DocType == Id && x.ItemId == Itemid
                     select new QA_InspecActual_Header
                     {
                         Id = x.Id,
                         DocType = x.DocType,
                         QA_InspecTemplateReff = x.QA_InspecTemplateReff,
                         QA_InspecTemplate_HeaderImageId = x.QA_InspecTemplate_HeaderImageId,
                         SystemGen = x.SystemGen,
                         QA_InspecSapIdReff = x.QA_InspecSapIdReff,
                         SupplierId = x.SupplierId,
                         SupplierName = x.SupplierName,
                         ItemId = x.ItemId,
                         ItemName = x.ItemName,
                         ItemType = x.ItemType,
                         RoHS_Version = x.RoHS_Version,
                         IdentifiStockId = x.IdentifiStockId,
                         Quantity = x.Quantity,
                         AqlQuantity = x.AqlQuantity,
                         InspecDate = x.InspecDate,
                         CreateBy = x.CreateBy,
                         CreateDate = x.CreateDate
                     });     

            return q.ToList().OrderBy(x => x.QA_InspecSapIdReff);
        }         

        [HttpGet("FindByActualId/{Id}")]
        public IEnumerable<QA_InspecActual_Header> GetInspec_ActualByHeaderId(Int64 Id)
        {
            var q = (from x in db.QA_InspecActual_Headers
                     where x.Id == Id
                     select new QA_InspecActual_Header
                     {
                         Id = x.Id,
                         DocType = x.DocType,
                         QA_InspecTemplateReff = x.QA_InspecTemplateReff,
                         QA_InspecTemplate_HeaderImageId = x.QA_InspecTemplate_HeaderImageId,
                         SystemGen = x.SystemGen,
                         QA_InspecSapIdReff = x.QA_InspecSapIdReff,
                         SupplierId = x.SupplierId,
                         SupplierName = x.SupplierName,
                         ItemId = x.ItemId,
                         ItemName = x.ItemName,
                         ItemType = x.ItemType,
                         RoHS_Version = x.RoHS_Version,
                         IdentifiStockId = x.IdentifiStockId,
                         Quantity = x.Quantity,
                         AqlQuantity = x.AqlQuantity,
                         InspecDate = x.InspecDate,
                         CreateBy = x.CreateBy,
                         CreateDate = x.CreateDate,
                         QA_InspecActual_TopicDatas = (from y in x.QA_InspecActual_TopicDatas
                                                       select new QA_InspecActual_TopicData
                                                       {
                                                           Id = y.Id,
                                                           GroupId = y.GroupId,
                                                           GroupLineNumber = y.GroupLineNumber,
                                                           TopicDetail = y.TopicDetail,
                                                           Min = y.Min,
                                                           Max = y.Max,
                                                           Value_1 = y.Value_1,
                                                           Value_2 = y.Value_2,
                                                           Value_3 = y.Value_3,
                                                           Value_4 = y.Value_4,
                                                           Value_5 = y.Value_5,
                                                           Value_Remark = y.Value_Remark,
                                                           QA_InspecMeasuring_ToolId = y.QA_InspecMeasuring_ToolId,
                                                           QA_InspecMeasuring_Tool = y.QA_InspecMeasuring_Tool
                                                       }).OrderBy(y => y.GroupId).ThenBy(y => y.GroupLineNumber).ToList(),
                         QA_InspecTemplate_HeaderImage = x.QA_InspecTemplate_HeaderImage
                     }).ToList();

            return q;
        }

        [HttpPost()]
        public ActionResult CreateInspec_Actual(QA_InspecActual_Header item)
        {
            try
            {
                db.QA_InspecActual_Headers.Add(item);
                db.SaveChanges();
   
                return StatusCode(200);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }

       [HttpGet("GetInspecTemplate/{inspecId}/{TemplateProduct}")]
        public IEnumerable<QA_InspecActual_Header> GetInspecForm(int inspecId, string TemplateProduct)
        {
            var find = db.QA_InspecTemplate_Headers.Where(x => x.ItemId == TemplateProduct && x.Active == true).FirstOrDefault();
            if (find == null)
            {
                return null;
            }

            var InspecAction = db.QA_InspecActual_Headers.Where(x => x.QA_InspecSapIdReff == inspecId).FirstOrDefault();
            if (InspecAction != null)
            {
                return null;
            }

            string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/ana_businessanalytics_analytics.svc/RPYT2RGAT7Y_F59B9A8EB94F07QueryResults?$format=json&$select=CINSP_LFC_STATUS,CBTD_REF_ID,CINSP_QUANTITY,CINSP_DATE,CINSPECTION_ID,CPRIORITY,TPRIORITY,CPROD_CAT_UUID,CMATERIAL_UUID,TMATERIAL_UUID,CSUPPLIER_UUID,TSUPPLIER_UUID&$top=1&$filter=CINSPECTION_ID eq '{0}'", inspecId);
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
                var ser = new DataContractJsonSerializer(typeof(sapInspec.Rootobject));
                var p2 = (sapInspec.Rootobject)ser.ReadObject(ms);

                List<clsInspec> listInspec = new List<clsInspec>();

                foreach (var item in p2.d.results)
                {
                    clsInspec x = new clsInspec();

                    //var lot = GetInspecLot(item.CINSPECTION_ID);

                    x.SortInspecDate = item.CINSP_DATE;
                    x.InspecDate = String.Format("{0:dd/MM/yyyy}", item.CINSP_DATE);
                    x.InspecId = item.CINSPECTION_ID;
                    x.WarehouseOrderId = item.CBTD_REF_ID;
                    x.PriorityId = item.CPRIORITY;
                    x.PriorityName = item.TPRIORITY;
                    x.SupplierId = item.CSUPPLIER_UUID;
                    x.SupplierName = item.TSUPPLIER_UUID;
                    x.ProductTypeId = item.CPROD_CAT_UUID.Substring(0, 5);
                    x.ProductId = item.CMATERIAL_UUID;
                    x.TemplateProduct = item.CMATERIAL_UUID.Substring(0, 20) + "XX";
                    x.ProductName = item.TMATERIAL_UUID;
                    //x.LotSize = Convert.ToDecimal(lot.LotSizeQuantity);
                    x.InspecQty = Convert.ToDecimal(item.CINSP_QUANTITY);
                    //x.IdentifiedStockId = lot.IdentifiedStockID;

                    listInspec.Add(x);
                }

                QA_InspecActual_Header frm = new QA_InspecActual_Header();

                frm.DocType = 1;
                frm.QA_InspecSapIdReff = Convert.ToInt64(listInspec[0].InspecId.ToString());
                frm.QA_InspecTemplateReff = find.Id;
                frm.QA_InspecTemplate_HeaderImageId = find.QA_InspecTemplate_HeaderImageId;
                frm.SystemGen = true;
                frm.SupplierId = listInspec[0].SupplierId;
                frm.SupplierName = listInspec[0].SupplierName;
                frm.ItemId = listInspec[0].ProductId;
                frm.ItemName = listInspec[0].ProductName;
                frm.ItemType = find.ItemType;
                frm.IdentifiStockId = listInspec[0].IdentifiedStockId;
                frm.Quantity = (listInspec == null ? 0 : listInspec[0].LotSize.GetValueOrDefault(0));
                frm.AqlQuantity = (listInspec == null ? 0 : listInspec[0].InspecQty.GetValueOrDefault(0));
                //frm.InspecDate = Convert.ToDateTime(listInspec[0].InspecDate);
                //frm.InspecDate = DateTime.Parse(listInspec[0].InspecDate);
                frm.InspecDate = listInspec[0].SortInspecDate;
                frm.RoHS_Version = find.RoHS_Version;
                frm.CreateBy = "3605";
                frm.CreateDate = DateTime.Now;

                foreach (var item in db.QA_InspecTemplate_Topics.Where(x => x.QA_InspecTemplate_HeaderId == find.Id).ToList())
                {
                    QA_InspecActual_TopicData topic = new QA_InspecActual_TopicData();

                    topic.GroupId = item.GroupId;
                    topic.GroupLineNumber = item.GroupLineNumber;
                    topic.TopicDetail = item.TopicDetail;
                    topic.Min = item.Min;
                    topic.Max = item.Max;
                    topic.QA_InspecMeasuring_ToolId = item.QA_InspecMeasuring_ToolId;
                    topic.Value_Remark = item.Remark;

                    frm.QA_InspecActual_TopicDatas.Add(topic);
                }

                QA_InspecActual_TopicData topicJude = new QA_InspecActual_TopicData();

                topicJude.GroupId = 3;
                topicJude.GroupLineNumber = 1;
                topicJude.TopicDetail = "-";
                topicJude.Min = null;
                topicJude.Max = null;
                topicJude.QA_InspecMeasuring_ToolId = 8;
                topicJude.Value_Remark = null;

                frm.QA_InspecActual_TopicDatas.Add(topicJude);

                List<QA_InspecActual_Header> listQA_InspecActual_Header = new List<QA_InspecActual_Header>();
                listQA_InspecActual_Header.Add(frm);

                return listQA_InspecActual_Header.ToList();
                //return listInspec.ToList();
            }
            else
            {
                return null;
            }
        }

        //private clsInspecLot_And_IdentifiedStock GetInspecLot(string id)
        //{
        //    string uri = string.Format("https://my354121.sapbydesign.com/sap/byd/odata/cust/v1/tlp_inspec/MaterialInspectionCollection?$format=json&$filter=ID eq '{0}'", id);
        //    var client = new RestClient(uri);
        //    client.Timeout = -1;
        //    var request = new RestRequest(Method.GET);
        //    request.AddHeader("Content-Type", "application/json");
        //    request.AddHeader("Accept", "application/json");
        //    request.AddHeader("x-csrf-token", "fetch");
        //    request.AddHeader("Authorization", SapAuth.Authorization);
        //    request.AddHeader("Cookie", SapAuth.Cookie);
        //    IRestResponse response = client.Execute(request);


        //    if (response.StatusCode == HttpStatusCode.OK)
        //    {
        //        string json = response.Content;
        //        var ms = new MemoryStream(Encoding.UTF8.GetBytes(json));
        //        var ser = new DataContractJsonSerializer(typeof(sapInspecLot_And_IdentifiedStock.Rootobject));
        //        var p2 = (sapInspecLot_And_IdentifiedStock.Rootobject)ser.ReadObject(ms);

        //        clsInspecLot_And_IdentifiedStock listInspecLot = new clsInspecLot_And_IdentifiedStock();

        //        foreach (var item in p2.d.results)
        //        {
        //            listInspecLot.InspecId = item.ID;
        //            listInspecLot.IdentifiedStockID = item.IdentifiedStockID;
        //            listInspecLot.LotSizeQuantity = Convert.ToDecimal(item.LotSizeQuantity);
        //        }

        //        return listInspecLot;
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}
    }
}
