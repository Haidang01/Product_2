using System;
using HD_Helpers;
using Libs.Constants;
using Libs.Models.Commons;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.DataAccess;
using WebAPI.Exceptions;
using WebAPI.Helpers;

namespace WebAPI.Services
{
    public class SystemDictionaryServices : BaseServices
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly CommonServices _commonServices;

        private readonly string tableName = SCREENS.SystemDictionary;
        private readonly CacheService _cacheService;

        public SystemDictionaryServices(IHttpContextAccessor accesor, ApplicationDbContext dbContext,
            CommonServices commonService, CacheService cacheService, IConfiguration config) : base(accesor, config)
        {
            _dbContext = dbContext;
            _commonServices = commonService;
            _cacheService = cacheService;

            // _dbContext.SystemOperations
            //     .Where(a => a.ScreenCode == SCREENS.SystemGroup).ToList();
        }

        /// <summary>
        /// Xóa
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task Delete(int id)
        {
            using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            var condition = $"[ID] = '{id}'";
            // var errorList = HD_CoreHelper.DeleteData(connection, _tableName, condition, transaction);
            //
            // if (!string.IsNullOrEmpty(errorList))
            // {
            //     transaction.Rollback();
            //     throw new HdsException(new Message(400, errorList));
            // }

            transaction.Commit();
        }

        public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            var listSearch = dictionaryData.ConvertToListSearch();
            var dynamicList = HD_CoreHelper.GetDataSearch(connection, tableName, listSearch, pageSize: pageSize, pageIndex: pageIndex);

            return dynamicList;
        }

        /// <summary>
        /// get data detail
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<object> GetDataById(Guid id)
        {
            using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            var model = HD_CoreHelper.GetDataDetail(connection, tableName, id);

            return model;
        }

        /// <summary>
        /// Insert or Update
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task<int> Upsert(ExpandoObject data)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();
            //var errorList = string.Empty;

            //var keyStr = string.Empty;
            //var valueStr = string.Empty;

            //var sql = $"SELECT * FROM {Libs.Constants.SCREENS.SystemOperationUpsert} WHERE ScreenCode = @ScreenCode";
            //var columns = connection.Query<SystemOperationUpsert>(sql, new { ScreenCode = tableName }, transaction: transaction).ToList();

            //var expandoDict = (IDictionary<string, object>)data;
            //var keyValuePair = expandoDict.FirstOrDefault();
            //if (expandoDict.TryGetValue("id", out object Id) && !string.IsNullOrEmpty(Id?.ToString()) && int.Parse(Id.ToString()) > 0)
            //{
            //    sql = $"SELECT * FROM {tableName} WHERE ID = @ID";
            //    var item = connection.Query(sql, new { id = Id }, transaction: transaction).FirstOrDefault();
            //    if (item == null)
            //    {
            //        transaction.Rollback();
            //        throw new HdsException(new Message(400, $"Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại."));
            //    }

            //    //Edit
            //    errorList += HD_CoreHelper.UpdateData(connection, tableName, columns, expandoDict, _userName, transaction);
            //}
            //else
            //{
            //    //Validate
            //    var errMsg = HD_CoreHelper.CheckDataExistDB(connection, columns, tableName, expandoDict, transaction);
            //    if (!string.IsNullOrEmpty(errMsg))
            //    {
            //        transaction.Rollback();
            //        throw new HdsException(new Message(400, $"Mã bộ phận {keyValuePair.Value} đã tồn tại trên hệ thống. Vui lòng kiểm tra lại."));
            //    }

            //    //Add
            //    errorList += HD_CoreHelper.InsertData(connection, tableName, columns, expandoDict, keyStr, valueStr, _userName, transaction);
            //}

            //if (!string.IsNullOrEmpty(errorList))
            //{
            //    transaction.Rollback();
            //    throw new HdsException(new Message(400, errorList));
            //}

            HD_CoreHelperOld.ValidateUpsert(connection, transaction, tableName, data, "Mã nhà máy");
            HD_CoreHelperOld.UpsertData(connection, transaction, tableName, data, _userName);

            await transaction.CommitAsync();
            return 0;
        }

        public async Task<bool> UploadData(string base64String)
        {
            string errorList = "";
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();

            //errorList = HD_CoreHelper.ValidateUpload(connection, tableName, base64String, transaction, out List<SystemOperationUpsert> columns, out List<ExpandoObject> listData, out int rowIndex);
            ////if (!string.IsNullOrEmpty(errorList))
            ////{
            ////    transaction.Rollback();
            ////    throw new HdsException(new Message(400, errorList));
            ////}

            //var keyStr = string.Empty;
            //var valueStr = string.Empty;

            //foreach (ExpandoObject data in listData)
            //{
            //    var expandoDict = (IDictionary<string, object>)data;

            //    //Add
            //    errorList = HD_CoreHelper.InsertData(connection, tableName, columns, expandoDict, keyStr, valueStr, _userName, transaction);
            //    if (!string.IsNullOrEmpty(errorList))
            //    {
            //        transaction.Rollback();
            //        throw new HdsException(new Message(400, errorList));
            //    }
            //}

            // errorList = HD_CoreHelper.ValidateUpload(connection, tableName, base64String, transaction, out List<SystemOperationUpsert> columns, out List<ExpandoObject> listData, out int rowIndex);
            // if (!string.IsNullOrEmpty(errorList))
            // {
            //     await transaction.RollbackAsync();
            //     throw new HdsException(new Message(400, errorList));
            // }
            //
            // HD_CoreHelper.UploadData(connection, transaction, tableName, columns, listData, _userName);

            await transaction.CommitAsync();
            return true;
        }
    }
}
