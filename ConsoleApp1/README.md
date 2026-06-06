# Pc_Analyzer - System Monitor

A C# console application designed to monitor, analyze, and export hardware and system information for Windows systems. 
This project was created as part of my learning journey in C# as an adolescent developer.

## Features

- **Hardware Analysis**: Detailed information about CPU, GPU, RAM, Motherboard, BIOS, Disks, and Monitors.
- **System Information**: Comprehensive OS details and Network adapter configurations.
- **Real-time Performance**: Live monitoring with visual bar charts and graphs for CPU, GPU, and RAM usage.
- **JSON Export**: Easily export system reports to structured JSON files for backup or analysis.
- **Interactive UI**: A modern, visual-focused console interface built with `Spectre.Console`.

## Prerequisites

- Windows Operating System
- .NET SDK (Compatible with .NET 10.0)

## Project Structure

This project is organized into modular components:

- **Classe.cs**: Contains the UI display logic and console formatting using `Spectre.Console`.
- **SystemInfo.cs**: Handles WMI (Windows Management Instrumentation) queries to retrieve system hardware data.
- **PerformanceMonitor.cs**: Integrates with `LibreHardwareMonitor` to track real-time hardware usage.
- **ExportJson.cs**: Manages the serialization and export of system data to JSON.
- **Menu.cs**: Manages application navigation and the main user interaction loop.
- **Color.cs**: Helper class for custom console color styling.

## Usage

1. Build and run the project using your preferred IDE (e.g., Visual Studio).
2. Follow the on-screen menu to navigate between System Information, Performance Monitoring, and Export options.


