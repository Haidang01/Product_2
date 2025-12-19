using Dapper;
using HD_ExcelHelper;
using HD_Helpers;
using HD_Helpers.Models;
using Libs.Constants;
using Libs.Models.Commons;
using Libs.Models.SystemScreen;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI.DataAccess;
using WebAPI.Exceptions;
using WebAPI.Helpers;
using static HD_Helpers.Models.EnumList;
using static Libs.Constants.WebApi;

namespace WebAPI.Services;

public class SystemScreenServices : BaseServices
{
    private readonly ApplicationDbContext _dbContext;
    private readonly CommonServices _commonServices;
    private readonly string _screenCode = SCREENS.SystemScreen;
    private readonly CacheService _cacheService;

    public SystemScreenServices(IHttpContextAccessor accesor, ApplicationDbContext dbContext,
        CommonServices commonService, CacheService cacheService, IConfiguration config) : base(accesor, config)
    {
        _dbContext = dbContext;
        _commonServices = commonService;
        _cacheService = cacheService;
    }

    public async Task<PaginatedResult<dynamic>> GetData(Dictionary<string, string> dictionaryData, int pageSize, int pageIndex)
    {
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

        var listSearch = dictionaryData.ConvertToListSearch();
        var dynamicList = HD_CoreHelper.GetDataSearch(connection, _screenCode, listSearch, pageSize: pageSize, pageIndex: pageIndex);

        return dynamicList;
    }

    public async Task<object> GetDataById(Guid id)
    {
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);

        var model = HD_CoreHelper.GetDataDetail(connection, _screenCode, id);

        var screenCodes = await connection.QueryAsync<dynamic>(
            "SELECT ScreenCode AS [value], ScreenCode AS [label] FROM SystemScreen"
        );
        var result = new
        {
            data = model,
            screenCodes = screenCodes.ToList()
        };

