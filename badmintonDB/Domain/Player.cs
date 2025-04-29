using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace badmintonDB.Domain
{
    public class Player
    {
        private int _idPlayer;
        private string _playerName;
        private DateTime _playerBirthDate;
        private Country _playerCountry;

        private PlayerDAO _plaDAO;

        public int IdPlayer
        {
            get { return this._idPlayer; }
            set { this._idPlayer = value; }
        }

        public string PlayerName
        {
            get { return this._playerName; }
            set { this._playerName = value; }
        }

        public DateTime PlayerBirthDate 
        {
            get { return this._playerBirthDate; }
            set { this._playerBirthDate = value; }
        }

        public Country PlayerCountry 
        {
            get { return this._playerCountry; }
            set { this._playerCountry = value; }
        }

        public Player() 
        {
            this._playerName = "";
            this._playerBirthDate = DateTime.Now;
            this._playerCountry = new Country();
            this._plaDAO = new PlayerDAO();
        }

        public Player (int id)
        {
            this._idPlayer = id;
            this._playerName = "";
            this._playerBirthDate = DateTime.Now;
            this._playerCountry = new Country();
            this._plaDAO = new PlayerDAO();

        }

        public List<Player> ReadAllPlayers()
        {
            return this._plaDAO.ReadAll();
        }

        public void ReadPlayerById(int id) //Es necesario pasar el id como parametro?
        {
            this._plaDAO.ReadById(this);
        }

        public void ReadPlayerByName(string name) //Es necesario pasar el nombre como parametro? 
        {
            this._plaDAO.ReadByName(this);
        }

        public int InsertPlayer()
        {
            return this._plaDAO.Insert(this);
        }

        public int UpdatePlayer()
        {
            return this._plaDAO.Update(this);
        }

        public int DeletePlayer()
        {
            return this._plaDAO.Delete(this);
        }

        public List<Tournament> ReadTournamentsPlayed()
        {
            return _plaDAO.ReadTournamentsPlayed(this);
        }

        public bool CanBeDeleted()
        {
            return !_plaDAO.HasPlayedMatches(this);
        }



    }
}
