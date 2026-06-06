using Perso;
using System.Management;

namespace InfoSystem;

/// <summary>
/// Provides static methods to retrieve various system information using WMI (Windows Management Instrumentation).
/// </summary>
static class SystemInfo
{
    /// <summary>
    /// Retrieves information about the CPU.
    /// </summary>
    /// <returns>A tuple containing the computer name and a list of CPU information strings.</returns>
    public static (string, List<string>) GetCpuInfo()
    {
        try
        {
            ManagementObjectSearcher searcher = new("select * from Win32_Processor");
            var objects = searcher.Get();

            if (objects == null || objects.Count == 0)
            {
                Console.WriteLine("No processor information found via WMI.");
                Console.ReadLine();
                return ("", new List<string>());
            }

            string cpuName = "";
            string cpuManufacturer = "";
            string cpuNumberOfCores = "";
            string cpuNumberOfLogicalProcessors = "";
            string cpuMaxClockSpeed = "";
            string cpuCurrentClockSpeed = "";
            string cpuProcessorId = "";
            string cpuSocketDesignation = "";
            string cpuArchitecture = "";
            string cpuL2CacheSize = "";
            string cpuL3CacheSize = "";
            string csName = "";

            foreach (ManagementObject obj in objects)
            {
                cpuName = obj["Name"]?.ToString() ?? "";
                cpuManufacturer = obj["Manufacturer"]?.ToString() ?? "";
                cpuNumberOfCores = obj["NumberOfCores"]?.ToString() ?? "";
                cpuNumberOfLogicalProcessors = obj["NumberOfLogicalProcessors"]?.ToString() ?? "";
                cpuMaxClockSpeed = obj["MaxClockSpeed"]?.ToString() ?? "";
                cpuCurrentClockSpeed = obj["CurrentClockSpeed"]?.ToString() ?? "";
                cpuProcessorId = obj["ProcessorId"]?.ToString() ?? "";
                cpuSocketDesignation = obj["SocketDesignation"]?.ToString() ?? "";
                cpuArchitecture = obj["Architecture"]?.ToString() ?? "";
                cpuL2CacheSize = obj["L2CacheSize"]?.ToString() ?? "";
                cpuL3CacheSize = obj["L3CacheSize"]?.ToString() ?? "";
            }

            // Display CPU info
            Classe.ShowCPU(
                cpuName,
                cpuManufacturer,
                cpuNumberOfCores,
                cpuNumberOfLogicalProcessors,
                cpuMaxClockSpeed,
                cpuCurrentClockSpeed,
                cpuProcessorId,
                cpuSocketDesignation,
                cpuArchitecture,
                cpuL2CacheSize,
                cpuL3CacheSize
                );

            ManagementObjectSearcher searcherName =
                new("select * from Win32_OperatingSystem");

            foreach (ManagementObject tr in searcherName.Get())
                csName = tr["CSName"]?.ToString() ?? "";

            List<string> data = new()
            {
                $"Cpu Name = {cpuName}",
                $"Cpu Manufacturer = {cpuManufacturer}",
                $"Cpu Number of Cores = {cpuNumberOfCores}",
                $"Cpu Number of logical Processors = {cpuNumberOfLogicalProcessors}",
                $"Cpu Max Clock speed = {cpuMaxClockSpeed} MHz",
                $"Cpu Current Clock speed = {cpuCurrentClockSpeed} MHZ",
                $"Cpu ID = {cpuProcessorId}",
                $"Cpu socket = {cpuSocketDesignation}",
                $"Cpu Architecture = {cpuArchitecture}",
                $"Cpu L2 Cache Size = {cpuL2CacheSize}",
                $"Cpu L3 Cache Size = {cpuL3CacheSize}"
            };

            return (csName, data);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetCpuInfo: {ex.Message}");
            Console.ReadLine();
            return ("", new List<string>());
        }
    }

