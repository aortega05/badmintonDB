namespace badmintonDB.Presentation
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent(); // For constructing the form
        }

        private void manageCountries_Click(object sender, EventArgs e) // Button for acceding the countries management
        {
            frmCountries frmC = new frmCountries();
            frmC.ShowDialog();
        }

        private void managePlayers_Click(object sender, EventArgs e) // For managing players
        {
            frmPlayers frmP = new frmPlayers();
            frmP.ShowDialog();
        }

        private void manageTournaments_Click(object sender, EventArgs e) // For managing tournaments
        {
            frmTournaments frmT = new frmTournaments();
            frmT.ShowDialog();
        }

        private void manageSeasons_Click(object sender, EventArgs e) // For managing Seasons
        {
            frmSeasons frmS = new frmSeasons();
            frmS.ShowDialog();
        }
    }
}
