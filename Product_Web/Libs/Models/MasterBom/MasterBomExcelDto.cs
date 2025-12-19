using System;

namespace Libs.Models.MasterBom;

public class MasterBomExcelDto
{
    public string Formula { get; set; }
    public string Version { get; set; }
    public string MaterialType{ get; set; }
    public DateTime? CreationDate { get; set; }
    public string ProductCode { get; set; }
    public string ProductName { get; set; }
    public string? Quantity { get; set; }
    public string? QuantityPercent { get; set; }
    public string Remark { get; set; }
}