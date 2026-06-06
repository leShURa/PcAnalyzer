using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using PersoColor;
using Spectre.Console;

namespace Perso;

/// <summary>
/// Provides utility methods for displaying system information and UI components 
/// in the console for the System Monitor application.
/// </summary>
public static class Classe
{

    /// <summary>
    /// Displays CPU hardware information in a stylized format.
    /// </summary>
    public static void ShowCPU(
        string cpuName,
        string cpuManufacturer,
        string cpuNumberOfCores,
        string cpuNumberOfLogicalProcessors,
        string cpuMaxClockSpeed,
        string cpuCurrentClockSpeed,
        string cpuProcessorID,
        string cpuSocketDesignation,
        string cpuArchitecture,
        string cpuL2CacheSize,
        string cpuL3CacheSize
        )
    {
        Console.Clear();

        ColorPerso.WriteLine("> CPU INFO : ", "Red");

        Console.WriteLine("  ");
        Console.WriteLine("  ");

        Hook("~ CPU ~", "Red");
        ColorPerso.WriteLine($"CPU Name                           = {cpuName}", "White");

        Console.WriteLine("  ");

        Hook("~ CPU ~", "Red");
        ColorPerso.WriteLine($"CPU Manufacturer                   = {cpuManufacturer}", "White");

        Console.WriteLine("  ");

        Hook("~ CPU ~", "Red");
        ColorPerso.WriteLine($"CPU Number of Cores                = {cpuNumberOfCores}", "White");

        Console.WriteLine("  ");

        Hook("~ CPU ~", "Red");
        ColorPerso.WriteLine($"CPU Number of Logicals Processor   = {cpuNumberOfLogicalProcessors}", "White");

        Console.WriteLine("  ");

        Hook("~ CPU ~", "Red");
        ColorPerso.WriteLine($"CPU Max clock speed                = {cpuMaxClockSpeed} MHz (Megahertz)", "White");

        Console.WriteLine("  ");

        Hook("~ CPU ~", "Red");
        ColorPerso.WriteLine($"CPU Current clock speed            = {cpuCurrentClockSpeed} MHz (Megahertz)", "White");

        Console.WriteLine("  ");

        Hook("~ CPU ~", "Red");
        ColorPerso.WriteLine($"CPU Processor ID                   = {cpuProcessorID}", "White");

        Console.WriteLine("  ");

        Hook("~ CPU ~", "Red");
        ColorPerso.WriteLine($"CPU Socket Designation             = {cpuSocketDesignation}", "White");

        Console.WriteLine("  ");
        Hook("~ CPU ~", "Red");

        // Map architecture numeric codes to human-readable labels
        if (cpuArchitecture == "0") { ColorPerso.WriteLine($"CPU Architecture                  = x86", "White"); }
        if (cpuArchitecture == "1") { ColorPerso.WriteLine($"CPU Architecture                  = MIPS", "White"); }
        if (cpuArchitecture == "2") { ColorPerso.WriteLine($"CPU Architecture                  = Alpha", "White"); }
        if (cpuArchitecture == "3") { ColorPerso.WriteLine($"CPU Architecture                  = PowerPC", "White"); }
        if (cpuArchitecture == "5") { ColorPerso.WriteLine($"CPU Architecture                  = ARM", "White"); }
        if (cpuArchitecture == "6") { ColorPerso.WriteLine($"CPU Architecture                  = Itanium", "White"); }
        if (cpuArchitecture == "9") { ColorPerso.WriteLine($"CPU Architecture                   = x64 (AMD64)", "White"); }
        if (cpuArchitecture == "12") { ColorPerso.WriteLine($"CPU Architecture                 = ARM64", "White"); }

        Console.WriteLine("  ");

        Hook("~ CPU ~", "Red");
        ColorPerso.WriteLine($"CPU L2 Cache Size                  = {cpuL2CacheSize} Ko (Kilobytes)", "White");

        Console.WriteLine("  ");

        Hook("~ CPU ~", "Red");
        ColorPerso.WriteLine($"CPU L3 Cache Size                  = {cpuL3CacheSize} Ko (Kilobytes)", "White");

        Console.WriteLine("  ");

        Hook("~ 1 ~", "Red");
        ColorPerso.WriteLine("Export in JSON", "White");

        Console.WriteLine("  ");

        Hook("0", "Red");
        ColorPerso.WriteLine("Back", "White");
    }

