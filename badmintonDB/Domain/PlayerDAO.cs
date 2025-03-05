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

        public List<Player> ReadAll()//sdsd
        { //fd
            List<Player> result = new List<Player>();
            string sql = "SELECT * FROM Players ORDER BY idPlayer;";
            List<string[]> table = DBBroker.GetInstance().Read(sql);
            foreach (string[] row in table)
            {
                Player p = new Player(Convert.ToInt32(row[0]));
                p.PlayerName = row[1];
                p.PlayerBirthDate = Convert.ToDateTime(row[2]);

                p.PlayerCountry = new Country(row[3]);
                p.PlayerCountry.ReadCountryById();

                result.Add(p);    
            }
            return result;
        }

        public void ReadById(Player p)
        {

        }

        public void ReadByName(Player p)
        {

        }

        public int Insert(Player p)
        {
            string sql = "INSERT INTO Players(plaName, plaBirthDate, plaCountry) VALUES ('" + p.PlayerName + "', '" + p.PlayerBirthDate.ToString("yyyy-MM-dd") + "', '" +p.PlayerCountry.idCountry + "');";
            return DBBroker.GetInstance().Change(sql);
        }
    }
}
