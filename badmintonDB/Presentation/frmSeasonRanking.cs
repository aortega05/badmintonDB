using badmintonDB.Domain;

namespace badmintonDB.Presentation
{
    public partial class frmSeasonRanking : Form
    {
        int selectedSeason;

        public frmSeasonRanking(int seasonId)
        {
            InitializeComponent(); 
            selectedSeason = seasonId; // Store the selected season passed from the other form
        }

        private void frmSeasonRanking_Load(object sender, EventArgs e)
        {
            try
            {
                Season season = new Season(selectedSeason);
                Match mat = new Match();

                List<Match> matches = season.ReadAllMatchesFilterBySeason(); // Get all matches of the selected season

                List<Player> allPlayers = new Player().ReadAllPlayers(); // Load all players from the database

                List<Player> rankingPlayers = new List<Player>();
                List<int> points = new List<int>();
                List<int> finalsPlayed = new List<int>();
                List<int> tournamentsWon = new List<int>();

                foreach (Player p in allPlayers) // Loop through every player in the database
                {
                    // Initialize the player stats
                    int playerPoints = 0;
                    int playerFinals = 0;
                    int playerWins = 0;

                    List<int> processedTournaments = new List<int>(); // Store processed tournaments for this player to avoid double counting

                    foreach (Match match in matches)
                    {
                        int tournamentId = match.tournamentMatch.IdTournament;

                        if (processedTournaments.Contains(tournamentId)) // Skip the tournament if it has been processed
                            continue;

                        List<Match> tournamentMatches = new List<Match>(); // Get all matches from this tournament
                        for (int i = 0; i < matches.Count; i++)
                        {
                            if (matches[i].tournamentMatch.IdTournament == tournamentId)
                            {
                                tournamentMatches.Add(matches[i]);
                            }
                        }

                        // Initialize values to track this player's best performance in this tournament
                        char highestRound = '\0'; 
                        bool playerWonFinal = false;

                        for (int i = 0; i < tournamentMatches.Count; i++) // Go through every match in this tournament
                        {
                            Match m = tournamentMatches[i];

                            List<Player> participants = mat.GetPlayersByMatch(m.idMatch); // Get the players who played in this match
                            bool participated = false;

                            for (int j = 0; j < participants.Count; j++) // Check if the current player was in the match
                            {
                                if (participants[j].IdPlayer == p.IdPlayer)
                                {
                                    participated = true;
                                    break;
                                }
                            }

                            if (participated) // If the player participated, update the best round reached
                            {
                                if (m.round == 'F') // Final
                                {
                                    highestRound = 'F';
                                    if (m.winner.IdPlayer == p.IdPlayer)
                                    {
                                        playerWonFinal = true;
                                    }
                                }
                                else if (m.round == 'S' && highestRound != 'F') // Semifinal
                                {
                                    highestRound = 'S';
                                }
                                else if (m.round == 'Q' && highestRound != 'F' && highestRound != 'S') // Quarterfinal
                                {
                                    highestRound = 'Q';
                                }
                            }
                        }

                        if (highestRound != '\0') // Only proceed if the player reached any round
                        {
                            switch (highestRound)
                            {
                                case 'F':
                                    playerFinals++; /
                                    if (playerWonFinal)
                                    {
                                        playerPoints += 100; 
                                        playerWins++;         
                                    }
                                    else
                                    {
                                        playerPoints += 50; 
                                    }
                                    break;
                                case 'S':
                                    playerPoints += 25; 
                                    break;
                                case 'Q':
                                    playerPoints += 10; 
                                    break;
                            }

                            processedTournaments.Add(tournamentId); // Marking the tournament as processed for this player
                        }
                    }

                    // If the player had any result worth showing, add them to the ranking
                    if (playerPoints > 0 || playerFinals > 0 || playerWins > 0)
                    {
                        rankingPlayers.Add(p);
                        points.Add(playerPoints);
                        finalsPlayed.Add(playerFinals);
                        tournamentsWon.Add(playerWins);
                    }
                }

                for (int i = 0; i < rankingPlayers.Count; i++) // Fill the DataGridView with all the ranking data
                {
                    dataGridView1.Rows.Add(
                        rankingPlayers[i].PlayerName,
                        points[i],
                        tournamentsWon[i],
                        finalsPlayed[i]
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading ranking: " + ex.Message);
            }
        }
    }
}

