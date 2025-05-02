namespace badmintonDB.Domain
{
    public class Edition
    {
        private Season _seasonEdition;
        private Tournament _tournamentEdition;
        private int _orderInSeason;
        private SeasonDAO _seDAO; // Used to perform database operations related to editions

        public Season SeasonEdition
        {
            get { return this._seasonEdition; }
            set { this._seasonEdition = value; }
        }

        public Tournament TournamentEdition
        {
            get { return this._tournamentEdition; }
            set { this._tournamentEdition = value; }
        }

        public int OrderInSeason
        {
            get { return this._orderInSeason; }
            set { this._orderInSeason = value; }
        }

        public Edition()
        {
            this._seDAO = new SeasonDAO(); // DAO initialized for later use
            this._seasonEdition = new Season(); // Creates a default season instance
            this._tournamentEdition = new Tournament(); // Creates a default tournament instance
            this._orderInSeason = 0;
        }

        public Edition(int seasonId)
        {
            this._seasonEdition = new Season(seasonId); // Initializes season with given ID
            this._tournamentEdition = new Tournament();
            this._orderInSeason = 0;
            this._seDAO = new SeasonDAO();
        }

        public Edition(Season season, Tournament tournament, int order) // Constructor used when all the data of an edition is available
        {
            this._seasonEdition = season;
            this._tournamentEdition = tournament;
            this._orderInSeason = order;
            this._seDAO = new SeasonDAO();
        }

        public int InsertEdition()
        {
            return _seDAO.InsertEdition(this); // Persists this Edition in the database
        }

        public int DeleteEdition()
        {
            return _seDAO.DeleteEditionsBySeason(_seasonEdition.IdSeason); // Deletes all editions associated with the given season
        }

        public List<Edition> ReadAllEditions()
        {
            return _seDAO.ReadAllEdition(); // Loads all editions from the database
        }

        public List<Edition> ReadEditionsByTournament(Tournament t)
        {
            return _seDAO.ReadEditionsByTournamentId(t.IdTournament); // Gets editions for a specific tournament using its ID
        }
    }
}





