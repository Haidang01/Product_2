using System;
using static Libs.Constants.WebApp;
namespace Libs.Models.License;

public class LicenseModel
{
    public string DeviceName { get; set; }
    
    public string MacAddress { get; set; }
    
    public string MainBoard { get; set; }

    public string DefaultGateway { get; set; }

    public string ProjectName { get; set; } = PROJECT_NAME;

    public string ProjectSecrectKey { get; set; } = SECRECT_KEY;
}