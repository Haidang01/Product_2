namespace Libs.Models.MasterProductProcess;

public class MasterProductProcessSearchDto
{
    public int Id { get; set; }

    public string ProcessCode { get; set; }

    public string ProcessName { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public int? NumberProcess { get; set; }

    public string Factory { get; set; }

    public string Department { get; set; }
    public string LogCreate { get; set; }
    public string LogUpdate { get; set; }
    public string UpdateDescription { get; set; }
}