namespace Libs.Models.UserAccount;

public class UserAccountUpdatePasswordModel
{
    public string OldPassword { get; set; }
    public string NewPassword { get; set; }
    public string ConfirmPassword { get; set; }
}