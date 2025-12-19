using System;
using System.IO;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using WebApplication.Helpers;

namespace WebApplication.Controllers;

public class LicenseController : Controller
{
    public ActionResult DownloadMachineInfoFile()
    {
        LicenseHelper.WriteMachineInfoToFile();

        var machineFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MachineInfo.txt");
        
        var fileContent = System.IO.File.ReadAllText(machineFilePath);

        return File(Encoding.UTF8.GetBytes(fileContent), "text/plain", "MachineInfo.txt");
    }

}