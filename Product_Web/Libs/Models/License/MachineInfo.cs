namespace Libs.Models.License;

public class MachineInfo : LicenseModel
{
    public string Processor { get; set; }
    
    public string InstalledRam { get; set; }
    
    public string ProductId { get; set; }
    
    public string SystemType { get; set; }
}