    /// <summary>
    /// Displays GPU hardware information in a stylized format.
    /// </summary>
    public static void ShowGPU(
        string gpuName,
        string gpuAdapterRam,
        string gpuDriverVersion,
        string gpuVideoProcessor,
        string gpuCurrentRefreshRate,
        string gpuCurrentHorizontalResolution,
        string gpuCurrentVerticalResolution
        )
    {
        Console.Clear();

        ColorPerso.WriteLine("> GPU INFO : ", "Blue");

        Console.WriteLine("  ");
        Console.WriteLine("  ");

        Hook("~ GPU ~", "Blue");
        ColorPerso.WriteLine($"GPU Name                            = {gpuName}", "White");

        Console.WriteLine("  ");

        Hook("~ GPU ~", "Blue");
        ColorPerso.WriteLine($"GPU VRAM                            = {gpuAdapterRam} octets (bytes)", "White");

        Console.WriteLine("  ");

        Hook("~ GPU ~", "Blue");
        ColorPerso.WriteLine($"GPU Driver version                  = {gpuDriverVersion}", "White");

        Console.WriteLine("  ");

        Hook("~ GPU ~", "Blue");
        ColorPerso.WriteLine($"GPU Video Processor                 = {gpuVideoProcessor}", "White");

        Console.WriteLine("  ");

        Hook("~ GPU ~", "Blue");
        ColorPerso.WriteLine($"GPU Current refresh                 = {gpuCurrentRefreshRate} Hz", "White");

        Console.WriteLine("  ");

        Hook("~ GPU ~", "Blue");
        ColorPerso.WriteLine($"GPU Current horizontal resolution   = {gpuCurrentHorizontalResolution}p (Pixels)", "White");

        Console.WriteLine("  ");

        Hook("~ GPU ~", "Blue");
        ColorPerso.WriteLine($"GPU Current vertical resolution     = {gpuCurrentVerticalResolution}p (Pixels)", "White");

        Console.WriteLine("  ");

        Hook("~ 1 ~", "Blue");
        ColorPerso.WriteLine("Export in JSON", "White");

        Console.WriteLine("  ");

        Hook("0", "Blue");
        ColorPerso.WriteLine("Back", "White");
    }

    /// <summary>
    /// Displays RAM memory information in a stylized format.
    /// </summary>
    public static void ShowRAM(
        string ramCapacity,
        string ramSpeed,
        string ramManufacturer,
        string ramPartNumber,
        string ramSerialNumber,
        string ConfiguredClockSpeed
        )
    {
        Console.Clear();

        ColorPerso.WriteLine("> RAM INFO : ", "Green");

        Console.WriteLine("  ");
        Console.WriteLine("  ");

        Hook("~ RAM ~", "Green");
        ColorPerso.WriteLine($"RAM Capacity               = {ramCapacity} gb (GigaBytes)", "White");

        Console.WriteLine("  ");

        Hook("~ RAM ~", "Green");
        ColorPerso.WriteLine($"RAM Speed                  = {ramSpeed} MHz (MegeHertz)", "White");

        Console.WriteLine("  ");

        Hook("~ RAM ~", "Green");
        ColorPerso.WriteLine($"RAM Manufacturer           = {ramManufacturer}", "White");

        Console.WriteLine("  ");

        Hook("~ RAM ~", "Green");
        ColorPerso.WriteLine($"RAM Part Number            = {ramPartNumber}", "White");

        Console.WriteLine("  ");

        Hook("~ RAM ~", "Green");
        ColorPerso.WriteLine($"RAM Serial number          = {ramSerialNumber}", "White");

        Console.WriteLine("  ");

        Hook("~ RAM ~", "Green");
        ColorPerso.WriteLine($"RAM Configured clock speed = {ConfiguredClockSpeed} MHz (MegeHertz)", "White");

        Console.WriteLine("  ");

        Hook("~ 1 ~", "Green");
        ColorPerso.WriteLine("Export in JSON", "Green");

        Console.WriteLine("  ");

        Hook("0", "Green");
        ColorPerso.WriteLine("Back", "White");
    }

