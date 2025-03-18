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
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }

        private void manageCountries_Click(object sender, EventArgs e)
        {
            frmCountries frmC = new frmCountries();
            frmC.ShowDialog();
        }

        private void managePlayers_Click(object sender, EventArgs e)
        {
            frmPlayers frmP = new frmPlayers();
            frmP.ShowDialog();
        }

        private void manageTournaments_Click(object sender, EventArgs e)
        {
            frmTournaments frmT = new frmTournaments();
            frmT.ShowDialog();
        }

        private void txtAction_Click(object sender, EventArgs e)
        {

        }

        private void manageSeasons_Click(object sender, EventArgs e)
        {
            frmSeasons frmS = new frmSeasons();
            frmS.ShowDialog();
        }
    }
}
