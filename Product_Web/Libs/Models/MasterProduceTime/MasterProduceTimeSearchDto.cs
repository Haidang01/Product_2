namespace Libs.Models.MasterProduceTime;

public class MasterProduceTimeSearchDto
{
    public int Id { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public decimal SetupHour { get; set; }

    public decimal StandardProduceTimeHour { get; set; }

    public string Factory { get; set; }

    public string Department { get; set; }
    public string LogCreate { get; set; }
    public string LogUpdate { get; set; }
    public string UpdateDescription { get; set; }
}