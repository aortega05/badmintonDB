using badmintonDB.Persistence;

namespace badmintonDB.Domain
{
    public class SeasonDAO
    {
        public SeasonDAO()
        {
            // Empty constructor, needed for instantiation from other classes
        }

        public List<Match> ReadAllMatches()
        {
            List<Match> result = new List<Match>();
            string sql = "SELECT * FROM Matches ORDER BY idMatch;";
            List<string[]> table = DBBroker.GetInstance().Read(sql);
            foreach (string[] row in table)
            {
                Match m = new Match(Convert.ToInt32(row[0]));

                m.seasonMatch = new Season(Convert.ToInt32(row[1]));
                m.tournamentMatch = new Tournament(Convert.ToInt32(row[2]));
                Player winner = new Player(Convert.ToInt32(row[3]));
                winner.ReadPlayerById(winner.IdPlayer); // Load full player data
                m.winner = winner;

                m.round = Convert.ToChar(row[4]);

                result.Add(m);
            }
            return result;
        }

        public int GetLastInsertedMatchId()
        {
            string sql = "SELECT MAX(idMatch) FROM Matches;";
            List<string[]> result = DBBroker.GetInstance().Read(sql);

            if (result.Count > 0 && result[0][0] != "")
            {
                return Convert.ToInt32(result[0][0]); // Return the highest match ID
            }

            return 0; // If no rows exist
        }

        public List<Edition> ReadEditionsByTournamentId(int tournamentId)
        {
            List<Edition> result = new List<Edition>();
            string sql = "SELECT * FROM Editions WHERE tournament = " + tournamentId + " ORDER BY season;";
            List<string[]> table = DBBroker.GetInstance().Read(sql);

            foreach (string[] row in table)
            {
                Edition e = new Edition();
                e.SeasonEdition = new Season(Convert.ToInt32(row[0]));

                Tournament t = new Tournament(Convert.ToInt32(row[1]));
                t.ReadTournamentById(t.IdTournament); // Load tournament name/city/country
                e.TournamentEdition = t;

                e.OrderInSeason = Convert.ToInt32(row[2]);

                result.Add(e);
            }

            return result;
        }

        public List<Edition> ReadAllEdition()
        {
            List<Edition> result = new List<Edition>();
            string sql = "SELECT * FROM Editions ORDER BY season, orderInSeason;";
            List<string[]> table = DBBroker.GetInstance().Read(sql);

            foreach (string[] row in table)
            {
                Edition e = new Edition();

                e.SeasonEdition = new Season(Convert.ToInt32(row[0]));

                Tournament t = new Tournament(Convert.ToInt32(row[1]));
                t.ReadTournamentById(t.IdTournament); // Load tournament info
                e.TournamentEdition = t;

                e.OrderInSeason = Convert.ToInt32(row[2]);

                result.Add(e);
            }

            return result;
        }

        public List<string[]> GetRawPlaysByMatchId(int matchId)
        {
            string sql = "SELECT * FROM Plays WHERE idMatch = " + matchId + ";";
            return DBBroker.GetInstance().Read(sql); // Raw string data for flexibility
        }

        public int InsertMatch(Match m)
        {
            string sql = "INSERT INTO Matches(season, tournament, winner, round) VALUES (" +
                m.seasonMatch.IdSeason + ", " +
                m.tournamentMatch.IdTournament + ", " +
                m.winner.IdPlayer + ", '" +
                m.round + "');";
            return DBBroker.GetInstance().Change(sql);
        }

        public int DeleteMatchesBySeason(int seasonId)
        {
            string sql = "DELETE FROM Matches WHERE season = " + seasonId + ";";
            return DBBroker.GetInstance().Change(sql);
        }

        public int InsertEdition(Edition e)
        {
            string sql = "INSERT INTO Editions(season, tournament, orderInSeason) VALUES (" +
                e.SeasonEdition.IdSeason + ", " +
                e.TournamentEdition.IdTournament + ", " +
                e.OrderInSeason + ");";
            return DBBroker.GetInstance().Change(sql);
        }

        public int DeleteEditionsBySeason(int seasonId)
        {
            string sql = "DELETE FROM Editions WHERE season = " + seasonId + ";";
            return DBBroker.GetInstance().Change(sql);
        }

        public int DeletePlaysBySeason(int seasonId)
        {
            string sql = "DELETE FROM Plays WHERE idMatch IN (" +
                         "SELECT idMatch FROM Matches WHERE season = " + seasonId + ");";
            return DBBroker.GetInstance().Change(sql); // Cascading delete of related plays
        }

