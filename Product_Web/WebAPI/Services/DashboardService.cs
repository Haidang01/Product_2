using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Libs.Constants;
using Libs.Models.Dashboard;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WebAPI.DataAccess;
using WebAPI.Exceptions;

namespace WebAPI.Services;

public class DashboardService : BaseServices
{
    private readonly ApplicationDbContext _dbContext;
    private readonly CommonServices _commonServices;

    public DashboardService(IHttpContextAccessor accessor, ApplicationDbContext dbContext, IConfiguration config, CommonServices commonServices) : base(accessor, config)
    {
        _dbContext = dbContext;
        _commonServices = commonServices;
    }

    //public async Task<object> GetDashboardData(DashboardSearchDto searchDto)
    //{
    //    return new DashboardResult
    //    {
    //        BarChart = await GetBarChartData(searchDto),
    //        TableChart = await GetTableChartData(searchDto),
    //        PieChart = await GetPieChartData(searchDto),
    //        ProductionSummary = await GetProductionSummary(searchDto)
    //    };
    //}

    //private async Task<ProductionSummaryDto> GetProductionSummary(DashboardSearchDto searchDto)
    //{
    //    IQueryable<ProduceIn> query = _dbContext.ProduceIns;

    //    var year = searchDto.Year ?? DateTime.Now.Year;
    //    switch (searchDto.Type)
    //    {
    //        case "year":
    //            query = query.Where(x => x.WoDate.Year == year);
    //            break;

    //        case "quarter":
    //            var quarter = searchDto.Quarter ?? GetQuarter(DateTime.Now);
    //            var startMonth = (quarter - 1) * 3 + 1;
    //            var endMonth = startMonth + 2;
    //            query = query.Where(x =>
    //                x.WoDate.Year == year && x.WoDate.Month >= startMonth && x.WoDate.Month <= endMonth);
    //            break;

    //        case "month":
    //            var month = searchDto.Month ?? DateTime.Now.Month;
    //            query = query.Where(x => x.WoDate.Year == year && x.WoDate.Month == month);
    //            break;

    //        case "week":
    //            query = query.Where(x => x.WoDate.Year == year);
    //            break;

    //        default:
    //            return new ProductionSummaryDto();
    //    }

    //    var data = await query.ToListAsync();
    //    if (!data.Any())
    //        return new ProductionSummaryDto();

    //    if (searchDto.Type == "week")
    //    {
    //        var week = searchDto.Week ?? ISOWeek.GetWeekOfYear(DateTime.Now);
    //        data = data.Where(x => ISOWeek.GetWeekOfYear(x.WoDate) == week).ToList();
    //    }

    //    var totalQuantity = data.Sum(x => x.Quantity);
    //    var totalPlan = data.Sum(x => x.QuantityPlan);
    //    var totalNg = data.Sum(x => x.QuantityNg);
    //    var totalProduced = totalQuantity + totalNg;

    //    return new ProductionSummaryDto
    //    {
    //        TotalQuantity = totalQuantity,
    //        CompletionRate = totalPlan == 0 ? 0 : totalQuantity * 100.0m / totalPlan,
    //        ErrorRate = totalProduced == 0 ? 0 : totalNg * 100.0m / totalProduced
    //    };
    //}

    //private async Task<List<PieChartDto>> GetPieChartData(DashboardSearchDto searchDto)
    //{
    //    var currentYear = DateTime.Now.Year;
    //    var currentQuarter = GetQuarter(DateTime.Now);
    //    var year = searchDto.Year ?? currentYear;
    //    var month = searchDto.Month ?? DateTime.Now.Month;
    //    var quarter = searchDto.Quarter ?? currentQuarter;
    //    var week = searchDto.Week ?? GetWeekNumber(DateTime.Now);

    //    // Lấy tất cả dữ liệu cần thiết trong năm, quý, tháng hoặc tuần từ cơ sở dữ liệu với JOIN
    //    var dataSale = await (from s in _dbContext.SaleOuts
    //                          join c in _dbContext.MasterCustomerVendors on s.CustomerCode equals c.ItemCode into customerJoin
    //                          from customer in customerJoin.DefaultIfEmpty()
    //                          where s.DeliveryDate.Year == year
    //                          select new
    //                          {
    //                              s.CustomerCode,
    //                              CustomerName = customer != null ? customer.ItemName : _commonServices.GetMasterCustomerVendorsByCode(_dbContext, s.CustomerCode).ItemName,
    //                              s.Amount,
    //                              s.DeliveryDate
    //                          }).ToListAsync();