    /// <summary>
    /// Displays motherboard information in a stylized format.
    /// </summary>
    public static void ShowMOTHERBOARD(
        string mbManufacturer,
        string mbProduct,
        string mbSerialNumber
        )
    {
        Console.Clear();

        ColorPerso.WriteLine("> MOTHERBOARD INFO : ", "Magenta");

        Console.WriteLine("  ");

        Hook("~ Motherboard ~", "Magenta");
        ColorPerso.WriteLine($"Motherboard Manufacturer  = {mbManufacturer}", "White");

        Console.WriteLine("  ");

        Hook("~ Motherboard ~", "Magenta");
        ColorPerso.WriteLine($"Motherboard Product       = {mbProduct}", "White");

        Console.WriteLine("  ");

        Hook("~ Motherboard ~", "Magenta");
        ColorPerso.WriteLine($"Motherboard Serial Number = {mbSerialNumber}", "White");

        Console.WriteLine("  ");

        Hook("~ 1 ~", "Magenta");
        ColorPerso.WriteLine("Export in JSON", "White");

        Console.WriteLine("  ");

        Hook("0", "Magenta");
        ColorPerso.WriteLine("Back", "White");
    }

    /// <summary>
    /// Displays BIOS information in a stylized format.
    /// </summary>
    public static void ShowBIOS(
        string BIOSManufacturer,
        string BIOSSMBIOSBIOSVersion,
        string BIOSReleaseDate
        )
    {
        Console.Clear();

        ColorPerso.WriteLine("> BIOS INFO : ", "Cyan");

        Console.WriteLine("  ");
        Console.WriteLine("  ");

        Hook("~ BIOS ~", "Cyan");
        ColorPerso.WriteLine($"BIOS Manufacturer     = {BIOSManufacturer}", "White");

        Console.WriteLine("  ");

        Hook("~ BIOS ~", "Cyan");
        ColorPerso.WriteLine($"BIOS Version          = {BIOSSMBIOSBIOSVersion}", "White");

        Console.WriteLine("  ");

        Hook("~ BIOS ~", "Cyan");
        ColorPerso.WriteLine($"BIOS ReleaseDate      = {BIOSReleaseDate}", "White");

        Console.WriteLine("  ");

        Hook("~ 1 ~", "Cyan");
        ColorPerso.WriteLine("Export in JSON", "White");

        Console.WriteLine("  ");

        Hook("0", "Cyan");
        ColorPerso.WriteLine("Back", "White");
    }

    /// <summary>
    /// Displays storage disk information in a stylized format.
    /// </summary>
    /// <param name="diskCounter">The index of the disk being displayed.</param>
    public static void ShowDisk(
        string diskModel,
        string diskSize,
        string diskSerialNumber,
        string diskInterfaceType,
        string diskMediaType,
        int diskCounter
        )
    {
        Console.Clear();

        ColorPerso.WriteLine($"Disk {diskCounter} : ", "Cobalt");

        Console.WriteLine("  ");
        Console.WriteLine("  ");

        Hook("~ Disk ~", "Cobalt");
        ColorPerso.WriteLine($"Disk Model                = {diskModel}", "White");

        Console.WriteLine("  ");

        Hook("~ Disk ~", "Cobalt");
        ColorPerso.WriteLine($"Disk Size                 = {diskSize} gb (GigaBytes)", "White");

        Console.WriteLine("  ");

        Hook("~ Disk ~", "Cobalt");
        ColorPerso.WriteLine($"Disk Serial number        = {diskSerialNumber}", "White");

        Console.WriteLine("  ");

        Hook("~ Disk ~", "Cobalt");
        ColorPerso.WriteLine($"Disk Interface type       = {diskInterfaceType}", "White");

        Console.WriteLine("  ");

        Hook("~ Disk ~", "Cobalt");
        ColorPerso.WriteLine($"Disk Media Type           = {diskMediaType}", "White");

        Console.WriteLine("  ");

        Hook("~ 1 ~", "Cobalt");
        ColorPerso.WriteLine("Export in JSON", "White");

        Console.WriteLine("  ");

        Hook("0", "Cobalt");
        ColorPerso.WriteLine("Back", "White");

    }

