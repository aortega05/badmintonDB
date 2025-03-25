using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace badmintonDB.Domain
{
    public class Edition
    {
        private Season _seasonEdition;
        private Tournament _tournamentEdition;
        private int _orderInSeason;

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

        public Edition() { }

        public Edition(Season season, Tournament tournament, int order)
        {
            this._seasonEdition = season;
            this._tournamentEdition = tournament;
            this._orderInSeason = order;
        }

        public Edition(int order)
        {
            this._tournamentEdition = new Tournament();
            this._seasonEdition = new Season();
            this._orderInSeason = order;
        }
    }
}




