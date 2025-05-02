namespace badmintonDB.Domain
{
    public class Match
    {
        private int _idMatch;
        private Season _seasonMatch;                   // Season in which the match is played
        private Tournament _tournamentMatch;           // Tournament to which the match belongs
        private Player _winner;                        // Winner of the match
        private char _round;                           // Round of the tournament (e.g., 'Q', 'S', 'F')
        private SeasonDAO _seDAO;                      // DAO for DB operations related to the match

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
            get { return this._tournamentMatch; }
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
            this._round = '\0'; // Null character as default value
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
            this._seasonMatch = new Season(idSeason); // Initializes season with given ID
            this._tournamentMatch = new Tournament();
            this._winner = new Player();
            this._round = '\0';
            this._seDAO = new SeasonDAO();
        }

        public List<Match> ReadAllMatches()
        {
            return _seDAO.ReadAllMatches(); // Retrieves all matches from the database
        }

        public List<string[]> GetRawPlaysByMatchId()
        {
            return _seDAO.GetRawPlaysByMatchId(this.idMatch); // Gets set scores for the match
        }

        public List<Match> ReadMatchesByPlayer(Player player, int seasonid)
        {
            return this._seDAO.ReadMatchesByPlayerAndSeason(player, seasonid); // Player's matches in a season
        }

        public Player GetOpponentInMatch(int matchId, int playerId)
        {
            return this._seDAO.GetOpponent(matchId, playerId); // Returns the opponent of the player
        }

        public List<Player> GetPlayersByMatch(int matchId)
        {
            return _seDAO.ReadPlayersByMatch(matchId); // Retrieves both players in the match
        }

        public int DeleteMatch()
        {
            return _seDAO.DeleteMatchesBySeason(_seasonMatch.IdSeason); // Deletes matches of a season
        }

        public static Player SimulateMatch(Player p1, Player p2, Season season, Edition edition, char round, SeasonDAO dao)
        {
            Random rnd = new Random(); // Used for randomizing the result

            int[] p1_sets = new int[3]; // Scores for player 1
            int[] p2_sets = new int[3]; // Scores for player 2
            int p1_wins = 0;
            int p2_wins = 0;

            for (int s = 0; s < 2; s++) // Simulates first 2 sets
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

            int? set3_p1 = null; // Nullable to skip DB insert if no 3rd set
            int? set3_p2 = null;

            if (p1_wins == 1 && p2_wins == 1) // Simulate 3rd set if tied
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

            Player winner = (p1_wins > p2_wins) ? p1 : p2; // Determine winner

            Match match = new Match // Initializing the match with the data of the simulation
            {
                seasonMatch = season,
                tournamentMatch = edition.TournamentEdition,
                winner = winner,
                round = round
            };

            dao.InsertMatch(match); // Insert match into DB
            int matchId = dao.GetLastInsertedMatchId(); // Retrieve auto-generated ID

            dao.InsertPlay(p1, matchId, p1_sets[0], p1_sets[1], set3_p1); // Insert player 1 stats
            dao.InsertPlay(p2, matchId, p2_sets[0], p2_sets[1], set3_p2); // Insert player 2 stats

            return winner; // Return the winner of the simulated match
        }
    }
}