    /// <summary>
    /// Retrieves information about the GPU (Video Controller).
    /// </summary>
    /// <returns>A tuple containing the computer name and a list of GPU information strings.</returns>
    public static (string, List<string>) GetGpuInfo()
    {
        ManagementObjectSearcher searcher = new("select * from Win32_VideoController");

        string gpuName = "";
        string gpuAdapterRam = "";
        string gpuDriverVersion = "";
        string gpuVideoProcessor = "";
        string gpuCurrentRefreshRate = "";
        string gpuCurrentHorizontalResolution = "";
        string gpuCurrentVerticalResolution = "";

        foreach (ManagementObject obj in searcher.Get())
        {
            gpuName = obj["Name"]?.ToString() ?? "";
            gpuAdapterRam = obj["AdapterRam"]?.ToString() ?? "";
            gpuDriverVersion = obj["DriverVersion"]?.ToString() ?? "";
            gpuVideoProcessor = obj["VideoProcessor"]?.ToString() ?? "";
            gpuCurrentRefreshRate = obj["CurrentRefreshRate"]?.ToString() ?? "";
            gpuCurrentHorizontalResolution = obj["CurrentHorizontalResolution"]?.ToString() ?? "";
            gpuCurrentVerticalResolution = obj["CurrentVerticalResolution"]?.ToString() ?? "";
        }

        // Display GPU info
        Classe.ShowGPU(
            gpuName,
            gpuAdapterRam,
            gpuDriverVersion,
            gpuVideoProcessor,
            gpuCurrentRefreshRate,
            gpuCurrentHorizontalResolution,
            gpuCurrentVerticalResolution
        );

        string csName = "";
        ManagementObjectSearcher searcherName =
            new("select * from Win32_OperatingSystem");

        foreach (ManagementObject tr in searcherName.Get())
            csName = tr["CSName"]?.ToString() ?? "";

        List<string> data = new()
        {
            $"Gpu Name = {gpuName}",
            $"Gpu VRAM = {gpuAdapterRam} bytes",
            $"Gpu Driver version = {gpuDriverVersion}",
            $"Gpu Video Processor = {gpuVideoProcessor}",
            $"Gpu Current Refresh Rate = {gpuCurrentRefreshRate} Hz",
            $"Gpu Current Horizontal Resolution = {gpuCurrentHorizontalResolution} Pixels",
            $"Gpu Current Vertical Resolution = {gpuCurrentVerticalResolution} Pixels"
        };

        return (csName, data);
    }

    /// <summary>
    /// Retrieves information about the physical RAM installed.
    /// </summary>
    /// <returns>A tuple containing the computer name and a list of RAM information strings.</returns>
    public static (string, List<string>) GetRAMInfo()
    {
        ManagementObjectSearcher searcher = new("select * from Win32_PhysicalMemory");

        long totalCapacity = 0;

        string ramSpeed = "";
        string ramManufacturer = "";
        string ramPartNumber = "";
        string ramSerialNumber = "";
        string ramConfiguredClockSpeed = "";

        foreach (ManagementObject obj in searcher.Get())
        {
            totalCapacity += Convert.ToInt64(obj["Capacity"] ?? 0);
            ramSpeed = obj["Speed"]?.ToString() ?? "";
            ramManufacturer = obj["Manufacturer"]?.ToString() ?? "";
            ramPartNumber = obj["PartNumber"]?.ToString() ?? "";
            ramSerialNumber = obj["SerialNumber"]?.ToString() ?? "";
            ramConfiguredClockSpeed = obj["ConfiguredClockSpeed"]?.ToString() ?? "";
        }

        double gb = totalCapacity / 1024.0 / 1024.0 / 1024.0;

        // Display RAM info
        Classe.ShowRAM(
            gb.ToString(),
            ramSpeed,
            ramManufacturer,
            ramPartNumber,
            ramSerialNumber,
            ramConfiguredClockSpeed
        );

        string csName = "";
        ManagementObjectSearcher searcherName =
            new("select * from Win32_OperatingSystem");

        foreach (ManagementObject tr in searcherName.Get())
            csName = tr["CSName"]?.ToString() ?? "";

        List<string> data = new()
        {
            $"RAM Total capacity = {gb} GB",
            $"RAM Speed = {ramSpeed} MHz",
            $"RAM Manufacturer = {ramManufacturer}",
            $"RAM Part number = {ramPartNumber}",
            $"RAM Serial number = {ramSerialNumber}",
            $"RAM Configured clock speed = {ramConfiguredClockSpeed} MHz"
        };

        return (csName, data);
    }

