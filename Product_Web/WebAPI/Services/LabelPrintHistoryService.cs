using Microsoft.AspNetCore.Http;
using WebAPI.DataAccess;
using System.Threading.Tasks;
using Libs.Models.Commons;
using Libs.Constants;
using HD_Helpers;
using System.Collections.Generic;
using Libs.Models.PalletPrintHistory;
using WebAPI.Exceptions;
using Microsoft.Data.SqlClient;
using WebAPI.Helpers;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace WebAPI.Services
{
    public class LabelPrintHistoryService : BaseServices
    {
        private readonly ApplicationDbContext _dbContext;
        private CommonServices _commonServices;
        private readonly string tableName = SCREENS.LabelPrintHistory;

        public LabelPrintHistoryService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonServices, IConfiguration config) : base(accesor, config)
        {
            _dbContext = dbContext;
            _commonServices = commonServices;
        }

        public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            var listSearch = dictionaryData.ConvertToListSearch();

            var dynamicList = HD_CoreHelper.GetDataSearch(connection, tableName, listSearch, user: _userName, pageSize: pageSize, pageIndex: pageIndex);

            return dynamicList;
        }

        public async Task<List<dynamic>> GetDetail(string woNo, string palletNo)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            var condition = $"[WoNo]='{woNo}' AND [PalletNo]='{palletNo}'";
            var data = HD_CoreHelper.GetDataSearch_Old(connection, SCREENS.PalletPrintHistoryDetail, condition: condition, user: _userName);
            if (data == null)
            {
                throw new HdsException(new Message(400, "Không tìm thấy dữ liệu"));
            }

            return data;
        }
    }
}
