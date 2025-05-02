using badmintonDB.Domain;

namespace badmintonDB.Presentation
{
    public partial class frmResultPlayers : Form
    {
        private Player _player;
        private int _seasonId;

        public frmResultPlayers(Player player, int seasonId)
        {
            InitializeComponent();
            _player = player; // The choosen player and season are stored in the constructor
            _seasonId = seasonId;
        }

        private void frmResultPlayers_Load(object sender, EventArgs e)
        {
            Season season = new Season(_seasonId);
            Match mat = new Match();
            List<Match> playerMatches; // List of all the matches of a player in a certain season

            try
            {
                playerMatches = mat.ReadMatchesByPlayer(_player,_seasonId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading matches: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
 
            List<Match> bestMatches = new List<Match>(); // This list will store the match of the most advanced round in a tournament

            foreach (Match match in playerMatches)
            {
                bool exists = false; // For checking if we have a match of that tournament

                for (int i = 0; i < bestMatches.Count; i++) // The first time it wont be executed, first it must have a match added
                {
                    Match existing = bestMatches[i];

                    if (existing.tournamentMatch.IdTournament == match.tournamentMatch.IdTournament) // If the matches are from the same tournament
                    {
                        if (CompareRounds(match.round, existing.round) > 0) 
                        {
                            bestMatches[i] = match; // If the player has arrived a better round the match is selected
                        }
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    bestMatches.Add(match); // If it does not exist, means that is the first match found of that tournament
                }
            }
           
            foreach (Match match in bestMatches)
            {
                Player rival;
                try
                {
                    rival = mat.GetOpponentInMatch(match.idMatch, _player.IdPlayer); // Gets the rival of that match
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading rival: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    continue;
                }

                string result = (match.winner.IdPlayer == _player.IdPlayer && match.round == 'F') ? "Won" : "Lost";
                string round = GetRoundName(match.round);

                // The collected data is added to a row of the GridView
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
            return GetRoundValue(r1) - GetRoundValue(r2); // If result is positive, the match is introduced to the best match array
        }

        private int GetRoundValue(char r) // Logic for selecting the best round
        {
            if (r == 'Q') return 1;
            if (r == 'S') return 2;
            if (r == 'F') return 3;
            return 0;
        }

        private string GetRoundName(char round) // To represent the full name in the Form
        {
            switch (round)
            {
                case 'Q': return "Quarterfinal";
                case 'S': return "Semifinals";
                case 'F': return "Final";
                default: return "Unknown";
            }
        }
    }
}