    /// <summary>
    /// Retrieves information about the motherboard.
    /// </summary>
    /// <returns>A tuple containing the computer name and a list of motherboard information strings.</returns>
    public static (string, List<string>) GetMotherBoardInfo()
    {
        ManagementObjectSearcher searcher = new("select * from Win32_BaseBoard");

        string mbManufacturer = "";
        string mbProduct = "";
        string mbSerialNumber = "";

        foreach (ManagementObject obj in searcher.Get())
        {
            mbManufacturer = obj["Manufacturer"]?.ToString() ?? "";
            mbProduct = obj["Product"]?.ToString() ?? "";
            mbSerialNumber = obj["SerialNumber"]?.ToString() ?? "";
        }

        // Display Motherboard info
        Classe.ShowMOTHERBOARD(mbManufacturer, mbProduct, mbSerialNumber);

        string csName = "";
        ManagementObjectSearcher searcherName =
            new("select * from Win32_OperatingSystem");

        foreach (ManagementObject tr in searcherName.Get())
            csName = tr["CSName"]?.ToString() ?? "";

        List<string> data = new()
        {
            $"MotherBoard Manufacturer = {mbManufacturer}",
            $"MotherBoard Product = {mbProduct}",
            $"MotherBoard SerialNumber = {mbSerialNumber}"
        };

        return (csName, data);
    }

    /// <summary>
    /// Retrieves information about the BIOS.
    /// </summary>
    /// <returns>A tuple containing the computer name and a list of BIOS information strings.</returns>
    public static (string, List<string>) GetBIOSInfo()
    {
        ManagementObjectSearcher searcher = new("select * from Win32_BIOS");

        string BIOSManufacturer = "";
        string BIOSVersion = "";
        string BIOSReleaseDate = "";

        foreach (ManagementObject obj in searcher.Get())
        {
            BIOSManufacturer = obj["Manufacturer"]?.ToString() ?? "";
            BIOSVersion = obj["SMBIOSBIOSVersion"]?.ToString() ?? "";
            BIOSReleaseDate = obj["ReleaseDate"]?.ToString() ?? "";
        }

        // Display BIOS info
        Classe.ShowBIOS(BIOSManufacturer, BIOSVersion, BIOSReleaseDate);

        string csName = "";
        ManagementObjectSearcher searcherName =
            new("select * from Win32_OperatingSystem");

        foreach (ManagementObject tr in searcherName.Get())
            csName = tr["CSName"]?.ToString() ?? "";

        List<string> data = new()
        {
            $"BIOS Manufacturer = {BIOSManufacturer}",
            $"BIOS Version = {BIOSVersion}",
            $"BIOS Release date = {BIOSReleaseDate}"
        };

        return (csName, data);
    }

    /// <summary>
    /// Retrieves information about the physical storage disks.
    /// </summary>
    /// <returns>A tuple containing the computer name and a list of disk information strings.</returns>
    public static (string, List<string>) GetDiskInfo()
    {
        ManagementObjectSearcher searcher =
            new("SELECT * FROM Win32_DiskDrive");

        ManagementObjectSearcher searcherName =
            new("SELECT * FROM Win32_OperatingSystem");

        int diskCount = 0;
        string csName = "";
        List<string> data = new();

        // Get computer name once
        foreach (ManagementObject tr in searcherName.Get())
        {
            csName = tr["CSName"]?.ToString() ?? "";
        }

        // Get disk information
        foreach (ManagementObject obj in searcher.Get())
        {
            diskCount++;

            string diskModel = obj["Model"]?.ToString() ?? "";
            string diskInterfaceType = obj["InterfaceType"]?.ToString() ?? "";
            string diskMediaType = obj["MediaType"]?.ToString() ?? "";
            string diskSerialNumber = obj["SerialNumber"]?.ToString() ?? "";

            long diskBytes = Convert.ToInt64(obj["Size"] ?? 0);
            double diskGb = diskBytes / 1024.0 / 1024.0 / 1024.0;

            // Display Disk info
            Classe.ShowDisk(
                diskModel,
                diskGb.ToString("F2"),
                diskSerialNumber,
                diskInterfaceType,
                diskMediaType,
                diskCount
            );

            data.Add($"Disk count = {diskCount}");
            data.Add($"Disk Model = {diskModel}");
            data.Add($"Disk Interface type = {diskInterfaceType}");
            data.Add($"Disk Capacity = {diskGb:F2} GB");
            data.Add($"Disk Media type = {diskMediaType}");
            data.Add($"Disk Serial number = {diskSerialNumber}");
            data.Add(""); // Empty line between disks
        }

        return (csName, data);
    }

