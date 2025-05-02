using badmintonDB.Domain;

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
        }
        private void frmEditionMatches_Load(object sender, EventArgs e)
        {
            Match mat = new Match();
            List<Match> allMatches = mat.ReadAllMatches(); // Get all matches from DB

            // Clear previous results from all list boxes and label
            lblQuarterfinals.Items.Clear();
            lblSemifinals.Items.Clear();
            lblFinal.Items.Clear();
            lblChampions.Text = "";

            foreach (Match match in allMatches)
            {
                // Check if match belongs to the selected season and tournament
                if (match.seasonMatch.IdSeason == seasonId &&
                    match.tournamentMatch.IdTournament == tournamentId)
                {
                    List<string[]> plays = match.GetRawPlaysByMatchId(); // Get both players' set data

                    if (plays.Count < 2) continue; // Not a valid match

                    // Create Player objects from the IDs retrieved
                    Player p1 = new Player(Convert.ToInt32(plays[0][0]));
                    Player p2 = new Player(Convert.ToInt32(plays[1][0]));

                    try
                    {
                        // Load full data for both players
                        p1.ReadPlayerById(p1.IdPlayer);
                        p2.ReadPlayerById(p2.IdPlayer);
                    }
                    catch (FormatException ex)
                    {
                        MessageBox.Show("Error reading player by ID: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        continue;
                    }

                    // Construct score string using concatenation
                    string set1 = plays[0][2] + "-" + plays[1][2];
                    string set2 = plays[0][3] + "-" + plays[1][3];

                    string result = "[" + p1.PlayerName + " vs " + p2.PlayerName + "] Sets: " + set1 + ", " + set2;

                    // Add third set if present
                    if (!string.IsNullOrEmpty(plays[0][4]) && !string.IsNullOrEmpty(plays[1][4]))
                    {
                        result += ", " + plays[0][4] + "-" + plays[1][4];
                    }

                    // Add winner name to the result
                    string winnerName = (match.winner.IdPlayer == p1.IdPlayer) ? p1.PlayerName : p2.PlayerName;
                    result += " | Winner: " + winnerName;

                    // Show the match in the correct round list
                    switch (match.round)
                    {
                        case 'Q':
                            lblQuarterfinals.Items.Add(result); // Quarterfinals
                            break;
                        case 'S':
                            lblSemifinals.Items.Add(result); // Semifinals
                            break;
                        case 'F':
                            lblFinal.Items.Add(result); // Final
                            lblChampions.Text = " " + winnerName; // Display final winner
                            break;
                    }
                }
            }
        }
    }
}