    /// <summary>
    /// Displays Operating System information in a stylized format.
    /// </summary>
    public static void ShowOS(
        string caption,
        string version,
        string buildNumber,
        string osArchitecture,
        string serialNumber,
        string manufacturer,
        string windowsDirectory,
        string systemDirectory,
        string bootDevice,
        string csName,
        string systemDrive,
        string lastBootUpTime
    )
    {
        Console.Clear();

        ColorPerso.WriteLine("> OPERATING SYSTEM INFO :", "Emerald");

        Console.WriteLine("  ");

        Hook("~ OS ~", "Emerald");
        ColorPerso.WriteLine($"Name            = {caption}", "White");

        Console.WriteLine("  ");

        Hook("~ OS ~", "Emerald");
        ColorPerso.WriteLine($"Version         = {version}", "White");

        Console.WriteLine("  ");

        Hook("~ OS ~", "Emerald");
        ColorPerso.WriteLine($"Build           = {buildNumber}", "White");

        Console.WriteLine("  ");

        Hook("~ OS ~", "Emerald");
        ColorPerso.WriteLine($"Architecture    = {osArchitecture}", "White");

        Console.WriteLine("  ");

        Hook("~ OS ~", "Emerald");
        ColorPerso.WriteLine($"Serial Number   = {serialNumber}", "White");

        Console.WriteLine("  ");

        Hook("~ OS ~", "Emerald");
        ColorPerso.WriteLine($"Manufacturer    = {manufacturer}", "White");

        Console.WriteLine("  ");

        Hook("~ OS ~", "Emerald");
        ColorPerso.WriteLine($"Windows Dir     = {windowsDirectory}", "White");

        Console.WriteLine("  ");

        Hook("~ OS ~", "Emerald");
        ColorPerso.WriteLine($"System Dir      = {systemDirectory}", "White");

        Console.WriteLine("  ");

        Hook("~ OS ~", "Emerald");
        ColorPerso.WriteLine($"Boot Device     = {bootDevice}", "White");

        Console.WriteLine("  ");

        Hook("~ OS ~", "Emerald");
        ColorPerso.WriteLine($"PC Name         = {csName}", "White");

        Console.WriteLine("  ");

        Hook("~ OS ~", "Emerald");
        ColorPerso.WriteLine($"System Drive    = {systemDrive}", "White");

        Console.WriteLine("  ");

        Hook("~ OS ~", "Emerald");
        ColorPerso.WriteLine($"Last Boot       = {lastBootUpTime}", "White");

        Console.WriteLine("  ");

        Hook("~ 1 ~", "Emerald");
        ColorPerso.WriteLine("Export in JSON", "Emerald");

        Console.WriteLine("  ");

        Hook("0", "Emerald");
        ColorPerso.WriteLine("Back", "White");
    }

    /// <summary>
    /// Displays Network Adapter information in a stylized format.
    /// </summary>
    public static void ShowNetworkAdaptater(
        string description,
        string mac,
        string dhcpEnabled,
        string dhcpServer,
        string dnsHostName,
        string ip,
        string subnet,
        string gateway,
        string dns,
        string serviceName,
        string settingId,
        string dhcpStart,
        string dhcpEnd
    )
    {
        Console.Clear();

        ColorPerso.WriteLine("> Network Adapter INFO :", "Orange");

        Console.WriteLine("  ");

        Hook("~ Network ~", "Orange");
        ColorPerso.WriteLine($"Description              = {description}", "White");

        Console.WriteLine("  ");

        Hook("~ Network ~", "Orange");
        ColorPerso.WriteLine($"MAC Address              = {mac}", "White");

        Console.WriteLine("  ");

        Hook("~ Network ~", "Orange");
        ColorPerso.WriteLine($"DHCP Enabled             = {dhcpEnabled}", "White");

        Console.WriteLine("  ");

        Hook("~ Network ~", "Orange");
        ColorPerso.WriteLine($"DHCP Server              = {dhcpServer}", "White");

        Console.WriteLine("  ");

        Hook("~ Network ~", "Orange");
        ColorPerso.WriteLine($"DNS Host Name            = {dnsHostName}", "White");

        Console.WriteLine("  ");

        Hook("~ Network ~", "Orange");
        ColorPerso.WriteLine($"IP Address               = {ip}", "White");

        Console.WriteLine("  ");

        Hook("~ Network ~", "Orange");
        ColorPerso.WriteLine($"Subnet Mask              = {subnet}", "White");

        Console.WriteLine("  ");

        Hook("~ Network ~", "Orange");
        ColorPerso.WriteLine($"Gateway                  = {gateway}", "White");

        Console.WriteLine("  ");

        Hook("~ Network ~", "Orange");
        ColorPerso.WriteLine($"DNS Servers              = {dns}", "White");

        Console.WriteLine("  ");

        Hook("~ Network ~", "Orange");
        ColorPerso.WriteLine($"Service Name             = {serviceName}", "White");

        Console.WriteLine("  ");

        Hook("~ Network ~", "Orange");
        ColorPerso.WriteLine($"Setting ID               = {settingId}", "White");

        Console.WriteLine("  ");

        Hook("~ Network ~", "Orange");
        ColorPerso.WriteLine($"DHCP Lease Start         = {dhcpStart}", "White");

        Console.WriteLine("  ");

        Hook("~ Network ~", "Orange");
        ColorPerso.WriteLine($"DHCP Lease End           = {dhcpEnd}", "White");

        Console.WriteLine("  ");

        Hook("~ 1 ~", "Orange");
        ColorPerso.WriteLine("Export in JSON", "White");

        Console.WriteLine("  ");

        Hook("0", "Orange");
        ColorPerso.WriteLine("Back", "White");
    }