    /// <summary>
    /// Retrieves information about the Operating System.
    /// </summary>
    /// <returns>A tuple containing the computer name and a list of OS information strings.</returns>
    public static (string, List<string>) GetOSInfo()
    {
        try
        {
            ManagementScope scope = new("\\\\.\\root\\cimv2");
            ObjectQuery query = new("SELECT * FROM Win32_OperatingSystem");
            ManagementObjectSearcher searcher = new(scope, query);

            var results = searcher.Get();

            foreach (ManagementObject obj in results)
            {
                string caption = obj["Caption"]?.ToString() ?? "Unknown";
                string version = obj["Version"]?.ToString() ?? "Unknown";
                string buildNumber = obj["BuildNumber"]?.ToString() ?? "Unknown";
                string osArchitecture = obj["OSArchitecture"]?.ToString() ?? "Unknown";
                string serialNumber = obj["SerialNumber"]?.ToString() ?? "Unknown";
                string manufacturer = obj["Manufacturer"]?.ToString() ?? "Unknown";
                string windowsDirectory = obj["WindowsDirectory"]?.ToString() ?? "Unknown";
                string systemDirectory = obj["SystemDirectory"]?.ToString() ?? "Unknown";
                string bootDevice = obj["BootDevice"]?.ToString() ?? "Unknown";
                string csName = obj["CSName"]?.ToString() ?? "Unknown";
                string systemDrive = obj["SystemDrive"]?.ToString() ?? "Unknown";

                string lastBootUpTime = "";

                if (obj["LastBootUpTime"] != null)
                {
                    lastBootUpTime =
                        ManagementDateTimeConverter.ToDateTime(
                            obj["LastBootUpTime"].ToString()
                        ).ToString();
                }

                // Display OS info
                Classe.ShowOS(
                    caption,
                    version,
                    buildNumber,
                    osArchitecture,
                    serialNumber,
                    manufacturer,
                    windowsDirectory,
                    systemDirectory,
                    bootDevice,
                    csName,
                    systemDrive,
                    lastBootUpTime
                );

                List<string> data = new()
                {
                    $"OS caption = {caption}",
                    $"OS version = {version}",
                    $"OS Build number = {buildNumber}",
                    $"OS Architecture = {osArchitecture}",
                    $"OS Serial number = {serialNumber}",
                    $"OS Manufacturer = {manufacturer}",
                    $"OS Windows directory = {windowsDirectory}",
                    $"OS System directory = {systemDirectory}",
                    $"OS Boot device = {bootDevice}",
                    $"OS CS Name = {csName}",
                    $"OS System drive = {systemDrive}",
                    $"OS Last Boot up time = {lastBootUpTime}"
                };

                return (csName, data);
            }

            return ("", new List<string>());
        }
        catch
        {
            return ("", new List<string>());
        }
    }

