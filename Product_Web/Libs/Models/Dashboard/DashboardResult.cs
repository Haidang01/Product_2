using System.Collections.Generic;

namespace Libs.Models.Dashboard;

public class DashboardResult
{
    public List<BarChartDto> BarChart { get; set; }
    public List<TableChartDto> TableChart { get; set; }
    public List<PieChartDto> PieChart { get; set; }
    public ProductionSummaryDto ProductionSummary { get; set; }
}