        return result;
    }

    public async Task<IEnumerable<string>> GetDictionaryCode()
    {
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        await connection.OpenAsync();
        await using var transaction = connection.BeginTransaction();

        const string sql = @"SELECT DISTINCT DictionaryCode FROM SystemDictionary ";

        var result = await connection.QueryAsync<string>(sql, transaction: transaction);
        await transaction.CommitAsync();
        return result;
    }

    public async Task<List<dynamic>> GetSystemOperationData(string tableName, Guid screenId)
    {
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        await connection.OpenAsync();

        var sql = $"SELECT * FROM {tableName} WHERE ScreenId = @ScreenId";
        var data = await connection.QueryAsync<dynamic>(sql, new { ScreenId = screenId });
        return data.ToList();
    }

    public async Task<int> Upsert(ExpandoObject data)
    {
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        await connection.OpenAsync();
        var transaction = await connection.BeginTransactionAsync();

        try
        {
            var screenCode = (string)((IDictionary<string, object>)data)["screenCode"];
            dynamic item1 = data;
            var isUpdate = false;
            if (((IDictionary<string, object>)data).ContainsKey("isUpdate"))
                isUpdate = (bool)((IDictionary<string, object>)data)["isUpdate"];

            var existingId = await connection.ExecuteScalarAsync<Guid?>(
                "SELECT Id FROM SystemScreen WHERE ScreenCode = @ScreenCode",
                new { ScreenCode = screenCode },
                transaction
            );

            // Thêm mới cho systemScreen
            Guid screenId;
            if (existingId == null)
            {
                screenId = Guid.NewGuid();
                var systemScreen = new
                {
                    Id = screenId,
                    ScreenCode = item1.screenCode,
                    ScreenName = item1.screenName,
                    TableName = item1.tableName,
                    ViewApiPath = item1.viewApiPath,
                    UpsertApiPath = item1.upsertApiPath,
                    UploadApiPath = item1.uploadApiPath,
                    DownloadApiPath = item1.downloadApiPath,
                    ViewSelectCommand = item1.viewSelectCommand,
                    ViewOrderBy = item1.viewOrderBy,
                    DownloadTemplatePath = item1.downloadTemplatePath,
                    UploadRowHeaderIndex = item1.uploadRowHeaderIndex
                };
                var insertQuery = @"
                INSERT INTO SystemScreen
                (Id, ScreenCode, ScreenName, TableName, ViewApiPath, UpsertApiPath, UploadApiPath, DownloadApiPath,
                 ViewSelectCommand, ViewOrderBy, DownloadTemplatePath, UploadRowHeaderIndex)
                VALUES (@Id, @ScreenCode, @ScreenName, @TableName, @ViewApiPath, @UpsertApiPath, @UploadApiPath, 
                        @DownloadApiPath, @ViewSelectCommand, @ViewOrderBy, @DownloadTemplatePath, @UploadRowHeaderIndex)";
                await connection.ExecuteAsync(insertQuery, systemScreen, transaction);
            }
            else
            {
                // Update màn hình
                screenId = existingId.Value;
                await connection.ExecuteAsync(@"
        UPDATE SystemScreen
        SET ScreenName = @ScreenName,
            TableName = @TableName,
            ViewApiPath = @ViewApiPath,
            UpsertApiPath = @UpsertApiPath,
            UploadApiPath = @UploadApiPath,
            DownloadApiPath = @DownloadApiPath,
            ViewSelectCommand = @ViewSelectCommand,
            ViewOrderBy = @ViewOrderBy,
            DownloadTemplatePath = @DownloadTemplatePath,
            UploadRowHeaderIndex = @UploadRowHeaderIndex
        WHERE ScreenCode = @ScreenCode",
                    new
                    {
                        ScreenCode = item1.screenCode,
                        ScreenName = item1.screenName,
                        TableName = item1.tableName,
                        ViewApiPath = item1.viewApiPath,
                        UpsertApiPath = item1.upsertApiPath,
                        UploadApiPath = item1.uploadApiPath,
                        DownloadApiPath = item1.downloadApiPath,
                        ViewSelectCommand = item1.viewSelectCommand,
                        ViewOrderBy = item1.viewOrderBy,
                        DownloadTemplatePath = item1.downloadTemplatePath,
                        UploadRowHeaderIndex = item1.uploadRowHeaderIndex
                    }, transaction);
            }

            // Xóa dữ liệu cũ của các bảng con
            var deleteTables = new[]
            {
                "SystemOperationSearchArea",
                "SystemOperationSearchManual",
                "SystemOperationView",
                "SystemOperationUpsert",
                "SystemOperationUpsertMapping",
                "SystemOperationUpsertMappingItem",
                "SystemOperationUpload",
                "SystemOperationUploadMapping",
                "SystemOperationUploadMappingItem",
                "SystemOperationDelete"
            };

            var dataSearchArea = (List<dynamic>)((IDictionary<string, object>)data)["dataSearchArea"];
            var dataSearchManual = (List<dynamic>)((IDictionary<string, object>)data)["dataSearchManual"];
            var dataView = (List<dynamic>)((IDictionary<string, object>)data)["dataView"];
            var dataAddEdit = (List<dynamic>)((IDictionary<string, object>)data)["dataAddEdit"];
            var dataUpsertMapping = (List<dynamic>)((IDictionary<string, object>)data)["dataUpsertMapping"];
            var dataUpsertMappingDetail = (List<dynamic>)((IDictionary<string, object>)data)["dataUpsertMappingDetail"];
            var dataUpload = (List<dynamic>)((IDictionary<string, object>)data)["dataUpload"];
            var dataUploadMapping = (List<dynamic>)((IDictionary<string, object>)data)["dataUploadMapping"];
            var dataUploadMappingDetail = (List<dynamic>)((IDictionary<string, object>)data)["dataUploadMappingDetail"];
            var dataDelete = (List<dynamic>)((IDictionary<string, object>)data)["dataDelete"];
            var dataModal = (List<dynamic>)((IDictionary<string, object>)data)["dataModal"];
            var dataModalDetail = (List<dynamic>)((IDictionary<string, object>)data)["dataModalDetail"];
            var dataExport = (List<dynamic>)((IDictionary<string, object>)data)["dataExport"];
            var dataExportFilter = (List<dynamic>)((IDictionary<string, object>)data)["dataExportFilter"];
            var dataExportDetail = (List<dynamic>)((IDictionary<string, object>)data)["dataExportDetail"];

            if (dataSearchArea != null)
            {
                foreach (var item in dataSearchArea)
                {
                    if (isUpdate)
                    {
                        await connection.ExecuteAsync(@"
                        UPDATE SystemOperationSearchArea
                        SET ControlName = @ControlName, ControlType = @ControlType, ControlAction = @ControlAction, ControlColor = @ControlColor, ControlIcon = @ControlIcon, ControlParent = @ControlParent
                        WHERE Id = @Id", new
                        {
                            Id = item.Id,
                            ScreenCode = screenCode,
                            ControlCode = item.ControlCode,
                            ControlName = item.ControlName,
                            ControlType = item.ControlType,
                            ControlAction = item.ControlAction,
                            ControlColor = item.ControlColor,
                            ControlIcon = item.ControlIcon,
                            ControlParent = item.ControlParent
                        }, transaction);
                    }
                    else
                    {
                        await connection.ExecuteAsync(@"
                        INSERT INTO SystemOperationSearchArea
                        (ScreenId, ScreenCode, ControlCode, ControlName, ControlType, ControlAction, ControlColor, ControlIcon, ControlParent)
                        VALUES (@ScreenId, @ScreenCode, @ControlCode, @ControlName, @ControlType, @ControlAction, @ControlColor, @ControlIcon, @ControlParent)",
                            new
                            {
                                ScreenId = screenId,
                                ScreenCode = screenCode,
                                ControlCode = item.ControlCode,
                                ControlName = item.controlName,
                                ControlType = item.controlType,
                                ControlAction = item.controlAction,
                                ControlColor = item.controlColor,
                                ControlIcon = item.controlIcon,
                                ControlParent = item.controlParent
                            }, transaction);
                    }
                }
            }

            if (dataSearchManual != null)
            {
                foreach (var item in dataSearchManual)
                {
                    if (isUpdate)
                    {
                        await connection.ExecuteAsync(@"UPDATE SystemOperationSearchManual
                SET 
                    ColumnId = @ColumnId,
                    ColumnCode = @ColumnCode,
                    ColumnName = @ColumnName,
                    InputType = @InputType,
                    DefaultValue = @DefaultValue,
                    RowOrder = @RowOrder,
                    ColumnOrder = @ColumnOrder,
                    ForeignKeyTable = @ForeignKeyTable,
                    ForeignKeyCode = @ForeignKeyCode,
                    ForeignKeyName = @ForeignKeyName,
                    ForeignKeyCondition = @ForeignKeyCondition,
                    OnInput = @OnInput,
                    OnChange = @OnChange,
                    Hidden = @Hidden,
                    SelectCommand = @SelectCommand
                WHERE Id = @Id",
                            new
                            {
                                Id = item.Id,
                                ScreenCode = screenCode,
                                ColumnId = item.ColumnId,
                                ColumnCode = item.ColumnCode,
                                ColumnName = item.ColumnName,
                                InputType = item.InputType,
                                DefaultValue = item.DefaultValue,
                                RowOrder = item.RowOrder,
                                ColumnOrder = item.ColumnOrder,
                                ForeignKeyTable = item.ForeignKeyTable,
                                ForeignKeyCode = item.ForeignKeyCode,
                                ForeignKeyName = item.ForeignKeyName,
                                ForeignKeyCondition = item.ForeignKeyCondition,
                                OnInput = item.OnInput,
                                OnChange = item.OnChange,
                                Hidden = item.Hidden,
                                SelectCommand = item.SelectCommand
                            },
                            transaction);
                    }
                    else
                    {
                        await connection.ExecuteAsync(@"INSERT INTO SystemOperationSearchManual
                        (ScreenId, ScreenCode, ColumnId, ColumnCode, ColumnName, InputType, DefaultValue, RowOrder, ColumnOrder,
                        ForeignKeyTable, ForeignKeyCode, ForeignKeyName, ForeignKeyCondition, OnInput, OnChange, Hidden, SelectCommand)
                        VALUES (@ScreenId, @ScreenCode, @ColumnId, @ColumnCode, @ColumnName, @InputType, @DefaultValue, @RowOrder, @ColumnOrder,
                        @ForeignKeyTable, @ForeignKeyCode, @ForeignKeyName, @ForeignKeyCondition, @OnInput, @OnChange, @Hidden, @SelectCommand)",
                            new
                            {
                                ScreenId = screenId,
                                ScreenCode = screenCode,
                                ColumnId = item.columnId,
                                ColumnCode = item.ColumnCode,
                                ColumnName = item.columnName,
                                InputType = item.inputType,
                                DefaultValue = item.defaultValue,
                                RowOrder = Convert.ToInt32(item.rowOrder),
                                ColumnOrder = Convert.ToInt32(item.columnOrder),
                                ForeignKeyTable = item.foreignKeyTable,
                                ForeignKeyCode = item.foreignKeyCode,
                                ForeignKeyName = item.foreignKeyName,
                                ForeignKeyCondition = item.foreignKeyCondition,
                                OnInput = item.onInput,
                                OnChange = item.onChange,
                                Hidden = item.hidden,
                                SelectCommand = item.selectCommand
                            }, transaction);
                    }
                }
            }

            // Lưu dữ liệu vào bảng SystemOperationView 
            if (dataView != null)
            {
                foreach (var item in dataView)
                {
                    if (isUpdate)
                    {
                        await connection.ExecuteAsync(@"
                UPDATE SystemOperationView
                SET ColumnCode = @ColumnCode,
                    ColumnName = @ColumnName,
                    InputType = @InputType,
                    ColumnOrder = @ColumnOrder,
                    Style = @Style,
                    SearchVisible = @SearchVisible,
                    Hidden = @Hidden,
                    Width = @Width,
                    ForeignKeyTable = @ForeignKeyTable,
                    ForeignKeyCode = @ForeignKeyCode,
                    ForeignKeyName = @ForeignKeyName,
                    ForeignKeyDictionary = @ForeignKeyDictionary
                WHERE Id = @Id",
                            new
                            {
                                Id = item.Id,
                                ColumnCode = item.ColumnCode,
                                ColumnName = item.ColumnName,
                                InputType = item.InputType,
                                ColumnOrder = item.ColumnOrder,
                                Style = item.Style,
                                SearchVisible = item.SearchVisible,
                                Hidden = item.Hidden,
                                Width = item.Width,
                                ForeignKeyTable = item.ForeignKeyTable,
                                ForeignKeyCode = item.ForeignKeyCode,
                                ForeignKeyName = item.ForeignKeyName,
                                ForeignKeyDictionary = item.ForeignKeyDictionary
                            },
                            transaction);
                    }
                    else
                    {
                        await connection.ExecuteAsync(@"
                INSERT INTO SystemOperationView 
                (ScreenId, ScreenCode, ColumnCode, ColumnName, InputType, Style, SearchVisible, Hidden, Width, 
                 ForeignKeyTable, ForeignKeyCode, ForeignKeyName, ForeignKeyDictionary, ColumnOrder)
                VALUES (@ScreenId, @ScreenCode, @ColumnCode, @ColumnName, @InputType, @Style, 
                        @SearchVisible, @Hidden, @Width, @ForeignKeyTable, @ForeignKeyCode, 
                        @ForeignKeyName, @ForeignKeyDictionary, @ColumnOrder)",
                            new
                            {
                                ScreenId = screenId,
                                ScreenCode = screenCode,
                                ColumnCode = item.ColumnCode,
                                ColumnName = item.columnName,
                                InputType = item.inputType,
                                ColumnOrder = item.columnOrder,
                                Style = item.style,
                                SearchVisible = item.searchVisible,
                                Hidden = item.hidden,
                                Width = item.width,
                                ForeignKeyTable = item.foreignKeyTable,
                                ForeignKeyCode = item.foreignKeyCode,
                                ForeignKeyName = item.foreignKeyName,
                                ForeignKeyDictionary = item.foreignKeyDictionary
                            },
                            transaction);
                    }
                }
            }

            if (dataAddEdit != null)
            {
                foreach (var item in dataAddEdit)
                {
                    if (isUpdate)
                    {
                        await connection.ExecuteAsync(@"
                UPDATE SystemOperationUpsert
                SET TableName = @TableName, ModalAdd = @ModalAdd, ModalEdit = @ModalEdit, ColumnCode = @ColumnCode,
                    ColumnName = @ColumnName, UniqueKey = @UniqueKey, InputType = @InputType, DataType = @DataType,
                    ColumnLimit = @ColumnLimit, AllowNull = @AllowNull, DefaultValue = @DefaultValue,
                    ReadOnly = @ReadOnly, Hidden = @Hidden, RowOrder = @RowOrder, ColumnOrder = @ColumnOrder,
                    Formula = @Formula, OnInput = @OnInput, OnChange = @OnChange, TabIndex = @TabIndex,
                    RowSpan = @RowSpan, ColumnSpan = @ColumnSpan, SelectCommand = @SelectCommand, UpdateAction = @UpdateAction,
                    ForeignKeyTable = @ForeignKeyTable, ForeignKeyId = @ForeignKeyId, ForeignKeyCode = @ForeignKeyCode,
                    ForeignKeyName = @ForeignKeyName, ForeignKeyCodition = @ForeignKeyCodition, ForeignKeyDictionary = @ForeignKeyDictionary
                 WHERE Id = @Id",
                            new
                            {
                                Id = item.Id,
                                ScreenCode = screenCode,
                                TableName = item.TableName, ModalAdd = item.ModalAdd, ModalEdit = item.ModalEdit,
                                ColumnCode = item.ColumnCode, ColumnName = item.ColumnName, UniqueKey = item.UniqueKey,
                                InputType = item.InputType, DataType = item.DataType, ColumnLimit = item.ColumnLimit,
                                AllowNull = item.AllowNull, DefaultValue = item.DefaultValue, ReadOnly = item.ReadOnly,
                                Hidden = item.Hidden,
                                RowOrder = Convert.ToInt32(item.RowOrder),
                                ColumnOrder = Convert.ToInt32(item.ColumnOrder),
                                Formula = item.Formula, OnInput = item.OnInput, OnChange = item.OnChange,
                                TabIndex = Convert.ToInt32(item.TabIndex),
                                RowSpan = Convert.ToInt32(item.RowSpan), ColumnSpan = Convert.ToInt32(item.ColumnSpan),
                                SelectCommand = item.SelectCommand, UpdateAction = item.UpdateAction,
                                ForeignKeyTable = item.ForeignKeyTable, ForeignKeyId = item.ForeignKeyId,
                                ForeignKeyCode = item.ForeignKeyCode, ForeignKeyName = item.ForeignKeyName,
                                ForeignKeyCodition = item.ForeignKeyCodition,
                                ForeignKeyDictionary = item.ForeignKeyDictionary
                            },
                            transaction
                        );
                    }
                    else
                    {
                        await connection.ExecuteAsync(@"
                        INSERT INTO SystemOperationUpsert(
                            ScreenId, ScreenCode, TableName, ModalAdd, ModalEdit, ColumnCode, ColumnName, UniqueKey,
                            InputType, DataType, ColumnLimit, AllowNull, DefaultValue, ReadOnly, Hidden, RowOrder,
                            ColumnOrder,
                            Formula, OnInput, OnChange, TabIndex, RowSpan, ColumnSpan, SelectCommand, UpdateAction,
                            ForeignKeyTable, ForeignKeyId, ForeignKeyCode, ForeignKeyName, ForeignKeyCodition,
                            ForeignKeyDictionary)
                        VALUES(
                            @ScreenId, @ScreenCode, @TableName, @ModalAdd, @ModalEdit, @ColumnCode, @ColumnName,
                            @UniqueKey,
                            @InputType, @DataType, @ColumnLimit, @AllowNull, @DefaultValue, @ReadOnly, @Hidden,
                            @RowOrder, @ColumnOrder,
                            @Formula, @OnInput, @OnChange, @TabIndex, @RowSpan, @ColumnSpan, @SelectCommand,
                            @UpdateAction,
                            @ForeignKeyTable, @ForeignKeyId, @ForeignKeyCode, @ForeignKeyName, @ForeignKeyCodition,
                            @ForeignKeyDictionary)",
                            new
                            {
                                ScreenId = screenId,
                                ScreenCode = screenCode,
                                TableName = item.tableName,
                                ModalAdd = item.modalAdd,
                                ModalEdit = item.modalEdit,
                                ColumnCode = item.ColumnCode,
                                ColumnName = item.columnName,
                                UniqueKey = item.uniqueKey,
                                InputType = item.inputType,
                                DataType = item.dataType,
                                ColumnLimit = item.columnLimit,
                                AllowNull = item.allowNull,
                                DefaultValue = item.defaultValue,
                                ReadOnly = item.readOnly,
                                Hidden = item.hidden,
                                RowOrder = Convert.ToInt32(item.rowOrder),
                                ColumnOrder = Convert.ToInt32(item.columnOrder),
                                Formula = item.formula,
                                OnInput = item.onInput,
                                OnChange = item.onChange,
                                TabIndex = Convert.ToInt32(item.tabIndex),
                                RowSpan = Convert.ToInt32(item.rowSpan),
                                ColumnSpan = Convert.ToInt32(item.columnSpan),
                                SelectCommand = item.selectCommand,
                                UpdateAction = item.updateAction,
                                ForeignKeyTable = item.foreignKeyTable,
                                ForeignKeyId = item.foreignKeyId,
                                ForeignKeyCode = item.foreignKeyCode,
                                ForeignKeyName = item.foreignKeyName,
                                ForeignKeyCodition = item.foreignKeyCodition,
                                ForeignKeyDictionary = item.foreignKeyDictionary
                            }, transaction);
                    }
                }
            }

            // Lưu dữ liệu vào bảng SystemOperationUpsertMapping
            if (dataUpsertMapping != null)
            {
                foreach (var item in dataUpsertMapping)
                {
                    if (isUpdate)
                    {
                        await connection.ExecuteAsync(@"
                UPDATE SystemOperationUpsertMapping
                SET 
                    TableMapping = @TableMapping,
                    InsertAction = @InsertAction,
                    UpdateAction = @UpdateAction,
                    MappingType = @MappingType,
                    ConditionMapping = @ConditionMapping,
                    TableData = @TableData,
                    ConditionData = @ConditionData,
                    QueryData = @QueryData,
                    ListKeyMapping = @ListKeyMapping
                WHERE Id = @Id",
                            new
                            {
                                Id = item.Id,
                                TableMapping = item.TableMapping,
                                InsertAction = item.InsertAction,
                                UpdateAction = item.UpdateAction,
                                MappingType = item.MappingType,
                                ConditionMapping = item.ConditionMapping,
                                TableData = item.TableData,
                                ConditionData = item.ConditionData,
                                QueryData = item.QueryData,
                                ListKeyMapping = item.ListKeyMapping
                            },
                            transaction);
                    }
                    else
                    {
                        await connection.ExecuteAsync(@"
                INSERT INTO SystemOperationUpsertMapping 
                (ScreenId, ScreenCode, TableMapping, InsertAction, UpdateAction, MappingType, ConditionMapping, TableData, ConditionData, QueryData, ListKeyMapping)
                VALUES 
                (@ScreenId, @ScreenCode, @TableMapping, @InsertAction, @UpdateAction, @MappingType, @ConditionMapping, @TableData, @ConditionData, @QueryData, @ListKeyMapping)",
                            new
                            {
                                ScreenId = screenId,
                                ScreenCode = screenCode,
                                TableMapping = item.tableMapping,
                                InsertAction = item.insertAction,
                                UpdateAction = item.updateAction,
                                MappingType = item.mappingType,
                                ConditionMapping = item.conditionMapping,
                                TableData = item.tableData,
                                ConditionData = item.conditionData,
                                QueryData = item.queryData,
                                ListKeyMapping = item.listKeyMapping
                            }, transaction);
                    }
                }
            }

            // Lưu dữ liệu vào bảng SystemOperationUpsertMappingDetail
            if (dataUpsertMappingDetail != null)
            {
                foreach (var item in dataUpsertMappingDetail)
                {
                    if (isUpdate)
                    {
                        await connection.ExecuteAsync(@"
                UPDATE SystemOperationUpsertMappingItem
                SET 
                    TableMapping = @TableMapping,
                    ColumnUpsert = @ColumnUpsert,
                    InputType = @InputType,
                    ColumnMapping = @ColumnMapping,
                    MappingTypeException = @MappingTypeException,
                    Formula = @Formula,
                    DefaultValue = @DefaultValue,
                    KeyMapping = @KeyMapping
                WHERE Id = @Id",
                            new
                            {
                                Id = item.Id,
                                TableMapping = item.TableMapping,
                                ColumnUpsert = item.ColumnUpsert,
                                InputType = item.InputType,
                                ColumnMapping = item.ColumnMapping,
                                MappingTypeException = item.MappingTypeException,
                                Formula = item.Formula,
                                DefaultValue = item.DefaultValue,
                                KeyMapping = item.KeyMapping
                            },
                            transaction);
                    }
                    else
                    {
                        await connection.ExecuteAsync(@"
                INSERT INTO SystemOperationUpsertMappingItem 
                (ScreenId, ScreenCode, TableMapping, ColumnUpsert, InputType, ColumnMapping, MappingTypeException, Formula, DefaultValue, KeyMapping)
                VALUES 
                (@ScreenId, @ScreenCode, @TableMapping, @ColumnUpsert, @InputType, @ColumnMapping, @MappingTypeException, @Formula, @DefaultValue, @KeyMapping)",
                            new
                            {
                                ScreenId = screenId,
                                ScreenCode = screenCode,
                                TableMapping = item.tableMapping,
                                ColumnUpsert = item.columnUpsert,
                                InputType = item.inputType,
                                ColumnMapping = item.columnMapping,
                                MappingTypeException = item.mappingTypeException,
                                Formula = item.formula,
                                DefaultValue = item.defaultValue,
                                KeyMapping = item.keyMapping
                            },
                            transaction);
                    }
                }
            }

            // Lưu dữ liệu vào bảng SystemOperationUpload
            if (dataUpload != null)
            {
                foreach (var item in dataUpload)
                {
                    if (isUpdate)
                    {
                        await connection.ExecuteAsync(@"
                UPDATE SystemOperationUpload
                SET 
                    ColumnCode = @ColumnCode,
                    ColumnHeader = @ColumnHeader,
                    UniqueKey = @UniqueKey,
                    ColumnType = @ColumnType,
                    DataType = @DataType,
                    CellAddress = @CellAddress,
                    AllowNull = @AllowNull,
                    UpdateAction = @UpdateAction,
                    ForeignKeyTable = @ForeignKeyTable,
                    ForeignKeyId = @ForeignKeyId,
                    ForeignKeyCode = @ForeignKeyCode,
                    ForeignKeyDictionary = @ForeignKeyDictionary
                WHERE Id = @Id",
                            new
                            {
                                Id = item.Id,
                                ColumnCode = item.ColumnCode,
                                ColumnHeader = item.ColumnHeader,
                                UniqueKey = item.UniqueKey,
                                ColumnType = item.ColumnType,
                                DataType = item.DataType,
                                CellAddress = item.CellAddress,
                                AllowNull = item.AllowNull,
                                UpdateAction = item.UpdateAction,
                                ForeignKeyTable = item.ForeignKeyTable,
                                ForeignKeyId = item.ForeignKeyId,
                                ForeignKeyCode = item.ForeignKeyCode,
                                ForeignKeyDictionary = item.ForeignKeyDictionary
                            },
                            transaction);
                    }
                    else
                    {
                        await connection.ExecuteAsync(@"
                INSERT INTO SystemOperationUpload 
                (ScreenId, ScreenCode, ColumnCode, ColumnHeader, UniqueKey, ColumnType, DataType, CellAddress, AllowNull, UpdateAction, ForeignKeyTable, ForeignKeyId, ForeignKeyCode, ForeignKeyDictionary)
                VALUES 
                (@ScreenId, @ScreenCode, @ColumnCode, @ColumnHeader, @UniqueKey, @ColumnType, @DataType, @CellAddress, @AllowNull, @UpdateAction, @ForeignKeyTable, @ForeignKeyId, @ForeignKeyCode, @ForeignKeyDictionary)",
                            new
                            {
                                ScreenId = screenId,
                                ScreenCode = screenCode,
                                ColumnCode = item.columnCode,
                                ColumnHeader = item.columnHeader,
                                UniqueKey = item.uniqueKey,
                                ColumnType = item.columnType,
                                DataType = item.dataType,
                                CellAddress = item.cellAddress,
                                AllowNull = item.allowNull,
                                UpdateAction = item.updateAction,
                                ForeignKeyTable = item.foreignKeyTable,
                                ForeignKeyId = item.foreignKeyId,
                                ForeignKeyCode = item.foreignKeyCode,
                                ForeignKeyDictionary = item.foreignKeyDictionary
                            },
                            transaction);
                    }
                }
            }

            // Lưu dữ liệu vào bảng SystemOperationUploadMapping
            if (dataUploadMapping != null)
            {
                foreach (var item in dataUploadMapping)
                {
                    if (isUpdate)
                    {
                        await connection.ExecuteAsync(@"
                UPDATE SystemOperationUploadMapping
                SET 
                    TableMapping = @TableMapping,
                    InsertAction = @InsertAction,
                    UpdateAction = @UpdateAction,
                    MappingType = @MappingType,
                    ConditionMapping = @ConditionMapping,
                    ListKeyMapping = @ListKeyMapping
                WHERE Id = @Id",
                            new
                            {
                                Id = item.Id,
                                TableMapping = item.TableMapping,
                                InsertAction = item.InsertAction,
                                UpdateAction = item.UpdateAction,
                                MappingType = item.MappingType,
                                ConditionMapping = item.ConditionMapping,
                                ListKeyMapping = item.ListKeyMapping
                            },
                            transaction);
                    }
                    else
                    {
                        await connection.ExecuteAsync(@"
                INSERT INTO SystemOperationUploadMapping
                (ScreenId, ScreenCode, TableMapping, InsertAction, UpdateAction, MappingType, ConditionMapping, ListKeyMapping)
                VALUES 
                (@ScreenId, @ScreenCode, @TableMapping, @InsertAction, @UpdateAction, @MappingType, @ConditionMapping, @ListKeyMapping)",
                            new
                            {
                                ScreenId = screenId,
                                ScreenCode = screenCode,
                                TableMapping = item.tableMapping,
                                InsertAction = item.insertAction,
                                UpdateAction = item.updateAction,
                                MappingType = item.mappingType,
                                ConditionMapping = item.conditionMapping,
                                ListKeyMapping = item.listKeyMapping
                            },
                            transaction);
                    }
                }
            }

            // Lưu dữ liệu vào bảng SystemOperationUploadMappingDetail
            if (dataUploadMappingDetail != null)
            {
                foreach (var item in dataUploadMappingDetail)
                {
                    if (isUpdate)
                    {
                        await connection.ExecuteAsync(@"
                UPDATE SystemOperationUploadMappingItem
                SET 
                    TableMapping = @TableMapping,
                    ColumnUpload = @ColumnUpload,
                    InputType = @InputType,
                    ColumnMapping = @ColumnMapping,
                    MappingTypeException = @MappingTypeException,
                    Formula = @Formula,
                    DefaultValue = @DefaultValue
                WHERE Id = @Id",
                            new
                            {
                                Id = item.Id,
                                TableMapping = item.TableMapping,
                                ColumnUpload = item.ColumnUpload,
                                InputType = item.InputType,
                                ColumnMapping = item.ColumnMapping,
                                MappingTypeException = item.MappingTypeException,
                                Formula = item.Formula,
                                DefaultValue = item.DefaultValue
                            },
                            transaction);
                    }
                    else
                    {
                        await connection.ExecuteAsync(@"
                INSERT INTO SystemOperationUploadMappingItem
                (ScreenId, ScreenCode, TableMapping, ColumnUpload, InputType, ColumnMapping, MappingTypeException, Formula, DefaultValue)
                VALUES 
                (@ScreenId, @ScreenCode, @TableMapping, @ColumnUpload, @InputType, @ColumnMapping, @MappingTypeException, @Formula, @DefaultValue)",
                            new
                            {
                                ScreenId = screenId,
                                ScreenCode = screenCode,
                                TableMapping = item.tableMapping,
                                ColumnUpload = item.columnUpload,
                                InputType = item.inputType,
                                ColumnMapping = item.columnMapping,
                                MappingTypeException = item.mappingTypeException,
                                Formula = item.formula,
                                DefaultValue = item.defaultValue
                            },
                            transaction);
                    }
                }
            }

            // Lưu dữ liệu vào bảng SystemOperationDelete
            if (dataDelete != null)
            {
                foreach (var item in dataDelete)
                {
                    if (isUpdate)
                    {
                        await connection.ExecuteAsync(@"
                UPDATE SystemOperationDelete
                SET 
                    TableName = @TableName,
                    TableType = @TableType,
                    Condition = @Condition,
                    MessageException = @MessageException,
                    MessageParams = @MessageParams
                WHERE Id = @Id",
                            new
                            {
                                Id = item.Id,
                                TableName = item.TableName,
                                TableType = item.TableType,
                                Condition = item.Condition,
                                MessageException = item.MessageException,
                                MessageParams = item.MessageParams
                            },
                            transaction);
                    }
                    else
                    {
                        await connection.ExecuteAsync(@"
                INSERT INTO SystemOperationDelete
                (ScreenId, ScreenCode, TableName, TableType, Condition, MessageException, MessageParams)
                VALUES 
                (@ScreenId, @ScreenCode, @TableName, @TableType, @Condition, @MessageException, @MessageParams)",
                            new
                            {
                                ScreenId = screenId,
                                ScreenCode = screenCode,
                                TableName = item.tableName,
                                TableType = item.tableType,
                                Condition = item.condition,
                                MessageException = item.messageException,
                                MessageParams = item.messageParams
                            },
                            transaction);
                    }
                }
            }

            if (dataModal != null)
            {
                foreach (var item in dataModal)
                {
                    if (isUpdate)
                    {
                        await connection.ExecuteAsync(@"
                UPDATE SystemOperationModal
                SET 
                    ModalId = @ModalId,
                    ModalName = @ModalName,
                    SelectCommand = @SelectCommand
                WHERE Id = @Id",
                            new
                            {
                                Id = item.Id,
                                ModalId = item.ModalId,
                                ModalName = item.ModalName,
                                SelectCommand = item.SelectCommand
                            },
                            transaction);
                    }
                    else
                    {
                        await connection.ExecuteAsync(@"
                INSERT INTO SystemOperationModal
                (ScreenId, ScreenCode, ModalId, ModalName, SelectCommand)
                VALUES
                 (@ScreenId, @ScreenCode, @ModalId, @ModalName, @SelectCommand)",
                            new
                            {
                                ScreenId = screenId,
                                ScreenCode = screenCode,
                                ModalId = item.modalId,
                                ModalName = item.modalName,
                                SelectCommand = item.selectCommand
                            },
                            transaction);
                    }
                }
            }

            if (dataModalDetail != null)
            {
                foreach (var item in dataModalDetail)
                {
                    var dict = (IDictionary<string, object>)item;
                    var modalIdValue = dict.ContainsKey("ModalId") ? dict["ModalId"] : dict["modalId"];

                    var operationModalId = await connection.ExecuteScalarAsync<Guid?>(
                        @" SELECT Id FROM SystemOperationModal WHERE ModalId = @ModalId",
                        new { ModalId = modalIdValue }, transaction);
                    if (operationModalId == null)
                    {
                        throw new Exception($"Không tìm thấy OperationModalId cho ModalId = {modalIdValue}");
                    }

                    if (isUpdate)
                    {
                        await connection.ExecuteAsync(@" UPDATE SystemOperationModalDetail
                SET 
                    OperationModalId = @OperationModalId,
                    ScreenCode = @ScreenCode,
                    ModalId = @ModalId,
                    ControlId = @ControlId,
                    ColumnCode = @ColumnCode,
                    ControlName = @ControlName,
                    InputType = @InputType,
                    RowOrder = @RowOrder,
                    ColumnOrder = @ColumnOrder,
                    RowSpan = @RowSpan,
                    ColumnSpan = @ColumnSpan
                WHERE Id = @Id",
                            new
                            {
                                Id = item.Id,
                                OperationModalId = operationModalId,
                                ScreenCode = screenCode,
                                ModalId = item.ModalId,
                                ControlId = item.ControlId,
                                ColumnCode = item.ColumnCode,
                                ControlName = item.ControlName,
                                InputType = item.InputType,
                                RowOrder = Convert.ToInt32(item.RowOrder),
                                ColumnOrder = Convert.ToInt32(item.ColumnOrder),
                                RowSpan = Convert.ToInt32(item.RowSpan),
                                ColumnSpan = Convert.ToInt32(item.ColumnSpan)
                            },
                            transaction);
                    }
                    else
                    {
                        await connection.ExecuteAsync(@"
                INSERT INTO SystemOperationModalDetail
                (OperationModalId, ScreenCode, ModalId, ControlId, ColumnCode, ControlName, InputType, RowOrder, ColumnOrder, RowSpan, ColumnSpan)
                VALUES
                (@OperationModalId, @ScreenCode, @ModalId, @ControlId, @ColumnCode, @ControlName, @InputType, @RowOrder, @ColumnOrder, @RowSpan, @ColumnSpan)",
                            new
                            {
                                OperationModalId = operationModalId,
                                ScreenCode = screenCode,
                                ModalId = item.modalId,
                                ControlId = item.controlId,
                                ColumnCode = item.columnCode,
                                ControlName = item.controlName,
                                InputType = item.inputType,
                                RowOrder = Convert.ToInt32(item.rowOrder),
                                ColumnOrder = Convert.ToInt32(item.columnOrder),
                                RowSpan = Convert.ToInt32(item.rowSpan),
                                ColumnSpan = Convert.ToInt32(item.columnSpan)
                            },
                            transaction);
                    }
                }
            }

            if (dataExport != null)
            {
                foreach (var item in dataExport)
                {
                    if (isUpdate)
                    {
                        await connection.ExecuteAsync(@"
                UPDATE SystemOperationExport
                SET 
                    ScreenId = @ScreenId,
                    ScreenCode = @ScreenCode,
                    ExportName = @ExportName,
                    SelectCommand = @SelectCommand,
                    RowHeaderIndex = @RowHeaderIndex
                WHERE Id = @Id",
                            new
                            {
                                Id = item.Id,
                                ScreenId = screenId,
                                ScreenCode = screenCode,
                                ExportName = item.ExportName,
                                SelectCommand = item.SelectCommand,
                                RowHeaderIndex = Convert.ToInt32(item.RowHeaderIndex)
                            },
                            transaction);
                    }
                    else
                    {
                        await connection.ExecuteAsync(@"
                INSERT INTO SystemOperationExport
                ( ScreenId, ScreenCode, ExportName, SelectCommand, RowHeaderIndex)
                VALUES
                (@ScreenId, @ScreenCode, @ExportName, @SelectCommand, @RowHeaderIndex)",
                            new
                            {
                                ScreenId = screenId,
                                ScreenCode = screenCode,
                                ExportName = item.exportName,
                                SelectCommand = item.selectCommand,
                                RowHeaderIndex = Convert.ToInt32(item.rowHeaderIndex)
                            },
                            transaction);
                    }
                }
            }

            if (dataExportFilter != null)
            {
                foreach (var item in dataExportFilter)
                {
                    var dict = (IDictionary<string, object>)item;
                    var exportNameValue = dict.ContainsKey("ExportName") ? dict["ExportName"] : dict["exportName"];

                    var operationExportName = await connection.ExecuteScalarAsync<Guid?>(
                        @" SELECT Id FROM SystemOperationExport WHERE ExportName = @ExportName",
                        new { ExportName = exportNameValue }, transaction);
                    if (operationExportName == null)
                    {
                        throw new Exception($"Không tìm thấy OperationModalId cho ModalId = {exportNameValue}");
                    }

                    if (isUpdate)
                    {
                        await connection.ExecuteAsync(@"
                UPDATE SystemOperationExportFilter
                SET 
                    OperationExportId = @OperationExportId,
                    ScreenCode = @ScreenCode,
                    ExportName = @ExportName,
                    ControlId = @ControlId,
                    ControlCode = @ControlCode,
                    ControlName = @ControlName,
                    InputType = @InputType,
                    DefaultValue = @DefaultValue,
                    RowOrder = @RowOrder,
                    ColumnOrder = @ColumnOrder,
                    SelectCommand = @SelectCommand,
                    OnInput = @OnInput,
                    OnChange = @OnChange
                WHERE Id = @Id",
                            new
                            {
                                Id = item.Id,
                                OperationExportId = operationExportName,
                                ScreenCode = screenCode,
                                ExportName = item.ExportName,
                                ControlId = item.ControlId,
                                ControlCode = item.ControlCode,
                                ControlName = item.ControlName,
                                InputType = item.InputType,
                                DefaultValue = item.DefaultValue,
                                RowOrder = Convert.ToInt32(item.RowOrder),
                                ColumnOrder = Convert.ToInt32(item.ColumnOrder),
                                SelectCommand = item.SelectCommand,
                                OnInput = item.OnInput,
                                OnChange = item.OnChange
                            },
                            transaction);
                    }
                    else
                    {
                        await connection.ExecuteAsync(@"
                INSERT INTO SystemOperationExportFilter
                ( OperationExportId, ScreenCode, ExportName,ControlId, ControlCode, ControlName, InputType, DefaultValue, RowOrder, ColumnOrder, SelectCommand, OnInput, OnChange)
                VALUES
                (@OperationExportId, @ScreenCode, @ExportName ,@ControlId, @ControlCode, @ControlName, @InputType, @DefaultValue, @RowOrder, @ColumnOrder, @SelectCommand, @OnInput, @OnChange)",
                            new
                            {
                                OperationExportId = operationExportName,
                                ScreenCode = screenCode,
                                ExportName = item.exportName,
                                ControlId = item.controlId,
                                ControlCode = item.controlCode,
                                ControlName = item.controlName,
                                InputType = item.inputType,
                                DefaultValue = item.defaultValue,
                                RowOrder = Convert.ToInt32(item.rowOrder),
                                ColumnOrder = Convert.ToInt32(item.columnOrder),
                                SelectCommand = item.selectCommand,
                                OnInput = item.onInput,
                                OnChange = item.onChange
                            },
                            transaction);
                    }
                }
            }

            if (dataExportDetail != null)
            {
                foreach (var item in dataExportDetail)
                {
                    var dict = (IDictionary<string, object>)item;
                    var exportNameValue = dict.ContainsKey("ExportName") ? dict["ExportName"] : dict["exportName"];

                    var operationExportName = await connection.ExecuteScalarAsync<Guid?>(
                        @" SELECT Id FROM SystemOperationExport WHERE ExportName = @ExportName",
                        new { ExportName = exportNameValue }, transaction);
                    if (operationExportName == null)
                    {
                        throw new Exception($"Không tìm thấy OperationModalId cho ModalId = {exportNameValue}");
                    }

                    if (isUpdate)
                    {
                        await connection.ExecuteAsync(@"
                UPDATE SystemOperationExportDetail
                SET 
                    ScreenCode = @ScreenCode,
                    OperationExportId = @OperationExportId,
                    ExportName = @ExportName,
                    ColumnCode = @ColumnCode,
                    ColumnHeader = @ColumnHeader,
                    ColumnType = @ColumnType,
                    DataType = @DataType,
                    CellAddress = @CellAddress,
                    AllowNull = @AllowNull
                WHERE Id = @Id",
                            new
                            {
                                Id = item.Id,
                                ScreenCode = screenCode,
                                OperationExportId = operationExportName,
                                ExportName = item.ExportName,
                                ColumnCode = item.ColumnCode,
                                ColumnHeader = item.ColumnHeader,
                                ColumnType = item.ColumnType,
                                DataType = item.DataType,
                                CellAddress = item.CellAddress,
                                AllowNull = item.AllowNull
                            },
                            transaction);
                    }
                    else
                    {
                        await connection.ExecuteAsync(@"
                INSERT INTO SystemOperationExportDetail
                (ScreenCode, OperationExportId, ExportName ,ColumnCode, ColumnHeader, ColumnType, DataType, CellAddress, AllowNull)
                VALUES
                ( @ScreenCode, @OperationExportId,  @ExportName , @ColumnCode, @ColumnHeader, @ColumnType, @DataType, @CellAddress, @AllowNull)",
                            new
                            {
                                ScreenCode = screenCode,
                                OperationExportId = operationExportName,
                                ExportName = item.exportName,
                                ColumnCode = item.columnCode,
                                ColumnHeader = item.columnHeader,
                                ColumnType = item.columnType,
                                DataType = item.dataType,
                                CellAddress = item.cellAddress,
                                AllowNull = item.allowNull
                            },
                            transaction);
                    }
                }
            }

            // Commit transaction
            await transaction.CommitAsync();
            return 0;
        }
        catch (Exception ex)
        {
            // Rollback transaction in case of error
            await transaction.RollbackAsync();
            // Log exception (optional)
            Console.WriteLine(ex.Message);
            return 1;
        }
    }

    public Task<string> DownloadTemplate(string uploadType)
    {
        byte[] excelBytes;
        var filename = "";
        switch (uploadType)
        {
            case SystemScreenType.SearchArea:
                filename = FilePaths.SearchArea;
                break;
            case SystemScreenType.View:
                filename = FilePaths.View;
                break;
            case SystemScreenType.Upsert:
                filename = FilePaths.Upsert;
                break;
            case SystemScreenType.Upload:
                filename = FilePaths.Upload;
                break;
            case SystemScreenType.Export:
                filename = FilePaths.Export;
                break;
            default:
                throw new ArgumentException($"Unsupported upload type: {uploadType}");
        }

        var templateFile = new FileInfo(filename);
        using (var templatePackage = new ExcelPackage(templateFile))
        {
            var worksheet = templatePackage.Workbook.Worksheets[0];

            excelBytes = templatePackage.GetAsByteArray();
        }

        var base64String = Convert.ToBase64String(excelBytes);
        return Task.FromResult(base64String);
    }

    public async Task<bool> UploadData(string base64String, string uploadType)
    {
        var errorList = "";
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        await connection.OpenAsync();
        await using var transaction = connection.BeginTransaction();
        var worksheet = new WorksheetHelper(base64String, WebApp.CULTURE_INFO);

        List<ExpandoObject> listData;
        var tableName = "";
        var rowHeaderIndex = 2;
        var columnMaps = new ColumnMapDto();
        if (uploadType == SystemScreenType.Upsert)
        {
            //Upsert
            tableName = "SystemOperationUpsert";

            columnMaps.AddColumn("Mã trường", "ColumnCode", DataType.String, false);
            columnMaps.AddColumn("Tên trường", "ColumnName", DataType.String, false);
            columnMaps.AddColumn("Loại nhập", "InputType", DataType.String, true);
            columnMaps.AddColumn("Kiểu dữ liệu", "DataType", DataType.String, true);
            columnMaps.AddColumn("Size giới hạn", "ColumnLimit", DataType.String, true);
            columnMaps.AddColumn("Null hay không null", "AllowNull", DataType.Interger, true);
            columnMaps.AddColumn("Giá trị mặc định", "DefaultValue", DataType.String, true);
            columnMaps.AddColumn("Chỉ đọc", "ReadOnly", DataType.Interger, true);
            columnMaps.AddColumn("Có cho upload hay không", "ColumnAllowUpload", DataType.String, true);
            columnMaps.AddColumn("Số vị trí dòng", "RowOrder", DataType.Interger, true);
            columnMaps.AddColumn("Số vị trí cột", "ColumnOrder", DataType.Interger, true);
            columnMaps.AddColumn("Bảng khóa ngoại", "ForeignKeyTable", DataType.String, true);
            columnMaps.AddColumn("Id khóa ngoại", "ForeignKeyId", DataType.Interger, true);
            columnMaps.AddColumn("Mã khóa ngoại", "ForeignKeyCode", DataType.String, true);
            columnMaps.AddColumn("Tên khóa ngoại", "ForeignKeyName", DataType.String, true);
            columnMaps.AddColumn("Điều kiện bảng phụ", "ForeignKeyCodition", DataType.String, true);
            columnMaps.AddColumn("Mã loại Dictionary", "ForeignKeyDictionary", DataType.String, true);
            columnMaps.AddColumn("Trường khóa của Bảng", "ColumnKeyOfTable", DataType.Interger, true);
            columnMaps.AddColumn("Trường công thức", "Formula", DataType.String, true);
            columnMaps.AddColumn("Tên hàm nhập", "OnInput", DataType.String, true);
            columnMaps.AddColumn("Tên hàm chọn", "OnChange", DataType.String, true);
            columnMaps.AddColumn("Cột trong miniTable", "ColumnOfMiniTable", DataType.Interger, true);
            columnMaps.AddColumn("Có cho chỉnh sửa hay không", "ColumnNotEdit", DataType.Interger, true);
            columnMaps.AddColumn("Ẩn hiện trường", "Hidden", DataType.Interger, true);
            columnMaps.AddColumn("Xử lý cập nhật", "UpdateAction", DataType.String, true);
        }
        else if (uploadType == SystemScreenType.View)
        {
            //View
            tableName = "SystemOperationView";

            columnMaps.AddColumn("Thứ tự cột", "ColumnOrder", DataType.Interger, false);
            columnMaps.AddColumn("Mã trường", "ColumnCode", DataType.String, false);
            columnMaps.AddColumn("Tên trường", "ColumnName", DataType.String, false);
            columnMaps.AddColumn("Căn text", "Style", DataType.String, true);
            columnMaps.AddColumn("Visible tìm kiếm", "SearchVisible", DataType.Interger, true);
            columnMaps.AddColumn("Ẩn trường", "Hidden", DataType.Interger, true);
            columnMaps.AddColumn("Size trường", "Width", DataType.String, true);
            columnMaps.AddColumn("Bảng khóa ngoại", "ForeignKeyTable", DataType.String, true);
            columnMaps.AddColumn("Mã khóa ngoại", "ForeignKeyCode", DataType.String, true);
            columnMaps.AddColumn("Tên khóa ngoại", "ForeignKeyName", DataType.String, true);
            columnMaps.AddColumn("Mã loại Dictionary", "ForeignKeyDictionary", DataType.String, true);
        }
        else if (uploadType == SystemScreenType.SearchArea)
        {
            //SearchArea
            tableName = "SystemOperationSearchArea";

            columnMaps.AddColumn("Mã button", "ControlCode", DataType.String, false);
            columnMaps.AddColumn("Tên button", "ControlName", DataType.String, false);
            columnMaps.AddColumn("Tên hàm xử lý", "ControlAction", DataType.String, true);
            columnMaps.AddColumn("Tên màu Button", "ControlColor", DataType.String, true);
            columnMaps.AddColumn("Mã HTML Icon", "ControlIcon", DataType.String, true);
            columnMaps.AddColumn("Mã trường cha", "ControlParent", DataType.String, true);
        }
        else if (uploadType == SystemScreenType.Upload)
        {
            //Upload
            tableName = "SystemOperationUploadExternColumn";

            columnMaps.AddColumn("Mã bảng dữ liệu", "TableName", DataType.String, false);
            columnMaps.AddColumn("Mã button", "ColumnCode", DataType.String, false);
            columnMaps.AddColumn("Tên trường excel", "HeaderExcel", DataType.String, true);
            columnMaps.AddColumn("Loại mapping", "MappingType", DataType.String, true);
            columnMaps.AddColumn("Cột công thức", "MappingCalculator", DataType.String, true);
            columnMaps.AddColumn("Dòng tiêu đề", "RowHeaderIndex", DataType.Interger, true);
        }
        else if (uploadType == SystemScreenType.Export)
        {
            //Export
            tableName = "SystemOperationUpsert";
            columnMaps.AddColumn("Mã bảng dữ liệu", "TableName", DataType.String, false);
            columnMaps.AddColumn("Mã button", "ColumnCode", DataType.String, false);
            columnMaps.AddColumn("Tên trường excel", "HeaderExcel", DataType.String, true);
            columnMaps.AddColumn("Loại mapping", "MappingType", DataType.String, true);
            columnMaps.AddColumn("Cột công thức", "MappingCalculator", DataType.String, true);
            columnMaps.AddColumn("Dòng tiêu đề", "RowHeaderIndex", DataType.Interger, true);
        }

        var excelResponse = ExcelHelper.GetDataFromExcel(base64String, WebApp.CULTURE_INFO, columnMaps, headerRowIndex: rowHeaderIndex);


        errorList += excelResponse.ErrorContent;
        listData = JsonConvert.DeserializeObject<List<ExpandoObject>>(JsonConvert.SerializeObject(excelResponse.ListData));

        var screenCode = worksheet.GetData("B1", DataType.String).String;
        var saveResult = await SaveDataAsync(connection, transaction, listData, tableName, columnMaps, screenCode);

        if (saveResult)
        {
            await transaction.CommitAsync();
            return true;
        }
        else
        {
            await transaction.RollbackAsync();
            return false;
        }
    }

    public async Task<bool> SaveDataAsync(SqlConnection connection, SqlTransaction transaction,
        List<ExpandoObject> listData, string tableName, ColumnMapDto columnMaps, string screenCode)
    {
        try
        {
            var insertCommand = new StringBuilder();
            var insertValues = new List<object>();

            foreach (var item in listData)
            {
                var columnNames = new List<string>();
                var valuePlaceholders = new List<string>();

                // Thêm ScreenCode vào danh sách cột cần chèn
                columnNames.Add("ScreenCode");
                valuePlaceholders.Add("@ScreenCode");
                insertValues.Add(screenCode);

                foreach (var columnMap in columnMaps.Columns)
                {
                    var dict = (IDictionary<string, object>)item;
                    dict.TryGetValue(columnMap.ColumnName, out var value);

                    columnNames.Add(columnMap.ColumnName);
                    valuePlaceholders.Add($"@{columnMap.ColumnName}");
                    insertValues.Add(value);
                }

                insertCommand.AppendLine(
                    $"INSERT INTO {tableName} ({string.Join(", ", columnNames)}) VALUES ({string.Join(", ", valuePlaceholders)})");
            }

            // Sử dụng Dapper hoặc SqlCommand để thực thi câu lệnh SQL
            await connection.ExecuteAsync(insertCommand.ToString(), insertValues.ToArray(), transaction);

            return true;
        }
        catch (Exception ex)
        {
            // Ghi log lỗi hoặc xử lý ngoại lệ
            throw new Exception("Lỗi khi lưu dữ liệu: " + ex.Message);
        }
    }

    public async Task<SystemScreenDetailModel> GetSystemScreenConfigAsync(string screenCode)
    {
        using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        var result = new SystemScreenDetailModel
        {
            ScreenCode = screenCode,
            ScreenName = "",
            DataSystemScreen =
                await connection.QuerySingleOrDefaultAsync("SELECT * FROM SystemScreen WHERE ScreenCode = @screenCode",
                    new { screenCode }),
            DataSearchArea =
                await connection.QueryAsync("SELECT * FROM SystemOperationSearchArea WHERE ScreenCode = @screenCode",
                    new { screenCode }),
            DataSearchManual =
                await connection.QueryAsync("SELECT * FROM SystemOperationSearchManual WHERE ScreenCode = @screenCode",
                    new { screenCode }),
            DataView = await connection.QueryAsync("SELECT * FROM SystemOperationView WHERE ScreenCode = @screenCode",
                new { screenCode }),
            DataAddEdit =
                await connection.QueryAsync("SELECT * FROM SystemOperationUpsert WHERE ScreenCode = @screenCode",
                    new { screenCode }),
            DataUpsertMapping = await connection.QueryAsync(
                "SELECT * FROM SystemOperationUpsertMapping WHERE ScreenCode = @screenCode",
                new { screenCode }),
            DataUpsertMappingDetail = await connection.QueryAsync(
                "SELECT * FROM SystemOperationUpsertMappingItem WHERE ScreenCode = @screenCode",
                new { screenCode }),
            DataUpload = await connection.QueryAsync(
                "SELECT * FROM SystemOperationUpload WHERE ScreenCode = @screenCode", new { screenCode }),
            DataUploadMapping = await connection.QueryAsync(
                "SELECT * FROM SystemOperationUploadMapping WHERE ScreenCode = @screenCode",
                new { screenCode }),
            DataUploadMappingDetail = await connection.QueryAsync(
                "SELECT * FROM SystemOperationUploadMappingItem WHERE ScreenCode = @screenCode",
                new { screenCode }),
            DataDelete =
                await connection.QueryAsync("SELECT * FROM SystemOperationDelete WHERE ScreenCode = @screenCode",
                    new { screenCode }),
            DataModal = await connection.QueryAsync(
                "SELECT * FROM SystemOperationModal WHERE ScreenCode = @screenCode",
                new { screenCode }),
            DataModalDetail = await connection.QueryAsync(
                "SELECT * FROM SystemOperationModalDetail WHERE ScreenCode = @screenCode",
                new { screenCode }),
            DataExport = await connection.QueryAsync(
                "SELECT * FROM SystemOperationExport WHERE ScreenCode = @screenCode",
                new { screenCode }),
            DataExportFilter = await connection.QueryAsync(
                "SELECT * FROM SystemOperationExportFilter WHERE ScreenCode = @screenCode",
                new { screenCode }),
            DataExportDetail = await connection.QueryAsync(
                "SELECT * FROM SystemOperationExportDetail WHERE ScreenCode = @screenCode",
                new { screenCode }),
        };
        return result;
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

}