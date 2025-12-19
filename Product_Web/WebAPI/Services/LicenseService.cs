using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Libs.Models.License;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace WebAPI.Services;

public class LicenseService
{
    public static string GetServerInfo()
    {
        LicenseModel license = new()
        {
            DeviceName = Environment.MachineName,
            MacAddress = GetLanMacAddress(),
            MainBoard = GetMainBoard()
        };

        var jsonString = JsonSerializer.Serialize(license);
        return HD_Helpers.StringHelper.EncryptSha256Hash(jsonString);
    }

    public static string GetProjectSecrectKey()
    {
        LicenseModel license = new();
        var jsonString = JsonSerializer.Serialize(license);
        return HD_Helpers.StringHelper.EncryptSha256Hash(jsonString);
    }

    private static async Task<string> GetLicense()
    {
        var licenseData = string.Empty;
        var filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "License.bin");
        if (File.Exists(filePath))
        {
            licenseData = await File.ReadAllTextAsync(filePath);
        }

        return licenseData;
    }

    public async Task<bool> ValidateServer()
    {
        //Chứng thực trực tiếp từ file License.bin
        var license = await GetLicense();
        if (!string.IsNullOrEmpty(license))
        {
            var serverInfo = GetServerInfo();
            var proSecrectKey = GetProjectSecrectKey();
            if (license.Contains(serverInfo))
            {
                return true;
            }
            else if (license.Contains(proSecrectKey))
            {
                //TODO: Giới hạn licesnce
                int date = int.Parse(license.Split('&')[1]);
                int year = date / 10000;
                int month = (date % 10000) / 100;
                int day = date % 100;
                DateTime expiredDate = new DateTime(year, month, day);
                if (DateTime.Today >= expiredDate)
                {
                    return false;
                }
                return true;
            }
        }

        //Tự chứng thực cho các máy cùng mạng với Server
        const string hdsServerIp = "192.168.1.188";
        const string hdsServerGateway = "192.168.1.1";
        //var serverCheck = await GetMacAddressByIpAsync(hdsServerIp);

        var ipClient = string.Empty;
        var ipClients = await Dns.GetHostAddressesAsync(Dns.GetHostName());
        if (ipClients != null && ipClients.Length > 0)
        {
            ipClient = ipClients[ipClients.Length - 1].ToString();
        }
        var gatewayClient = GetDefaultGateway(ipClient);
        if (hdsServerGateway == gatewayClient)
        {
            return true;
        }

        return false;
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

    private static string GetDefaultGateway(string ipAddress)
    {
        var ip = IPAddress.Parse(ipAddress);

        var defaultGateway = NetworkInterface.GetAllNetworkInterfaces()
        .Where(ni => ni.GetIPProperties().UnicastAddresses.Any(ua => ua.Address.Equals(ip)))
        .SelectMany(ni => ni.GetIPProperties().GatewayAddresses)
        .FirstOrDefault(g => g.Address.AddressFamily == AddressFamily.InterNetwork)?.Address.ToString();

        return defaultGateway;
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

    private async Task<LicenseModel> GetMacAddressByIpAsync(string ipAddress)
    {
        LicenseModel result = new();
        if (!IPAddress.TryParse(ipAddress, out _))
        {
            throw new ArgumentException(@"Địa chỉ IP không hợp lệ.", nameof(ipAddress));
        }
        try
        {
            var hostEntry = await Dns.GetHostEntryAsync(ipAddress!);

            result.DeviceName = hostEntry.HostName.Split(".")[0];

            // Kiểm tra nếu địa chỉ IP cung cấp là một trong những địa chỉ IP cục bộ
            var localIpAddresses = await Dns.GetHostAddressesAsync(Dns.GetHostName());
            if (localIpAddresses.Contains(IPAddress.Parse(ipAddress)))
            {
                // Lấy địa chỉ MAC của máy cục bộ
                foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
                {
                    var ipProps = nic.GetIPProperties();
                    foreach (var ip in ipProps.UnicastAddresses)
                    {
                        if (ip.Address.ToString() == ipAddress)
                        {
                            result.MacAddress = nic.GetPhysicalAddress().ToString();
                            result.DefaultGateway = ipProps.GatewayAddresses.FirstOrDefault(g => g.Address.AddressFamily == AddressFamily.InterNetwork)?.Address.ToString();

                            return result;
                        }
                    }
                }
            }
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "arp",
                    Arguments = $"-a {ipAddress}",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            var output = await process.StandardOutput.ReadToEndAsync();
            await process.WaitForExitAsync();
            result.MacAddress = ParseMacAddress(output, ipAddress).Replace("-", "").ToUpper();
            result.DefaultGateway = GetDefaultGateway(ipAddress);
        }
        catch (Exception ex)
        {

        }

        return result;
    }

    private static string ParseMacAddress(string arpOutput, string ipAddress)
    {
        var pattern = $@"{Regex.Escape(ipAddress)}\s+([\w\-]+)";
        var regex = new Regex(pattern, RegexOptions.IgnoreCase);
        var match = regex.Match(arpOutput);

        return match.Success ? match.Groups[1].Value : null;
    }

}