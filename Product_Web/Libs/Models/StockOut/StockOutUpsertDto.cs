using System;

namespace Libs.Models.StockOut;

public class StockOutUpsertDto
{
    public string StockOutNo { get; set; } = string.Empty;
    public string StockOutType { get; set; }
    public string SaleOrderNo { get; set; }
    public string CustomerCode { get; set; }
    public Guid CustomerId { get; set; }
    public string SaleDeliveryPlace { get; set; }
    public string PurchaseOrderNo { get; set; }
    public Guid VendorId { get; set; }
    public string ProduceInstructionNo { get; set; }
    public DateTime StockOutDate { get; set; }
    public Guid ProductId { get; set; }
    public decimal QuantityPlan { get; set; }
    public decimal QuantityReal { get; set; }
    public string LotNo { get; set; }
    public string BatchNo { get; set; }
    public Guid EmployeeId { get; set; }
    

}