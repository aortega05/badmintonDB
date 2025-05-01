using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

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
        public List<Edition> ReadAllEditions()
        {
            return _seDAO.ReadAllEdition();
        }
        
        public List<Match> ReadAllMatches()
        {
            return _seDAO.ReadAllMatches();
        }
        public List<string[]> GetRawPlaysByMatchId(int matchId)
        {
            return _seDAO.GetRawPlaysByMatchId(matchId);
        }


        public int DeleteSeasonData()
        {
            int deletedEditions = _seDAO.DeleteEditionsBySeason(_idSeason);
            int deletedMatches = _seDAO.DeleteMatchesBySeason(_idSeason);
            int deletedPlays = _seDAO.DeletePlaysBySeason(_idSeason);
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
                AddEdition(edition);
                _seDAO.InsertEdition(edition);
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
                    Player winner = SimulateMatch(tournamentPlayers[i], tournamentPlayers[i + 1], this, edition, 'Q', _seDAO);
                    semifinalPlayers.Add(winner);
                }

                List<Player> finalPlayers = new List<Player>();
                for (int i = 0; i < 4; i += 2)
                {
                    Player winner = SimulateMatch(semifinalPlayers[i], semifinalPlayers[i + 1], this, edition, 'S', _seDAO);
                    finalPlayers.Add(winner);
                }

                SimulateMatch(finalPlayers[0], finalPlayers[1], this, edition, 'F', _seDAO);
            }
        }

        private Player SimulateMatch(Player p1, Player p2, Season season, Edition edition, char round, SeasonDAO dao)
        {
            Random rnd = new Random();
            int[] p1_sets = new int[3];
            int[] p2_sets = new int[3];
            int p1_wins = 0;
            int p2_wins = 0;

            for (int s = 0; s < 2; s++)
            {
                if (rnd.Next(2) == 0)
                {
                    p1_sets[s] = 21;
                    p2_sets[s] = rnd.Next(0, 20);
                    p1_wins++;
                }
                else
                {
                    p2_sets[s] = 21;
                    p1_sets[s] = rnd.Next(0, 20);
                    p2_wins++;
                }
            }

            int? set3_p1 = null; 
            int? set3_p2 = null;

            if (p1_wins == 1 && p2_wins == 1)
            {
                if (rnd.Next(2) == 0)
                {
                    p1_sets[2] = 21;
                    p2_sets[2] = rnd.Next(0, 20);
                    p1_wins++;
                }
                else
                {
                    p2_sets[2] = 21;
                    p1_sets[2] = rnd.Next(0, 20);
                    p2_wins++;
                }

                set3_p1 = p1_sets[2];
                set3_p2 = p2_sets[2];
            }

            Player winner = (p1_wins > p2_wins) ? p1 : p2;

            Match match = new Match
            {
                seasonMatch = season,
                tournamentMatch = edition.TournamentEdition,
                winner = winner,
                round = round
            };

            dao.InsertMatch(match);
            int matchId = dao.GetLastInsertedMatchId();

            dao.InsertPlay(p1, matchId, p1_sets[0], p1_sets[1], set3_p1);
            dao.InsertPlay(p2, matchId, p2_sets[0], p2_sets[1], set3_p2);

            return winner;
        }

        public List<Match> ReadMatchesByPlayer(Player player)
        {
            return this._seDAO.ReadMatchesByPlayerAndSeason(player, this._idSeason);
        }

        public Player GetOpponentInMatch(int matchId, int playerId)
        {
            return this._seDAO.GetOpponent(matchId, playerId);
        }


        public List<Edition> ReadEditionsByTournament(Tournament t)
        {
            return _seDAO.ReadEditionsByTournamentId(t.IdTournament);
        }

        public Player GetFinalWinnerOptimized(Tournament tournament)
        {
            return _seDAO.GetFinalWinner(this._idSeason, tournament.IdTournament);
        }


        public List<Player> GetPlayersByMatch(int matchId)
        {
            return _seDAO.ReadPlayersByMatch(matchId);
        }

        public List<Match> ReadAllMatchesFilter()
        {
            List<Match> all = _seDAO.ReadAllMatches();
            List<Match> result = new List<Match>();
            foreach (Match m in all)
            {
                if (m.seasonMatch.IdSeason == _idSeason)
                {
                    result.Add(m);
                }
            }
            return result;
        }


    }
}
