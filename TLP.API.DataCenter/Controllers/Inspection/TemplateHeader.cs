using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Scaffolding.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.Inspection
{
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class TemplateHeader : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public TemplateHeader(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpGet("FindByDocType/{Id}")]
        public IEnumerable<QA_InspecTemplate_Header> GetTemplate_HeaderByDocType(Int64 Id)
        {
            var q = (from x in db.QA_InspecTemplate_Headers
                     where x.DocType == Id && x.Active == true
                     select new QA_InspecTemplate_Header
                     {
                         Id = x.Id,
                         DocType = x.DocType,
                         QA_InspecTemplate_HeaderImageId = x.QA_InspecTemplate_HeaderImageId,
                         ItemId = x.ItemId,
                         ItemName = x.ItemName,
                         ItemType = x.ItemType,
                         RoHS_Version = x.RoHS_Version,
                         Active = x.Active,
                         CreateBy = x.CreateBy,
                         CreateDate = x.CreateDate,
                         ChangeActiveBy = x.ChangeActiveBy,
                         ChangeActiveDate = x.ChangeActiveDate,
                         ChangeActiveRemark = x.ChangeActiveRemark,
                         LastModifyBy = x.LastModifyBy,
                         LastModifyDate = x.LastModifyDate//,                         
                         //QA_InspecTemplate_Topics = x.QA_InspecTemplate_Topics.ToList()
                     }).ToList();

            return q;
        }

        [HttpGet("FindByHeaderId/{Id}")]
        public IEnumerable<QA_InspecTemplate_Header> GetTemplate_HeaderByHeaderId(Int64 Id)
        {
            var q = (from x in db.QA_InspecTemplate_Headers
                     where x.Id == Id
                     select new QA_InspecTemplate_Header
                     {
                         Id = x.Id,
                         DocType = x.DocType,
                         QA_InspecTemplate_HeaderImageId = x.QA_InspecTemplate_HeaderImageId,
                         ItemId = x.ItemId,
                         ItemName = x.ItemName,
                         ItemType = x.ItemType,
                         RoHS_Version = x.RoHS_Version,
                         Active = x.Active,
                         CreateBy = x.CreateBy,
                         CreateDate = x.CreateDate,
                         ChangeActiveBy = x.ChangeActiveBy,
                         ChangeActiveDate = x.ChangeActiveDate,
                         ChangeActiveRemark = x.ChangeActiveRemark,                        
                         LastModifyBy = x.LastModifyBy,
                         LastModifyDate = x.LastModifyDate,                      
                         QA_InspecTemplate_Topics = (from y in x.QA_InspecTemplate_Topics
                                                     select new QA_InspecTemplate_Topic
                                                     {
                                                         Id = y.Id,
                                                         GroupId = y.GroupId,
                                                         GroupLineNumber = y.GroupLineNumber,
                                                         TopicDetail = y.TopicDetail,
                                                         Min = y.Min,
                                                         Max = y.Max,
                                                         Remark = y.Remark,
                                                         QA_InspecMeasuring_ToolId = y.QA_InspecMeasuring_ToolId,
                                                         QA_InspecMeasuring_Tool = y.QA_InspecMeasuring_Tool                                                         
                                                     }).OrderBy(y => y.GroupId).ThenBy(y => y.GroupLineNumber).ToList(),
                         QA_InspecTemplate_HeaderImage =x.QA_InspecTemplate_HeaderImage
                     }).ToList();

            return q;
        }

        [HttpPost()]
        public IEnumerable<QA_InspecTemplate_Header> CreateTemplate_Header(QA_InspecTemplate_Header item)
        {
            try
            {
                var find = db.QA_InspecTemplate_Headers.Where(x => x.Active == true && x.ItemId == item.ItemId).FirstOrDefault();
                if (find != null)
                {
                    find.Active = false;
                    db.Update(find);
                    db.SaveChanges();
                }            

                db.QA_InspecTemplate_Headers.Add(item);
                db.SaveChanges();

                Int64 id = item.Id;

                var q = (from x in db.QA_InspecTemplate_Headers
                         select new QA_InspecTemplate_Header
                         {
                             Id = x.Id,
                             DocType = x.DocType,
                             QA_InspecTemplate_HeaderImageId = x.QA_InspecTemplate_HeaderImageId,
                             ItemId = x.ItemId,
                             ItemName = x.ItemName,
                             ItemType = x.ItemType,
                             RoHS_Version = x.RoHS_Version,
                             Active = x.Active,
                             CreateBy = x.CreateBy,
                             CreateDate = x.CreateDate,
                             ChangeActiveBy = x.ChangeActiveBy,
                             ChangeActiveDate = x.ChangeActiveDate,
                             ChangeActiveRemark = x.ChangeActiveRemark,
                             LastModifyBy = x.LastModifyBy,
                             LastModifyDate = x.LastModifyDate,                            
                             QA_InspecTemplate_Topics = x.QA_InspecTemplate_Topics.ToList()
                         }).ToList();

                return q;
            }
            catch (Exception ex)
            {
                var error = new QA_InspecTemplate_Header { Id = 0, ItemName = ex.Message };
                List<QA_InspecTemplate_Header> error_show = new List<QA_InspecTemplate_Header>();
                error_show.Add(error);
                return error_show.ToList();
            }
        }

        [HttpPut()]
        public IEnumerable<QA_InspecTemplate_Header> UpdateTemplate_Header(QA_InspecTemplate_Header item)
        {
            try
            {
                db.Update(item);
                db.SaveChanges();

                Int64 id = item.Id;

                var q = (from x in db.QA_InspecTemplate_Headers
                         select new QA_InspecTemplate_Header
                         {
                             Id = x.Id,
                             DocType = x.DocType,
                             QA_InspecTemplate_HeaderImageId = x.QA_InspecTemplate_HeaderImageId,
                             ItemId = x.ItemId,
                             ItemName = x.ItemName,
                             ItemType = x.ItemType,
                             RoHS_Version = x.RoHS_Version,
                             Active = x.Active,
                             CreateBy = x.CreateBy,
                             CreateDate = x.CreateDate,
                             ChangeActiveBy = x.ChangeActiveBy,
                             ChangeActiveDate = x.ChangeActiveDate,
                             ChangeActiveRemark = x.ChangeActiveRemark,
                             LastModifyBy = x.LastModifyBy,
                             LastModifyDate = x.LastModifyDate,                          
                             QA_InspecTemplate_Topics = x.QA_InspecTemplate_Topics.ToList()
                         }).ToList();

                return q;
            }
            catch (Exception ex)
            {
                var error = new QA_InspecTemplate_Header { Id = 0, ItemName = ex.Message };
                List<QA_InspecTemplate_Header> error_show = new List<QA_InspecTemplate_Header>();
                error_show.Add(error);
                return error_show.ToList();
            }
        }
    }
}
