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
            SeasonDAO dao = new SeasonDAO();

            List<Match> playerMatches = dao.ReadMatchesByPlayerAndSeason(_player, _seasonId);

            HashSet<int> tournamentsHandled = new HashSet<int>();

            foreach (Match match in playerMatches)
            {
                if (!tournamentsHandled.Contains(match.tournamentMatch.IdTournament))
                {
                    tournamentsHandled.Add(match.tournamentMatch.IdTournament);

                    Player rival = dao.GetOpponent(match.idMatch, _player.IdPlayer);

                    string result = (match.winner.IdPlayer == _player.IdPlayer && match.round == 'F') ? "Won" : "Lost";
                    string round = GetRoundName(match.round);

                    dataGridView1.Rows.Add(
                        match.tournamentMatch.TournamentName,
                        result,
                        round,
                        rival?.PlayerName ?? "Unknown"
                    );
                }
            }
        }

        private string GetRoundName(char round)
        {
            if (round == 'Q')
            {
                return "Quarterfinal";

            }
            else if (round == 'S')
            {
                return "Semifinals";
            }
            else
            {
                return "Final";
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
