using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using System.Drawing;

namespace ClientApp
{
    [Serializable]
    public class FootballTeam
    {
        public string Name { get; set; }
        public string Country { get; set; }
        public byte[] Logo { get; set; }
        public string[] Players { get; set; }
    }

    public partial class Form1 : Form
    {
        private List<FootballTeam> teams = new();

        public Form1()
        {
            InitializeComponent();
            btnList.Click += BtnList_Click;
            btnSearch.Click += BtnSearch_Click;
            lstTeams.SelectedIndexChanged += LstTeams_SelectedIndexChanged;
        }

        private void BtnList_Click(object sender, EventArgs e)
        {
            teams = SendCommand("LIST");
            DisplayTeams(teams);
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string player = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(player))
            {
                MessageBox.Show("¬ведiть iм'€ гравц€!");
                return;
            }

            teams = SendCommand($"SEARCH {player}");
            DisplayTeams(teams);
        }

        private List<FootballTeam> SendCommand(string command)
        {
            try
            {
                using var client = new TcpClient("127.0.0.1", 5000);
                using var stream = client.GetStream();
                using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
                using var reader = new StreamReader(stream, Encoding.UTF8);

                writer.WriteLine(command);
                string json = reader.ReadToEnd();

                if (string.IsNullOrWhiteSpace(json))
                    return new List<FootballTeam>();

                return JsonSerializer.Deserialize<List<FootballTeam>>(json)!;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ѕомилка: {ex.Message}");
                return new List<FootballTeam>();
            }
        }

        private void DisplayTeams(List<FootballTeam> teams)
        {
            lstTeams.Items.Clear();
            lblInfo.Text = "";
            picLogo.Image = null;

            foreach (var t in teams)
                lstTeams.Items.Add(t.Name);

            if (teams.Count > 0)
                ShowTeam(teams[0]);
        }

        private void LstTeams_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstTeams.SelectedIndex < 0 || lstTeams.SelectedIndex >= teams.Count)
                return;
            ShowTeam(teams[lstTeams.SelectedIndex]);
        }

        private void ShowTeam(FootballTeam team)
        {
            lblInfo.Text = $"{team.Name} ({team.Country})\n√равцi: {string.Join(", ", team.Players)}";

            if (team.Logo?.Length > 0)
            {
                using var ms = new MemoryStream(team.Logo);
                picLogo.Image = Image.FromStream(ms);
            }
            else
            {
                picLogo.Image = null;
            }
        }
    }
}