    //    // Lọc dữ liệu theo loại tìm kiếm (quý, tháng, tuần)
    //    var filteredData = dataSale.Where(s =>
    //        (searchDto.Type == "quarter" && GetQuarter(s.DeliveryDate) == quarter) ||
    //        (searchDto.Type == "month" && s.DeliveryDate.Month == month) ||
    //        (searchDto.Type == "week" && GetWeekOfYear(s.DeliveryDate) == week) ||
    //        searchDto.Type == "year"
    //    ).ToList();

    //    // Nhóm dữ liệu theo khách hàng và tính tổng doanh thu
    //    var allCustomerData = filteredData
    //        .GroupBy(s => new { s.CustomerCode, s.CustomerName })
    //        .Select(g => new PieChartDto
    //        {
    //            CustomerCode = g.Key.CustomerCode,
    //            CustomerName = g.Key.CustomerName,
    //            Revenue = g.Sum(s => s.Amount)
    //        })
    //        .Where(x => x.Revenue > 0)
    //        .ToList();

    //    // Lấy top 5 khách hàng có doanh thu cao nhất
    //    var dataTop5 = allCustomerData
    //        .OrderByDescending(x => x.Revenue)
    //        .Take(5)
    //        .ToList();

    //    // Lọc các khách hàng còn lại không nằm trong top 5
    //    var dataOthers = allCustomerData
    //        .Where(d => dataTop5.All(t => t.CustomerCode != d.CustomerCode))
    //        .ToList();
    //    if (dataOthers.Count == 0)
    //    {
    //        return dataTop5;
    //    }

    //    // Tính tổng doanh thu của các khách hàng còn lại
    //    var totalOthersRevenue = dataOthers.Sum(d => d.Revenue);

    //    // Kết hợp kết quả top 5 và "Khách hàng khác"
    //    var result = dataTop5
    //        .Concat(new[]
    //        {
    //             new PieChartDto
    //             {
    //                 CustomerCode = "KHÁC",
    //                 CustomerName = "Khách hàng khác",
    //                 Revenue = totalOthersRevenue
    //             }
    //        })
    //        .ToList();

    //    return result;
    //}

    //private async Task<List<BarChartDto>> GetBarChartData(DashboardSearchDto searchDto)
    //{
    //    var result = new List<BarChartDto>();
    //    var currentYear = DateTime.Now.Year;
    //    if (searchDto.Year != null && searchDto.Year > currentYear)
    //    {
    //        throw new HdsException(new Message(400, "Năm không được lớn hơn năm hiện tại!"));
    //    }

    //    switch (searchDto.Type)
    //    {
    //        case "year":
    //            var effectiveStartYear = searchDto.Year ?? (currentYear - 5);

    //            var years = Enumerable.Range(effectiveStartYear, currentYear - effectiveStartYear + 1).ToList();

    //            // Truy vấn dữ liệu theo năm
    //            var dataYear = await _dbContext.StockOuts
    //                .Where(s => s.StockOutDate.Year >= effectiveStartYear && s.StockOutDate.Year <= currentYear)
    //                .GroupBy(s => s.DeliveryDate.Year)
    //                .Select(g => new
    //                {
    //                    Year = g.Key,
    //                    Revenue = g.Sum(s => s.Amount)
    //                })
    //                .ToListAsync();

    //            result = years
    //                .Select(year =>
    //                {
    //                    var yearData = dataYear.FirstOrDefault(d => d.Year == year);
    //                    return new BarChartDto
    //                    {
    //                        TimePeriod = year,
    //                        Revenue = year > currentYear
    //                            ? yearData?.Revenue
    //                            : (yearData?.Revenue ?? 0)
    //                    };
    //                })
    //                .ToList();
    //            break;
    //        case "quarter":
    //            var targetYear = searchDto.Year ?? currentYear;

    //            var quarters = new List<int> { 1, 2, 3, 4 };

    //            var dataQuarter = await _dbContext.SaleOuts
    //                .Where(s => s.DeliveryDate.Year == targetYear)
    //                .GroupBy(s => new
    //                {
    //                    Year = s.DeliveryDate.Year,
    //                    Quarter = (s.DeliveryDate.Month + 2) / 3
    //                })
    //                .Select(g => new
    //                {
    //                    Year = g.Key.Year,
    //                    Quarter = g.Key.Quarter,
    //                    Revenue = g.Sum(s => s.Amount)
    //                })
    //                .ToListAsync();

    //            result = quarters
    //                .Select(quarter => new BarChartDto
    //                {
    //                    TimePeriod = quarter,
    //                    Revenue = dataQuarter.FirstOrDefault(d => d.Quarter == quarter)?.Revenue
    //                })
    //                .ToList();
    //            break;

    //        case "month":
    //            var yearForMonth = searchDto.Year ?? currentYear;
    //            var months = Enumerable.Range(1, 12).ToList();

