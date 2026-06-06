using LibreHardwareMonitor.Hardware;
using Perso;

namespace ConsoleApp1;

/// <summary>
/// Provides methods to monitor hardware performance using the LibreHardwareMonitor library.
/// </summary>
public static class GetPerf
{
    // Random instance (currently unused, but preserved)
    static Random rnd = new Random();

    /// <summary>
    /// Configures and initializes the computer hardware monitor.
    /// </summary>
    public static readonly Computer computer = new()
    {
        IsCpuEnabled = true,
        IsGpuEnabled = true,
        IsMemoryEnabled = true
    };

    /// <summary>
    /// Initializes the hardware monitoring system.
    /// </summary>
    public static void HardwareMonitor()
    {
        computer.Open();
    }

    /// <summary>
    /// Updates the state of all detected hardware components.
    /// </summary>
    public static void Update()
    {
        foreach (IHardware hardware in computer.Hardware)
        {
            hardware.Update();
        }
    }

    /// <summary>
    /// Retrieves the current load percentage for CPU, GPU, and RAM.
    /// </summary>
    /// <returns>A tuple containing CPU, GPU, and RAM usage as nullable floats.</returns>
    public static (float? Cpu, float? Gpu, float? Ram) GetUsage()
    {
        float? cpu = null;
        float? gpu = null;
        float? ram = null;

        foreach (var hardware in computer.Hardware)
        {
            hardware.Update();

            foreach (var sensor in hardware.Sensors)
            {
                if (sensor.SensorType != SensorType.Load)
                    continue;

                string name = sensor.Name.ToLower();

                // CPU usage
                if (name.Contains("cpu total"))
                    cpu = sensor.Value;

                // RAM usage
                else if (name == "memory")
                    ram = sensor.Value;

                // Refresh hardware state before checking GPU
                hardware.Update();

                // Check again to ensure we have the latest data
                if (sensor.SensorType != SensorType.Load)
                    continue;

                name = sensor.Name.ToLower();

                // Detect NVIDIA gaming load/GPU 3D load
                if (name.Contains("d3d 3d") ||
                    name.Contains("gpu 3d") ||
                    name.Contains("3d"))
                {
                    gpu = Math.Max(gpu ?? 0, sensor.Value ?? 0);
                }
            }
        }
        return (cpu, gpu, ram);
    }
}
