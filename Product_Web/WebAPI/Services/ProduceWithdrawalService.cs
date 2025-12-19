using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using Libs.Models.Commons;
using Libs.Constants;
using HD_Helpers;
using System.Collections.Generic;
using WebAPI.Helpers;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Libs.Constants;

namespace WebAPI.Services
{
    public class ProduceWithdrawalService : BaseServices
    {
        private CommonServices _commonServices;
        private readonly string tableName = SCREENS.ProduceWithdrawal;
        public ProduceWithdrawalService(IHttpContextAccessor accesor, CommonServices commonServices, IConfiguration config) : base(accesor, config)
        {
            _commonServices = commonServices;
        }

        /// <summary>
        /// Search
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            var listSearch = dictionaryData.ConvertToListSearch();
            var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, tableName, listSearch, user: _userName, pageSize: pageSize, pageIndex: pageIndex);
            return dynamicList;
        }
    }
}