    //            var dataMonth = await _dbContext.SaleOuts
    //                .Where(s => s.DeliveryDate.Year == yearForMonth)
    //                .GroupBy(s => s.DeliveryDate.Month)
    //                .Select(g => new
    //                {
    //                    Month = g.Key,
    //                    Revenue = g.Sum(s => s.Amount)
    //                })
    //                .ToListAsync();

    //            result = months
    //                .Select(month =>
    //                {
    //                    var monthData = dataMonth.FirstOrDefault(d => d.Month == month);
    //                    return new BarChartDto
    //                    {
    //                        TimePeriod = month,
    //                        Revenue = searchDto.Year > currentYear ||
    //                                  (searchDto.Year == currentYear && month >= DateTime.Now.Month)
    //                            ? monthData?.Revenue
    //                            : (monthData?.Revenue ?? 0)
    //                    };
    //                })
    //                .ToList();
    //            break;
    //        case "week":
    //            var currentDate = DateTime.Now;
    //            var yearForWeek = searchDto.Year ?? currentDate.Year;
    //            var weekNumber = searchDto.Week ?? GetWeekNumber(currentDate);
    //            if (searchDto.Year == currentYear && weekNumber > GetWeekNumber(currentDate))
    //            {
    //                throw new HdsException(new Message(400, "Tuần không được lớn hơn tuần hiện tại!"));
    //            }

    //            // Lấy ngày bắt đầu và kết thúc của tuần
    //            var firstDayOfWeek = FirstDateOfWeek(yearForWeek, weekNumber);
    //            var lastDayOfWeek = firstDayOfWeek.AddDays(6);

    //            // Truy vấn dữ liệu theo tuần
    //            var dataWeek = await _dbContext.SaleOuts
    //                .Where(s => s.DeliveryDate.Date >= firstDayOfWeek && s.DeliveryDate.Date <= lastDayOfWeek)
    //                .GroupBy(s => s.DeliveryDate.Date)
    //                .Select(g => new
    //                {
    //                    Date = g.Key,
    //                    Revenue = g.Sum(s => s.Amount)
    //                })
    //                .ToListAsync();

    //            var weekDates = Enumerable.Range(0, 7).Select(offset => firstDayOfWeek.AddDays(offset)).ToList();

    //            result = weekDates
    //                .Select(date =>
    //                {
    //                    var weekData = dataWeek.FirstOrDefault(d => d.Date == date);
    //                    return new BarChartDto
    //                    {
    //                        TimePeriod = date.Day,
    //                        Revenue = searchDto.Year > currentYear ||
    //                                  (searchDto.Year == currentYear && date.Date >= currentDate.Date)
    //                            ? weekData?.Revenue
    //                            : (weekData?.Revenue ?? 0)
    //                    };
    //                })
    //                .ToList();
    //            break;
    //    }

    //    return result;
    //}

    //private async Task<List<TableChartDto>> GetTableChartData(DashboardSearchDto searchDto)
    //{
    //    var result = new List<TableChartDto>();
    //    switch (searchDto.Type)
    //    {
    //        case "year":
    //            var dataYear = await _dbContext.SaleOuts
    //                .Where(s => s.DeliveryDate.Year == (searchDto.Year ?? DateTime.Now.Year))
    //                .GroupBy(s => s.ProductCode)
    //                .Select(g => new
    //                {
    //                    ProductCode = g.Key,
    //                    ProductName = _commonServices.GetMasterItemByProductCode(_dbContext, g.FirstOrDefault().ProductCode).ProductName,
    //                    TotalRevenue = g.Sum(s => s.Amount)
    //                })
    //                .Where(x => x.TotalRevenue > 0)
    //                .OrderByDescending(x => x.TotalRevenue)
    //                .Take(5)
    //                .ToListAsync();

    //            result.AddRange(dataYear.Select(item => new TableChartDto
    //            {
    //                ProductCode = item.ProductCode,
    //                ProductName = _commonServices.GetMasterItemByProductCode(_dbContext, item.ProductCode).ProductName,
    //                TotalRevenue = item.TotalRevenue
    //            }));
    //            break;

    //        case "quarter":
    //            var quarter = searchDto.Quarter ?? GetQuarter(DateTime.Now);

    //            var dataQuarter = await _dbContext.SaleOuts
    //                .Where(s => s.DeliveryDate.Year == searchDto.Year)
    //                .Select(s => new
    //                {
    //                    s.ProductCode,
    //                    ProductName = _commonServices.GetMasterItemByProductCode(_dbContext, s.ProductCode).ProductName,
    //                    s.Amount,
    //                    s.DeliveryDate
    //                })
    //                .ToListAsync();

