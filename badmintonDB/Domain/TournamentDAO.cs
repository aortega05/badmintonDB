using badmintonDB.Persistence;

namespace badmintonDB.Domain
{
    public class TournamentDAO
    {
        public TournamentDAO()
        {
            // Empty constructor: used for instantiation from tournament class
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
                t.TournamentCountry = new Country(row[3]); // Assign country by ID
                t.TournamentCountry.ReadCountryById(); // And then load full country info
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
                t.TournamentCountry.ReadCountryById(); // Load country details
            }
            else // if the id is not found
            {
                // Handle the case where no results are found
                t.TournamentName = null;
                t.TournamentCity = null;
                t.TournamentCountry = null;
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
                t.TournamentCountry.ReadCountryById(); // Load country info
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
            string sql = "INSERT INTO Tournaments(touName, touCity, touCountry) VALUES ('" +
                         t.TournamentName + "', '" +
                         t.TournamentCity + "', '" +
                         t.TournamentCountry.idCountry + "');";
            return DBBroker.GetInstance().Change(sql);
        }

        public int Update(Tournament t)
        {
            string sql = "UPDATE Tournaments SET touName = '" + t.TournamentName +
                         "', touCity = '" + t.TournamentCity +
                         "', touCountry = '" + t.TournamentCountry.idCountry +
                         "' WHERE idTournament = " + t.IdTournament + ";";
            return DBBroker.GetInstance().Change(sql);
        }

        public int Delete(Tournament t)
        {
            string sql = "DELETE FROM Tournaments WHERE idTournament = " + t.IdTournament + ";";
            return DBBroker.GetInstance().Change(sql);
        }

        public List<Edition> ReadTouEditionsByPlayer(Tournament tournament, Player player)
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
                e.SeasonEdition = new Season(Convert.ToInt32(row[0])); // Set season from DB
                e.TournamentEdition = tournament; 
                e.OrderInSeason = Convert.ToInt32(row[2]);
                result.Add(e);
            }

            return result;
        }
    }
}


