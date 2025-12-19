
using System;
using HD_Helpers;
using Libs.Constants;
using Libs.Models.Commons;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Dynamic;
using System.Threading.Tasks;
using WebAPI.DataAccess;
using WebAPI.Helpers;

namespace WebAPI.Services
{
    public class UserConfigServices : BaseServices
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly CommonServices _commonServices;
        private readonly string tableName = SCREENS.UserConfig;

        public UserConfigServices(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonService, IConfiguration config) : base(accesor, config)
        {
            _dbContext = dbContext;
            _commonServices = commonService;
        }

        public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            var listSearch = dictionaryData.ConvertToListSearch();
            var dynamicList = HD_CoreHelper.GetDataSearch(connection, tableName, listSearch, pageSize: pageSize, pageIndex: pageIndex);
            return dynamicList;
        }

        public async Task<object> GetDataById(Guid id)
        {
            using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            var model = HD_CoreHelper.GetDataDetail(connection, tableName, id);

            return model;
        }

        public async Task<int> Upsert(ExpandoObject data)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();

            HD_CoreHelper.ValidateUpsert(connection, transaction, tableName, data, out var results, _userName);
            HD_CoreHelper.UpsertData(connection, transaction, tableName, results, _userName, hasDefaultColumn: false);

            await transaction.CommitAsync();
            return 0;
        }

    }
}
