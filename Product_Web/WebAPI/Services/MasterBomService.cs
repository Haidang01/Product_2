using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using WebAPI.DataAccess;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Libs.Models.MasterBom;
using Libs.Models.Commons;
using Libs.Constants;
using HD_Helpers;
using HD_Helpers.Models;
using HD_ExcelHelper;
using Newtonsoft.Json;
using EPS.Service.Dtos.Common;
using static Libs.Constants.WebApi;
using OfficeOpenXml;
using System.IO;
using WebAPI.Helpers;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Dynamic;
using WebAPI.Exceptions;

namespace WebAPI.Services
{
    public class MasterBomService : BaseServices
    {
        private readonly ApplicationDbContext _dbContext;

        private readonly CommonServices _commonServices;

        //private SystemAccount _account;
        private readonly string templateFilePath = FilePath.MasterBom_TemplateImport;
        private readonly string tableName = SCREENS.MasterBom;

        public MasterBomService(IHttpContextAccessor accesor, ApplicationDbContext dbContext,
            CommonServices commonService, IConfiguration config) : base(accesor, config)
        {
            _dbContext = dbContext;
            _commonServices = commonService;
        }

        public async Task<List<MasterBomTreeModel>> GetData1(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
        {
            try
            {
                await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
                await connection.OpenAsync();

                var listSearch = dictionaryData.ConvertToListSearch();

                List<MasterBomTreeModel> listData = new();
                var bomParents = await _dbContext.MasterBoms
                    .Where(s => s.BomType == "Rate")
                    .Select(a => new
                    {
                        ProductParentCode = a.ProductParent.ProductCode,
                        ProductFinalCode = a.ProductFinal.ProductCode,
                        ProductChildCode = a.ProductChild.ProductCode,
                        a.StartDate,
                        a.Version,
                        a.UsageRate,
                    }).Distinct().ToListAsync();
                var condition = $"[ProductParentCode] NOT IN (SELECT DISTINCT([ProductChildCode]) FROM {tableName})";
                var dynamicList = HD_CoreHelper.GetDataSearch_Old(connection, tableName, listSearch, condition, user: _userName);
                if (dynamicList != null && dynamicList.Count > 0)
                {
                    var id = 1;
                    foreach (var parent in dynamicList)
                    {
                        var parentDict = new Dictionary<string, object>(parent, StringComparer.OrdinalIgnoreCase);
                        if (string.IsNullOrEmpty(parentDict["ProductParentCode"].ToString())) continue;

                        condition = $"[ProductCode]=N'{parentDict["ProductParentCode"].ToString().Split(' ')[0]}'";
                        dynamic  product = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", null, condition: condition, user: _userName);
                        condition = $"[DictionaryItemKey]=N'{product?.Classification}' AND [DictionaryCode]=N'MasterItemClassification'";
                        var type = HD_CoreHelper.GetDictionaryByConditions(connection, "MasterItemClassification", "DictionaryItemKey", product?.Classification, null);
                        var productParentCode = parentDict["ProductParentCode"].ToString()?.Split('(')[0].Trim();
                        var productFinalCode = parentDict["ProductFinalCode"].ToString()?.Split('(')[0].Trim();
                        var isProductFinalOrSemiFg = parentDict["ProductFinalCode"] != null && productFinalCode == productParentCode || (string)parentDict["BomType"] == "Rate";
                        var data = listData.FirstOrDefault(a => a.ProductParentCode == parentDict["ProductParentCode"].ToString());
                        if (data != null) continue;
                        var bomParent = bomParents.FirstOrDefault(a =>
                            a.ProductChildCode == parentDict["ProductParentCode"].ToString()?.Split('(')[0].Trim() && a.Version == parentDict["Version"].ToString());
                        decimal.TryParse(parentDict["UsageRate"]?.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var usageRate);
                        MasterBomTreeModel newParent = new()
                        {
                            Id = id,
                            ProductParentCode = HD_CoreHelper.FormatValueView(parentDict["ProductParentCode"])?.ToString(),
                            StartDate = HD_CoreHelper.FormatValueView(parentDict["StartDate"])?.ToString(),
                            EndDate = HD_CoreHelper.FormatValueView(parentDict["EndDate"])?.ToString(),
                            QuantityNG = HD_CoreHelper.FormatValueView(parentDict["QuantityNg"])?.ToString(),
                            RatioNG = HD_CoreHelper.FormatValueView(parentDict["RatioNg"])?.ToString(),
                            ProductGroup = product.ProductTypeCode,
                            UsageRate = HD_CoreHelper.FormatValueView(parentDict["UsageRate"])?.ToString(),
                            QuantityPercent = isProductFinalOrSemiFg ? "" : (usageRate * 100).ToString("0.####", CultureInfo.InvariantCulture) + "%",
                            Quantity = isProductFinalOrSemiFg ? "1" : (usageRate * bomParent.UsageRate).ToString("0.####", CultureInfo.InvariantCulture),
                            Unit = HD_CoreHelper.FormatValueView(parentDict["Unit"])?.ToString(),
                            Manufactor = HD_CoreHelper.FormatValueView(parentDict["Manufactor"])?.ToString(),
                            Classification = HD_CoreHelper.FormatValueView(type?.DictionaryItemValue)?.ToString(),
                            BomType = HD_CoreHelper.FormatValueView(parentDict["BomType"])?.ToString()
                        };
                        listData.Add(newParent);
                        id++;
                        UpdateBom1(newParent, connection, tableName, _userName);
                    }
                }

                return listData;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        private static void UpdateBom1(MasterBomTreeModel bomParent, SqlConnection connection, string tableName, string user)
        {
            List<MasterBomTreeModel> listChild = new();
        
            var condition = $"[ProductParentCode]=N'{bomParent.ProductParentCode.Split(' ')[0]}'";
            var boms = HD_CoreHelper.GetDataSearch_Old(connection, tableName, null, supplementaryConditions : condition, user: user);
            var isProductSemiFg = bomParent.BomType == "Rate";
        
            if (boms != null && boms.Count > 0)
            {
                foreach (var bom in boms)
                {
                    var bomDict = new Dictionary<string, object>(bom, StringComparer.OrdinalIgnoreCase);
                    if (string.IsNullOrEmpty(bomDict["ProductChildCode"].ToString())) continue;
        
                    condition = $"[ProductCode]=N'{bomDict["ProductChildCode"].ToString().Split(' ')[0]}'";
                    var product = HD_CoreHelper.GetDataByConditions(connection, "MasterItem", null, condition: condition, user: user);
                    condition = $"[DictionaryItemKey]=N'{product?.Classification}' AND [DictionaryCode]=N'MasterItemClassification'";
                    var type = HD_CoreHelper.GetDictionaryByConditions(connection, "MasterItemClassification", "DictionaryItemKey", product?.Classification, null);
        
                    bool isUsageParsed = decimal.TryParse(
                        bomDict["UsageRate"]?.ToString(),
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture,
                        out var usageRate
                    );
        
                    bool isParentUsageParsed = decimal.TryParse(
                        bomParent.UsageRate,
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture,
                        out var parentUsageRate
                    );
        
                    string quantity = (isUsageParsed && isParentUsageParsed)
                        ? (usageRate * parentUsageRate).ToString("0.####", CultureInfo.InvariantCulture)
                        : "";
                    MasterBomTreeModel newChild = new()
                    {
                        ProductParentCode = HD_CoreHelper.FormatValueView(bomDict["ProductChildCode"])?.ToString(),
                        StartDate = HD_CoreHelper.FormatValueView(bomDict["StartDate"])?.ToString(),
                        EndDate = HD_CoreHelper.FormatValueView(bomDict["EndDate"])?.ToString(),
                        QuantityNG = HD_CoreHelper.FormatValueView(bomDict["QuantityNg"])?.ToString(),
                        RatioNG = HD_CoreHelper.FormatValueView(bomDict["RatioNg"])?.ToString(),
                        ProductGroup = product.ProductTypeCode,
                        UsageRate = HD_CoreHelper.FormatValueView(bomDict["UsageRate"])?.ToString(),
                        QuantityPercent = isProductSemiFg ? "" : (usageRate * 100).ToString("0.####", CultureInfo.InvariantCulture) + "%",
                        Quantity = isProductSemiFg ? usageRate.ToString("0.####", CultureInfo.InvariantCulture) : quantity,
                        Unit = HD_CoreHelper.FormatValueView(bomDict["Unit"])?.ToString(),
                        Manufactor = HD_CoreHelper.FormatValueView(bomDict["Manufactor"])?.ToString(),
                        Classification = HD_CoreHelper.FormatValueView(type?.DictionaryItemValue)?.ToString()
                    };
                    listChild.Add(newChild);
                    UpdateBom1(newChild, connection, tableName, user);
                }
            }
        
            bomParent.Children = listChild;
        }
        
        public async Task<MasterBomModel> GetDataById1(Guid id)
        {
            MasterBomModel viewRes = new();
            MasterBom bom = await _dbContext.MasterBoms.Include(masterBom => masterBom.ProductParent).Include(masterBom => masterBom.ProductChild)
                .Include(masterBom => masterBom.WorkCenter).FirstOrDefaultAsync(a => a.Id == id);
            if (bom != null)
            {
                viewRes.Id = bom.Id;
        
                var itemParent = _commonServices.GetMasterItemByProductCode(_dbContext, bom.ProductParent.ProductCode);
                viewRes.ProductParent = $"{bom.ProductParent.ProductCode} ({itemParent.ProductName})";

                if (bom.ProductChild.ProductCode != null)
                {
                    var itemChildren = _commonServices.GetMasterItemByProductCode(_dbContext, bom.ProductChild.ProductCode);
                    viewRes.ProductChild = $"{bom.ProductChild.ProductCode} ({itemChildren.ProductName})";
                }

                //viewRes.Ratio = bom.re.ToString("#,0.#", new CultureInfo("en-US"));
                viewRes.UsageRate = bom.UsageRate.ToString("#,0.#", new CultureInfo("en-US"));
                viewRes.StartDate = bom.StartDate == null ? null : bom.StartDate.Value.ToString("yyyy-MM-dd");
                viewRes.EndDate = bom.EndDate == null ? null : bom.EndDate.Value.ToString("yyyy-MM-dd");
                // viewRes.UnitCode = bom.;
                viewRes.WorkCenterCode = bom.WorkCenter?.WorkCenterCode;
                viewRes.QuantityNG = bom.QuantityNg == null
                    ? null
                    : bom.QuantityNg.Value.ToString("#,0.#", new CultureInfo("en-US"));
                viewRes.RatioNG = bom.RatioNg == null
                    ? null
                    : bom.RatioNg.Value.ToString("#,0.#", new CultureInfo("en-US"));
            }
        
            viewRes.WorkCenter = await _commonServices.GetMasterWorkCenterCombobox(_dbContext);
            viewRes.ProductParentBoms = await _commonServices.GetProductComboboxAsync(new List<string> { MasterItemType.SemiFg, MasterItemType.Fg });
            viewRes.ProductParents = await _commonServices.GetProductComboboxAsync(new List<string> { MasterItemType.SemiFg, MasterItemType.Fg }, "Chọn sản phẩm cha");
            viewRes.BomTypes = await _commonServices.GetSystemDictionaryCombobox("BomType");
        
            viewRes.ProductChilds =
                await _commonServices.GetProductComboboxAsync(new List<string> { MasterItemType.SemiFg, MasterItemType.Raw, MasterItemType.Pack }, "Chọn sản phẩm con");
            return viewRes;
        }
        
        public async Task<MasterBomTreeUpdateModel> GetDataByProduct1(string productParentCode)
        {
            try
            {
                await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        
                MasterBomTreeUpdateModel viewRes = new();
                viewRes.BomUpdateDetails = new List<BomUpdateDetails>();
        
                var condition =
                    $"[ProductParentCode]=N'{productParentCode}' AND ([EndDate] IS NULL OR ([EndDate] <> '' AND [EndDate] = (SELECT MAX([EndDate]) FROM MasterBom WHERE [ProductParentCode] = N'{productParentCode}')))";
                var listBom = HD_CoreHelper.GetListDataByConditions(connection, tableName, null, null, condition: condition, user: _userName);
                foreach (var bom in listBom)
                {
                    var bomDict = new Dictionary<string, object>(bom, StringComparer.OrdinalIgnoreCase);
                    var dd = await _dbContext.MasterItems.FirstOrDefaultAsync(a => a.ProductCode == bomDict["ProductChildCode"].ToString());
                    // if (MasterItemTypeDictionary.TryGetValue(dd.Classification, out string value))
                    // {
                    //     bomDict["Classification"] = value;
                    // }
                    // else
                    // {
                    //     bomDict["Classification"] = "";
                    // }
        
                    BomUpdateDetails viewDetail = new();
                    viewDetail.Id = int.Parse(bomDict["Id"].ToString());
                    viewDetail.ProductChildCode = bomDict["ProductChildCode"].ToString();
                    viewDetail.UsageRate = HD_CoreHelper.FormatValueView(bomDict["UsageRate"])?.ToString();
                    viewDetail.StartDate = HD_CoreHelper.FormatValueView(bomDict["StartDate"])?.ToString();
                    viewDetail.EndDate = HD_CoreHelper.FormatValueView(bomDict["EndDate"])?.ToString();
                    viewDetail.Unit = HD_CoreHelper.FormatValueView(bomDict["Unit"])?.ToString();
                    viewDetail.Manufactor = HD_CoreHelper.FormatValueView(bomDict["Manufactor"])?.ToString();
                    viewDetail.QuantityNG = HD_CoreHelper.FormatValueView(bomDict["QuantityNg"])?.ToString();
                    viewDetail.RatioNG = HD_CoreHelper.FormatValueView(bomDict["RatioNg"])?.ToString();
                    viewDetail.Classification = HD_CoreHelper.FormatValueView(bomDict["Classification"])?.ToString();
                    viewDetail.BomType = HD_CoreHelper.FormatValueView(bomDict["BomType"])?.ToString();
        
                    viewRes.BomUpdateDetails.Add(viewDetail);
                }
        
                var bomParent = await _dbContext.MasterBoms
                    .FirstOrDefaultAsync(a => a.ProductParent.ProductCode == productParentCode);
        
                var versions = await _dbContext.MasterBoms
                    .Where(a => a.ProductParent.ProductCode == productParentCode && a.Version != null)
                    .Select(x => new ComboboxModel
                    {
                        Value = x.Version,
                        Label = x.Version
                    })
                    .Distinct()
                    .ToListAsync();
        
                viewRes.Versions = versions;
                viewRes.Version = versions.FirstOrDefault()?.Value.ToString();
                // viewRes.Formula = bomParent.Formula;
        
                // if (MasterItemTypeDictionary.TryGetValue(_dbContext.MasterItems.FirstOrDefault(a => a.ProductCode == productParentCode).Classification, out string value1))
                // {
                //     viewRes.Classification = value1;
                // }
                // else
                // {
                //     viewRes.Classification = "";
                // }
        
                viewRes.WorkCenters = await _commonServices.GetMasterWorkCenterCombobox(_dbContext);
                viewRes.ProductParents =
                    await _commonServices.GetMasterItemCombobox(_dbContext, MasterItemType.SemiFg);
                viewRes.ProductChilds =
                    await _commonServices.GetMasterItemCombobox(_dbContext, MasterItemType.SemiFg);
                return viewRes;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
        
        // public async Task<int> Upsert1(ExpandoObject data)
        // {
        //     await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        //     await connection.OpenAsync();
        //     await using var transaction = connection.BeginTransaction();
        //
        //     var expandoDict = new Dictionary<string, object>(data, StringComparer.OrdinalIgnoreCase);
        //     var lstDataTable = expandoDict["DataTable"] as List<dynamic>;
        //     foreach (var item in lstDataTable)
        //     {
        //         item.ProductParentCode = expandoDict["ProductParentCode"];
        //         item.startDate = expandoDict["StartDate"];
        //         item.endDate = expandoDict["EndDate"];
        //
        //         if (item.id.ToString().Split('-').Length > 1)
        //         {
        //             item.id = "0";
        //             HD_CoreHelper.ValidateUpsert(connection, transaction, tableName, item, "Sản phẩm");
        //         }
        //
        //         HD_CoreHelper.UpsertData(connection, transaction, tableName, item, _userName);
        //     }
        //
        //     await transaction.CommitAsync();
        //     return 0;
        // }
        //
        // public async Task<bool> UploadData1(string base64String)
        // {
        //     ServiceResponseModel resultSaveData = new();
        //     var errorList = "";
        //     try
        //     {
        //         var productFinishCode = "";
        //         var buffer = Convert.FromBase64String(base64String);
        //
        //         var rowHeaderIndex = 3;
        //         var columnMaps = new ColumnMapDto();
        //         columnMaps.AddColumn(header: "Formula", name: "Formula", allowNull: false, dataType: EnumList.DataType.String);
        //         columnMaps.AddColumn(header: "Version", name: "Version", allowNull: false, dataType: EnumList.DataType.String);
        //         columnMaps.AddColumn(header: "CREATION_DATE", name: "CreationDate", allowNull: false, dataType: EnumList.DataType.Date);
        //         columnMaps.AddColumn(header: "Material type", name: "MaterialType", allowNull: false, dataType: EnumList.DataType.String);
        //         columnMaps.AddColumn(header: "Item Code", name: "ProductCode", allowNull: false, dataType: EnumList.DataType.String);
        //         columnMaps.AddColumn(header: "Item Name", name: "ProductName", allowNull: false, dataType: EnumList.DataType.String);
        //         columnMaps.AddColumn(header: "Quantity (%)", name: "QuantityPercent", allowNull: true, dataType: EnumList.DataType.String);
        //         columnMaps.AddColumn(header: "Quantity", name: "Quantity", allowNull: true, dataType: EnumList.DataType.String);
        //         columnMaps.AddColumn(header: "Remark", name: "Remark", allowNull: true, dataType: EnumList.DataType.String);
        //
        //         var excelResponse = ExcelHelper.GetDataFromExcel(base64String, WebApp.SYSTEM_CULTURE_INFO, columnMaps, headerRowIndex: rowHeaderIndex);
        //         errorList += excelResponse.ErrorContent;
        //         var listData = JsonConvert.DeserializeObject<List<MasterBomExcelDto>>(JsonConvert.SerializeObject(excelResponse.ListData));
        //
        //         var masterBomList = new List<MasterBom>();
        //
        //         var fgItem = listData.FirstOrDefault(x => x.MaterialType == "F.G");
        //
        //         MasterBomExcelDto currentSemi = null;
        //
        //         foreach (var item in listData)
        //         {
        //             if (item.MaterialType == "F.G")
        //             {
        //                 continue;
        //             }
        //
        //             if (item.MaterialType == "Semi - FG")
        //             {
        //                 // Lưu quan hệ F.G -> Semi-FG
        //                 var bomSemi = new MasterBom
        //                 {
        //                     ProductParentCode = fgItem?.ProductCode,
        //                     ProductParentName = fgItem?.ProductName,
        //                     ProductChildCode = item.ProductCode,
        //                     ProductChildName = item.ProductName,
        //                     UsageRate = item.Quantity != null ? ParseDecimal(item.Quantity) : 0,
        //                     Formula = item.Formula,
        //                     Version = item.Version,
        //                     Remark = item.Remark,
        //                     BomType = "Rate",
        //                     ProductFinalCode = fgItem?.ProductCode,
        //                     ProductFinalName = fgItem?.ProductName,
        //                     FactoryCode = _account.FactoryCode,
        //                     DepartmentCode = _account.DepartmentCode,
        //                     StartDate = item.CreationDate,
        //                     CreateBy = _userName,
        //                     AddDateTime = DateTime.Now
        //                 };
        //
        //                 masterBomList.Add(bomSemi);
        //
        //                 currentSemi = item;
        //                 continue;
        //             }
        //
        //             var bom = new MasterBom();
        //
        //             if (item.MaterialType == "Pack")
        //             {
        //                 bom.ProductParentCode = fgItem?.ProductCode;
        //                 bom.ProductParentName = fgItem?.ProductName;
        //             }
        //             else if (item.MaterialType == "Raw")
        //             {
        //                 bom.ProductParentCode = currentSemi?.ProductCode;
        //                 bom.ProductParentName = currentSemi?.ProductName;
        //             }
        //
        //             bom.ProductChildCode = item.ProductCode;
        //             bom.ProductChildName = item.ProductName;
        //             bom.UsageRate = item.MaterialType == "Raw"
        //                 ? item.QuantityPercent != null ? ParseDecimal(item.QuantityPercent) : 0
        //                 : item.Quantity != null
        //                     ? ParseDecimal(item.Quantity)
        //                     : 0;
        //             bom.Formula = item.Formula;
        //             bom.Version = item.Version;
        //             bom.Remark = item.Remark;
        //             bom.BomType = item.MaterialType == "Raw" ? "Percent" : "Rate";
        //
        //             bom.ProductFinalCode = fgItem?.ProductCode;
        //             bom.ProductFinalName = fgItem?.ProductName;
        //             bom.FactoryCode = _account.FactoryId;
        //             bom.DepartmentCode = _account.DepartmentId;
        //             bom.StartDate = item.CreationDate;
        //
        //             bom.CreateBy = _userName;
        //             bom.AddDateTime = DateTime.Now;
        //
        //             masterBomList.Add(bom);
        //         }
        //
        //
        //         if (masterBomList.Count > 0)
        //         {
        //             await _dbContext.MasterBoms.AddRangeAsync(masterBomList);
        //             await _dbContext.SaveChangesAsync();
        //         }
        //         else
        //         {
        //             errorList += "File excel không có dữ liệu hợp lệ để lưu.";
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         errorList += $"Message Exception: {ex.Message}, Inner Exception: {ex.InnerException}";
        //     }
        //
        //     if (errorList != "")
        //     {
        //         throw new HdsException(new Message(422, errorList));
        //     }
        //
        //     return true;
        // }
        //
        // decimal ParseDecimal(string input)
        // {
        //     if (string.IsNullOrWhiteSpace(input))
        //         return 0;
        //
        //     input = input.Replace(",", ".");
        //
        //     if (decimal.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
        //     {
        //         return decimal.Round(result, 10);
        //     }
        //
        //     return 0;
        // }
        //
        //
        // #region code old
        //
        // /// <summary>
        // /// Search
        // /// </summary>
        // /// <param name="dictionaryData"></param>
        // /// <returns></returns>
        // public async Task<List<MasterBomTreeModel>> GetData(Dictionary<string, string> dictionaryData)
        // {
        //     foreach (var key in dictionaryData.Keys.ToList())
        //     {
        //         if (dictionaryData.ContainsKey("ItemCode1") && dictionaryData["ItemCode1"] == "Productparent")
        //         {
        //             dictionaryData["ItemCode1"] = "ProductParent";
        //         }
        //     }
        //
        //     var sql =
        //         @"SELECT * FROM MasterBom WHERE StartDate = (SELECT MAX(StartDate) FROM MasterBom) OR EndDate IS NULL";
        //
        //     var listSearch = dictionaryData.ConvertToListSearch();
        //     listSearch.UpdateSqlColumnName("ProductParent", "ProductChild");
        //     sql += listSearch.BuildSqlCondition();
        //     sql += _commonServices.SqlWithFactoryAndDepartment(_dbContext);
        //     var products = await _dbContext.MasterItems
        //         .AsNoTracking()
        //         .ToListAsync();
        //     var workCenters =
        //         await _dbContext.MasterWorkCenters.ToDictionaryAsync(wc => wc.WorkCode, wc => wc.WorkName);
        //     var factories =
        //         await _dbContext.MasterFactories.ToDictionaryAsync(wc => wc.FactoryCode, wc => wc.FactoryName);
        //     var departments =
        //         await _dbContext.MasterDepartments.ToDictionaryAsync(wc => wc.DepartmentCode, wc => wc.DepartmentName);
        //     var listRawData = await _dbContext.MasterBoms.FromSqlRaw(sql).Select(a => new
        //     {
        //         a.Id,
        //         a.ProductParentCode,
        //         ProductParent = $"{a.ProductParentCode} ({a.ProductParentName})",
        //         a.ProductChildCode,
        //         ProductChild = $"{a.ProductChildCode} ({a.ProductChildName})",
        //         UsageRate = a.UsageRate.ToString("#,0.#", new CultureInfo("en-US")),
        //         WorkCenter = Libs.Helpers.Helpers.GetDataName(workCenters, a.Manufactor),
        //         a.Unit,
        //         QuantityNG = a.QuantityNg == null
        //             ? null
        //             : a.QuantityNg.Value.ToString("#,0.#", new CultureInfo("en-US")),
        //         RatioNG = a.RatioNg == null ? null : a.RatioNg.Value.ToString("#,0.#", new CultureInfo("en-US")),
        //         StartDate = a.StartDate == null ? null : a.StartDate.Value.ToString("dd/MM/yyyy"),
        //         EndDate = a.EndDate == null ? null : a.EndDate.Value.ToString("dd/MM/yyyy"),
        //         Factory = Libs.Helpers.Helpers.GetDataName(factories, a.FactoryCode),
        //         Department = Libs.Helpers.Helpers.GetDataName(departments, a.DepartmentCode)
        //     }).ToListAsync();
        //     var listBom =
        //         JsonConvert.DeserializeObject<List<MasterBomCollectionModel>>(JsonConvert.SerializeObject(listRawData));
        //     foreach (var item in listBom)
        //     {
        //         item.Classification =
        //             products.FirstOrDefault(x => x.ProductCode == item.ProductChildCode)?.Classification;
        //     }
        //
        //     var childCodes = listBom
        //         //.Where(s => s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode)
        //         .Select(x => x.ProductChildCode)
        //         .Distinct()
        //         .ToHashSet();
        //
        //     var listParent = listBom
        //         .Where(x => !childCodes.Contains(x.ProductParentCode))
        //         .Select(a => new
        //         {
        //             ProductParentCode = a.ProductParentCode == "" ? a.ProductChildCode : a.ProductParentCode,
        //             ProductParent = a.ProductParent == "" ? a.ProductChild : a.ProductParent,
        //             a.StartDate,
        //             a.EndDate,
        //             a.UsageRate,
        //             a.Classification,
        //             a.Unit,
        //             a.QuantityNg,
        //             a.RatioNg,
        //             a.WorkCenter,
        //             //a.DofU
        //         }).DistinctBy(x => x.ProductParentCode)
        //         .ToList();
        //     List<MasterBomTreeModel> listData = new();
        //     var id = 1;
        //     foreach (var parent in listParent)
        //     {
        //         MasterBomTreeModel newParent = new()
        //         {
        //             Id = id,
        //             ProductParentCode = parent.ProductParentCode,
        //             Product = parent.ProductParent,
        //             StartDate = parent.StartDate,
        //             EndDate = parent.EndDate,
        //             QuantityNG = parent.QuantityNg,
        //             RatioNG = parent.RatioNg,
        //             Classification = parent.Classification,
        //             UsageRate = parent.UsageRate,
        //             Unit = parent.Unit,
        //             Manufactor = parent.WorkCenter,
        //         };
        //         listData.Add(newParent);
        //         id++;
        //         UpdateBom(newParent, listBom);
        //     }
        //
        //     return listData;
        // }
        //
        // //Đọc toàn bộ dữ liệu BOM (kể cả bom con) của sản phẩm
        // private static void UpdateBom(MasterBomTreeModel bom, List<MasterBomCollectionModel> listCollection)
        // {
        //     var listCollectionFilter = listCollection.Where(a => a.ProductParentCode == bom.ProductParentCode).ToList();
        //     List<MasterBomTreeModel> listChild = new();
        //     foreach (var child in listCollectionFilter)
        //     {
        //         MasterBomTreeModel newChild = new();
        //
        //         newChild.ProductParentCode = child.ProductChildCode;
        //         newChild.Product = child.ProductChild;
        //         //newChild.DofU = child.DofU;
        //         newChild.UsageRate = child.UsageRate;
        //         newChild.Manufactor = child.WorkCenter;
        //         newChild.Unit = child.Unit;
        //         newChild.QuantityNG = child.QuantityNg;
        //         newChild.RatioNG = child.RatioNg;
        //         newChild.StartDate = child.StartDate;
        //         newChild.EndDate = child.EndDate;
        //         newChild.Classification = child.Classification;
        //         //newChild.ImagePath = await GetBomImagePath(child.ProductChildCode);
        //         listChild.Add(newChild);
        //         UpdateBom(newChild, listCollection);
        //     }
        //
        //     bom.Children = listChild;
        // }
        //
        // //private async Task<string> GetBomImagePath(string productCode)
        // //{
        // //    string result = "";
        //
        // //    var product = await _dbContext.MasterItems.FirstOrDefaultAsync(a => a.ProductCode == productCode);
        // //    if (product != null)
        // //    {
        // //        switch (product?.Classification)
        // //        {
        // //            case MasterItemType.Material:
        // //                result = "@Url.Content(\'~/images/material.png\')";
        // //                break;
        // //            case MasterItemType.SemiProduct:
        // //                result = "@Url.Content(\'~/images/semi-product.png\')";
        // //                break;
        // //            case MasterItemType.Product:
        // //                result = "@Url.Content(\'~/images/product.png\')";
        // //                break;
        // //        }
        // //    }
        //
        // //    return result;
        // //}
        //
        // /// <summary>
        // /// Get item detail
        // /// </summary>
        // /// <param name="id"></param>
        // /// <returns></returns>
        // public async Task<MasterBomModel> GetDataById(int id)
        // {
        //     MasterBomModel viewRes = new();
        //     MasterBom bom = await _dbContext.MasterBoms.FirstOrDefaultAsync(a => a.Id == id);
        //     if (bom != null)
        //     {
        //         viewRes.Id = bom.Id;
        //
        //         var itemParent = _commonServices.GetMasterItemByProductCode(_dbContext, bom.ProductParentCode);
        //         viewRes.ProductParent = $"{bom.ProductParentCode} ({itemParent.ProductName})";
        //
        //         var itemChildren = _commonServices.GetMasterItemByProductCode(_dbContext, bom.ProductChildCode);
        //         viewRes.ProductChild = $"{bom.ProductChildCode} ({itemChildren.ProductName})";
        //
        //         //viewRes.Ratio = bom.re.ToString("#,0.#", new CultureInfo("en-US"));
        //         viewRes.UsageRate = bom.UsageRate.ToString("#,0.#", new CultureInfo("en-US"));
        //         viewRes.StartDate = bom.StartDate == null ? null : bom.StartDate.Value.ToString("yyyy-MM-dd");
        //         viewRes.EndDate = bom.EndDate == null ? null : bom.EndDate.Value.ToString("yyyy-MM-dd");
        //         viewRes.UnitCode = bom.Unit;
        //         viewRes.WorkCenterCode = bom.Manufactor;
        //         viewRes.QuantityNG = bom.QuantityNg == null
        //             ? null
        //             : bom.QuantityNg.Value.ToString("#,0.#", new CultureInfo("en-US"));
        //         viewRes.RatioNG = bom.RatioNg == null
        //             ? null
        //             : bom.RatioNg.Value.ToString("#,0.#", new CultureInfo("en-US"));
        //     }
        //
        //     viewRes.WorkCenter = _commonServices.GetMasterWorkCenterCombobox(_dbContext);
        //     viewRes.ProductParents =
        //         _commonServices.GetMasterItemCombobox(_dbContext, MasterItemType.SemiFg);
        //     viewRes.ProductParentBoms = _commonServices.GetMasterBomCombobox(_dbContext);
        //     viewRes.ProductChilds =
        //         _commonServices.GetMasterItemCombobox(_dbContext, MasterItemType.SemiFg);
        //     return viewRes;
        // }
        //
        // public async Task<MasterBomTreeUpdateModel> GetDataByProduct(string productParentCode)
        // {
        //     MasterBomTreeUpdateModel viewRes = new();
        //     viewRes.BomUpdateDetails = new List<BomUpdateDetails>();
        //
        //     var hasEndDateNull = _dbContext.MasterBoms
        //         .Where(s => s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode)
        //         .Any(a => a.ProductParentCode == productParentCode && a.EndDate.HasValue == false);
        //     var maxEndDate = _dbContext.MasterBoms
        //         .Where(s => s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode)
        //         .Where(a => a.ProductParentCode == productParentCode).Max(s => s.EndDate);
        //     var listBom = await _dbContext.MasterBoms
        //         .Where(s => s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode).Where(a => a.ProductParentCode == productParentCode &&
        //             ((hasEndDateNull && a.EndDate == null) ||
        //              (!hasEndDateNull && a.EndDate == maxEndDate)))
        //         .ToListAsync();
        //     viewRes.Versions = listBom
        //         .Where(a => a.ProductParentCode == productParentCode)
        //         .Select(x => new ComboboxModel
        //         {
        //             Value = x.EndDate.HasValue
        //                 ? x.StartDate.Value.ToString("yyyy/MM/dd") + "~" + x.EndDate.Value.ToString("yyyy/MM/dd")
        //                 : x.StartDate.Value.ToString("yyyy/MM/dd"),
        //             Label = x.EndDate.HasValue
        //                 ? x.StartDate.Value.ToString("dd/MM/yyyy") + "~" + x.EndDate.Value.ToString("dd/MM/yyyy")
        //                 : x.StartDate.Value.ToString("dd/MM/yyyy")
        //         })
        //         .DistinctBy(x => x.Value)
        //         .ToList();
        //
        //     foreach (var item in listBom)
        //     {
        //         BomUpdateDetails viewDetail = new();
        //         viewDetail.Id = item.Id;
        //         viewDetail.ProductChildCode = item.ProductChildCode;
        //         //viewDetail.Ratio = item.DofU.ToString("#,0.#", new CultureInfo("en-US"));
        //         viewDetail.UsageRate = item.UsageRate.ToString("#,0.#", new CultureInfo("en-US"));
        //         viewDetail.StartDate = item.StartDate == null ? null : item.StartDate.Value.ToString("yyyy-MM-dd");
        //         viewDetail.EndDate = item.EndDate == null ? null : item.EndDate.Value.ToString("yyyy-MM-dd");
        //         viewDetail.Unit = item.Unit;
        //         viewDetail.WorkCenter = item.Manufactor;
        //         viewDetail.QuantityNG = item.QuantityNg == null
        //             ? null
        //             : item.QuantityNg.Value.ToString("#,0.#", new CultureInfo("en-US"));
        //         viewDetail.RatioNG = item.RatioNg == null
        //             ? null
        //             : item.RatioNg.Value.ToString("#,0.#", new CultureInfo("en-US"));
        //         viewRes.BomUpdateDetails.Add(viewDetail);
        //     }
        //
        //     viewRes.WorkCenters = _commonServices.GetMasterWorkCenterCombobox(_dbContext);
        //     viewRes.ProductParents =
        //         _commonServices.GetMasterItemCombobox(_dbContext, MasterItemType.SemiFg);
        //     viewRes.ProductChilds =
        //         _commonServices.GetMasterItemCombobox(_dbContext, MasterItemType.SemiFg);
        //     return viewRes;
        // }
        //
        // /// <summary>
        // /// Insert or Update item
        // /// </summary>
        // /// <param name="data"></param>
        // /// <returns></returns>
        // public async Task<ServiceResponseModel> Upsert(MasterBomUpsertModel data)
        // {
        //     ServiceResponseModel res = new();
        //
        //     if (data.ProductParentCode == data.ProductChildCode)
        //     {
        //         return res.OnException(message: $"Sản phẩm cha và sản phẩm con không được trùng nhau.");
        //     }
        //
        //     if (data.Id > 0)
        //     {
        //         var bom = await _dbContext.MasterBoms.FirstOrDefaultAsync(a => a.Id == data.Id);
        //         if (bom == null)
        //         {
        //             return res.OnException(responseCode: 409,
        //                 message: "Bản ghi không tồn tại trên hệ thống. Vui lòng kiểm tra lại.");
        //         }
        //
        //         bom.UsageRate = Convert.ToDecimal(data.UsageRate);
        //         //bom.DofU = Convert.ToDecimal(data.Ratio);
        //         bom.Manufactor = data.WorkCenter;
        //         bom.Unit = data.Unit;
        //         bom.StartDate = data.StartDate;
        //         bom.EndDate = data.EndDate;
        //         bom.QuantityNg = Convert.ToDecimal(data.QuantityNG);
        //         bom.RatioNg = Convert.ToDecimal(data.RatioNG);
        //
        //         bom.ModDateTime = DateTime.Now;
        //         bom.UpdateBy = _userName;
        //         bom.UpdVesionNo += 1;
        //
        //         _dbContext.MasterBoms.Update(bom);
        //     }
        //     else
        //     {
        //         MasterBom newBom = new MasterBom();
        //
        //         var checkBom = await _dbContext.MasterBoms
        //             .Where(s => s.FactoryCode == _account.FactoryCode && s.DepartmentCode == _account.DepartmentCode)
        //             .FirstOrDefaultAsync(a =>
        //                 a.ProductParentCode.Equals(data.ProductParentCode) &&
        //                 a.ProductChildCode.Equals(data.ProductChildCode));
        //         if (checkBom != null)
        //         {
        //             if (checkBom.EndDate.HasValue && checkBom.EndDate.Value >= data.StartDate)
        //             {
        //                 return res.OnException(message: $"BOM đã tồn tại. Vui lòng kiểm tra lại.");
        //             }
        //
        //             if (checkBom.EndDate == null)
        //             {
        //                 checkBom.EndDate = data.StartDate.AddDays(-1);
        //                 checkBom.ModDateTime = DateTime.Now;
        //                 checkBom.UpdateBy = _userName;
        //                 checkBom.UpdVesionNo += 1;
        //
        //                 _dbContext.MasterBoms.Update(checkBom);
        //             }
        //         }
        //
        //         newBom.ProductParentCode = data.ProductParentCode;
        //         newBom.ProductParentName = _commonServices
        //             .GetMasterItemByProductCode(_dbContext, data.ProductParentCode)?.ProductName;
        //         newBom.ProductChildCode = data.ProductChildCode;
        //         newBom.ProductChildName = _commonServices.GetMasterItemByProductCode(_dbContext, data.ProductChildCode)
        //             ?.ProductName;
        //         newBom.UsageRate = Convert.ToDecimal(data.UsageRate);
        //         //newBom.DofU = Convert.ToDecimal(data.Ratio);
        //         newBom.Manufactor = data.WorkCenter;
        //         newBom.Unit = data.Unit;
        //         newBom.StartDate = data.StartDate;
        //         newBom.EndDate = data.EndDate;
        //         newBom.QuantityNg = Convert.ToDecimal(data.QuantityNG);
        //         newBom.RatioNg = Convert.ToDecimal(data.RatioNG);
        //         newBom.FactoryCode = _account.FactoryId;
        //         newBom.DepartmentCode = _account.DepartmentId;
        //         newBom.AddDateTime = DateTime.Now;
        //         newBom.CreateBy = _userName;
        //         newBom.UpdVesionNo = 0;
        //
        //         _dbContext.MasterBoms.Add(newBom);
        //     }
        //
        //     await _dbContext.SaveChangesAsync();
        //
        //     return res.OnSuccess();
        // }
        //
        public async Task<int> UpsertBomTable2(MasterBomUpsertTreeModel data)
        {
            var listNewBom = new List<MasterBom>();
            var listEditBom = new List<MasterBom>();
            var masterBomsToDelete = new List<MasterBom>();
            foreach (var id in data.ListDeletedId)
            {
                var bomToDelete = await _dbContext.MasterBoms.FindAsync(id);
                if (bomToDelete != null)
                {
                    masterBomsToDelete.Add(bomToDelete);
                }
            }
        
            var products = await _dbContext.MasterItems
                .AsNoTracking()
                .ToListAsync();
            _dbContext.MasterBoms.RemoveRange(masterBomsToDelete);
            if (data.DataTable.Count == 0)
            {
                throw new HdsException(new Message(422, $"Bảng giữ liệu không được để trống!"));
            }
        
            foreach (var item in data.DataTable)
            {
                var startDateInt = DateHelper.ConvertToInt(item.StartDate);
                var endDateInt = DateHelper.ConvertToInt(item.EndDate);
                var product = products.FirstOrDefault(x => x.ProductCode == data.ProductParentCode);
                if(product == null)
                {
                    throw new HdsException(new Message(422, $"Sản phẩm cha '{data.ProductParentCode}' không tồn tại trong hệ thống. Vui lòng kiểm tra lại!"));
                }
                if (item.Id != Guid.Empty)
                {
                    var existingBom = await _dbContext.MasterBoms.FirstOrDefaultAsync(a => a.Id == item.Id);
                    if (existingBom == null)
                    {
                        throw new HdsException(new Message(409, $"Bản ghi không tồn tại trên hệ thống. Vui này kiểm tra lại!"));
                    }
        
                    existingBom.BomType = item.BomType;
                    existingBom.Remark = item.Remark;
                    existingBom.UsageRate = item.UsageRate;
                    
                    //existingBom.DofU = !string.IsNullOrEmpty(item.Ratio) ? Convert.ToDecimal(item.Ratio) : 0;
                    // existingBom.WorkCenterId = item.Manufactor;
                    // existingBom.Unit = item.Unit;
                    existingBom.StartDate = startDateInt;
                    existingBom.EndDate = endDateInt;
                    existingBom.QuantityNg =
                        !string.IsNullOrEmpty(item.QuantityNG) ? Convert.ToDecimal(item.QuantityNG) : 0;
                    existingBom.RatioNg = !string.IsNullOrEmpty(item.RatioNG) ? Convert.ToDecimal(item.RatioNG) : 0;
                    existingBom.CreatedDateTime = DateTime.Now;
                    existingBom.CreatedBy = _userName;
                    existingBom.UpdatedVersionNo = 0;
                    existingBom.Remark = item.Remark;;
        
                    listEditBom.Add(existingBom);
                }
                else
                {
                    var newBom = new MasterBom();
                    var checkBom = await _dbContext.MasterBoms
                        .Where(s => s.Factory.FactoryCode == _account.FactoryCode &&
                                    s.Department.WorkCenterCode == _account.DepartmentCode).FirstOrDefaultAsync(a =>
                            a.ProductParent.ProductCode.Equals(data.ProductParentCode) &&
                            a.ProductChild.ProductCode.Equals(item.ProductChildCode));
                    if (checkBom != null)
                    {
                        if (checkBom.EndDate.HasValue && checkBom.EndDate >= startDateInt)
                        {
                            throw new HdsException(new Message(422, $"BOM đã tồn tại. Vui lòng kiểm tra lại."));
                        }
        
                        if (data.ProductParentCode == item.ProductChildCode)
                        {
                            throw new HdsException(new Message(422, $"Sản phẩm cha '{data.ProductParentCode}' và sản phẩm con '{item.ProductChildCode}' không được trùng nhau!"));
                        }
        
                        if (checkBom.EndDate == null)
                        {
                            checkBom.EndDate = DateHelper.ConvertToInt(item.StartDate.AddDays(-1));
                            checkBom.UpdatedDateTime = DateTime.Now;
                            checkBom.UpdatedBy = _userName;
                            checkBom.UpdatedVersionNo += 1;
        
                            _dbContext.MasterBoms.Update(checkBom);
                        }
                    }
        
                    newBom.ProductParentId = _commonServices
                        .GetMasterItemByProductCode(_dbContext, data.ProductParentCode)?.Id;
                    newBom.ProductChildId = _commonServices
                        .GetMasterItemByProductCode(_dbContext, item.ProductChildCode)?.Id;
                    newBom.UsageRate = item.UsageRate / 100;
                    //newBom.DofU = item.Ratio != "" ? Convert.ToDecimal(item.Ratio) : 0;
                    // newBom.WorkCenterId = item.Manufactor;
                    // newBom.Unit = item.Unit;
                    // newBom.Formula = data.Formula;
                    newBom.Version = data.Version;
                    // if (product.Classification == MasterItemType.Fg)
                    // {
                    //     newBom.ProductFinalCode = product.ProductCode;
                    //     newBom.ProductFinalName = product.ProductName;
                    // }
        
                    newBom.StartDate = startDateInt;
                    newBom.EndDate = endDateInt;
                    newBom.BomType = item.BomType;
                    newBom.Remark = item.Remark;
                    newBom.QuantityNg = item.QuantityNG != "" ? Convert.ToDecimal(item.QuantityNG) : 0;
                    newBom.RatioNg = item.RatioNG != "" ? Convert.ToDecimal(item.RatioNG) : 0;
                    newBom.FactoryId = _account.FactoryId;
                    newBom.DepartmentId = _account.DepartmentId;
                    newBom.CreatedDateTime = DateTime.Now;
                    newBom.CreatedBy = _userName;
                    newBom.UpdatedVersionNo = 0;
        
                    listNewBom.Add(newBom);
                }
            }
        
            _dbContext.MasterBoms.AddRange(listNewBom);
            _dbContext.MasterBoms.UpdateRange(listEditBom);
        
            await _dbContext.SaveChangesAsync();
        
            return data.Id;
        }
        
        public async Task<ServiceResponseModel> UploadData(string base64String)
        {
            ServiceResponseModel res = new();
            string errorList = "";
            try
            {
                var rowHeaderIndex = 1;
                var columnMaps = new ColumnMapDto();
                columnMaps.AddColumn(header: "Item cha", name: "ProductParentCode", allowNull: false,
                    dataType: EnumList.DataType.String);
                columnMaps.AddColumn(header: "Item con", name: "ProductChildCode", allowNull: false,
                    dataType: EnumList.DataType.String);
                columnMaps.AddColumn(header: "Tỷ lệ sử dụng", name: "Ratio", allowNull: false,
                    dataType: EnumList.DataType.Decimal);
                columnMaps.AddColumn(header: "Trung tâm sản xuất", name: "WorkCenter", allowNull: false,
                    dataType: EnumList.DataType.String);
                columnMaps.AddColumn(header: "NG", name: "QuantityNg", allowNull: true,
                    dataType: EnumList.DataType.Interger);
                columnMaps.AddColumn(header: "Tỷ lệ NG", name: "RatioNg", allowNull: true,
                    dataType: EnumList.DataType.Decimal);
                columnMaps.AddColumn(header: "Ngày bắt đầu", name: "StartDate", allowNull: false,
                    dataType: EnumList.DataType.Date);
                columnMaps.AddColumn(header: "Ngày kết thúc", name: "EndDate", allowNull: false,
                    dataType: EnumList.DataType.Date);
        
                var excelResponse = ExcelHelper.GetDataFromExcel(base64String, WebApp.SYSTEM_CULTURE_INFO, columnMaps,
                    headerRowIndex: rowHeaderIndex);
                errorList += excelResponse.ErrorContent;
                var listData =
                    JsonConvert.DeserializeObject<List<MasterBomUpsertModel>>(
                        JsonConvert.SerializeObject(excelResponse.ListData));
        
                List<string> listProductParentCode = new();
                List<string> listProductChildCode = new();
                List<string> listLocationCode = new();
        
                List<string> listProductParentDuplicate = new();
                List<string> listProductChildrenDuplicate = new();
                List<MasterBom> listNew = new();
                List<MasterBom> list = new();
                List<MasterBom> listUpdate = new();
                List<MasterItem> listItem = new();
        
                listItem = await _dbContext.MasterItems.Where(s =>
                    s.Factory.FactoryCode == _account.FactoryCode && s.Department.WorkCenterCode == _account.DepartmentCode).ToListAsync();
                list = await _dbContext.MasterBoms.Where(s =>
                    s.Factory.FactoryCode == _account.FactoryCode && s.Department.WorkCenterCode == _account.DepartmentCode).ToListAsync();
        
                listProductParentCode = list.Select(a => a.ProductParent.ProductCode).ToList();
                listProductChildCode = list.Select(a => a.ProductChild.ProductCode).ToList();
        
                var rowIndex = rowHeaderIndex;
                foreach (var data in listData)
                {
                    rowIndex++;
                    string errorItem = "";
                    var startDateInt = DateHelper.ConvertToInt(data.StartDate);
                    var endDateInt = DateHelper.ConvertToInt(data.EndDate);
                    //Kiểm tra trùng trong file upload
                    if (data.ProductParentCode == data.ProductChildCode)
                    {
                        errorItem +=
                            $"Item cha '{data.ProductParentCode}' trùng với item con'{data.ProductChildCode}' đã tồn tại trên hệ thống!";
                    }
        
                    var checkDuplicate = listData.Count(item =>
                        item.ProductParentCode == data.ProductParentCode &&
                        item.ProductChildCode == data.ProductChildCode);
                    if (checkDuplicate >= 2 && !listProductParentDuplicate.Contains(data.ProductParentCode) &&
                        !listProductChildrenDuplicate.Contains(data.ProductChildCode))
                    {
                        errorItem += $"Có {checkDuplicate} BOM '{data.ProductParentCode}' bị trùng trong file upload! ";
                        listProductParentDuplicate.Add(data.ProductParentCode);
                    }
        
                    var checkDataParent = listItem.FirstOrDefault(item => item.ProductCode == data.ProductParentCode);
                    var checkDataChildren = listItem.FirstOrDefault(item => item.ProductCode == data.ProductChildCode);
                    //Kiểm tra trùng trên hệ thống
                    if (listProductParentCode.Contains(data.ProductParentCode))
                    {
                        errorItem += $"BOM '{data.ProductParentCode}' đã tồn tại trên hệ thống!";
                    }
        
                    if (checkDataParent == null)
                    {
                        errorItem += $"Item cha '{data.ProductParentCode}' không tồn tại trên hệ thống!";
                    }
        
                    if (checkDataChildren == null)
                    {
                        errorItem += $"Item con '{data.ProductChildCode}' không tồn tại trên hệ thống!";
                    }
        
                    // if (checkDataParent.Classification != MasterItemType.Fg &&
                    //     checkDataParent.Classification != MasterItemType.SemiFg)
                    // {
                    //     errorItem +=
                    //         $"Item cha '{data.ProductParentCode}' không thuộc loại thành phẩm hoặc bán thành phẩm!";
                    // }
        
                    if (errorItem != "")
                    {
                        errorList += $"Dòng thứ {rowIndex}: {errorItem}{Environment.NewLine}";
                    }
        
                    if (errorList != "")
                    {
                        continue;
                    }
        
                    var model = new MasterBom();
                    var currentBom = list.FirstOrDefault(a =>
                        a.ProductParent.ProductCode.Equals(data.ProductParentCode) &&
                        a.ProductChild.ProductCode.Equals(data.ProductChildCode));
                    if (currentBom != null)
                    {
                        if (currentBom.EndDate.HasValue && data.StartDate != null &&
                            currentBom.EndDate.Value >= startDateInt)
                        {
                            return res.OnException(message: $"BOM đã tồn tại. Vui lòng kiểm tra lại.");
                        }
        
                        if (currentBom.EndDate == null)
                        {
                            currentBom.EndDate = DateHelper.ConvertToInt(data.StartDate.AddDays(-1));
                            currentBom.UpdatedDateTime = DateTime.Now;
                            currentBom.UpdatedBy = _userName;
                            currentBom.UpdatedVersionNo += 1;
        
                            listUpdate.Add(currentBom);
                        }
                    }
        
        
                    model.ProductParentId = checkDataParent?.Id;
                    model.ProductChildId = checkDataChildren?.Id;
                    model.UsageRate = Convert.ToDecimal(data.UsageRate);
                    //model.DofU = data.Ratio != "" ? Convert.ToDecimal(data.Ratio) : 0;
                    // model.WorkCenterId = 
                    // model.Unit = data.Unit;
                    model.StartDate = startDateInt;
                    model.EndDate = endDateInt;
                    model.QuantityNg = data.QuantityNG != "" ? Convert.ToDecimal(data.QuantityNG) : 0;
                    model.RatioNg = data.RatioNG != "" ? Convert.ToDecimal(data.RatioNG) : 0;
                    model.FactoryId = _account.FactoryId;
                    model.DepartmentId = _account.DepartmentId;
                    model.CreatedDateTime = DateTime.Now;
                    model.CreatedBy = _userName;
                    model.UpdatedVersionNo = 0;
        
                    listNew.Add(model);
                }
        
                if (errorList == "")
                {
                    try
                    {
                        await _dbContext.MasterBoms.AddRangeAsync(listNew);
                        _dbContext.MasterBoms.UpdateRange(listUpdate);
                        await _dbContext.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        errorList +=
                            $"Phát sinh lỗi khi lưu dữ liệu. Message Exception: {ex.Message}, Inner Exception: {ex.InnerException}{Environment.NewLine}";
                    }
                }
            }
            catch (Exception ex)
            {
                errorList += $"Message Exception: {ex.Message}, Inner Exception: {ex.InnerException}";
            }
        
            if (errorList != "")
            {
                return res.OnException(message: "Phát sinh lỗi khi upload data. Vui lòng kiểm tra lại file log!",
                    data: errorList);
            }
        
            return res.OnSuccess();
        }
 
        public async Task<string> DownloadTemplate()
        {
            byte[] excelBytes;
            // Load the template file using ExcelPackage
            var templateFile = new FileInfo(templateFilePath);
            using (var templatePackage = new ExcelPackage(templateFile))
            {
                ExcelWorksheet worksheet = templatePackage.Workbook.Worksheets[0];
        
                worksheet.Cells["B1"].Value = _account.FactoryId;
                worksheet.Cells["B2"].Value = _account.DepartmentId;
        
                excelBytes = templatePackage.GetAsByteArray();
            }
        
            string base64String = Convert.ToBase64String(excelBytes);
            return base64String;
        }
        
        public async Task RemoveVersion(string productParentCode, DateTime startDate)
        {
            var allBoms = await _dbContext.MasterBoms.Include(masterBom => masterBom.ProductParent).ToListAsync();
            var startDateInt = DateHelper.ConvertToInt(startDate);
            var listBomToDelete = allBoms.Where(a => a.ProductParent.ProductCode == productParentCode && a.StartDate != null && a.StartDate == startDateInt).ToList();
            if (listBomToDelete.Count == 0)
            {
                throw new Exception("Không tìm thấy BOM với StartDate đã cho.");
            }
        
            _dbContext.MasterBoms.RemoveRange(listBomToDelete);
        
            await _dbContext.SaveChangesAsync();
        }
        public async Task RemoveVersion(string productParentCode,string startDate)
        {
            var allBoms = await _dbContext.MasterBoms.Include(masterBom => masterBom.ProductParent).ToListAsync();
        
            var maxStartDate = allBoms
                .Where(a => a.ProductParent.ProductCode == productParentCode)
                .Max(a => a.StartDate);
        
            if (maxStartDate == null)
            {
                throw new HdsException(new Message(400, "Không tìm thấy BOM với StartDate lớn nhất."));
            }
        
            // Lấy tất cả BOM liên quan đến StartDate lớn nhất
            var listBomToDelete = GetChildBoms(new List<MasterBom>(), productParentCode, maxStartDate, allBoms);
        
            // Kiểm tra nếu có nhiều StartDate khác nhau
            var distinctStartDates = allBoms
                .Where(a => a.ProductParent.ProductCode == productParentCode)
                .Select(a => a.StartDate)
                .Distinct()
                .OrderBy(d => d)
                .ToList();
        
            if (distinctStartDates.Count > 1)
            {
                var previousStartDate = distinctStartDates
                    .Where(d => d < maxStartDate)
                    .OrderByDescending(d => d)
                    .FirstOrDefault();
        
                if (previousStartDate != null)
                {
                    var listBomToUpdate = GetChildBoms(new List<MasterBom>(), productParentCode, previousStartDate,
                        allBoms);
        
                    // Cập nhật  cho BOM trong danh sách cập nhật
                    foreach (var bom in listBomToUpdate)
                    {
                        bom.EndDate = null; // Hoặc giá trị thích hợp
                    }
        
                    _dbContext.MasterBoms.UpdateRange(listBomToUpdate);
                }
            }
        
            _dbContext.MasterBoms.RemoveRange(listBomToDelete);
        
            await _dbContext.SaveChangesAsync();
        }
        
        private List<MasterBom> GetChildBoms(List<MasterBom> listBom, string productParentCode, int? startDate, List<MasterBom> allBoms)
        {
            // Lấy BOM cho sản phẩm cha với StartDate đã cho
            var childBoms = allBoms
                .Where(a => a.ProductParent.ProductCode == productParentCode && a.StartDate == startDate)
                .ToList();
        
            foreach (var bom in childBoms)
            {
                listBom.Add(bom);
                // Đệ quy để tìm các BOM con
                GetChildBoms(listBom, bom.ProductChild.ProductCode, startDate, allBoms);
            }
        
            return listBom;
        }
    }
}