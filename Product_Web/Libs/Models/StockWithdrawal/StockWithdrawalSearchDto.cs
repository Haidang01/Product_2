namespace Libs.Models.ProduceWithdrawalDetail;

public class ProduceWithdrawalDetailSearchDto
{
    public int Id { get; set; }
  
    public string Wo { get; set; }
    
    public string So { get; set; }
    
    public string BranchCode { get; set; }
    
    public string ProductParentCode { get; set; }
    
    public string ProductParent { get; set; }
    
    public string ProductCode { get; set; }
    
    public string Product { get; set; }
    
    public string QuantityPlan { get; set; }
    
    public string Quantity { get; set; }
    
    public string Remaining { get; set; }
    
    public string NumberOutput { get; set; }
    
    public string WarehouseName { get; set; }
    
    public string WithdrawalDateTime { get; set; }

    public string Factory { get; set; }

    public string Department { get; set; }
    public string LogCreate { get; set; }
    public string LogUpdate { get; set; }
    public string UpdateDescription { get; set; }
}