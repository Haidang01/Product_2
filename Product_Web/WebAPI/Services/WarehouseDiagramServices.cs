using System;
using Dapper;
using Libs.Constants;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.DataAccess;

namespace WebAPI.Services;

public class WarehouseDiagramServices : BaseServices
{
    private readonly ApplicationDbContext _dbContext;
    private readonly CommonServices _commonServices;

    public WarehouseDiagramServices(IHttpContextAccessor accessor, ApplicationDbContext dbContext,
        IConfiguration config, CommonServices commonServices) : base(accessor, config)
    {
        _dbContext = dbContext;
        _commonServices = commonServices;
    }

    public async Task<object> GetDiagram(string warehouseCode)
    {
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        await connection.OpenAsync();

        // Nếu không truyền mã kho -> lấy tất cả
        string whereClause = string.IsNullOrEmpty(warehouseCode)
            ? ""
            : "WHERE MasterWorkCenter.WorkCenterCode = @WarehouseCode";

        string today = DateTime.Now.ToString("yyyyMMdd");

        string sql = $@"
        SELECT 
    MasterWorkCenter.WorkCenterCode AS WarehouseCode,
    MasterLocation.LocationCode,
    MasterWorkCenter.WorkCenterName AS WarehouseName,
    ISNULL(SUM(StockReport.QuantityLast), 0) AS QuantityPallet
FROM MasterLocation
INNER JOIN MasterWorkCenter
    ON MasterLocation.WarehouseId = MasterWorkCenter.Id
LEFT JOIN dbo.fnStockReport(NULL, NULL, @StartDate, @EndDate) AS StockReport
    ON MasterWorkCenter.WorkCenterCode = StockReport.WarehouseCode
    AND MasterLocation.LocationCode = StockReport.LocationCode
{whereClause}
GROUP BY 
    MasterWorkCenter.WorkCenterCode,
    MasterLocation.LocationCode,
    MasterWorkCenter.WorkCenterName
ORDER BY 
    MasterWorkCenter.WorkCenterCode,
    MasterLocation.LocationCode;

    ";

        var rawData = await connection.QueryAsync(sql, new
        {
            WarehouseCode = warehouseCode,
            StartDate = today,
            EndDate = today
        });

        var result = rawData.Select(r => new
        {
            id = $"{r.LocationCode}",
            warehouse = r.WarehouseCode,
            warehouseName = r.WarehouseName,
            status = ConvertStatus(Convert.ToInt32(r.QuantityPallet))
        }).ToList<dynamic>();

        return new
        {
            diagrams = result,
            warehouses = await _commonServices.GetMasterWorkCenterCombobox(
                _dbContext,
                WebApi.WorkCenterGroup.Warehouse
            )
        };
    }

    private string ConvertStatus(int quantityPallet)
    {
        if (quantityPallet == 0)
            return nameof(SlotStatus.EMPTY);
        if (quantityPallet == 1)
            return nameof(SlotStatus.ONE);
        return nameof(SlotStatus.FULL);
    }


    public enum SlotStatus
    {
        EMPTY, // Chưa có hàng
        ONE, // Đang có hàng (1 pallet)
        FULL // Đã đầy (2 pallet trở lên)
    }

    public async Task<object> GetDetail(string locationCode, string warehouse)
    {
        await using var connection = new SqlConnection(WebApp.CONNECTION_STRING);
        await connection.OpenAsync();

        string today = DateTime.Now.ToString("yyyyMMdd");

        string sql = @"
        SELECT 
            StockReport.ProductCode,
            MasterItem.ProductName,
            MasterItem.Unit,
            MasterWorkCenter.WorkCenterName,
            MasterLocation.LocationName,
            StockReport.WarehouseCode,
            StockReport.LocationCode,
            StockReport.QuantityFirst,
            StockReport.QuantityIn,
            StockReport.QuantityOut,
            StockReport.QuantityNg,
            StockReport.QuantityLast
        FROM dbo.fnStockReport(
            @WarehouseCode, NULL, @StartDate, @EndDate
        ) AS StockReport
        LEFT JOIN MasterItem 
            ON MasterItem.ProductCode = StockReport.ProductCode
        LEFT JOIN MasterWorkCenter 
            ON MasterWorkCenter.WorkCenterCode = StockReport.WarehouseCode
        LEFT JOIN MasterLocation 
            ON MasterLocation.LocationCode = StockReport.LocationCode
        WHERE StockReport.LocationCode = @LocationCode 
          AND StockReport.WarehouseCode = @WarehouseCode
        ORDER BY MasterItem.ProductName;
    ";

        var data = await connection.QueryAsync(sql, new
        {
            WarehouseCode = warehouse,
            LocationCode = locationCode,
            StartDate = today,
            EndDate = today
        });

        return data;
    }
}