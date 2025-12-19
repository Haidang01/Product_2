namespace Libs.Models.PurchasePrice;

public class MasterPurchasePriceSearchDto
{
    public int Id { get; set; }
    public string Code { get; set; }
    public string Vendor { get; set; }
    public string StartDate { get; set; }
    public string EndDate { get; set; }
    public string MinQty { get; set; }
    public string SAmount { get; set; }
    public string Amount { get; set; }
    public string TaxRate { get; set; }
    public string TaxKbn { get; set; }
    public string Factory { get; set; }
    public string Department { get; set; }
    public string LogCreate { get; set; }
    public string LogUpdate { get; set; }
    public string UpdateDescription { get; set; }
}