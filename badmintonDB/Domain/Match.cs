namespace badmintonDB.Domain
{
    public class Match
    {
        private int _idMatch;
        private Season _seasonMatch;
        private Tournament _tournamentMatch;
        private Player _winner;
        private char _round;
        private SeasonDAO _seDAO;


        public int idMatch
        {
            get { return this._idMatch; }
            set { this._idMatch = value; }
        }
        public Season seasonMatch
        {
            get { return this._seasonMatch; }
            set { this._seasonMatch = value; }
        }
        public Tournament tournamentMatch
        {
            get { return this._tournamentMatch;}
            set { this._tournamentMatch = value; }
        }
        public Player winner
        {
            get { return this._winner; }
            set { this._winner = value; }
        }
        public char round
        {
            get { return this._round; }
            set { this._round = value; }
        }

        public Match() 
        {
            this._seasonMatch = new Season();
            this._tournamentMatch = new Tournament();
            this._winner = new Player();
            this._round = '\0';
            this._seDAO = new SeasonDAO();
        }

        public Match(int id, Season season, Tournament tournament, Player winner, char round)
        {
            this._idMatch = id;
            this._seasonMatch = season;
            this._tournamentMatch = tournament;
            this._winner = winner;
            this._round = round;
            this._seDAO = new SeasonDAO();
        }

        public Match(int id)
        {
            this._idMatch = id;
            this._seasonMatch = new Season();
            this._tournamentMatch = new Tournament();
            this._winner = new Player();
            this._round = '\0';
            this._seDAO = new SeasonDAO();
        }
        public Match(int id, int idSeason)
        {
            this._idMatch = id;
            this._seasonMatch = new Season(idSeason);
            this._tournamentMatch = new Tournament();
            this._winner = new Player();
            this._round = '\0';
            this._seDAO = new SeasonDAO();
        }

        public List<Match> ReadAllMatches()
        {
            return _seDAO.ReadAllMatches();
        }

        public List<string[]> GetRawPlaysByMatchId()
        {
            return _seDAO.GetRawPlaysByMatchId(this.idMatch);
        }

        public List<Match> ReadMatchesByPlayer(Player player, int seasonid)
        {
            return this._seDAO.ReadMatchesByPlayerAndSeason(player, seasonid);
        }


        public Player GetOpponentInMatch(int matchId, int playerId)
        {
            return this._seDAO.GetOpponent(matchId, playerId);
        }


        public List<Player> GetPlayersByMatch(int matchId)
        {
            return _seDAO.ReadPlayersByMatch(matchId);
        }


        public int DeleteMatch()
        {
            return _seDAO.DeleteMatchesBySeason(_seasonMatch.IdSeason);
        }


        public static Player SimulateMatch(Player p1, Player p2, Season season, Edition edition, char round, SeasonDAO dao)
        {
            Random rnd = new Random();
            int[] p1_sets = new int[3];
            int[] p2_sets = new int[3];
            int p1_wins = 0;
            int p2_wins = 0;

            for (int s = 0; s < 2; s++)
            {
                if (rnd.Next(2) == 0)
                {
                    p1_sets[s] = 21;
                    p2_sets[s] = rnd.Next(0, 20);
                    p1_wins++;
                }
                else
                {
                    p2_sets[s] = 21;
                    p1_sets[s] = rnd.Next(0, 20);
                    p2_wins++;
                }
            }

            int? set3_p1 = null;
            int? set3_p2 = null;

            if (p1_wins == 1 && p2_wins == 1)
            {
                if (rnd.Next(2) == 0)
                {
                    p1_sets[2] = 21;
                    p2_sets[2] = rnd.Next(0, 20);
                    p1_wins++;
                }
                else
                {
                    p2_sets[2] = 21;
                    p1_sets[2] = rnd.Next(0, 20);
                    p2_wins++;
                }

                set3_p1 = p1_sets[2];
                set3_p2 = p2_sets[2];
            }

            Player winner = (p1_wins > p2_wins) ? p1 : p2;

            Match match = new Match
            {
                seasonMatch = season,
                tournamentMatch = edition.TournamentEdition,
                winner = winner,
                round = round
            };

            dao.InsertMatch(match);
            int matchId = dao.GetLastInsertedMatchId();

            dao.InsertPlay(p1, matchId, p1_sets[0], p1_sets[1], set3_p1);
            dao.InsertPlay(p2, matchId, p2_sets[0], p2_sets[1], set3_p2);

            return winner;
        }



    }


}