    /// <summary>
    /// Displays monitor hardware information in a stylized format.
    /// </summary>
    public static void ShowMonitor(
        string monitorName,
        string monitorScreenWidth,
        string ScreenHeight,
        string Description,
        string monitorPixelsPerXLogicalInch,
        string monitorPixelsPerYLogicalInch,
        string monitorMonitorManufacturer,
        string monitorBandwidth,
        string monitorDisplayType,
        string monitorMonitorType,
        string monitorSystemName
        )
    {
        Console.Clear();

        ColorPerso.WriteLine("> Monitor INFO :", "Lavender");

        Console.WriteLine("  ");
        Console.WriteLine("  ");

        Hook("~ Monitor ~", "Lavender");
        ColorPerso.WriteLine($"Monitor Name            = {monitorName}", "White");

        Console.WriteLine("  ");

        Hook("~ Monitor ~", "Lavender");
        ColorPerso.WriteLine($"Monitor Screen Width    = {monitorScreenWidth}", "White");

        Console.WriteLine("  ");

        Hook("~ Monitor ~", "Lavender");
        ColorPerso.WriteLine($"Monitor Screen Height   = {ScreenHeight}", "White");

        Console.WriteLine("  ");

        Hook("~ Monitor ~", "Lavender");
        ColorPerso.WriteLine($"Monitor Description     = {Description}", "White");

        Console.WriteLine("  ");

        Hook("~ Monitor ~", "Lavender");
        ColorPerso.WriteLine($"Monitor DPI height      = {monitorPixelsPerXLogicalInch} ppp (Pixel per Inch)", "White");

        Console.WriteLine("  ");

        Hook("~ Monitor ~", "Lavender");
        ColorPerso.WriteLine($"Monitor DPI width       = {monitorPixelsPerYLogicalInch} ppp (Pixel per Inch)", "White");

        Console.WriteLine("  ");

        Hook("~ Monitor ~", "Lavender");
        ColorPerso.WriteLine($"Monitor Manufacturer    = {monitorMonitorManufacturer}", "White");

        Console.WriteLine("  ");

        Hook("~ Monitor ~", "Lavender");
        ColorPerso.WriteLine($"Monitor Band width      = {monitorBandwidth}", "White");

        Console.WriteLine("  ");

        Hook("~ Monitor ~", "Lavender");
        ColorPerso.WriteLine($"Monitor Display type    = {monitorDisplayType}", "White");

        Console.WriteLine("  ");

        Hook("~ Monitor ~", "Lavender");
        ColorPerso.WriteLine($"Monitor Type            = {monitorMonitorType}", "White");

        Console.WriteLine("  ");

        Hook("~ Monitor ~", "Lavender");
        ColorPerso.WriteLine($"Monitor System name     = {monitorSystemName}", "White");

        Console.WriteLine("  ");

        Hook("~ 1 ~", "Lavender");
        ColorPerso.WriteLine("Export in JSON", "Lavender");

        Console.WriteLine("  ");

        Hook("0", "Lavender");
        ColorPerso.WriteLine("Back", "White");
    }

    /// <summary>
    /// Draws a UI 'hook' indicator for menu options.
    /// </summary>
    /// <param name="Name">The label text to display.</param>
    /// <param name="color">The color of the hook.</param>
    public static void Hook(string Name, string color)
    {
        ColorPerso.Write("[", color);
        ColorPerso.Write(Name, "LightGoldenrodYellow");
        ColorPerso.Write("] ", color);
        Console.ForegroundColor = ConsoleColor.White;
    }

    /// <summary>
    /// Displays the main menu of the application.
    /// </summary>
    /// <param name="path">The file path to the title text file.</param>
    public static void MainMenu(string path)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Clear();

        Console.WriteLine(" ");
        Console.WriteLine(" ");

        string text = File.ReadAllText(path);

