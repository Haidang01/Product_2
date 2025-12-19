namespace Libs.Models.MasterWorkCenter;

public class MasterWorkCenterSearchDto
{
    public int Id { get; set; }

    public string WorkCenterCode { get; set; }

    public string WorkCenterName { get; set; }

    public string Group { get; set; }

    public string Type { get; set; }

    public string Class { get; set; }

    public string ProcessingFee { get; set; }

    public string Factory { get; set; }

    public string Department { get; set; }
    public string LogCreate { get; set; }
    public string LogUpdate { get; set; }
    public string UpdateDescription { get; set; }
}