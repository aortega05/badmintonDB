using badmintonDB.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace badmintonDB.Presentation
{
    public partial class frmSeasonRanking : Form
    {
        int selectedSeason;
        public frmSeasonRanking(int seasonId)
        {
            InitializeComponent();
            selectedSeason = seasonId;
        }
        


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {




        }

        private void frmSeasonRanking_Load(object sender, EventArgs e)
        {
            try
            {
                SeasonDAO dao = new SeasonDAO();
                var ranking = dao.GetDetailedRankingBySeason(selectedSeason);

                foreach (var entry in ranking.OrderByDescending(x => x.points))
                {
                    dataGridView1.Rows.Add(
                        entry.player.PlayerName,
                        entry.points,
                        entry.tournamentsWon,
                        entry.finalsPlayed
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading ranking: " + ex.Message);
            }
        }

    }
}
