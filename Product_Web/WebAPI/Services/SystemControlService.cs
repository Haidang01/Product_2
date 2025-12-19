using Libs.Models.OperationAction;
using Libs.Models.SystemControl;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Localization;
using WebAPI.DataAccess;

namespace WebAPI.Services
{
    public class SystemControlService : BaseServices
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly CommonServices _commonService;
        private string CurrentCulture { get; set; }

        public SystemControlService(IHttpContextAccessor accessor, ApplicationDbContext dbContext,
            CommonServices commonService, IConfiguration config) : base(accessor, config)
        {
            _dbContext = dbContext;
            _commonService = commonService;

            var requestCultureFeature = accessor.HttpContext?.Features.Get<IRequestCultureFeature>();
            CurrentCulture = requestCultureFeature?.RequestCulture.Culture.Name;
        }

        /// <summary>
        /// Search
        /// </summary>
        /// <param name="screenCode"></param>
        /// <returns></returns>
        public async Task<ControlColumnDto> GetControl(string screenCode)
        {
            try
            {
                var systemTranslates = await _dbContext.SystemTranslates.ToListAsync();
                var lstControl = new List<SystemOperationSearchAreaDto>();
                var searchAreas = await _dbContext.SystemOperationSearchAreas
                    .Where(a => a.ScreenCode == screenCode && string.IsNullOrEmpty(a.ControlParent)).ToListAsync();
                foreach (var searchArea in searchAreas)
                {
                    var obj = new SystemOperationSearchAreaDto
                    {
                        Id = searchArea.Id,
                        ScreenCode = searchArea.ScreenCode,
                        ControlCode = searchArea.ControlCode,
                        ControlName = GetTranslatedColumnName(systemTranslates, searchArea.ControlName, CurrentCulture),
                        ControlAction = string.Format("{0}{1}", char.ToLower(searchArea.ControlAction[0]),
                            searchArea.ControlAction.Substring(1)),
                        ControlIcon = searchArea.ControlIcon.ToLower(),
                        ControlColor = searchArea.ControlColor.ToLower(),
                        ControlParent = searchArea.ControlParent
                    };

                    var controlChilds = await _dbContext.SystemOperationSearchAreas
                        .Where(a => a.ScreenCode == obj.ScreenCode && a.ControlParent == obj.ControlCode).ToListAsync();
                    foreach (var controlChild in controlChilds)
                    {
                        var objChild = new SystemOperationSearchAreaDto();
                        objChild.Id = controlChild.Id;
                        objChild.ScreenCode = controlChild.ScreenCode;
                        objChild.ControlCode = controlChild.ControlCode;
                        objChild.ControlName = controlChild.ControlName;
                        objChild.ControlAction = string.Format("{0}{1}", char.ToLower(controlChild.ControlAction[0]),
                            controlChild.ControlAction.Substring(1));
                        objChild.ControlIcon = controlChild.ControlIcon.ToLower();
                        objChild.ControlColor = controlChild.ControlColor.ToLower();
                        obj.listControlChild.Add(objChild);
                    }

                    lstControl.Add(obj);
                }

                var lstColumn = await _dbContext.SystemOperationViews.Where(a => a.ScreenCode == screenCode)
                    .Select(a => new OperationActionSearchDto
                    {
                        Id = a.Id,
                        ScreenCode = a.ScreenCode,
                        ColumnCode = string.Format("{0}{1}", char.ToLower(a.ColumnCode[0]), a.ColumnCode.Substring(1)),
                        ColumnName = a.ColumnName,
                        Style = a.Style,
                        SearchVisible = a.SearchVisible,
                        Hidden = a.Hidden,
                        InputType = a.InputType,
                        ForeignKeyTable = a.ForeignKeyTable,
                        Width = a.Width,
                        ColumnOrder = a.ColumnOrder ?? 1,
                    }).OrderBy(a => a.ColumnOrder).ToListAsync();

                //Upsert
                List<OperationActionUpsertDto> lstColumnInsert = new List<OperationActionUpsertDto>();
                List<OperationActionUpsertDto> lstColumnUpdate = new List<OperationActionUpsertDto>();
                List<OperationActionUpsertDto> lstColumnMiniTable = new List<OperationActionUpsertDto>();
                lstColumnMiniTable.Add(new OperationActionUpsertDto()
                {
                    Id = Guid.NewGuid(),
                    ScreenCode = screenCode,
                    ColumnCode = "action",
                    ColumnName = "#",
                    InputType = "action",
                });

                var listColumnUpsert = await _dbContext.SystemOperationUpserts.Where(a => a.ScreenCode == screenCode)
                    .OrderBy(a => a.RowOrder).ThenBy(a => a.ColumnOrder).ToListAsync();
                foreach (var column in listColumnUpsert)
                {
                    OperationActionUpsertDto objInsert = new OperationActionUpsertDto();
                    objInsert.Id = column.Id;
                    objInsert.ScreenCode = column.ScreenCode;
                    objInsert.ColumnCode = string.Format("{0}{1}", char.ToLower(column.ColumnCode[0]),
                        column.ColumnCode.Substring(1));
                    objInsert.ColumnName =
                        GetTranslatedColumnName(systemTranslates, column.ColumnName, CurrentCulture);
                    objInsert.InputType = column.InputType;
                    objInsert.AllowNull = column.AllowNull;
                    objInsert.DataType = column.DataType;
                    objInsert.ReadOnly = column.ReadOnly;
                    objInsert.ForeignKeyTable = column.ForeignKeyTable;
                    objInsert.OnInput = column.OnInput;
                    objInsert.OnChange = column.OnChange;
                    objInsert.DefaultValue = column.DefaultValue;
                    objInsert.Formula = column.Formula;
                    objInsert.RowSpan = column.RowSpan;
                    objInsert.ColumnSpan = column.ColumnSpan;
                    objInsert.Hidden = column.Hidden;

                    if (column.ColumnCode.ToLower() == "updateddescription")
                    {
                        objInsert.Hidden = true;
                        objInsert.AllowNull = true;
                    }

                    lstColumnInsert.Add(objInsert);

                    OperationActionUpsertDto objUpdate = new OperationActionUpsertDto();
                    objUpdate.Id = column.Id;
                    objUpdate.ScreenCode = column.ScreenCode;
                    objUpdate.ColumnCode = string.Format("{0}{1}", char.ToLower(column.ColumnCode[0]),
                        column.ColumnCode.Substring(1));
                    objUpdate.ColumnName =
                        GetTranslatedColumnName(systemTranslates, column.ColumnName, CurrentCulture);
                    objUpdate.InputType = column.InputType;
                    objUpdate.AllowNull = column.AllowNull;
                    objUpdate.DataType = column.DataType;
                    objUpdate.ReadOnly = column.ReadOnly;
                    objUpdate.ForeignKeyTable = column.ForeignKeyTable;
                    objUpdate.OnInput = column.OnInput;
                    objUpdate.OnChange = column.OnChange;
                    objUpdate.DefaultValue = column.DefaultValue;
                    objUpdate.Formula = column.Formula;
                    objUpdate.RowSpan = column.RowSpan;
                    objUpdate.ColumnSpan = column.ColumnSpan;
                    objUpdate.Hidden = column.Hidden;
                    lstColumnUpdate.Add(objUpdate);

                    // if (column.ColumnOfMiniTable != null && column.ColumnOfMiniTable.Value)
                    // {
                    //     OperationActionUpsertDto objMini = new OperationActionUpsertDto();
                    //     objMini.Id = column.Id;
                    //     objMini.ScreenCode = column.ScreenCode;
                    //     objMini.ColumnCode = string.Format("{0}{1}", char.ToLower(column.ColumnCode[0]),
                    //         column.ColumnCode.Substring(1));
                    //     objMini.ColumnName =
                    //         GetTranslatedColumnName(systemTranslates, column.ColumnName, CurrentCulture);
                    //     objMini.InputType = column.InputType;
                    //     objMini.DataType = column.DataType;
                    //     objMini.ReadOnly = column.ReadOnly;
                    //     objMini.AllowNull = column.AllowNull;
                    //     objMini.ForeignKeyTable = column.ForeignKeyTable;
                    //     objMini.OnInput = column.OnInput;
                    //     objMini.OnChange = column.OnChange;
                    //     objMini.Formula = column.Formula;
                    //     objMini.ColumnOfMiniTable = column.ColumnOfMiniTable;
                    //     objMini.Hidden = column.Hidden;
                    //
                    //     lstColumnMiniTable.Add(objMini);
                    // }
                }

                var screenEntities = await _dbContext.SystemScreens
                    .Where(a => a.ScreenCode == screenCode)
                    .ToListAsync();
                var screens = screenEntities.Select(a => new OperationActionScreenDto
                {
                    Id = a.Id,
                    ScreenCode = a.ScreenCode,
                    ScreenName = a.ScreenName,
                    TableName = a.TableName,
                    ViewApiPath = a.ViewApiPath,
                    ViewSelectCommand = a.ViewSelectCommand,
                    ViewOrderBy = a.ViewOrderBy,
                    UpsertApiPath = a.UpsertApiPath,
                    UpsertGetDetailApiPath = a.UpsertGetDetailApiPath,
                    DeleteApiPath = a.DeleteApiPath,
                    UploadApiPath = a.UploadApiPath,
                    DownloadApiPath = a.DownloadApiPath,
                    DownloadTemplatePath = a.DownloadTemplatePath,
                    UploadRowHeaderIndex = a.UploadRowHeaderIndex
                }).ToList();

                ControlColumnDto model = new ControlColumnDto
                {
                    TableConfig = lstColumn.Select(x =>
                    {
                        x.ColumnName = GetTranslatedColumnName(systemTranslates, x.ColumnName, CurrentCulture);
                        return x;
                    }).ToList(),
                    FormInsertConfig = lstColumnInsert,
                    FormUpdateConfig = lstColumnUpdate,
                    listColumnMiniTable = lstColumnMiniTable,
                    SearchConfig = lstControl,
                    ScreenConfig = screens
                };

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        private static string GetTranslatedColumnName(List<SystemTranslate> translations, string columnName,
            string culture)
        {
            var translation = translations.FirstOrDefault(x => x.TranslateCode == columnName);

            if (translation == null) return columnName;
            return culture switch
            {
                "vi-VN" => translation.Language1,
                "en-US" => translation.Language2,
                "ja-JP" => translation.Language3,
                _ => translation.Language2
            };
        }
    }
}