using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using WebAPI.DataAccess;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Libs.Models.Commons;
using Libs.Models.MasterProductProcess;
using Libs.Constants;
using HD_Helpers;
using HD_Helpers.Models;
using HD_ExcelHelper;
using Newtonsoft.Json;
using OfficeOpenXml;
using WebAPI.Exceptions;
using static Libs.Constants.WebApi;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using WebAPI.Helpers;
using System.Dynamic;
namespace WebAPI.Services
{
    public class MasterProductProcessService : BaseServices
    {
        private readonly ApplicationDbContext _dbContext;
        private CommonServices _commonServices;
        //private SystemAccount _account;
        private readonly string templateFilePath = FilePath.MasterProductProcess_TemplateImport;
        private readonly string _screenCode = SCREENS.MasterProductProcess;

        public MasterProductProcessService(IHttpContextAccessor accesor, ApplicationDbContext dbContext, CommonServices commonServices, IConfiguration config) : base(accesor, config)
        {
            _dbContext = dbContext;
            _commonServices = commonServices;
        }

        public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

            var listSearch = dictionaryData.ConvertToListSearch();
            var dynamicList = HD_CoreHelper.GetDataSearchPagination(connection, _screenCode, listSearch, pageSize: pageSize, pageIndex: pageIndex);

            return dynamicList;
        }

