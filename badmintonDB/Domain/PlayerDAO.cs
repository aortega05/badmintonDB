using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using badmintonDB.Persistence;

namespace badmintonDB.Domain
{
    public class PlayerDAO
    {
        public PlayerDAO() 
        {

        }

        public List<Player> ReadAll()
        { 
            List<Player> result = new List<Player>();
            string sql = "SELECT * FROM Players ORDER BY idPlayer;";
            List<string[]> table = DBBroker.GetInstance().Read(sql);
            foreach (string[] row in table)
            {
                Player p = new Player(Convert.ToInt32(row[0]));
                p.PlayerName = row[1];
                p.PlayerBirthDate = Convert.ToDateTime(row[2]);

                p.PlayerCountry = new Country(row[3]);
                p.PlayerCountry.ReadCountryById(); // In this line there is a consult but the objerct is not updated
                //p.PlayerCountry.ReadCountryById(p.PlayerCountry);  This is the correct way to do it
                result.Add(p);    
            }
            return result;
        }

        public void ReadById(Player p)
        {

           
            string sql = "SELECT * FROM Players WHERE idPlayer = " + p.IdPlayer + ";";
            List<string[]> table = DBBroker.GetInstance().Read(sql);


            if (table.Count() > 0)
            {
                string[] row = table[0];
                p.PlayerName = row[1];
                    p.PlayerBirthDate = Convert.ToDateTime(row[2]);
                    p.PlayerCountry = new Country(row[3]);
                    p.PlayerCountry.ReadCountryById();// In this line there is a consult but the objerct is not updated
                                                      //p.PlayerCountry.ReadCountryById(p.PlayerCountry);  This is the correct way to do it

                   

                
            }
            else // if the id is not found
            {
                // Handle the case where no results are found
                p.PlayerName = null;
                p.PlayerBirthDate = DateTime.MinValue;
                p.PlayerCountry = null;

            }
        }

        public void ReadByName(Player p)
        {
            
            string sql = "SELECT * FROM Players WHERE plaName = '" + p.PlayerName + "';";
            List<string[]> table = DBBroker.GetInstance().Read(sql);

            if (table.Count() > 0)
            {
                    string[] row = table[0];
                    p.IdPlayer = Convert.ToInt32(row[0]);
                    p.PlayerBirthDate = Convert.ToDateTime(row[2]);
                    p.PlayerCountry = new Country(row[3]);
                    p.PlayerCountry.ReadCountryById();// In this line there is a consult but the objerct is not updated
                 //p.PlayerCountry.ReadCountryById(p.PlayerCountry);  This is the correct way to do it
                    
                
            }
            else // if the id is not found
            {
                // Handle the case where no results are found
                p.IdPlayer = 0;
                p.PlayerName = null;
                p.PlayerBirthDate = DateTime.MinValue;
                p.PlayerCountry = null;
            }


        }

        public int Insert(Player p)
        {
            string sql = "INSERT INTO Players(plaName, plaBirthDate, plaCountry) VALUES ('" + p.PlayerName + "', '" + p.PlayerBirthDate.ToString("yyyy-MM-dd") + "', '" +p.PlayerCountry.idCountry + "');";
            return DBBroker.GetInstance().Change(sql);
        }

        public int Delete(Player p)
        {
            string sql = "DELETE FROM Players WHERE idPlayer = " + p.IdPlayer + ";";
            return DBBroker.GetInstance().Change(sql);
        }

        public int Update(Player p)
        {
            string sql= "UPDATE Players SET plaName = '" + p.PlayerName + "', plaBirthDate = '" + p.PlayerBirthDate.ToString("yyyy-MM-dd") + "', plaCountry = '" + p.PlayerCountry.idCountry + "' WHERE idPlayer = " + p.IdPlayer + ";";
            return DBBroker.GetInstance().Change(sql);
        }

        public List<Edition> ReadEditionsPlayed(Player p)
        {
            List<Edition> result = new List<Edition>();

            string sql = "SELECT * FROM Editions " +
                         "WHERE (season, tournament) IN ( " +
                         "SELECT season, tournament FROM Matches " +
                         "WHERE idMatch IN ( " +
                         "SELECT idMatch FROM Plays WHERE idPlayer = " + p.IdPlayer + "));";
            // chooses the editions in which that player has played at least one match
            List<string[]> table = DBBroker.GetInstance().Read(sql);

            foreach (string[] row in table)
            {
                Edition e = new Edition();
                e.SeasonEdition = new Season(Convert.ToInt32(row[0]));
                e.TournamentEdition = new Tournament(Convert.ToInt32(row[1]));
                e.OrderInSeason = Convert.ToInt32(row[2]);
                result.Add(e);
            }

            return result;
        }

        public List<Match> ReadSeasonResult(Player p, int seasonId)
        {
            List<Match> result = new List<Match>();

            string sql = "SELECT * FROM Matches " +
                         "WHERE season = " + seasonId +
                         " AND idMatch IN (" +
                         "SELECT idMatch FROM Plays WHERE idPlayer = " + p.IdPlayer + ");";
            //returns the matches of a certain season for a specific player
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
