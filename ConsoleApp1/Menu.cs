using ConsoleApp1;
using ExportJson;
using InfoSystem;
using Perso;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp1;

/// <summary>
/// Manages the application's user interface navigation and menu system.
/// </summary>
class Menu
{
    /// <summary>
    /// Displays and processes the main application menu.
    /// </summary>
    public static async Task Home()
    {
        while (true)
        {
            Classe.MainMenu("Utils/title.txt");

            ConsoleKey key = Console.ReadKey(true).Key;

            // Handle main menu navigation
            switch (key)
            {
                case ConsoleKey.D1:
                    // Display sub-menu for component information
                    Classe.MenuSystemComponents();

                    ConsoleKey choiceComponentes = Console.ReadKey(true).Key;

                    switch (choiceComponentes)
                    {
                        case ConsoleKey.D1:
                            Classe.RunLoader();
                            var (Name, Data) = SystemInfo.GetCpuInfo();

                            ConsoleKey exit = Console.ReadKey(true).Key;
                            if (exit == ConsoleKey.D0) break;
                            if (exit == ConsoleKey.D1)
                            {
                                FileExportJson.CreateAndExportJson(Name, Data, "CPU", "No");
                                Classe.LoadingJsonExport();
                            }
                            break;

                        case ConsoleKey.D2:
                            Classe.RunLoader();
                            (Name, Data) = SystemInfo.GetGpuInfo();

                            exit = Console.ReadKey(true).Key;
                            if (exit == ConsoleKey.D0) break;
                            if (exit == ConsoleKey.D1)
                            {
                                FileExportJson.CreateAndExportJson(Name, Data, "GPU", "No");
                                Classe.LoadingJsonExport();
                            }
                            break;

                        case ConsoleKey.D3:
                            Classe.RunLoader();
                            (Name, Data) = SystemInfo.GetRAMInfo();

                            exit = Console.ReadKey(true).Key;
                            if (exit == ConsoleKey.D0) break;
                            if (exit == ConsoleKey.D1)
                            {
                                FileExportJson.CreateAndExportJson(Name, Data, "RAM", "No");
                                Classe.LoadingJsonExport();
                            }
                            break;

                        case ConsoleKey.D4:
                            Classe.RunLoader();
                            (Name, Data) = SystemInfo.GetDiskInfo();

                            exit = Console.ReadKey(true).Key;
                            if (exit == ConsoleKey.D0) break;
                            if (exit == ConsoleKey.D1)
                            {
                                FileExportJson.CreateAndExportJson(Name, Data, "DISK", "Yes");
                                Classe.LoadingJsonExport();
                            }
                            break;

                        case ConsoleKey.D5:
                            Classe.RunLoader();
                            (Name, Data) = SystemInfo.GetMonitorInfo();

                            exit = Console.ReadKey(true).Key;
                            if (exit == ConsoleKey.D0) break;
                            if (exit == ConsoleKey.D1)
                            {
                                FileExportJson.CreateAndExportJson(Name, Data, "MONITOR", "No");
                                Classe.LoadingJsonExport();
                            }
                            break;

                        case ConsoleKey.D6:
                            Classe.RunLoader();
                            (Name, Data) = SystemInfo.GetMotherBoardInfo();

                            exit = Console.ReadKey(true).Key;
                            if (exit == ConsoleKey.D0) break;
                            if (exit == ConsoleKey.D1)
                            {
                                FileExportJson.CreateAndExportJson(Name, Data, "MOTHERBOARD", "No");
                                Classe.LoadingJsonExport();
                            }
                            break;

                        case ConsoleKey.D7:
                            Classe.RunLoader();
                            (Name, Data) = SystemInfo.GetBIOSInfo();

                            exit = Console.ReadKey(true).Key;
                            if (exit == ConsoleKey.D0) break;
                            if (exit == ConsoleKey.D1)
                            {
                                FileExportJson.CreateAndExportJson(Name, Data, "BIOS", "No");
                                Classe.LoadingJsonExport();
                            }
                            break;

                        case ConsoleKey.D8:
                            Classe.RunLoader();
                            // Benchmark logic to be implemented
                            break;

                        case ConsoleKey.D0:
                            break;
                    }
                    break;

                case ConsoleKey.D2:
                    // Performance Monitoring Loop
                    GetPerf.HardwareMonitor();
                    while (true)
                    {
                        var (Cpu, Gpu, RAM) = GetPerf.GetUsage();
                        Classe.MonitorPerformance(Cpu, Gpu, RAM);

                        if (Console.KeyAvailable)
                        {
                            key = Console.ReadKey(true).Key;
                            if (key == ConsoleKey.D0) break;
                        }
                        Thread.Sleep(100);
                    }
                    break;

                case ConsoleKey.D3:
                    // Network Information
                    Classe.RunLoader();
                    var (name, data) = SystemInfo.GetNetworkInfo();

                    while (true)
                    {
                        key = Console.ReadKey(true).Key;
                        if (key == ConsoleKey.D0) break;
                        if (key == ConsoleKey.D1)
                        {
                            FileExportJson.CreateAndExportJson(name, data, "OS", "No");
                            Classe.LoadingJsonExport();
                        }
                        break;
                    }
                    break;

                case ConsoleKey.D4:
                    // OS Information
                    Classe.RunLoader();
                    (name, data) = SystemInfo.GetOSInfo();

                    while (true)
                    {
                        key = Console.ReadKey(true).Key;
                        if (key == ConsoleKey.D0) break;
                        if (key == ConsoleKey.D1)
                        {
                            FileExportJson.CreateAndExportJson(name, data, "OS", "No");
                            Classe.LoadingJsonExport();
                        }
                        break;
                    }
                    break;

                case ConsoleKey.D0:
                    // Exit the application
                    Environment.Exit(0);
                    break;
            }
        }
    }
}
