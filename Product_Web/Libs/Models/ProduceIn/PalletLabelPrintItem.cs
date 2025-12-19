namespace Libs.Models.ProduceIn;

public class PalletLabelPrintItem
{
    public int Stt { get; set; } 
    public bool Checked { get; set; } 
    public string Wo { get; set; }
    public string PalletNo { get; set; }
    public string ProductCode  { get; set; }
    public string ProductName  { get; set; }
    public string LotNo  { get; set; }
    public decimal Quantity  { get; set; }
    public string Warehouse  { get; set; }
    public string Location  { get; set; }
    public decimal NumberOfBoxes  { get; set; }
    public string ProduceDate  { get; set; }
    public string So { get; set; }
    public int Id { get; set; }
    public decimal? QuantityPerCarton { get; set; }

    public byte[] QrCode { get; set; }
    
    public string BatchNo { get; set; }
    public string PoNo { get; set; }
    public string BranchCode { get; set; }
}