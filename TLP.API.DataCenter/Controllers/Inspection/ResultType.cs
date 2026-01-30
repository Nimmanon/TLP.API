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
    [Route("apiTLP/[controller]")]
    [ApiController]
    public class ResultType : ControllerBase
    {
        private readonly dbDataCenter_Context db;
        public ResultType(dbDataCenter_Context db)
        {
            this.db = db;
        }

        [HttpGet()]
        public IEnumerable<QA_InspecMeasuring_ResultType> GetMeasuring_ResultType()
        {
            var q = (from x in db.QA_InspecMeasuring_ResultTypes
                     select new QA_InspecMeasuring_ResultType
                     {
                         Id = x.Id,
                         MeasuringResultTypeName = x.MeasuringResultTypeName,
                         TypeInt = x.TypeInt,
                         TypeDecimal_4Digit = x.TypeDecimal_4Digit,
                         TypeTextFree = x.TypeTextFree,
                         TypeList = x.TypeList,
                         TypeInt_List = x.TypeInt_List,
                         TypeDecimal_4Digit_List = x.TypeDecimal_4Digit_List,
                         TypeTextFree_List = x.TypeTextFree_List,
                         Active = x.Active,
                         QA_InspecMeasuring_ResultLists = x.QA_InspecMeasuring_ResultLists.ToList()
                     }).ToList();

            return q;
        }

        [HttpPost()]
        public IEnumerable<QA_InspecMeasuring_ResultType> CreateMeasuring_ResultType(QA_InspecMeasuring_ResultType item)
        {
            try
            {
                db.QA_InspecMeasuring_ResultTypes.Add(item);
                db.SaveChanges();

                Int64 id = item.Id;

                var q = (from x in db.QA_InspecMeasuring_ResultTypes
                         where x.Id == id
                         select new QA_InspecMeasuring_ResultType
                         {
                             Id = x.Id,
                             MeasuringResultTypeName = x.MeasuringResultTypeName,
                             TypeInt = x.TypeInt,
                             TypeDecimal_4Digit = x.TypeDecimal_4Digit,
                             TypeTextFree = x.TypeTextFree,
                             TypeList = x.TypeList,
                             TypeInt_List = x.TypeInt_List,
                             TypeDecimal_4Digit_List = x.TypeDecimal_4Digit_List,
                             TypeTextFree_List = x.TypeTextFree_List,
                             Active = x.Active,
                             QA_InspecMeasuring_ResultLists = x.QA_InspecMeasuring_ResultLists
                                                              .Select(y => new QA_InspecMeasuring_ResultList
                                                              {
                                                                  Id = y.Id,
                                                                  QA_InspecMeasuring_ResultTypeId = y.QA_InspecMeasuring_ResultTypeId,
                                                                  ListSortNum = y.ListSortNum,
                                                                  Value = y.Value,
                                                                  CreateBy = y.CreateBy,
                                                                  CreateDate = y.CreateDate,
                                                                  LastModifyBy = y.LastModifyBy,
                                                                  LastModifyDate = y.LastModifyDate
                                                              }).ToList()
                         }).ToList();
                return q;
            }
            catch (Exception ex)
            {
                var error = new QA_InspecMeasuring_ResultType { Id = 0, MeasuringResultTypeName = ex.Message };
                List<QA_InspecMeasuring_ResultType> error_show = new List<QA_InspecMeasuring_ResultType>();
                error_show.Add(error);
                return error_show.ToList();
            }
        }

        [HttpPut()]
        public IEnumerable<QA_InspecMeasuring_ResultType> UpdateMeasuring_ResultType(QA_InspecMeasuring_ResultType item)
        {
            try
            {
                db.Update(item);
                db.SaveChanges();

                Int64 id = item.Id;

                var q = (from x in db.QA_InspecMeasuring_ResultTypes
                         where x.Id == id
                         select new QA_InspecMeasuring_ResultType
                         {
                             Id = x.Id,
                             MeasuringResultTypeName = x.MeasuringResultTypeName,
                             TypeInt = x.TypeInt,
                             TypeDecimal_4Digit = x.TypeDecimal_4Digit,
                             TypeTextFree = x.TypeTextFree,
                             TypeList = x.TypeList,
                             TypeInt_List = x.TypeInt_List,
                             TypeDecimal_4Digit_List = x.TypeDecimal_4Digit_List,
                             TypeTextFree_List = x.TypeTextFree_List,
                             Active = x.Active,
                             QA_InspecMeasuring_ResultLists = x.QA_InspecMeasuring_ResultLists
                                                              .Select(y => new QA_InspecMeasuring_ResultList
                                                              {
                                                                  Id = y.Id,
                                                                  QA_InspecMeasuring_ResultTypeId = y.QA_InspecMeasuring_ResultTypeId,
                                                                  ListSortNum = y.ListSortNum,
                                                                  Value = y.Value,
                                                                  CreateBy = y.CreateBy,
                                                                  CreateDate = y.CreateDate,
                                                                  LastModifyBy = y.LastModifyBy,
                                                                  LastModifyDate = y.LastModifyDate
                                                              }).ToList()
                         }).ToList();

                return q;
            }
            catch (Exception ex)
            {
                var error = new QA_InspecMeasuring_ResultType { Id = 0, MeasuringResultTypeName = ex.Message };
                List<QA_InspecMeasuring_ResultType> error_show = new List<QA_InspecMeasuring_ResultType>();
                error_show.Add(error);
                return error_show.ToList();
            }
        }
    }
}
