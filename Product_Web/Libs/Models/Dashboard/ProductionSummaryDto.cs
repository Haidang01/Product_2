namespace Libs.Models.Dashboard;

public class ProductionSummaryDto
{
    public decimal TotalQuantity { get; set; }
    public decimal CompletionRate { get; set; }
    public decimal ErrorRate { get; set; }
}