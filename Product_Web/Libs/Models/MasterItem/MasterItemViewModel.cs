namespace Libs.Models.MasterItem;

public class MasterItemViewModel
{
    public int Id { get; set; }
    
    public string ProductCode { get; set; }
    
    public string CustomerProductCode { get; set; }
    
    public string ProductName { get; set; }
    
    public string WorkCenter { get; set; }
    
    public string Unit { get; set; }
    
    public string Classification { get; set; }
    
    public string MoldUse { get; set; }
    
    public string Specifications { get; set; }
    
    public string WarehouseCode { get; set; }
    
    public string WithdrawalCode { get; set; }
    
    public string StockOutType { get; set; }
    
    public int? UpdatedVesionNo { get; set; }

    public string Factory { get; set; }

    public string Department { get; set; }
}