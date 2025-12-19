// using HD_WebHelper.Models;
// using Libs.Models.ProduceIn;
// using Microsoft.AspNetCore.Http;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Configuration;
// using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
// using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using WebAPI.DataAccess;
// using static Libs.Constants.WebApi;
//
// namespace WebAPI.Services
// {
//     public class StockProductService : BaseServices
//     {
//         private readonly ApplicationDbContext _dbContext;
//         private readonly CommonServices _commonServices;
//         public StockProductService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonServices, IConfiguration config) : base(accesor, config)
//         {
//             _dbContext = dbContext;
//             _commonServices = commonServices;
//         }
//
//         public async Task<List<Libs.Models.Commons.ComboboxModel>> GetBatchNoCombobox(string wo, string productCode)
//         {
//             try
//             {
//                 var batchNos = await _dbContext.ProduceCommandListBatchNos
//                     .AsNoTracking()
//                     .Where(p => p.WoNo == wo && p.ProductCode == productCode)
//                     .Select(p => new Libs.Models.Commons.ComboboxModel
//                     {
//                         Label = p.BatchNo,
//                         Value = p.BatchNo
//                     })
//                     .Distinct()
//                     .ToListAsync();
//
//                 return batchNos;
//             }
//             catch (Exception ex)
//             {
//
//                 throw;
//             }
//         }
//
//         public async Task<ServiceResponseModel> SaveProduct(List<PalletLabelPrintItem> pallets)
//         {
//             var res = new ServiceResponseModel();
//             using (var trans = _dbContext.Database.BeginTransaction())
//             {
//                 try
//                 {
//                     foreach (var pallet in pallets)
//                     {
//                         var product = _commonServices.GetMasterItemByProductCode(_dbContext, pallet.ProductCode);
//                         var warehouse = _commonServices.GetMasterWorkCenterByCode(_dbContext, pallet.Warehouse);
//                         var location = _commonServices.GetMasterLocationByCode(_dbContext, pallet.Location);
//
//                         var produceIn = await _dbContext.ProduceIns.FirstOrDefaultAsync(p => p.WoNo == pallet.Wo && p.ProductCode == pallet.ProductCode);
//                         if (produceIn != null)
//                         {
//                             var produceInDetails = await _dbContext.ProduceInDetails.FirstOrDefaultAsync(p => p.WoNo == pallet.Wo && p.ProductCode == pallet.ProductCode && p.WarehouseCode == pallet.Warehouse && p.LocationCode == pallet.Location && p.LotNo == pallet.LotNo);
//                             if (produceInDetails != null)
//                             {
//                                 produceInDetails.Quantity += pallet.Quantity;
//                                 produceInDetails.Remaining = (produceInDetails.NumOfPlan - produceInDetails.Quantity) <= 0 ? 0 : (produceInDetails.NumOfPlan - produceInDetails.Quantity);
//                                 produceInDetails.Price = produceInDetails.Quantity * produceInDetails.UnitPrice;
//                                 produceInDetails.PalletNo += string.Format(";{0}", pallet.PalletNo);
//
//                                 _dbContext.ProduceInDetails.Update(produceInDetails);
//                             }
//                             else
//                             {
//                                 //2. ProduceInDetail
//                                 ProduceInDetail newDetail = new();
//                                 newDetail.WoNo = pallet.Wo;
//                                 newDetail.WoDate = produceIn.WoDate;
//                                 newDetail.So = produceIn.So;
//                                 newDetail.BranchCode = produceIn.BranchCode;
//                                 newDetail.ProductCode = product?.ProductCode;
//                                 newDetail.WarehouseCode = warehouse.WorkCenterCode;
//                                 newDetail.LocationCode = location.LocationCode;
//                                 newDetail.NumOfPlan = produceIn.NumOfPlan;
//                                 newDetail.Quantity = pallet.Quantity;
//                                 newDetail.QuantityNg = 0;
//                                 newDetail.Remaining = 0;
//                                 newDetail.UnitPrice = produceIn.UnitPrice;
//                                 newDetail.Price = newDetail.Quantity * newDetail.UnitPrice;
//                                 newDetail.ScanDate = DateTime.Today;
//                                 newDetail.LotNo = pallet.LotNo;
//                                 newDetail.Status = Libs.Constants.WebApi.ProduceInStatus.NhapTruocQA;
//                                 newDetail.Classification = Libs.Constants.WebApi.InputTypeCode.InPlan;
//                                 newDetail.ListBatchNo = pallet.BatchNo;
//                                 newDetail.NumberInput = 1;
//
//                                 newDetail.AddDateTime = DateTime.Now;
//                                 newDetail.CreateBy = _userName;
//                                 newDetail.UpdVesionNo = 0;
//                                 newDetail.InputId = produceIn.Id;
//                                 newDetail.FactoryCode = _account.FactoryId;
//                                 newDetail.DepartmentCode = _account.DepartmentId;
//                                 newDetail.PalletNo = pallet.PalletNo;
//
//                                 _dbContext.ProduceInDetails.Add(newDetail);
//                             }
//
//                             //3. Update tồn kho
//                             await _commonServices.StockUpsertInventoryOut(_dbContext, pallet.ProductCode, produceIn.WarehouseCode, produceIn.LocationCode, quantityShip: pallet.Quantity, lotNo: pallet.LotNo, stockType: StockType.ProduceIn);
//
//                             await _commonServices.StockUpsertInventoryIn(_dbContext, pallet.ProductCode, pallet.Warehouse, pallet.Location, quantity: pallet.Quantity, quantityNg: 0, lotNo: pallet.LotNo, stockInDate: DateTime.Today, stockType: StockType.ProduceIn);
//                         }
//                     }
//
//                     await _dbContext.SaveChangesAsync();
//                     trans.Commit();
//                     res.Message = string.Empty;
//                     res.ResponseCode = 0;
//
//                     return res;
//                 }
//                 catch (Exception ex)
//                 {
//                     trans.Rollback();
//                     res.Message = ex.Message;
//                     res.ResponseCode = -1;
//
//                     return res;
//                 }
//             }
//         }
//     }
// }
