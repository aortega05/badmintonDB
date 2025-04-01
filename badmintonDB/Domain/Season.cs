using System;
using System.Collections.Generic;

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

        public void AddEdition(Edition edition)
        {
            _editions.Add(edition);
        }

        public void RemoveEdition(Edition edition)
        {
            _editions.Remove(edition);
        }

        public List<int> ReadAllSeasonYears()
        {
            return _seDAO.ReadAllSeasonYears();
        }

        public int DeleteSeasonData()
        {
            // We delete matches and editions related to that season
            int deletedEditions = _seDAO.DeleteEditionsBySeason(_idSeason);
            int deletedMatches = _seDAO.DeleteMatchesBySeason(_idSeason);
            return deletedEditions + deletedMatches;
        }

        public void GenerateSeason(int year, List<Tournament> tournaments)
        {
            // Load players from the database
            Player p = new Player();
            List<Player> players = p.ReadAllPlayers();

            if (players == null || players.Count < 2)
            {
                MessageBox.Show("At least two players are required to generate matches.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this._idSeason = year;
            this._seasonName = "Season " + year;
            this._editions.Clear();

            int order = 1;
            foreach (var tournament in tournaments)
            {
                Edition edition = new Edition(this, tournament, order);
                AddEdition(edition);
                _seDAO.InsertEdition(edition);
                order++;
            }

            // Create matches for each edition
            Random rnd = new Random();
            foreach (var edition in _editions)
            {
                int numMatches = rnd.Next(5, 11);

                for (int i = 0; i < numMatches; i++)
                {
                    Player player1 = players[rnd.Next(players.Count)];
                    Player player2;

                    do
                    {
                        player2 = players[rnd.Next(players.Count)];
                    } while (player1.IdPlayer == player2.IdPlayer);

                    Player winner = rnd.Next(2) == 0 ? player1 : player2;
                    char round = (char)('A' + rnd.Next(4));

                    Match match = new Match
                    {
                        seasonMatch = this,
                        tournamentMatch = edition.TournamentEdition,
                        winner = winner,
                        round = round
                    };

                    _seDAO.InsertMatch(match);
                }
            }
        }

    }
}
