using HD_Helpers;
using Libs.Constants;
using Libs.Models.Commons;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.DataAccess;
using WebAPI.Helpers;
using static Libs.Constants.WebApi;

namespace WebAPI.Services
{
    public class HistorySaleOrderService : BaseServices
    {
        private readonly ApplicationDbContext _dbContext;
        private CommonServices _commonServices;
        private UserAccount _account;
        private readonly string _screenCode = Libs.Constants.SCREENS.SaleOrder;
        public HistorySaleOrderService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonServices, IConfiguration config) : base(accesor, config)
        {
            _dbContext = dbContext;
            _commonServices = commonServices;
            //_account = dbContext.SystemAccounts.FirstOrDefault(a => a.UserName == _userName);
        }
        public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            var conditions = $"[QuantityRemain] = 0";

            var listSearch = dictionaryData.ConvertToListSearch();
            var dynamicList = HD_CoreHelper.GetDataSearch(connection, _screenCode, listSearch, conditions: conditions, pageSize: pageSize, pageIndex: pageIndex);

            return dynamicList;
        }
    }
}
