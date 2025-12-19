namespace Libs.Models.UserAccount;

public class UserAccountSearchDto
{
    public int Id { get; set; }
    
    public string UserName { get; set; }
    
    public string FullName { get; set; }
    
    public string Dob { get; set; }
    
    public string Group { get; set; }
    
    public string Address { get; set; }
    
    public string Email { get; set; }
    
    public string DeactivationDate { get; set; }

    public string Factory { get; set; }

    public string Department { get; set; }
}