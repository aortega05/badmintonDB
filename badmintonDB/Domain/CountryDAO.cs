using badmintonDB.Persistence;

namespace badmintonDB.Domain
{
    public class CountryDAO
    {
        public List<Country> ReadAll()
        {
            List<Country> result = new List<Country>();
            string sql = "SELECT * FROM Countries ORDER BY idCountry";
            List<string[]> table = DBBroker.GetInstance().Read(sql);
            foreach (string[] row in table)
            {
                Country c = new Country();
                c.idCountry = row[0];
                c.countryName = row[1];
                result.Add(c);
            }
            return result;
        }

        public void ReadById(Country c)
        {
            string sql = "SELECT * FROM Countries WHERE idCountry='" + c.idCountry + "';";
            List<string[]> table = DBBroker.GetInstance().Read(sql);

            if (table.Count > 0)
            {
                string[] row = table[0];
                c.countryName = row[1];
            }
            else
            {
                c.countryName = null; // The case in which no results were found
            }
        }

        public void ReadByName(Country c)
        {
            string sql = "SELECT * FROM Countries WHERE couName='" + c.countryName + "';";
            List<string[]> table = DBBroker.GetInstance().Read(sql);

            if (table.Count > 0)
            {
                string[] row = table[0];
                c.idCountry = row[0];
            }
            else
            {
                c.idCountry = null; // No id found for the provided country name
            }
        }

        public int Insert(Country c)
        {
            // Inserts a new country using its ID and name
            string sql = "INSERT INTO Countries VALUES ('" + c.idCountry + "', '" + c.countryName + "');";
            return DBBroker.GetInstance().Change(sql);
        }

        public int Update(Country c)
        {
            // Updates the name of an existing country based on its ID
            string sql = "UPDATE Countries SET couName = '" + c.countryName + "' WHERE idCountry = '" + c.idCountry + "';";
            return DBBroker.GetInstance().Change(sql);
        }

        public int Delete(Country c)
        {
            // Deletes the country record with the given ID
            string sql = "DELETE FROM Countries WHERE idCountry = '" + c.idCountry + "';";
            return DBBroker.GetInstance().Change(sql);
        }
    }
}

