// using Microsoft.AspNetCore.Http;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.Configuration;
// using WebAPI.DataAccess;
// using System.Threading.Tasks;
// using Libs.Models.Commons;
// using Libs.Models.ProduceRobot;
// using HD_WebHelper;
// using System.Linq;
// using System;
// using static Libs.Constants.WebApi;
// using Microsoft.AspNetCore.Authorization;
// using System.Reflection.PortableExecutable;
// using System.Diagnostics.Metrics;
// using Serilog.Filters;
//
// namespace WebAPI.Services
// {
//     public class ProduceRobotServices
//     {
//         private readonly DbContextOptions<ApplicationDbContext> _dbContext;
//         private readonly IConfiguration _configuration;
//         private readonly string _userName = "Robot";
//
//         public ProduceRobotServices(IHttpContextAccessor accesor, DbContextOptions<ApplicationDbContext> dbContext, IConfiguration config) 
//         {
//             _dbContext = dbContext;
//             _configuration = config;
//         }
//
//         public async Task<ServiceResponseModel> Connect(ProduceRobotConnectModel data)
//         {
//             ServiceResponseModel res = new();
//             ProduceRobotRequestModel result = new();
//             using (var _db = new ApplicationDbContext(_dbContext))
//             {
//                 if (data.MachineStatusCode == 1)
//                 {
//                     var produceCommand = await _db.ProduceCommands.Where(a => a.MachineCode == null || a.Completed == "E").OrderBy(item => item.ReleasedDate).FirstOrDefaultAsync();
//                     if (produceCommand == null)
//                     {
//                         return res.OnException(message: $"Chưa có chỉ thị sản xuất cần xử lý! ");
//                     }
//                     var produceIn = await _db.ProduceIns.Where(a => a.WoNo == produceCommand.Wo).FirstOrDefaultAsync();
//
//                     result.WoNo = produceCommand.Wo;
//                     result.WarehouseCode = produceCommand.WarehouseCode;
//                     result.ProductCode = produceCommand.ProductCode;
//                     result.QuantityPlan = produceIn.NumOfPlan;
//                     result.QuantityProduced = produceIn.Quantity + produceIn.QuantityNg;
//                     result.QuantityRemain = produceIn.Remaining;
//
//                     //Robot bị NG: Update WO về null
//                     var oldMachine = _db.MasterMachines.FirstOrDefault(a => a.MachineCode.Equals(produceCommand.MachineCode));
//                     if (oldMachine != null)
//                     {
//                         oldMachine.WoNo = string.Empty;
//
//                         oldMachine.ModDateTime = DateTime.Now;
//                         oldMachine.UpdateBy = _userName;
//                         oldMachine.UpdVesionNo += 1;
//
//                         _db.MasterMachines.Update(oldMachine);
//                     }
//
//                     //Chỉ thị sản xuất: Update thông tin robot đang chạy chỉ thị & trạng thái của 
//                     produceCommand.MachineCode = data.MachineCode;
//                     produceCommand.Completed = "N";
//
//                     produceCommand.ModDateTime = DateTime.Now;
//                     produceCommand.UpdateBy = _userName;
//                     produceCommand.UpdVesionNo += 1;
//
//                     _db.ProduceCommands.Update(produceCommand);
//
//                     //Robot vừa nhận chỉ thị: Update WO và trạng thái = đang chạy
//                     var newMachine = _db.MasterMachines.FirstOrDefault(a => a.MachineCode.Equals(data.MachineCode));
//                     newMachine.WoNo = produceCommand.Wo;
//                     newMachine.MachineStatusCode = 3;
//
//                     newMachine.ModDateTime = DateTime.Now;
//                     newMachine.UpdateBy = _userName;
//                     newMachine.UpdVesionNo += 1;
//
//                     _db.MasterMachines.Update(newMachine);
//
//                     await _db.SaveChangesAsync();
//                 }
//                 else
//                 {
//                     return res.OnException(message: $"Máy {data.MachineCode} chưa sẵn sàng để nhận chỉ thị sản xuất! ");
//                 }
//             }
//             return res.OnSuccess(data: result);
//         }
//
//         public async Task<ServiceResponseModel> SaveResult(ProduceRobotResultModel data)
//         {
//             ServiceResponseModel res = new();
//             ProduceRobotRequestModel result = new();
//             using (var _db = new ApplicationDbContext(_dbContext))
//             {
//                 var produceCommand = await _db.ProduceCommands.FirstOrDefaultAsync(a => a.MachineCode == data.MachineCode && a.Wo == data.WoNo);
//                 if (produceCommand == null)
//                 {
//                     return res.OnException(message: $"Mã chỉ thị sản xuất không tồn tại trên hệ thống!");
//                 }
//
//                 var machine = _db.MasterMachines.FirstOrDefault(a => a.MachineCode.Equals(data.MachineCode));
//
//                 var produceIn = await _db.ProduceIns.FirstOrDefaultAsync(a => a.WoNo == data.WoNo);
//                 var totalQuantity = produceIn.Quantity + data.Quantity;
//                 var totalQuantityNg = produceIn.QuantityNg + data.QuantityNg;
//                 var quantityRemain = produceIn.NumOfPlan - totalQuantity - totalQuantityNg;
//                 var lotNo = $"{data.WoNo}-{DateTime.Now.ToString("yyMMdd")}";
//
//                 produceIn.MachineCode = data.MachineCode;
//                 produceIn.Quantity = totalQuantity;
//                 produceIn.QuantityNg = totalQuantityNg;
//                 produceIn.Remaining = quantityRemain;
//
//                 produceIn.NumberInput = produceIn.NumberInput + 1 ?? 1;
//                 produceIn.ScanDate = DateTime.Today;
//                 produceIn.LotNo = lotNo;
//
//                 produceIn.ModDateTime = DateTime.Now;
//                 produceIn.UpdateBy = _userName;
//                 produceIn.UpdVesionNo += 1;
//
//                 _db.ProduceIns.Update(produceIn);
//
//                 ProduceInDetail produceInDetail = new();
//                 produceInDetail.WoNo = data.WoNo;
//                 produceInDetail.WoDate = produceCommand.PlanDate;
//                 produceInDetail.ProductCode = produceCommand.ProductCode ?? "";
//                 produceInDetail.MachineCode = data.MachineCode;
//                 produceInDetail.WarehouseCode = data.WarehouseCode;
//                 produceInDetail.NumOfPlan = data.QuantityPlan;
//                 produceInDetail.Quantity = data.Quantity;
//                 produceInDetail.QuantityNg = data.QuantityNg;
//                 produceInDetail.Remaining = quantityRemain;
//                 produceInDetail.UnitPrice = produceIn.UnitPrice;
//                 produceInDetail.Price = produceIn.Price;
//                 produceInDetail.LotNo = lotNo;
//                 produceInDetail.ScanDate = DateTime.Now;
//                 produceInDetail.BranchCode = produceCommand.BranchCode ?? "";
//                 produceInDetail.So = produceCommand.So ?? "";
//                 produceInDetail.Status = ProduceInStatus.NhapKho;
//                 produceInDetail.NumberInput = produceIn.NumberInput;
//
//                 produceInDetail.CreateBy = _userName;
//                 produceInDetail.UpdVesionNo = 0;
//                 produceInDetail.AddDateTime = DateTime.Now;
//                 await _db.ProduceInDetails.AddAsync(produceInDetail);
//
//                 if (quantityRemain <= 0)
//                 {
//                     produceCommand.Completed = "Y";
//
//                     produceCommand.ModDateTime = DateTime.Now;
//                     produceCommand.UpdateBy = _userName;
//                     produceCommand.UpdVesionNo += 1;
//                 }
//
//                 //Robot đã hoàn thành chỉ thị & trả về trạng thái sẵn sàng (đợi nhận chỉ thị mới)
//                 if (data.MachineStatusCode == "1")
//                 {
//                     var listMachineRunning = await _db.MasterMachines.Where(a => a.MachineStatusCode.HasValue && a.MachineStatusCode.Value.ToString() == MachineStatus.RUN).ToListAsync();
//                     var listMachineRunningCode = listMachineRunning.Select(a => a.MachineCode).ToList();
//                     var checkProduceCommand = await _db.ProduceCommands.Where(a => !string.IsNullOrEmpty(a.MachineCode) || a.Completed == "E").OrderBy(item => item.ReleasedDate).FirstOrDefaultAsync();
//                     if (checkProduceCommand != null)
//                     {
//                         var produceInCheck = _db.ProduceIns.Where(a => a.WoNo == checkProduceCommand.Wo).OrderByDescending(o => o.Id).FirstOrDefault();
//
//                         result.WoNo = checkProduceCommand.Wo;
//                         result.WarehouseCode = checkProduceCommand.WarehouseCode;
//                         result.ProductCode = checkProduceCommand.ProductCode;
//                         result.QuantityPlan = produceInCheck.NumOfPlan;
//                         result.QuantityProduced = produceInCheck.Quantity + produceInCheck.QuantityNg;
//                         result.QuantityRemain = produceInCheck.Remaining;
//
//                         machine.WoNo = checkProduceCommand.Wo;
//
//                         machine.ModDateTime = DateTime.Now;
//                         machine.UpdateBy = _userName;
//                         machine.UpdVesionNo += 1;
//
//                         _db.MasterMachines.Update(machine);
//
//                         if (produceCommand != null)
//                         {
//                             produceCommand.MachineCode = data.MachineCode;
//                             produceCommand.Completed = "N";
//
//                             produceCommand.ModDateTime = DateTime.Now;
//                             produceCommand.UpdateBy = _userName;
//                             produceCommand.UpdVesionNo += 1;
//                         }
//                     }
//                     else
//                     {
//                         machine.MachineStatusCode = 1;
//
//                         machine.ModDateTime = DateTime.Now;
//                         machine.UpdateBy = _userName;
//                         machine.UpdVesionNo += 1;
//
//                         _db.MasterMachines.Update(machine);
//                     }
//                 }
//                 //Robot bị lỗi
//                 else if (data.MachineStatusCode == "2")
//                 {
//                     machine.WoNo = data.WoNo;
//                     machine.MachineStatusCode = 2;
//
//                     machine.ModDateTime = DateTime.Now;
//                     machine.UpdateBy = _userName;
//                     machine.UpdVesionNo += 1;
//
//                     _db.MasterMachines.Update(machine);
//
//                     if (produceCommand != null)
//                     {
//                         produceCommand.Completed = "E";
//
//                         produceCommand.ModDateTime = DateTime.Now;
//                         produceCommand.UpdateBy = _userName;
//                         produceCommand.UpdVesionNo += 1;
//                     }
//                 }
//
//                 _db.ProduceCommands.Update(produceCommand);
//                 _db.SaveChanges();
//             }
//             return res.OnSuccess(data: result);
//         }
//     }
// }
