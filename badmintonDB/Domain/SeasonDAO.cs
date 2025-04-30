using badmintonDB.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;

namespace badmintonDB.Domain
{
    public class SeasonDAO
    {
        public SeasonDAO() { }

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
                winner.ReadPlayerById(winner.IdPlayer);  // Ahora sí, cargamos los datos del ganador
                m.winner = winner;

                m.round = Convert.ToChar(row[4]);

                result.Add(m);
            }
            return result;
        }

        public int GetLastInsertedMatchId()
        {
            List<Match> allMatches = ReadAllMatches();

            if (allMatches.Count == 0)
                return 0;

            int maxId = allMatches[0].idMatch;

            for (int i = 1; i < allMatches.Count; i++)
            {
                if (allMatches[i].idMatch > maxId)
                {
                    maxId = allMatches[i].idMatch;
                }
            }

            return maxId;
        }
        public void ReadMatchById(Match m)
        {
            string sql = "SELECT * FROM Matches WHERE idMatch = " + m.idMatch + ";";
            List<string[]> table = DBBroker.GetInstance().Read(sql);

            if (table.Count > 0)
            {
                string[] row = table[0];
                m.seasonMatch = new Season(Convert.ToInt32(row[1]));
                m.tournamentMatch = new Tournament(Convert.ToInt32(row[2]));
                m.winner = new Player(Convert.ToInt32(row[3]));
                m.round = Convert.ToChar(row[4]);
            }
            else
            {
                m.seasonMatch = null;
                m.tournamentMatch = null;
                m.winner = null;
                m.round = '\0';
            }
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
                t.ReadTournamentById(t.IdTournament);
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
                t.ReadTournamentById(t.IdTournament);
                e.TournamentEdition = t;

                e.OrderInSeason = Convert.ToInt32(row[2]);

                result.Add(e);
            }

            return result;
        }

        public List<string[]> GetRawPlaysByMatchId(int matchId)
        {
            string sql = "SELECT * FROM Plays WHERE idMatch = " + matchId + ";";
            return DBBroker.GetInstance().Read(sql);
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
            return DBBroker.GetInstance().Change(sql);
        }

        public List<int> ReadAllSeasonYears()
        {
            List<int> years = new List<int>();
            string sql = "SELECT DISTINCT season FROM Editions ORDER BY season;";
            List<string[]> table = DBBroker.GetInstance().Read(sql);

            foreach (string[] row in table)
            {
                years.Add(Convert.ToInt32(row[0]));
            }

            return years;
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
                      set3.Value + ");";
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
                p.ReadPlayerById(idPlayer);       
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
                m.tournamentMatch.ReadTournamentById(m.tournamentMatch.IdTournament);

                Player winner = new Player(Convert.ToInt32(row[3]));
               
                winner.ReadPlayerById(winner.IdPlayer);

                m.winner = winner;

                m.round = Convert.ToChar(row[4]);

                result.Add(m);
            }

            return result;
        }



        public Player GetOpponent(int matchId, int playerId)
        {
            string sql = "SELECT player FROM  Plays " +
                         "WHERE idMatch = "+ matchId+ 
                         " AND player != "+playerId+";";

            List<string[]> table = DBBroker.GetInstance().Read(sql);

            if (table.Count > 0)
            {
                int rivalId = Convert.ToInt32(table[0][0]);
                Player rival = new Player(rivalId);
                rival.ReadPlayerById(rivalId);
                return rival;
            }

            return null; 
        }


        public List<(Player player, int points, int finalsPlayed, int tournamentsWon)> GetRankingBySeason(int seasonId)
        {
            List<(Player, int, int, int)> result = new List<(Player, int, int, int)>();

            string sql = "SELECT pl.idPlayer, pl.plaName, pl.plaBirthDate, pl.plaCountry, " +
                         "SUM(p.set1 + p.set2 + IFNULL(p.set3, 0)) AS TotalPoints, " +
                         "SUM(m.round = 'F') AS FinalsPlayed, " +
                         "SUM(m.round = 'F' AND m.winner = pl.idPlayer) AS TournamentsWon " +
                         "FROM plays p, matches m, players pl " +
                         "WHERE p.player = pl.idPlayer AND p.idMatch = m.idMatch AND m.season = " + seasonId + " " +
                         "GROUP BY pl.idPlayer, pl.plaName, pl.plaBirthDate, pl.plaCountry " +
                         "ORDER BY TotalPoints DESC, TournamentsWon DESC, pl.plaName ASC;";

            List<string[]> table = DBBroker.GetInstance().Read(sql);

            foreach (var row in table)
            {
                Player player = new Player(Convert.ToInt32(row[0]));
                player.PlayerName = row[1];
                player.PlayerBirthDate = Convert.ToDateTime(row[2]);
                player.PlayerCountry = new Country(row[3]);
                player.PlayerCountry.ReadCountryById();

                int points = Convert.ToInt32(row[4]);
                int finalsPlayed = Convert.ToInt32(row[5]);
                int tournamentsWon = Convert.ToInt32(row[6]);

                result.Add((player, points, finalsPlayed, tournamentsWon));
            }

            return result;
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
                winner.ReadPlayerById(winnerId);  // cargar datos completos
                return winner;
            }

            return null;
        }




    }
}
