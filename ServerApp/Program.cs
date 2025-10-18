using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace ServerApp
{
    [Serializable]
    public class FootballTeam
    {
        public string Name { get; set; }
        public string Country { get; set; }
        public byte[] Logo { get; set; }
        public string[] Players { get; set; }
    }

    class Program
    {
        static readonly string DataFile = "teams.json";
        static List<FootballTeam> teams = new();

        static void Main()
        {
            LoadTeams();
            TcpListener listener = new TcpListener(IPAddress.Any, 5000);
            listener.Start();
            Console.WriteLine("Сервер запущено. Очiкування клiєнтiв...");
            while (true)
            {
                var client = listener.AcceptTcpClient();
                Console.WriteLine("Клiєнт пiдключився");
                new Thread(() => HandleClient(client)).Start();
            }
        }
        static void HandleClient(TcpClient client)
        {
            using var stream = client.GetStream();
            using var reader = new StreamReader(stream, Encoding.UTF8);
            using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

            string? request = reader.ReadLine();
            Console.WriteLine($"Запит: {request}");

            if (request == "LIST")
            {
                string json = JsonSerializer.Serialize(teams);
                writer.WriteLine(json);
            }
            else if (request!.StartsWith("SEARCH "))
            {
                string player = request.Substring(7);
                var result = teams
                    .Where(t => t.Players.Any(p => p.Equals(player, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
                string json = JsonSerializer.Serialize(result);
                writer.WriteLine(json);
            }
            else
            {
                writer.WriteLine("UNKNOWN");
            }

            client.Close();
        }

        static void LoadTeams()
        {
            if (File.Exists(DataFile))
            {
                string json = File.ReadAllText(DataFile);
                teams = JsonSerializer.Deserialize<List<FootballTeam>>(json)!;
                Console.WriteLine("Данi завантажено з teams.json");
            }
            else
            {
                teams = new List<FootballTeam>
                {
                    new FootballTeam
                    {
                        Name = "Barcelona",
                        Country = "Spain",
                        Logo = File.ReadAllBytes("barcelona.png"),
                        Players = new[] {"Messi", "Suarez", "Pique"}
                    },
                    new FootballTeam
                    {
                        Name = "Liverpool",
                        Country = "England",
                        Logo = File.ReadAllBytes("liverpool.png"),
                        Players = new[] {"Salah", "Van Dijk", "Alisson"}
                    },
                    new FootballTeam
                    {
                        Name = "Real Madrid",
                        Country = "Spain",
                        Logo = File.ReadAllBytes("realmadrid.png"),
                        Players = new[] {"Mbappe", "Lunin", "Alaba"}
                    },
                    new FootballTeam
                    {
                        Name = "Manchester City",
                        Country = "England",
                        Logo = File.ReadAllBytes("manchestercity.png"),
                        Players = new[] { "Haaland", "Rodri", "Phil Foden" }
                    }
                };
                File.WriteAllText(DataFile, JsonSerializer.Serialize(teams));
                Console.WriteLine("Створено teams.json");
            }
        }
    }
}

