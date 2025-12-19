using HD_Helpers;
using HD_WebHelper;
using Libs.Models.Commons;
using Libs.Models.ProduceRetrieval;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using WebAPI.DataAccess;

namespace WebAPI.Services
{
    public class ProduceRetrievalServices : BaseServices
    {
        private readonly DbContextOptions<ApplicationDbContext> _dbContext;

        public ProduceRetrievalServices(IHttpContextAccessor accesor, DbContextOptions<ApplicationDbContext> dbContext, IConfiguration config) : base(accesor, config)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Search
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task<ServiceResponseModel> GetData(Dictionary<string, string> dictionarySearch)
        {
            ServiceResponseModel res = new();
            List<ProduceRetrievalViewModel> lsData = new List<ProduceRetrievalViewModel>();
            for (int i = 1; i < 30; i++)
            {
                ProduceRetrievalViewModel model = new ProduceRetrievalViewModel();
                model.PoNo = "PODA" + i;
                model.ProductCode = "PODA" + i;
                model.ProductName = "Name" + i;
                model.Customer = "SDS SAMSUNG";
                model.Quantity = (i * 1000).ToString("#,##0", new CultureInfo("en-US"));
                model.MaterialCode = "MT-COD" + i;
                model.MaterialName = "MT-NAME" + i;
                model.MaterialQuantity = (i * 500).ToString("#,##0", new CultureInfo("en-US"));
                model.InternalLotNo = "LOT-002" + i;
                model.CustomerLotNo = "LOT-CUS-002" + i;
                model.StockInDate = DateTime.Now.AddDays(-i).ToString("MM/dd/yyyy");

                lsData.Add(model);
            }

            return res.OnSuccess(data: lsData);
            
        }

        /// <summary>
        /// delete item
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ServiceResponseModel> Delete(int id)
        {
            ServiceResponseModel res = new();
            using (var _db = new ApplicationDbContext(_dbContext))
            {
                var item = await _db.StockReportInventories.FirstOrDefaultAsync(a => a.Id == id);
                if (item != null)
                {
                    _db.StockReportInventories.Remove(item);
                    await _db.SaveChangesAsync();
                }
                else
                {
                    return res.OnException(responseCode: 409, message: "Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại.");
                }
            }

            return res.OnSuccess();
        }
    }
}
