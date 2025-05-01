using badmintonDB.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace badmintonDB.Presentation
{
    public partial class frmResultPlayers : Form
    {
        private Player _player;
        private int _seasonId;

        public frmResultPlayers(Player player, int seasonId)
        {
            InitializeComponent();
            _player = player;
            _seasonId = seasonId;
        }

        private void frmResultPlayers_Load(object sender, EventArgs e)
        {
            Season season = new Season(_seasonId);
            List<Match> playerMatches;

            try
            {
                playerMatches = season.ReadMatchesByPlayer(_player);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading matches: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            
            List<Match> bestMatches = new List<Match>();

            foreach (Match match in playerMatches)
            {
                bool exists = false;

                for (int i = 0; i < bestMatches.Count; i++)
                {
                    Match existing = bestMatches[i];

                    if (existing.tournamentMatch.IdTournament == match.tournamentMatch.IdTournament)
                    {
                        if (CompareRounds(match.round, existing.round) > 0)
                        {
                            bestMatches[i] = match; 
                        }
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    bestMatches.Add(match);
                }
            }

            
            foreach (Match match in bestMatches)
            {
                Player rival;
                try
                {
                    rival = season.GetOpponentInMatch(match.idMatch, _player.IdPlayer);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading rival: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    continue;
                }

                string result = (match.winner.IdPlayer == _player.IdPlayer && match.round == 'F') ? "Won" : "Lost";
                string round = GetRoundName(match.round);

                dataGridView1.Rows.Add(
                    match.tournamentMatch.TournamentName,
                    result,
                    round,
                    rival != null ? rival.PlayerName : "Unknown"
                );
            }
        }

        private int CompareRounds(char r1, char r2)
        {
            return GetRoundValue(r1) - GetRoundValue(r2);
        }

        private int GetRoundValue(char r)
        {
            if (r == 'Q') return 1;
            if (r == 'S') return 2;
            if (r == 'F') return 3;
            return 0;
        }

        private string GetRoundName(char round)
        {
            switch (round)
            {
                case 'Q': return "Quarterfinal";
                case 'S': return "Semifinals";
                case 'F': return "Final";
                default: return "Unknown";
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