    //            var dataWithQuarter = dataQuarter
    //                .GroupBy(s => new
    //                {
    //                    s.ProductCode,
    //                    Quarter = GetQuarter(s.DeliveryDate) // Tính quý tại đây
    //                })
    //                .Select(g => new
    //                {
    //                    ProductCode = g.Key.ProductCode,
    //                    TotalRevenue = g.Sum(s => s.Amount),
    //                    Quarter = g.Key.Quarter
    //                })
    //                .Where(x => x.Quarter == quarter) // Lọc theo quý
    //                .OrderByDescending(x => x.TotalRevenue)
    //                .Take(5)
    //                .ToList();


    //            result.AddRange(dataWithQuarter.Select(item => new TableChartDto
    //            {
    //                ProductCode = item.ProductCode,
    //                TotalRevenue = item.TotalRevenue
    //            }));
    //            break;
    //        case "month":
    //            var month = searchDto.Month ?? DateTime.Now.Month;
    //            var dataMonth = await _dbContext.SaleOuts
    //                .Where(s => s.DeliveryDate.Year == searchDto.Year && s.DeliveryDate.Month == month)
    //                .GroupBy(s => s.ProductCode)
    //                .Select(g => new
    //                {
    //                    ProductCode = g.Key,
    //                    TotalRevenue = g.Sum(s => s.Amount)
    //                })
    //                .OrderByDescending(x => x.TotalRevenue)
    //                .Take(5)
    //                .ToListAsync();

    //            result.AddRange(dataMonth.Select(item => new TableChartDto
    //            {
    //                ProductCode = item.ProductCode,
    //                ProductName = _commonServices.GetMasterItemByProductCode(_dbContext, item.ProductCode).ProductName,
    //                TotalRevenue = item.TotalRevenue
    //            }));
    //            break;
    //        case "week":
    //            var week = searchDto.Week ?? GetWeekOfYear(DateTime.Now);
    //            var dataWeek = await _dbContext.SaleOuts
    //                .Where(s => s.DeliveryDate.Year == searchDto.Year)
    //                .GroupBy(s => s.ProductCode)
    //                .Select(g => new
    //                {
    //                    ProductCode = g.Key,
    //                    ProductName = _commonServices.GetMasterItemByProductCode(_dbContext, g.FirstOrDefault().ProductCode).ProductName,
    //                    TotalRevenue = g.Sum(s => s.Amount),
    //                    DeliveryDate = g.FirstOrDefault().DeliveryDate
    //                })
    //                .OrderByDescending(x => x.TotalRevenue)
    //                .ToListAsync();

    //            var filteredDataWeek = dataWeek
    //                .Where(item => GetWeekOfYear(item.DeliveryDate) == week)
    //                .Take(5)
    //                .ToList();

    //            result.AddRange(filteredDataWeek.Select(item => new TableChartDto
    //            {
    //                ProductCode = item.ProductCode,
    //                ProductName = _commonServices.GetMasterItemByProductCode(_dbContext, item.ProductCode).ProductName,
    //                TotalRevenue = item.TotalRevenue
    //            }));
    //            break;
    //        default:
    //            throw new HdsException(new Message(400, "Type không hợp lệ"));
    //    }

    //    return result;
    //}

    //private static int GetWeekOfYear(DateTime date)
    //{
    //    var culture = System.Globalization.CultureInfo.CurrentCulture;
    //    var calendar = culture.Calendar;
    //    var weekRule = culture.DateTimeFormat.CalendarWeekRule;
    //    var firstDayOfWeek = culture.DateTimeFormat.FirstDayOfWeek;
    //    return calendar.GetWeekOfYear(date, weekRule, firstDayOfWeek);
    //}

    //private static int GetQuarter(DateTime date)
    //{
    //    return (date.Month - 1) / 3 + 1;
    //}

    //private static int GetWeekNumber(DateTime date)
    //{
    //    var culture = CultureInfo.CurrentCulture;
    //    return culture.Calendar.GetWeekOfYear(date, culture.DateTimeFormat.CalendarWeekRule,
    //        culture.DateTimeFormat.FirstDayOfWeek);
    //}

    //private DateTime FirstDateOfWeek(int year, int weekNumber)
    //{
    //    var culture = System.Globalization.CultureInfo.CurrentCulture;
    //    var jan1 = new DateTime(year, 1, 1);
    //    var daysOffset = (int)culture.DateTimeFormat.FirstDayOfWeek - (int)jan1.DayOfWeek;

    //    var firstWeekDay = jan1.AddDays(daysOffset);
    //    var firstWeek = culture.Calendar.GetWeekOfYear(firstWeekDay, culture.DateTimeFormat.CalendarWeekRule,
    //        culture.DateTimeFormat.FirstDayOfWeek);

    //    return firstWeek == 1 ? firstWeekDay.AddDays((weekNumber - 1) * 7) : firstWeekDay.AddDays(weekNumber * 7);
    //}
}