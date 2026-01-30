using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TLP.API.DataCenter.dbContext;
using TLP.API.DbModels;

namespace TLP.API.DataCenter.Controllers.Inspection
{
    [Route("apiTLP/InspecImage")]
    [ApiController]

    public class TemplateHeaderImage : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public TemplateHeaderImage(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpGet("FindByDocType/{Id}")]
        public IEnumerable<QA_InspecTemplate_HeaderImage> GetTemplate_HeaderImageByDocType(Int64 Id)
        {
            var q = (from x in db.QA_InspecTemplate_HeaderImages
                     where x.DocType == Id// && x.Active == true
                     select new QA_InspecTemplate_HeaderImage
                     {
                         Id = x.Id,
                         DocType = x.DocType,
                         ImageReff = x.ImageReff,
                         Active = x.Active,
                         CreateBy = x.CreateBy,
                         CreateDate = x.CreateDate,
                         ChangeActiveBy = x.ChangeActiveBy,
                         ChangeActiveDate = x.ChangeActiveDate                         
                     }).ToList();

            return q;
        }

        [HttpGet("FindByImage/{Id}")]
        public IEnumerable<QA_InspecTemplate_HeaderImage> GetTemplate_HeaderImageByImage(Int64 Id)
        {
            var q = (from x in db.QA_InspecTemplate_HeaderImages
                     where x.Id == Id
                     select new QA_InspecTemplate_HeaderImage
                     {
                         Id = x.Id,
                         DocType = x.DocType,
                         ImageReff = x.ImageReff,
                         ImageBase64 = x.ImageBase64,
                         Active = x.Active,
                         CreateBy = x.CreateBy,
                         CreateDate = x.CreateDate,
                         ChangeActiveBy = x.ChangeActiveBy,
                         ChangeActiveDate = x.ChangeActiveDate
                     }).ToList();
            return q;
        }

        [HttpPost()] //Create Image Only
        public IEnumerable<QA_InspecTemplate_HeaderImage> CreateTemplate_HeaderImage(QA_InspecTemplate_HeaderImage item)
        {
            try
            {              

                db.QA_InspecTemplate_HeaderImages.Add(item);
                db.SaveChanges();

                Int64 id = item.Id;

                var q = db.QA_InspecTemplate_HeaderImages.Where(x => x.Id == id && x.Active == true).Select(x => x).ToList();

                return q;
            }
            catch (Exception ex)
            {
                var error = new QA_InspecTemplate_HeaderImage { Id = 0, ImageBase64 = ex.Message };
                List<QA_InspecTemplate_HeaderImage> error_show = new List<QA_InspecTemplate_HeaderImage>();
                error_show.Add(error);
                return error_show.ToList();
            }
        }

        //[HttpPost("WithTemplate/{Id}")] //Create Image With HeaderId
        //public IEnumerable<QA_InspecTemplate_HeaderImage> CreateTemplate_HeaderImageWithId(Int64 Id, QA_InspecTemplate_HeaderImage item)
        //{
        //    try
        //    {            
        //        db.QA_InspecTemplate_HeaderImages.Add(item);
        //        db.SaveChanges();

        //        Int64 imageId = item.Id;

        //        var q = db.QA_InspecTemplate_HeaderImages.Where(x => x.Id == imageId && x.Active == true).Select(x => x).ToList();

        //        var CurrentData = db.QA_InspecTemplate_Headers.FirstOrDefault(x => x.Id == Id);

        //        if (CurrentData != null)
        //        {
        //            CurrentData.QA_InspecTemplate_HeaderImageId = imageId;
        //        }
        //        db.SaveChanges();

        //        return q;
        //    }
        //    catch (Exception ex)
        //    {
        //        var error = new QA_InspecTemplate_HeaderImage { Id = 0, ImageBase64 = ex.Message };
        //        List<QA_InspecTemplate_HeaderImage> error_show = new List<QA_InspecTemplate_HeaderImage>();
        //        error_show.Add(error);
        //        return error_show.ToList();
        //    }
        //}

        [HttpPatch("{Id}")]
        public ActionResult CancelTemplate_HeaderImage(Int64 Id)
        {
            try
            {
                var CurrentData = db.QA_InspecTemplate_HeaderImages.FirstOrDefault(x => x.Id == Id);

                if (CurrentData != null)
                {
                    if (CurrentData.Active == true)
                    {
                        CurrentData.Active = false;
                    }
                    else
                    {
                        CurrentData.Active = true;
                    }                   
                }

                db.SaveChanges();

                return StatusCode(200);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }

    }
}
