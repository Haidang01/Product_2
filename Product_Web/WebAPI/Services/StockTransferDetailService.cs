using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WebAPI.DataAccess;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Libs.Models.Commons;
using Libs.Models.StockTransferDetail;
using Libs.Constants;
using HD_WebHelper;
using HD_Helpers;
using System.Collections.Generic;
using static Libs.Constants.WebApi;
using System.IO;
using Microsoft.Data.SqlClient;
using WebAPI.Helpers;

namespace WebAPI.Services
{
    public class StockTransferDetailService : BaseServices
    {
        private readonly ApplicationDbContext _dbContext;
        private CommonServices _commonServices;
        private readonly string tableName = SCREENS.StockTransferDetail;

        public StockTransferDetailService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, IConfiguration config, CommonServices commonServices) : base(accesor, config)
        {
            _dbContext = dbContext;
            _commonServices = commonServices;
        }
        public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionarySearch, int pageSize, int pageIndex)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            var conditions = $"[StatusRecord] <> 'D'" + _commonServices.SqlWithFactoryAndDepartment(_dbContext);
            var listSearch = dictionarySearch.ConvertToListSearch();

            var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, tableName, listSearch, pageSize: pageSize, pageIndex: pageIndex);;

            return dynamicList;
        }

        public async Task<object> GetDataById(Guid id)
        {
            using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            var model = HD_CoreHelper.GetDataDetail(connection, tableName, id);

            return model;
        }
        
        public async Task<Guid> Upsert(StockTransferDetailUpsertModel data)
        {
            var item = await _dbContext.StockTransferDetails.FirstOrDefaultAsync(a => a.Id == data.Id);
            // if (item != null)
            // {
            //     decimal remaining = 0;
            //     decimal changeQty = 0;
            //     int numInput = 0;
            //     var lstItem = await _dbContext.StockTransferDetails
            //         .Where(a => a.TransferId == item.TransferId && !a.StatusRecord.Equals('D'))
            //         .OrderBy(a => a.NumberTransfer).ToListAsync();
            //     remaining = lstItem[0].QuantityPlan;
            //     foreach (var i in lstItem)
            //     {
            //         if (remaining <= 0) //Xóa bản ghi dư thừa sau khi sửa số lượng
            //         {
            //             _dbContext.StockTransferDetails.Remove(i);
            //         }
            //         else
            //         {
            //             numInput++;
            //             i.NumberTransfer = numInput;
            //             //i.LotNo = data.LotNo;
            //             if (i.Id == item.Id) //Update số lượng nhập theo id
            //             {
            //                 changeQty = i.Quantity - data.Quantity;
            //                 i.Quantity = data.Quantity;
            //                 remaining -= i.Quantity;
            //                 i.Remaining = remaining;
            //                 i.UpdatedDateTime = DateTime.Now;
            //                 i.UpdatedBy = _userName;
            //                 i.UpdatedVersionNo += 1;
            //
            //                 _dbContext.Entry(i).State = EntityState.Modified;
            //             }
            //             else //Update số lượng còn lại của các lần nhập so với chỉ thị nhập
            //             {
            //                 remaining -= i.Quantity;
            //                 i.Remaining = remaining;
            //                 i.UpdatedDateTime = DateTime.Now;
            //                 i.UpdatedBy = _userName;
            //                 i.UpdatedVersionNo += 1;
            //
            //                 _dbContext.Entry(i).State = EntityState.Modified;
            //             }
            //
            //             //i.UpdateDescription += _commonServices.UpdateDescription(_userName, data.UpdateDescription);
            //         }
            //     }
            //
            //     // Update số lượng tồn kho sau khi nhập
            //     // await _commonServices.StockUpsertInventoryOut(_dbContext, item.ProductCode,
            //     //     item.WarehouseCode, item.FromLocationCode, quantityShip: changeQty,
            //     //     stockType: StockType.StockTransfer);
            //     //await _commonServices.StockUpsertInventoryIn(_dbContext, item.ProductCode, item.ProductName, item.WarehouseCode, item.DestinationCode, Quantity: changeQty, lotNo: item.LotNo, stockInDate:  Convert.ToDateTime(item.DeliveryDate));
            //
            //     var inputItem = await _dbContext.StockTransfers.FirstOrDefaultAsync(a => a.Id == item.TransferId);
            //     if (inputItem != null)
            //     {
            //         inputItem.Quantity -= changeQty;
            //         inputItem.Remaining = inputItem.QuantityPlan - inputItem.Quantity;
            //         inputItem.NumberTransfer = numInput <= 1 ? 1 : numInput;
            //         inputItem.UpdatedDateTime = DateTime.Now;
            //         inputItem.UpdatedBy = _userName;
            //         inputItem.UpdatedVersionNo += 1;
            //
            //         _dbContext.Entry(inputItem).State = EntityState.Modified;
            //     }
            // }

            await _dbContext.SaveChangesAsync();

            return data.Id;
        }
    }
}
