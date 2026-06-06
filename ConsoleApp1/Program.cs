
using ConsoleApp1;
using InfoSystem;
using LibreHardwareMonitor.Hardware;
using Microsoft.Data.Sqlite;
using Perso;
using Spectre.Console;
using System.Management;
using System.Text.Json;


public class ProgramMain
{
    public async static Task Main(string[] args)
    {
        Console.Title = "PC-ANALYZER";
        await Menu.Home();
        //var connection = new SqliteConnection("Data Source=database.db");

        //connection.Open();

        //string sql = @"
        //    CREATE TABLE IF NOT EXISTS Benchmarks (
        //        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        //        Cpu TEXT NOT NULL,
        //        Gpu TEXT NOT NULL,
        //        Ram INTEGER NOT NULL,
        //        Score INTEGER NOT NULL
        //    );";

        //using var command = new SqliteCommand(sql, connection);
        //command.ExecuteNonQuery();
    }
}

    