        // Animate the title text with a blue gradient
        for (int i = 0; i < text.Length; i++)
        {
            double t = (double)i / (text.Length - 1);

            int r = (int)(10 + 20 * t);
            int g = (int)(40 + 140 * t);
            int b = (int)(120 + 135 * t);

            Console.Write($"\x1b[38;2;{r};{g};{b}m{text[i]}");
        }

        Console.WriteLine("  ");
        Console.WriteLine("  ");
        ColorPerso.WriteLine("═══════════════════════════════════════════════════════════════════════════════════════════════════════════════════════", "RoyalBlue");
        ColorPerso.WriteLine("                                              System Monitor v1.0 ", "RoyalBlue");
        ColorPerso.WriteLine("═══════════════════════════════════════════════════════════════════════════════════════════════════════════════════════", "RoyalBlue");

        Console.WriteLine("  ");

        Hook("~ 1 ~", "DarkTurquoise");
        ColorPerso.WriteLine("System Components", "White");

        Console.WriteLine("  ");

        Hook("~ 2 ~", "DarkTurquoise");
        ColorPerso.WriteLine("Performance Monitor", "White");

        Console.WriteLine("  ");

        Hook("~ 3 ~", "DarkTurquoise");
        ColorPerso.WriteLine("Network Information", "White");

        Console.WriteLine("  ");

        Hook("~ 4 ~", "DarkTurquoise");
        ColorPerso.WriteLine("OS Information", "White");

        Console.WriteLine("  ");

        Hook("~ 0 ~", "DarkTurquoise");
        ColorPerso.WriteLine("Exit", "White");

        Console.WriteLine("  ");