        public List<Season> ReadAllSeasonYears()
        {

            List<Season> seasons = new List<Season>();
            string sql = "SELECT DISTINCT season FROM Editions ORDER BY season;";
            List<string[]> table = DBBroker.GetInstance().Read(sql);

            foreach (string[] row in table)
            {
                seasons.Add(new Season(Convert.ToInt32(row[0]))); // Extract season IDs (years)
            }

            return seasons;
        }

        public int InsertPlay(Player p, int matchId, int set1, int set2, int? set3)
        {
            string sql;

            if (set3.HasValue)
            {
                sql = "INSERT INTO Plays(player, idMatch, set1, set2, set3) VALUES (" +
                      p.IdPlayer + ", " +
                      matchId + ", " +
                      set1 + ", " +
                      set2 + ", " +
                      set3.Value + ");"; // As set3 is typed "int?" we have to concat with .Value
            }
            else
            {
                sql = "INSERT INTO Plays(player, idMatch, set1, set2, set3) VALUES (" +
                      p.IdPlayer + ", " +
                      matchId + ", " +
                      set1 + ", " +
                      set2 + ", NULL);";
            }

            return DBBroker.GetInstance().Change(sql);
        }

        public List<Player> ReadPlayersByMatch(int idMatch)
        {
            List<Player> players = new List<Player>();
            string sql = "SELECT player FROM Plays WHERE idMatch = " + idMatch + ";";
            List<string[]> rows = DBBroker.GetInstance().Read(sql);

            foreach (string[] row in rows)
            {
                int idPlayer = Convert.ToInt32(row[0]);
                Player p = new Player(idPlayer);
                p.ReadPlayerById(idPlayer); // Load full player details
                players.Add(p);
            }

            return players;
        }

        public List<Match> ReadMatchesByPlayerAndSeason(Player p, int seasonId)
        {
            List<Match> result = new List<Match>();

            string sql =
            "SELECT DISTINCT m.idMatch, m.season, m.tournament, m.winner, m.round " +
            "FROM Matches m, Plays pl " +
            "WHERE m.idMatch = pl.idMatch " +
            "AND pl.player = " + p.IdPlayer + " " +
            "AND m.season = " + seasonId + " " +
            "ORDER BY m.tournament;";

            List<string[]> table = DBBroker.GetInstance().Read(sql);

            foreach (string[] row in table)
            {
                Match m = new Match(Convert.ToInt32(row[0]));

                m.seasonMatch = new Season(Convert.ToInt32(row[1]));
                m.tournamentMatch = new Tournament(Convert.ToInt32(row[2]));
                m.tournamentMatch.ReadTournamentById(m.tournamentMatch.IdTournament); // Load tournament details

                Player winner = new Player(Convert.ToInt32(row[3]));
                winner.ReadPlayerById(winner.IdPlayer); // Load winner data
                m.winner = winner;

                m.round = Convert.ToChar(row[4]);

                result.Add(m);
            }

            return result;
        }

        public Player GetOpponent(int matchId, int playerId)
        {
            string sql = "SELECT player FROM Plays " +
                         "WHERE idMatch = " + matchId +
                         " AND player != " + playerId + ";";

            List<string[]> table = DBBroker.GetInstance().Read(sql);

            if (table.Count > 0)
            {
                int rivalId = Convert.ToInt32(table[0][0]);
                Player rival = new Player(rivalId);
                rival.ReadPlayerById(rivalId); // Load opponent data
                return rival;
            }

            return null;
        }

        public Player GetFinalWinner(int seasonId, int tournamentId)
        {
            string sql = "SELECT m.winner " +
                         "FROM Matches m " +
                         "WHERE m.season = " + seasonId +
                         " AND m.tournament = " + tournamentId +
                         " AND m.round = 'F' " +
                         "LIMIT 1;";

            List<string[]> table = DBBroker.GetInstance().Read(sql);

            if (table.Count > 0)
            {
                int winnerId = Convert.ToInt32(table[0][0]);
                Player winner = new Player(winnerId);
                winner.ReadPlayerById(winnerId);  // Loading complete data
                return winner;
            }

            return null;
        }

        public List<Match> ReadMatchesBySeason(int seasonId)
        {
            List<Match> result = new List<Match>();
            string sql = "SELECT * FROM Matches WHERE season = " + seasonId + " ORDER BY idMatch;";
            List<string[]> table = DBBroker.GetInstance().Read(sql);

            foreach (string[] row in table)
            {
                Match m = new Match(Convert.ToInt32(row[0]));

                m.seasonMatch = new Season(Convert.ToInt32(row[1]));
                m.tournamentMatch = new Tournament(Convert.ToInt32(row[2]));
                m.winner = new Player(Convert.ToInt32(row[3]));
                m.round = Convert.ToChar(row[4]);

                result.Add(m);
            }

            return result;
        }
    }
}

