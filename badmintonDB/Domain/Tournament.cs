namespace badmintonDB.Domain
{
    public class Tournament
    {
        private int _idTournament;
        private string _tournamentName;
        private string _tournamentCity;
        private Country _tournamentCountry;
        private TournamentDAO _touDAO; // Handles persistence for Tournament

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
            return this._touDAO.ReadAll(); // Load all tournaments from DB
        }

        public void ReadTournamentById(int id)
        {
            this._touDAO.ReadById(this); // Load full data based on current id
        }

        public void ReadTournamentByName(string name)
        {
            this._touDAO.ReadByName(this); // Load full data based on name
        }

        public int InsertTournament()
        {
            return this._touDAO.Insert(this); // Add tournament to DB
        }

        public int UpdateTournament()
        {
            return this._touDAO.Update(this); // Modify existing tournament
        }

        public int DeleteTournament()
        {
            return this._touDAO.Delete(this); // Remove tournament from DB
        }

        public List<Edition> ReadTournamentEditionsPlayedByPlayer(Player player) // Returns all editions of the tournament where the player has participated
        {
            return this._touDAO.ReadTouEditionsByPlayer(this, player);
        }
    }
}

