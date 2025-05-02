namespace badmintonDB.Domain
{
    public class Player
    {
        private int _idPlayer; // Unique identifier set by the database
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

        public Player() // The id of the player is not set here because it is assigned automatically by the database
        {
            this._playerName = "";
            this._playerBirthDate = DateTime.Now; // Default to today
            this._playerCountry = new Country();
            this._plaDAO = new PlayerDAO();
        }

        public Player(int id)
        {
            this._idPlayer = id;
            this._playerName = "";
            this._playerBirthDate = DateTime.Now;
            this._playerCountry = new Country();
            this._plaDAO = new PlayerDAO();
        }

        public List<Player> ReadAllPlayers()
        {
            return this._plaDAO.ReadAll(); // Returns list of all players from DB
        }

        public void ReadPlayerById(int id)
        {
            this._plaDAO.ReadById(this); // Loads player data into this instance
        }

        public void ReadPlayerByName(string name)
        {
            this._plaDAO.ReadByName(this); // Loads data using the player's name
        }

        public int InsertPlayer()
        {
            return this._plaDAO.Insert(this); // Inserts this player into DB
        }

        public int UpdatePlayer()
        {
            return this._plaDAO.Update(this); // Updates DB record for this player
        }

        public int DeletePlayer()
        {
            return this._plaDAO.Delete(this); // Deletes this player from DB
        }

        public List<Tournament> ReadTournamentsPlayed()
        {
            return this._plaDAO.ReadTournamentsPlayed(this); // List of tournaments in which the player has participated
        }

        public bool CanBeDeleted()
        {
            return !_plaDAO.HasPlayedMatches(this); // Returns false if the player has played any matches
        }
    }
}

