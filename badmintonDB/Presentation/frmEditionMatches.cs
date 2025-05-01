using badmintonDB.Domain;
using badmintonDB.Persistence;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace badmintonDB.Presentation
{
    public partial class frmEditionMatches : Form
    {
        private int seasonId;
        private int tournamentId;

        public frmEditionMatches(int seasonId, int tournamentId)
        {
            InitializeComponent();
            this.seasonId = seasonId;
            this.tournamentId = tournamentId;
            this.Load += frmEditionMatches_Load;
        }

        private void frmEditionMatches_Load(object sender, EventArgs e)
        {
            Season season = new Season();
            List<Match> allMatches = season.ReadAllMatches();

            lstQuarterfinals.Items.Clear();
            lstSemifinals.Items.Clear();
            lstFinal.Items.Clear();
            label5.Text = "";

            foreach (Match match in allMatches)
            {
                if (match.seasonMatch.IdSeason == seasonId &&
                    match.tournamentMatch.IdTournament == tournamentId)
                {
                    List<string[]> plays = season.GetRawPlaysByMatchId(match.idMatch);

                    if (plays.Count < 2) continue;

                    Player p1 = new Player(Convert.ToInt32(plays[0][0]));
                    Player p2 = new Player(Convert.ToInt32(plays[1][0]));
                    try
                    {
                        p1.ReadPlayerById(p1.IdPlayer);
                        p2.ReadPlayerById(p2.IdPlayer);

                    }
                    catch (FormatException ex)
                    {
                        MessageBox.Show($"Error reading player by ID: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        continue;
                    }
                    

                    string set1 = $"{plays[0][2]}-{plays[1][2]}";
                    string set2 = $"{plays[0][3]}-{plays[1][3]}";
                    string result = $"[{p1.PlayerName} vs {p2.PlayerName}] Sets: {set1}, {set2}";

                    if (!string.IsNullOrEmpty(plays[0][4]) && !string.IsNullOrEmpty(plays[1][4]))
                    {
                        result += $", {plays[0][4]}-{plays[1][4]}";
                    }

                    string winnerName = (match.winner.IdPlayer == p1.IdPlayer) ? p1.PlayerName : p2.PlayerName;
                    result += $" | Winner: {winnerName}";

                    switch (match.round)
                    {
                        case 'Q': lstQuarterfinals.Items.Add(result); break;
                        case 'S': lstSemifinals.Items.Add(result); break;
                        case 'F':
                            lstFinal.Items.Add(result);
                            label5.Text = " " + winnerName;
                            break;
                    }
                }
            }
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lstSemifinals_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lstFinal_SelectedIndexChanged(object sender, EventArgs e) { }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void frmEditionMatches_Load_1(object sender, EventArgs e)
        {

        }
    }
}
