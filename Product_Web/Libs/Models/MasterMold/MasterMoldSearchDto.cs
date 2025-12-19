namespace Libs.Models.MasterMold;

public class MasterMoldSearchDto
{
    public int Id { get; set; }
   
    public string MoldCode { get; set; }
    
    public string MoldName { get; set; }
    
    public string StartDate { get; set; }
    
    public string EndDate { get; set; }

    public string Factory { get; set; }

    public string Department { get; set; }
}