namespace badmintonDB.Domain
{
    public class Season
    {
        private int _idSeason;
        private string _seasonName;
        private List<Edition> _editions; // List of editions that belong to the season
        private SeasonDAO _seDAO;        // Data access object for persistence

        public int IdSeason
        {
            get { return _idSeason; }
            set { _idSeason = value; }
        }

        public string SeasonName
        {
            get { return _seasonName; }
            set { _seasonName = value; }
        }

        public List<Edition> Editions
        {
            get { return _editions; }
            set { _editions = value; }
        }

        public Season()
        {
            _idSeason = 0; // As the season has no table in the DB, the id is not automatically generated, we have to assign it
            _seasonName = "Season 0";
            _editions = new List<Edition>();
            _seDAO = new SeasonDAO();
        }

        public Season(int id)
        {
            _idSeason = id;
            _seasonName = "Season " + id;
            _editions = new List<Edition>();
            _seDAO = new SeasonDAO();
        }

        public List<Season> ReadAllSeasonYears()
        {
            return _seDAO.ReadAllSeasonYears(); // Retrieves all seasons' years from editions in DB
        }

        public int DeleteSeasonData()
        {
            Edition edition = new Edition(_idSeason); // Used to delete editions by season
            Match match = new Match(0, _idSeason);     // Used to delete matches by season
            int deletedPlays = _seDAO.DeletePlaysBySeason(_idSeason);
            int deletedMatches = match.DeleteMatch();
            int deletedEditions = edition.DeleteEdition();
            return deletedEditions + deletedMatches + deletedPlays;
        }

        public void GenerateSeason(int year, List<Tournament> tournaments)
        {
            Player p = new Player();
            List<Player> players = p.ReadAllPlayers(); // Load all available players

            if (players == null || players.Count < 8)
            {
                MessageBox.Show("At least 8 players are required to generate a full tournament bracket.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this._idSeason = year;
            this._seasonName = "Season " + year;
            this._editions.Clear(); // Clear any existing editions

            int order = 1;
            foreach (var tournament in tournaments)
            {
                Edition edition = new Edition(this, tournament, order); // Create a new edition linked to this season
                _editions.Add(edition);

                if (edition.InsertEdition() != 1)
                {
                    MessageBox.Show("Error inserting edition into the database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                order++;
            }

            Random rnd = new Random();

            foreach (var edition in _editions)
            {
                List<Player> shuffled = new List<Player>(players); // Copy the list to shuffle without modifying the original
                for (int i = shuffled.Count - 1; i > 0; i--)
                {
                    int j = rnd.Next(i + 1); // Random index between 0 and i
                    Player temp = shuffled[i]; // Swap players at i and j
                    shuffled[i] = shuffled[j];
                    shuffled[j] = temp;
                }

                List<Player> tournamentPlayers = shuffled.Take(8).ToList(); // Select first 8 players after shuffle

                List<Player> semifinalPlayers = new List<Player>();
                for (int i = 0; i < 8; i += 2) // Quarterfinals
                {
                    Player winner = Match.SimulateMatch(tournamentPlayers[i], tournamentPlayers[i + 1], this, edition, 'Q', _seDAO);
                    semifinalPlayers.Add(winner);
                }

                List<Player> finalPlayers = new List<Player>();
                for (int i = 0; i < 4; i += 2) // Semifinals
                {
                    Player winner = Match.SimulateMatch(semifinalPlayers[i], semifinalPlayers[i + 1], this, edition, 'S', _seDAO);
                    finalPlayers.Add(winner);
                }

                Match.SimulateMatch(finalPlayers[0], finalPlayers[1], this, edition, 'F', _seDAO); // Final match
            }
        }

        public Player GetFinalWinnerOptimized(Tournament tournament)
        {
            return _seDAO.GetFinalWinner(this._idSeason, tournament.IdTournament); // Return final winner from DB
        }

        public List<Match> ReadAllMatchesFilterBySeason()
        {
            List<Match> result = _seDAO.ReadMatchesBySeason(_idSeason); // Get all matches for this season
            return result;
        }
    }
}