        ColorPerso.WriteLine("═══════════════════════════════════════════════════════════════════════════════════════════════════════════════════════", "RoyalBlue");
        ColorPerso.WriteLine(" Select option >", "RoyalBlue");
        ColorPerso.WriteLine("═══════════════════════════════════════════════════════════════════════════════════════════════════════════════════════", "RoyalBlue");
    }

    /// <summary>
    /// Displays the sub-menu for viewing specific system components.
    /// </summary>
    public static void MenuSystemComponents()
    {
        Console.Clear();

        string title = File.ReadAllText("Utils/SystemMonitorTitle.txt");

        Console.WriteLine(" ");
        Console.WriteLine(" ");

        // Apply animated gradient to the title
        for (int i = 0; i < title.Length; i++)
        {
            double t = (double)i / (title.Length - 1);

            int r = (int)(10 + 20 * t);
            int g = (int)(40 + 140 * t);
            int b = (int)(120 + 135 * t);

            Console.Write($"\x1b[38;2;{r};{g};{b}m{title[i]}");
        }

        Console.WriteLine(" ");
        ColorPerso.WriteLine("═══════════════════════════════════════════════════════════════════════════════════════════════════════════════════════", "RoyalBlue");
        ColorPerso.WriteLine("                                              System Monitor v1.0 ", "RoyalBlue");
        ColorPerso.WriteLine("═══════════════════════════════════════════════════════════════════════════════════════════════════════════════════════", "RoyalBlue");

        Console.WriteLine(" ");

        Hook("~ 1 ~", "RoyalBlue");
        ColorPerso.WriteLine("CPU Information", "White");

        Console.WriteLine(" ");

        Hook("~ 2 ~", "RoyalBlue");
        ColorPerso.WriteLine("GPU Information", "White");

        Console.WriteLine(" ");

        Hook("~ 3 ~", "RoyalBlue");
        ColorPerso.WriteLine("RAM Information", "White");

        Console.WriteLine(" ");

        Hook("~ 4 ~", "RoyalBlue");
        ColorPerso.WriteLine("Disk Information", "White");

        Console.WriteLine(" ");

        Hook("~ 5 ~", "RoyalBlue");
        ColorPerso.WriteLine("Monitor Information", "White");

        Console.WriteLine(" ");

        Hook("~ 6 ~", "RoyalBlue");
        ColorPerso.WriteLine("Motherboard Information", "White");

        Console.WriteLine(" ");

        Hook("~ 7 ~", "RoyalBlue");
        ColorPerso.WriteLine("BIOS Information", "White");

        Console.WriteLine(" ");

        Hook("~ 0 ~", "RoyalBlue");
        ColorPerso.WriteLine("Back", "White");

        Console.WriteLine(" ");

        ColorPerso.WriteLine("═══════════════════════════════════════════════════════════════════════════════════════════════════════════════════════", "RoyalBlue");
        ColorPerso.WriteLine(" Select option >", "RoyalBlue");
        ColorPerso.WriteLine("═══════════════════════════════════════════════════════════════════════════════════════════════════════════════════════", "RoyalBlue");
    }

    /// <summary>
    /// Displays a loading animation while system modules are being initialized.
    /// </summary>
    public static void Loading()
    {
        Console.Clear();
        Console.CursorVisible = false;

        string[] frames = { "⠋","⠙","⠹","⠸","⠼","⠴","⠦","⠧","⠇","⠏" };

        int frame = 0;
        double hue = 0;

        for (int i = 0; i < 20; i++)
        {
            // Rainbow blue smooth transition
            int r = (int)(10 + 20 * Math.Sin(hue));
            int g = (int)(120 + 80 * Math.Sin(hue + 1));
            int b = (int)(200 + 55 * Math.Sin(hue + 2));

            r = Math.Clamp(r, 0, 255);
            g = Math.Clamp(g, 0, 255);
            b = Math.Clamp(b, 0, 255);

            Console.SetCursorPosition(0, 0);

            Console.Write(
                $"\x1b[38;2;{r};{g};{b}m" +
                $" {frames[frame]}  Loading system modules..." +
                "\x1b[0m"
            );

            frame = (frame + 1) % frames.Length;
            hue += 0.08;

            Thread.Sleep(45);
        }
    }

    /// <summary>
    /// Displays a loading animation for the JSON export process.
    /// </summary>
    public static void LoadingJsonExport()
    {
        Console.Clear();
        Console.CursorVisible = false;

        string[] frames = { "⠋","⠙","⠹","⠸","⠼","⠴","⠦","⠧","⠇","⠏" };

        int frame = 0;
        double hue = 0;

        for (int i = 0; i < 20; i++)
        {
            // Rainbow blue smooth transition
            int r = (int)(10 + 20 * Math.Sin(hue));
            int g = (int)(120 + 80 * Math.Sin(hue + 1));
            int b = (int)(200 + 55 * Math.Sin(hue + 2));

            r = Math.Clamp(r, 0, 255);
            g = Math.Clamp(g, 0, 255);
            b = Math.Clamp(b, 0, 255);

            Console.SetCursorPosition(0, 0);

            Console.Write(
                $"\x1b[38;2;{r};{g};{b}m" +
                $" {frames[frame]}  Loading Json Export..." +
                "\x1b[0m"
            );

            frame = (frame + 1) % frames.Length;
            hue += 0.08;

            Thread.Sleep(45);
        }
    }

    /// <summary>
    /// Displays the GPU temperature.
    /// </summary>
    /// <param name="temp">The temperature string to display.</param>
    public static void ShowTemperature(string temp)
    {
        Hook("~ GPU Temp ~", "Caramel");
        ColorPerso.WriteLine(temp, "White");
    }

    /// <summary>
    /// Generates a visual progress bar representation for component usage.
    /// </summary>
    /// <param name="Usage">The current percentage usage.</param>
    /// <param name="composant">The name of the component.</param>
    /// <returns>A formatted string representing the progress bar.</returns>
    public static string DrawCpuBar(float? Usage, string composant)
    {
        int width = 30;

        if (!Usage.HasValue)
            return $"{composant} Usage : [------------------------------] N/A";

        float value = Math.Clamp(Usage.Value / 100f, 0f, 1f);
        int filled = (int)(value * width);

        return $"{composant} Usage : ["
            + new string('█', filled)
            + new string('-', width - filled)
            + $"] {Usage.Value:0.0}%";
    }

    // Historical data storage for graphs
    static List<float> cpuHistory = new();
    static List<float> gpuHistory = new();
    static List<float> ramHistory = new();

    /// <summary>
    /// Displays the performance monitoring screen with bar charts and live graphs.
    /// </summary>
    /// <param name="CPUUsage">Current CPU usage.</param>
    /// <param name="GPUUsage">Current GPU usage.</param>
    /// <param name="RAMUsage">Current RAM usage.</param>
    public static void MonitorPerformance(float? CPUUsage, float? GPUUsage, float? RAMUsage)
    {
        string cpu = DrawCpuBar(CPUUsage, "CPU");
        var Cpu = new Text(
                $"{cpu}",
                new Style(foreground: Color.Cyan)
            );
        string gpu = DrawCpuBar(GPUUsage, "GPU");
        var Gpu = new Text(
                $"{gpu}",
                new Style(foreground: Color.Cyan)
            );
        string ram = DrawCpuBar(RAMUsage, "RAM");
        var RAM = new Text(
                $"{ram}",
                new Style(foreground: Color.Cyan)
            );
        string title = File.ReadAllText("Utils/ComposantsMonitoring.txt");
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Clear();
        Console.WriteLine(" ");
        Console.WriteLine(" ");
        
        // Animated title
        for (int i = 0; i < title.Length; i++)
        {
            double t = (double)i / (title.Length - 1);

            int r = (int)(10 + 20 * t);
            int g = (int)(40 + 140 * t);
            int b = (int)(120 + 135 * t);

            Console.Write($"\x1b[38;2;{r};{g};{b}m{title[i]}");
        }
        ColorPerso.WriteLine("═══════════════════════════════════════════════════════════════════════════════════════════════════════════════════════", "RoyalBlue");
        ColorPerso.WriteLine("                                                 COMPOSANTS MONITORING                                                 ", "RoyalBlue");
        ColorPerso.WriteLine("═══════════════════════════════════════════════════════════════════════════════════════════════════════════════════════", "RoyalBlue");
        Hook("0", "RoyalBlue");
        ColorPerso.WriteLine("Back", "White");
        
        var grid = new Grid();
        grid.AddColumn();
        grid.AddRow(Cpu);
        grid.AddRow(Gpu);
        grid.AddRow(RAM);
        
        cpuHistory.Add(CPUUsage ?? 0);
        gpuHistory.Add(GPUUsage ?? 0);
        ramHistory.Add(RAMUsage ?? 0);

        // Keep history size within limits
        if (cpuHistory.Count > 70) cpuHistory.RemoveAt(0);
        if (gpuHistory.Count > 70) gpuHistory.RemoveAt(0);
        if (ramHistory.Count > 70) ramHistory.RemoveAt(0);

        var panel = new Panel(
            new Rows(
                new Markup("[Cyan]CPU[/]"),
                new Markup($"[Cyan]{DrawGraph(cpuHistory)}[/]"),
                new Markup("[Cyan]GPU[/]"),
                new Markup($"[Cyan]{DrawGraph(gpuHistory)}[/]"),
                new Markup("[Cyan]RAM[/]"),
                new Markup($"[Cyan]{DrawGraph(ramHistory)}[/]"))
                )
            .Header("[bold blue]SYSTEM MONITOR GRAPH[/]")
            .Border(BoxBorder.Rounded)
            .BorderStyle(new Style(Color.Blue));

        var panel1 = new Panel(
            grid
            )
            .Header("[bold blue]SYSTEM MONITOR BAR[/]")
            .Border(BoxBorder.Rounded)
            .BorderStyle(new Style(Color.Blue));

        AnsiConsole.Write(panel);
        AnsiConsole.Write(panel1);
    }

    /// <summary>
    /// Generates a block-based ASCII graph representation from numerical data.
    /// </summary>
    /// <param name="data">List of usage values.</param>
    /// <returns>A string of block characters.</returns>
    public static string DrawGraph(List<float> data)
    {
        if (data.Count == 0) return "";

        char[] blocks = { '▁', '▂', '▃', '▄', '▅', '▆', '▇', '█' };
        float max = 100f;
        string result = "";

        foreach (var v in data)
        {
            int index = (int)((v / max) * (blocks.Length - 1));
            index = Math.Clamp(index, 0, blocks.Length - 1);
            result += blocks[index];
        }

        return result;
    }

    /// <summary>
    /// Displays a progress bar animation with color transitions.
    /// </summary>
    public static void RunLoader()
    {
        int total = 30; // Max bar size

        for (int step = 1; step <= 3; step++)
        {
            Console.Clear();

            ConsoleColor color = step switch
            {
                1 => ConsoleColor.Red,
                2 => ConsoleColor.Yellow,
                3 => ConsoleColor.Green,
                _ => ConsoleColor.White
            };

            for (int i = 1; i <= total; i++)
            {
                Console.Clear();

                int progress = i;
                string bar = new string('#', progress).PadRight(total, '-');

                Console.ForegroundColor = color;

                Console.Write($"Step {step}/3 [");
                Console.Write(bar);
                Console.ResetColor();
                Console.Write($"] {(progress * 100) / total}%");

                Thread.Sleep(5);
            }
        }
    }
}
