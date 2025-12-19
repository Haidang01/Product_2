namespace Libs.Models.MasterMachine;

public class MachineSearchDto
{
    public int Id { get; set; }

    public string MachineCode { get; set; }

    public string MachineName { get; set; }

    public string MachineStatusCode { get; set; }

    public string Factory { get; set; }

    public string Department { get; set; }
    public string LogCreate { get; set; }
    public string LogUpdate { get; set; }
    public string UpdateDescription { get; set; }
}