namespace badmintonDB.Domain
{
    public class Edition
    {
        private Season _seasonEdition;
        private Tournament _tournamentEdition;
        private int _orderInSeason;
        private SeasonDAO _seDAO;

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

        public Edition() {
            this._seDAO = new SeasonDAO();
            this._seasonEdition = new Season();
            this._tournamentEdition = new Tournament();
            this._orderInSeason = 0;
        }
        public Edition(int seasonId)
        {
            this._seasonEdition = new Season(seasonId);
            this._tournamentEdition = new Tournament(); 
            this._orderInSeason = 0;
            this._seDAO = new SeasonDAO();
        }


        public Edition(Season season, Tournament tournament, int order)
        {
            this._seasonEdition = season;
            this._tournamentEdition = tournament;
            this._orderInSeason = order;
            this._seDAO = new SeasonDAO();
        }

        

        public int InsertEdition()
        {
           return _seDAO.InsertEdition(this);
        }

        public int DeleteEdition()
        {
            return _seDAO.DeleteEditionsBySeason(_seasonEdition.IdSeason);
        }

        public List<Edition> ReadAllEditions()
        {
            return _seDAO.ReadAllEdition();
        }


        public List<Edition> ReadEditionsByTournament(Tournament t)
        {
            return _seDAO.ReadEditionsByTournamentId(t.IdTournament);
        }
    }
}




