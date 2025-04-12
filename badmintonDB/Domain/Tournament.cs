using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace badmintonDB.Domain
{
    public class Tournament
    {
        private int _idTournament;
        private string _tournamentName;
        private string _tournamentCity;
        private Country _tournamentCountry;
        //how can we relate the city with the country?
        private TournamentDAO _touDAO;

        public int IdTournament
        {
            get { return this._idTournament; }
            set { this._idTournament = value; }
        }

        public string TournamentName
        {
            get { return this._tournamentName; }
            set { this._tournamentName = value; }
        }

        public string TournamentCity
        {
            get { return this._tournamentCity; }
            set { this._tournamentCity = value; }
        }

        public Country TournamentCountry
        {
            get { return this._tournamentCountry; }
            set { this._tournamentCountry = value; }
        }

        public Tournament()
        {
            this._tournamentName = "";
            this._tournamentCity = "";
            this._tournamentCountry = new Country();
            this._touDAO = new TournamentDAO();
        }

        public Tournament(int id)
        {
            this._idTournament = id;
            this._tournamentName = "";
            this._tournamentCity = "";
            this._tournamentCountry = new Country();
            this._touDAO = new TournamentDAO();

        }

        public List<Tournament> ReadAllTournaments()
        {
            return this._touDAO.ReadAll();
        }

        public void ReadTournamentById(int id) //es necesario introducirle el id al metodo para leerlo? 
        {
            this._touDAO.ReadById(this);
        }

        public void ReadTournamentByName(string name) //es necesario introducirle el mombre al metodo para leerlo?
        {
            this._touDAO.ReadByName(this);
        }

        public int InsertTournament()
        {
            return this._touDAO.Insert(this);
        }

        public int UpdateTournament()
        {
            return this._touDAO.Update(this);
        }

        public int DeleteTournament()
        {
            return this._touDAO.Delete(this);
        }

        public List<Edition> ReadEditionsPlayedByPlayer(Player player)
        {
            TournamentDAO dao = new TournamentDAO();
            return dao.ReadEditionsByPlayer(this, player);
            //using "this" as parameter we are introducing the instance of the tournament
        }

    }

}
