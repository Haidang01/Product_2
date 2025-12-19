namespace Libs.Models.Dashboard;

public class DashboardSearchDto
{
    public string Type { get; set; }
    public int? Year { get; set; }
    public int? Quarter { get; set; }
    public int? Month { get; set; }
    public int? Week { get; set; }
}