        public async Task<object> GetDataById(Guid id)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            var model = HD_CoreHelper.GetDataDetail(connection, _screenCode, id);
            return model;
        }

        public async Task<MasterProductProcessViewModel> GetDataDownload(int id)
        {
            MasterProductProcessViewModel viewRes = new MasterProductProcessViewModel();
            if (id > 0)
            {
                //MasterProductProcess po = await _dbContext.MasterProductProcesses.FirstOrDefaultAsync(a => a.Id == id);
                //    if (po != null)
                //    {
                //        viewRes.Id = po.Id;
                //        viewRes.NumberProcess = po.NumberProcess;
                //        viewRes.StageCode = po.ProcessCode;
                //        viewRes.ProductCode = po.ProductCode;

                //        var lstItem = await _dbContext.MasterProductProcessDetails
                //            .Where(s => _account.UserGroupCode == WebApp.GROUP_ADMIN || (s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode))
                //            .Where(a => a.ProcessCode.Equals(po.ProcessCode) && a.ProductCode.Equals(po.ProductCode)).ToListAsync();
                //        foreach (var i in lstItem)
                //        {
                //            StageDetailTableViewRes tableViewRes = new StageDetailTableViewRes();
                //            tableViewRes.Id = i.Id;
                //            tableViewRes.Machine = string.IsNullOrEmpty(i.MachineCode) ? "0" : i.MachineCode;
                //            tableViewRes.Material = string.IsNullOrEmpty(i.MaterialCode) ? "0" : i.MaterialCode;
                //            tableViewRes.WorkCenter = string.IsNullOrEmpty(i.WorkCode) ? "0" : i.WorkCode;

                //            viewRes.TableView.Add(tableViewRes);
                //        }
                //    }
            }
            //var processCombobox = await _dbContext.MasterProcesses.AsNoTracking()
            //    .Select(x => new ComboboxModel
            //    {
            //        Value = x.ProcessCode,
            //        Label = $"{x.ProcessCode} ({x.ProcessName})",
            //    }).ToListAsync();
            //processCombobox.Insert(0, new ComboboxModel { Value = "", Label = "Chọn công đoạn" });
            //viewRes.ProductCombobox = await _commonServices.GetProductComboboxAsync(new List<string> { MasterItemType.SemiFg, MasterItemType.Fg }, "Chọn sản phẩm");
            //viewRes.ProcessCombobox = processCombobox;
            //viewRes.StagesCode = _commonServices.GetMasterProcessCombobox(_dbContext);
            //viewRes.MaterialCombobox = await _commonServices.GetProductComboboxAsync(new List<string> { MasterItemType.SemiFg, MasterItemType.Raw }, "Chọn sản phẩm");
            //viewRes.MachineCombobox = _commonServices.GetMachineCodeCombobox(_dbContext);
            //viewRes.WorkCenterCombobox = _commonServices.GetMasterWorkCenterCombobox(_dbContext, group: WorkCenterGroup.WarehouseAndCenter);

            var numberProcessCombobox = await _dbContext.MasterProductProcesses.AsNoTracking()
                .Select(x => new ComboboxModel
                {
                    Value = x.NumberProcess,
                    Label = x.NumberProcess.ToString(),
                }).ToListAsync();
            numberProcessCombobox.Insert(0, new ComboboxModel { Value = "", Label = "Chọn STT công đoạn" });
            viewRes.NumberProcessCombobox = numberProcessCombobox;

            return viewRes;
        }

        public async Task<List<ProductProcessItemsDto>> GetDataEdit(string processCode, string productCode, int numberProcess)
        {
            //var productProcesses = await _dbContext.MasterProductProcesses.FirstOrDefaultAsync(a => a.ProcessCode == processCode && a.ProductCode == productCode && a.NumberProcess == numberProcess);
            //if (productProcesses == null)
            //{
            //    throw new HdsException(new Message(409, "Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại."));
            //}
            //var productProcessItemsDto = await _dbContext.MasterProductProcessDetails.Where(a => a.ProcessCode == processCode && a.ProductCode == productCode)
            //    .Select(x => new ProductProcessItemsDto
            //    {
            //        ProcessCode = productProcesses.ProcessCode,
            //        ProductCode = productProcesses.ProductCode,
            //        NumberProcess = x.NumberProcess,
            //        MachineCode = x.MachineCode,
            //        MaterialCode = x.MaterialCode,
            //        WorkCenterCode = x.WorkCode,
            //        ProductProcessDetailId = x.Id,
            //        ProductProcessesId = productProcesses.Id
            //    }).ToListAsync();

            //return productProcessItemsDto;
            return null;
        }

        public async Task<int> Upsert(ExpandoObject data)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();

            var errorList = string.Empty;
            var expandoDict = new Dictionary<string, object>(data, StringComparer.OrdinalIgnoreCase);

            var condition = $"[ProductCode]=N'{expandoDict["ProductCode"]}' AND [ProcessCode]=N'{expandoDict["ProcessCode"]}' AND [NumberProcess]=N'{expandoDict["NumberProcess"]}'";

            var existingProcess = HD_CoreHelper.GetDataByConditions(connection, "MasterProductProcess", transaction, condition: condition, user: _userName);

            var lstDataTable = expandoDict["DataTable"] as List<dynamic>;
            foreach (var item in lstDataTable)
            {
                if (existingProcess != null)
                {
                    var kvpOrdinalIgnoreCase = new Dictionary<string, object>(item, StringComparer.OrdinalIgnoreCase);

                    condition = $"[ProductCode]=N'{kvpOrdinalIgnoreCase["ProductCode"]}' AND [ProcessCode]=N'{kvpOrdinalIgnoreCase["ProcessCode"]}'";
                    //errorList = HD_CoreHelper.DeleteData(connection, "MasterProductProcessDetail", condition, transaction, user: _userName);

                    //errorList = HD_CoreHelper.InsertData(connection, SCREENS.MasterProductProcessDetail, null, item, string.Empty, string.Empty, _userName, transaction);
                    //errorList = HD_CoreHelper.UpdateData(connection, SCREENS.MasterProductProcess, null, expandoDict, _userName, transaction);
                }
                else
                {
                    item.ProductCode = expandoDict["ProductCode"];
                    item.ProcessCode = expandoDict["ProcessCode"];
                    item.NumberProcess = expandoDict["NumberProcess"];

                    //errorList = HD_CoreHelper.InsertData(connection, SCREENS.MasterProductProcessDetail, null, item, string.Empty, string.Empty, _userName, transaction);
                    //errorList = HD_CoreHelper.InsertData(connection, SCREENS.MasterProductProcess, null, expandoDict, string.Empty, string.Empty, _userName, transaction);
                }
            }

            await transaction.CommitAsync();
            return 1;
        }

        public async Task Delete(List<string> ids)
        {
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();
            HD_CoreHelper.ValidateDelete(connection, transaction, _screenCode, ids);
            HD_CoreHelper.DeleteData(connection, _screenCode, ids, transaction);
            await transaction.CommitAsync();
        }

        public async Task<int> UploadData(string base64String)
        {
            var errorList = "";
            await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();

            HD_CoreHelper.ValidateUpload(connection, _screenCode, base64String, transaction, out List<SystemOperationUpsert> columns, out List<ExpandoObject> listData, out int rowIndex);

            var bytes = Convert.FromBase64String(base64String);
            using var stream = new MemoryStream(bytes);
            using var package = new ExcelPackage(stream);
            // Lấy worksheet đầu tiên
            var worksheet = package.Workbook.Worksheets[0];
            var productCode = worksheet.Cells["B1"].Value.ToString();
            var processCode = worksheet.Cells["B2"].Value.ToString();
            var numberProcess = worksheet.Cells["B3"].Value.ToString();

            foreach (var item in listData)
            {
                var expandoDict = new Dictionary<string, object>(item, StringComparer.OrdinalIgnoreCase);
                expandoDict["ProductCode"] = productCode;
                expandoDict["ProcessCode"] = processCode;
                expandoDict["NumberProcess"] = numberProcess;

                //errorList = HD_CoreHelper.InsertData(connection, SCREENS.MasterProductProcessDetail, null, expandoDict, string.Empty, string.Empty, _userName, transaction);

                //errorList = HD_CoreHelper.InsertData(connection, SCREENS.MasterProductProcess, null, expandoDict, string.Empty, string.Empty, _userName, transaction);
            }

            await transaction.CommitAsync();
            return 0;
        }

        public async Task<string> DownloadTemplate(string processCode, string productCode, string numberProcess)
        {
            var fileInfo = new FileInfo(templateFilePath);
            using var memoryStream = new MemoryStream();
            using var package = new ExcelPackage(fileInfo);
            var worksheet = package.Workbook.Worksheets[0];
            worksheet.Cells["B1"].Value = productCode;
            worksheet.Cells["B2"].Value = processCode;
            worksheet.Cells["B3"].Value = numberProcess;
            worksheet.Cells["B4"].Value = _account.FactoryId;
            worksheet.Cells["B5"].Value = _account.DepartmentId;

            package.SaveAs(memoryStream);
            var byteArray = memoryStream.ToArray();

            var base64String = Convert.ToBase64String(byteArray);
            return base64String;

        }
    }
}
