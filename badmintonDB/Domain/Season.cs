namespace badmintonDB.Domain
{
    public class Season
    {
        private int _idSeason;
        private string _seasonName;
        private List<Edition> _editions;
        private SeasonDAO _seDAO;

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
            _idSeason = 0;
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

        public Season(int id, string name)
        {
            _idSeason = id;
            _seasonName = name;
            _editions = new List<Edition>();
            _seDAO = new SeasonDAO();
        }

        public List<int> ReadAllSeasonYears()
        {
            return _seDAO.ReadAllSeasonYears();
        }
       

        public int DeleteSeasonData()
        {
            Edition edition = new Edition(_idSeason);
            Match match = new Match(0,_idSeason);
            int deletedPlays = _seDAO.DeletePlaysBySeason(_idSeason); 
            int deletedMatches = match.DeleteMatch(); 
            int deletedEditions = edition.DeleteEdition(); 
            return deletedEditions + deletedMatches+deletedPlays;
        }

        public void GenerateSeason(int year, List<Tournament> tournaments)
        {
            Player p = new Player();
            List<Player> players = p.ReadAllPlayers();

            if (players == null || players.Count < 8)
            {
                MessageBox.Show("At least 8 players are required to generate a full tournament bracket.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this._idSeason = year;
            this._seasonName = "Season " + year;
            this._editions.Clear();

            int order = 1;
            foreach (var tournament in tournaments)
            {
                Edition edition = new Edition(this, tournament, order);
                _editions.Add(edition);

               if(edition.InsertEdition() != 1)
                {
                    MessageBox.Show("Error inserting edition into the database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                order++;
            }

            Random rnd = new Random();

            foreach (var edition in _editions)
            {
                List<Player> shuffled = new List<Player>(players);
                for (int i = shuffled.Count - 1; i > 0; i--)
                {
                    int j = rnd.Next(i + 1);
                    Player temp = shuffled[i];
                    shuffled[i] = shuffled[j];
                    shuffled[j] = temp;
                }
                List<Player> tournamentPlayers = shuffled.Take(8).ToList();

                List<Player> semifinalPlayers = new List<Player>();
                for (int i = 0; i < 8; i += 2)
                {
                    Player winner = Match.SimulateMatch(tournamentPlayers[i], tournamentPlayers[i + 1], this, edition, 'Q', _seDAO);
                    semifinalPlayers.Add(winner);
                }

                List<Player> finalPlayers = new List<Player>();
                for (int i = 0; i < 4; i += 2)
                {
                    Player winner = Match.SimulateMatch(semifinalPlayers[i], semifinalPlayers[i + 1], this, edition, 'S', _seDAO);
                    finalPlayers.Add(winner);
                }

                Match.SimulateMatch(finalPlayers[0], finalPlayers[1], this, edition, 'F', _seDAO);
            }
        }

       

        public Player GetFinalWinnerOptimized(Tournament tournament)
        {
            return _seDAO.GetFinalWinner(this._idSeason, tournament.IdTournament);
        }


        

        public List<Match> ReadAllMatchesFilterBySeason()
        {
            List<Match> result = _seDAO.ReadMatchesBySeason(_idSeason);

            return result;

        }


    }
}
