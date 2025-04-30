using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;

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
            this._seasonMatch = new Season(); 
            this._tournamentMatch = new Tournament();
            this._winner = new Player();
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

       



    }


}
