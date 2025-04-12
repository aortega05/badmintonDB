using badmintonDB.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace badmintonDB.Domain
{
    public class TournamentDAO
    {

        public TournamentDAO()
        {


        }

        public List<Tournament> ReadAll()
        {
            List<Tournament> result = new List<Tournament>();
            string sql = "SELECT * FROM Tournaments ORDER BY idTournament;";
            List<string[]> table = DBBroker.GetInstance().Read(sql);
            foreach (string[] row in table)
            {
                Tournament t = new Tournament(Convert.ToInt32(row[0]));
                t.TournamentName = row[1];
                t.TournamentCity = row[2];
                t.TournamentCountry = new Country(row[3]);
                t.TournamentCountry.ReadCountryById(); // In this line there is a consult but the objerct is not updated
                //t.TournamentCountry.ReadCountryById(t.TournamentCountry);  This is the correct way to do it
                result.Add(t);
            }
            return result;
        }


        public void ReadById(Tournament t)
        {
            string sql = "SELECT * FROM Tournaments WHERE idTournament = " + t.IdTournament + ";";
            List<string[]> table = DBBroker.GetInstance().Read(sql);

            if (table.Count() > 0)
            {
                string[] row = table[0];
                t.TournamentName = row[1];
                t.TournamentCity = row[2];
                t.TournamentCountry = new Country(row[3]);
                t.TournamentCountry.ReadCountryById();// In this line there is a consult but the objerct is not updated
                //t.TournamentCountry.ReadCountryById(t.TournamentCountry);  This is the correct way to do it
            }
            else // if the id is not found
            {
                // Handle the case where no results are found
                t.TournamentName =null;
                t.TournamentCity =null;
                t.TournamentCountry =null;
            }
        }


        public void ReadByName(Tournament t)
        {
            string sql = "SELECT * FROM Tournaments WHERE touName = '" + t.TournamentName + "';";
            List<string[]> table = DBBroker.GetInstance().Read(sql);

            if (table.Count() > 0)
            {
                string[] row = table[0];
                t.IdTournament = Convert.ToInt32(row[0]);
                t.TournamentCity = row[2];
                t.TournamentCountry = new Country(row[3]);
                t.TournamentCountry.ReadCountryById(); // In this line there is a consult but the objerct is not updated
                                                       //t.TournamentCountry.ReadCountryById(t.TournamentCountry);  This is the correct way to do it

            }
            else
            {
                // Handle the case where no results are found
                t.IdTournament = 0;
                t.TournamentName = null;
                t.TournamentCountry = null;
                t.TournamentCity = null;
            }

        }

        public int Insert(Tournament t)
        {
            string sql = "INSERT INTO Tournaments(touName, touCity, touCountry) VALUES ('" + t.TournamentName + "', '" + t.TournamentCity + "', '" +t.TournamentCountry.idCountry + "');";
            return DBBroker.GetInstance().Change(sql);
        }

        public int Update(Tournament t)
        {
            string sql = "UPDATE Tournaments SET touName = '" + t.TournamentName + "', touCity = '" + t.TournamentCity + "', touCountry = '" + t.TournamentCountry.idCountry + "' WHERE idTournament = " + t.IdTournament + ";";
            return DBBroker.GetInstance().Change(sql);
        }

        public int Delete(Tournament t)
        {
            string sql = "DELETE FROM Tournaments WHERE idTournament = " + t.IdTournament + ";";
            return DBBroker.GetInstance().Change(sql);
        }

        public List<Edition> ReadEditionsByPlayer(Tournament tournament, Player player)
        {
            List<Edition> result = new List<Edition>();

            string sql = "SELECT * FROM Editions " +
                         "WHERE tournament = " + tournament.IdTournament +
                         " AND (season, tournament) IN (" +
                         "SELECT m.season, m.tournament " +
                         "FROM Matches m, Plays pl " +
                         "WHERE m.idMatch = pl.idMatch AND pl.player = " + player.IdPlayer + ");";

            List<string[]> table = DBBroker.GetInstance().Read(sql);

            foreach (string[] row in table)
            {
                Edition e = new Edition();
                e.SeasonEdition = new Season(Convert.ToInt32(row[0]));
                e.TournamentEdition = tournament;
                e.OrderInSeason = Convert.ToInt32(row[2]);
                result.Add(e);
            }

            return result;
        }



    }

}

