using System;
using System.IO;
using System.Management;
using System.Net.NetworkInformation;
using Libs.Models.License;

namespace WebApplication.Helpers;

public static class LicenseHelper
{
    public static void WriteMachineInfoToFile()
    {
        var machineFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MachineInfo.txt");
        var machineInfo = new MachineInfo
        {
            DeviceName = Environment.MachineName,
            MacAddress = GetLanMacAddress(),
            MainBoard = GetMainBoard(),
            Processor = GetProcessor(),
            InstalledRam = GetInstalledRam(),
            ProductId = GetProductId(),
            SystemType = GetSystemType(),
        };
        File.WriteAllText(machineFilePath, string.Empty);
        using var writer = new StreamWriter(machineFilePath, true);
        writer.WriteLine("DeviceName: " + machineInfo.DeviceName);
        writer.WriteLine("MacAddress: " + machineInfo.MacAddress);
        writer.WriteLine("MainBoard: " + machineInfo.MainBoard);
        writer.WriteLine("Processor: " + machineInfo.Processor);
        writer.WriteLine("InstalledRam: " + machineInfo.InstalledRam);
        writer.WriteLine("ProductId: " + machineInfo.ProductId);
        writer.WriteLine("SystemType: " + machineInfo.SystemType);
    }
    
    private static string GetLanMacAddress()
    {
        var nics = NetworkInterface.GetAllNetworkInterfaces();
        var lanMacAddress = string.Empty;

        foreach (var adapter in nics)
        {
            if (adapter.NetworkInterfaceType == NetworkInterfaceType.Ethernet)
            {
                lanMacAddress = adapter.GetPhysicalAddress().ToString();
                break;
            }
        }

        return lanMacAddress;
    }
    
    private static string GetMainBoard()
    {
        var mainBoard = string.Empty;
        var managementClass = new ManagementClass("Win32_BaseBoard");
        var managementObjects = managementClass.GetInstances();

        foreach (var managementObject in managementObjects)
        {
            mainBoard = managementObject["SerialNumber"].ToString();
            break;
        }
        return mainBoard!;
    }
    
    private static string GetProcessor()
    {
        var processor = string.Empty;
        using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Processor");
        foreach (var obj in searcher.Get()) processor = obj["Name"].ToString();
      
        return processor;
    }

    private static string GetInstalledRam()
    {
        double installedRam = 0;
        using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystem");
        foreach (ManagementObject obj in searcher.Get())
        {
            installedRam = Convert.ToInt64(obj["TotalPhysicalMemory"]);
            break;
        }

        return (installedRam / (1024 * 1024 * 1024)).ToString("0.00");
    }

    private static string GetProductId()
    {
        var productId = string.Empty;
        using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem");
        foreach (var obj in searcher.Get()) productId = obj["SerialNumber"].ToString();

        return productId;
    }

    private static string GetSystemType()
    {
        var systemType = string.Empty;
        var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem");
        foreach (var o in searcher.Get())
        {
            var os = (ManagementObject)o;
            // Lấy thông tin về kiểu hệ điều hành
            var architecture = os["OSArchitecture"].ToString();
            // Lấy thông tin về bộ xử lý
            var processorArchitecture = os["OSArchitecture"].ToString();
            systemType = $"{architecture} operating system, {processorArchitecture}-based processor";
        }

        return systemType;
    }
}