    /// <summary>
    /// Retrieves information about the network adapters.
    /// </summary>
    /// <returns>A tuple containing the computer name and a list of network information strings.</returns>
    public static (string, List<string>) GetNetworkInfo()
    {
        ManagementObjectSearcher searcher =
            new("SELECT * FROM Win32_NetworkAdapterConfiguration WHERE IPEnabled = True");

        foreach (ManagementObject obj in searcher.Get())
        {
            string description = obj["Description"]?.ToString() ?? "";

            string mac = obj["MACAddress"]?.ToString() ?? "";
            string dhcpEnabled = obj["DHCPEnabled"]?.ToString() ?? "";
            string dhcpServer = obj["DHCPServer"]?.ToString() ?? "";
            string dnsHostName = obj["DNSHostName"]?.ToString() ?? "";

            string ip = obj["IPAddress"] is string[] ipArr ? string.Join(", ", ipArr) : "";
            string subnet = obj["IPSubnet"] is string[] subArr ? string.Join(", ", subArr) : "";
            string gateway = obj["DefaultIPGateway"] is string[] gwArr ? string.Join(", ", gwArr) : "";
            string dns = obj["DNSServerSearchOrder"] is string[] dnsArr ? string.Join(", ", dnsArr) : "";

            // Display Network Adapter info
            Classe.ShowNetworkAdaptater(
                description,
                mac,
                dhcpEnabled,
                dhcpServer,
                dnsHostName,
                ip,
                subnet,
                gateway,
                dns,
                "",
                "",
                "",
                ""
            );

            string csName = "";
            ManagementObjectSearcher searcherName =
                new("select * from Win32_OperatingSystem");

            foreach (ManagementObject tr in searcherName.Get())
                csName = tr["CSName"]?.ToString() ?? "";

            List<string> data = new()
            {
                $"Network description = {description}",
                $"Network MAC = {mac}",
                $"Network DHCP Enabled = {dhcpEnabled}",
                $"Network DHCP Server = {dhcpServer}",
                $"Network DNS Host name = {dnsHostName}",
                $"Network IP = {ip}",
                $"Network Subnet = {subnet}",
                $"Network Gateway = {gateway}",
                $"Network DNS = {dns}"
            };

            return (csName, data);
        }

        return ("", new List<string>());
    }

    /// <summary>
    /// Retrieves information about the computer monitor.
    /// </summary>
    /// <returns>A tuple containing the computer name and a list of monitor information strings.</returns>
    public static (string, List<string>) GetMonitorInfo()
    {
        ManagementObjectSearcher searcher =
            new("select * from Win32_DesktopMonitor");

        string monitorName = "";
        string monitorScreenWidth = "";
        string screenHeight = "";
        string description = "";
        string pixelsX = "";
        string pixelsY = "";
        string manufacturer = "";
        string bandwidth = "";
        string displayType = "";
        string monitorType = "";
        string systemName = "";

        foreach (ManagementObject obj in searcher.Get())
        {
            monitorName = obj["Name"]?.ToString() ?? "";
            monitorScreenWidth = obj["ScreenWidth"]?.ToString() ?? "";
            screenHeight = obj["ScreenHeight"]?.ToString() ?? "";
            description = obj["Description"]?.ToString() ?? "";
            pixelsX = obj["PixelsPerXLogicalInch"]?.ToString() ?? "";
            pixelsY = obj["PixelsPerYLogicalInch"]?.ToString() ?? "";
            manufacturer = obj["MonitorManufacturer"]?.ToString() ?? "";
            bandwidth = obj["Bandwidth"]?.ToString() ?? "";
            displayType = obj["DisplayType"]?.ToString() ?? "";
            monitorType = obj["MonitorType"]?.ToString() ?? "";
            systemName = obj["SystemName"]?.ToString() ?? "";
        }

        // Display Monitor info
        Classe.ShowMonitor(
            monitorName,
            monitorScreenWidth,
            screenHeight,
            description,
            pixelsX,
            pixelsY,
            manufacturer,
            bandwidth,
            displayType,
            monitorType,
            systemName
        );

        string csName = "";
        ManagementObjectSearcher searcherName =
            new("select * from Win32_OperatingSystem");

        foreach (ManagementObject tr in searcherName.Get())
            csName = tr["CSName"]?.ToString() ?? "";

        List<string> data = new()
        {
            $"Monitor Name = {monitorName}",
            $"Monitor Width = {monitorScreenWidth}",
            $"Monitor Height = {screenHeight}",
            $"Monitor Description = {description}",
            $"Monitor Manufacturer = {manufacturer}"
        };

        return (csName, data);
    }
}
