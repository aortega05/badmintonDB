using badmintonDB.Domain;
using System.Collections.Generic;

namespace badmintonDB.Presentation
{
    public partial class frmPlayers : Form
    {

        private Player pla;
        private Country cou;
        private List<Season> playerSeasons = new List<Season>();

        public frmPlayers()
        {
            InitializeComponent();
        }

        private void frmPlayers_Load(object sender, EventArgs e)
        {
            seasonResult.Visible = false;

            try
            {
                pla = new Player();
                List<Player> list_pla = pla.ReadAllPlayers();

                foreach (Player pAux in list_pla)
                {
                    lstPlayers.Items.Add(pAux.PlayerName);
                }

                cou = new Country();
                List<Country> list_cou = cou.ReadAllCountries();

                foreach (Country cAux in list_cou)
                {
                    cbxPlaCountry.Items.Add(cAux);
                }

                cbxPlaCountry.DisplayMember = "countryName";  // This will show the name of the country
                lstPlayerTournaments.DisplayMember = "TournamentName";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading players or countries:\n" + ex.Message,
                                ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close(); // Close the form if there's an error
            }
        }





        private void lstPlayers_SelectedIndexChanged(object sender, EventArgs e)
        {
            deletePlayer.Enabled = true;
            updatePlayer.Enabled = true;

            List<Tournament> tournamentsPlayed;
            HashSet<int> seasonIds = new HashSet<int>();
            List<Edition> editions;
            int seasonId;

            if (lstPlayers.SelectedItem == null)
                return;

            pla = new Player();
            pla.PlayerName = lstPlayers.SelectedItem.ToString();

            try
            {
                pla.ReadPlayerByName(pla.PlayerName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }


            // Pull the player data 
            textPlaName.Text = pla.PlayerName;
            cbxPlaCountry.Text = pla.PlayerCountry.countryName;
            dateTimePicker1.Value = pla.PlayerBirthDate;

            // Clean the fields
            lstPlayerTournaments.Items.Clear();
            lstPlayerEditions.Items.Clear();
            comboBox1.Items.Clear();
            playerSeasons.Clear();


            try
            {
                tournamentsPlayed = pla.ReadTournamentsPlayed();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            

            foreach (Tournament t in tournamentsPlayed)
            {
                lstPlayerTournaments.Items.Add(t);

                try
                {
                    editions = t.ReadEditionsPlayedByPlayer(pla);

                    foreach (Edition ed in editions)
                    {
                         seasonId = ed.SeasonEdition.IdSeason;

                        if (!seasonIds.Contains(seasonId))
                        {
                            seasonIds.Add(seasonId);
                            playerSeasons.Add(ed.SeasonEdition);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

            }

           
            foreach (Season s in playerSeasons)
            {
                comboBox1.Items.Add(s.IdSeason); 
            }
        }


        private void txtPlayerId_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPlayerName_TextChanged(object sender, EventArgs e)
        {

        }



        private void txtPlayerBirthday_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPlayerCountry_TextChanged(object sender, EventArgs e)
        {

        }


        private void InsertPlayer_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(textPlaName.Text) || cbxPlaCountry.SelectedItem == null || dateTimePicker1.Value == DateTime.Now)
            {
                MessageBox.Show("Please fill in all fields before inserting a player.", "Empty Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            pla = new Player();

            pla.PlayerName = textPlaName.Text;
            pla.PlayerCountry = (Country)cbxPlaCountry.SelectedItem;
            pla.PlayerBirthDate = dateTimePicker1.Value;

            try
            {
                if (pla.InsertPlayer() == 1)
                {
                    lstPlayers.Items.Add(pla.PlayerName);
                    textPlaName.Text = "";
                    cbxPlaCountry.SelectedIndex = -1;
                    dateTimePicker1.Value = DateTime.Now;
                }
                else
                {
                    MessageBox.Show("An error happened while inserting a player, please check", "Eror on INSERT", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
        }

        private void DeletePlayer_Click(object sender, EventArgs e)
        {
            if (lstPlayers.SelectedItem == null)
            {
                MessageBox.Show("Please select a player to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            pla = new Player();
            int rowsAffected;
            List<Player> list_pla;


            pla.PlayerName = lstPlayers.SelectedItem.ToString();

            try
            {
                pla.ReadPlayerByName(pla.PlayerName);

                
                if (!pla.CanBeDeleted())
                {
                    MessageBox.Show("This player cannot be deleted because she has played matches.",
                                    "Delete Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete the player: " + lstPlayers.SelectedItem.ToString() + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                     rowsAffected = pla.DeletePlayer();

                    if (rowsAffected == 1)
                    {
                        MessageBox.Show("Player deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        lstPlayers.Items.Clear();
                         list_pla = pla.ReadAllPlayers();
                        foreach (Player pAux in list_pla)
                        {
                            lstPlayers.Items.Add(pAux.PlayerName);
                        }

                        textPlaName.Text = "";
                        cbxPlaCountry.SelectedIndex = -1;
                        dateTimePicker1.Value = DateTime.Now;
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete the player. No rows affected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            updatePlayer.Enabled = false;
            deletePlayer.Enabled = false;
        }


        private void ClearPlayer_Click(object sender, EventArgs e)
        {
            textPlaName.Text = "";
            cbxPlaCountry.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;

            lstPlayerTournaments.Items.Clear();
            lstPlayerEditions.Items.Clear();
            comboBox1.Items.Clear();
            comboBox1.SelectedIndex = -1;
            playerSeasons.Clear();

            seasonResult.Text = "";
            seasonResult.Visible = false;

            pla = null;

            if (lstPlayers.SelectedItem != null)
            {
                lstPlayers.ClearSelected();
            }

            updatePlayer.Enabled = false;
            deletePlayer.Enabled = false;

        }


        private void UpdatePlayer_Click(object sender, EventArgs e)
        {



            if (string.IsNullOrEmpty(textPlaName.Text) || cbxPlaCountry.SelectedIndex==-1)
            {
                MessageBox.Show("Please fill Name and Coutry fields.", "Empty Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            string selectedPlayerName = lstPlayers.SelectedItem.ToString();


            pla = new Player();
            pla.PlayerName = selectedPlayerName;

            try
            {
                pla.ReadPlayerByName(pla.PlayerName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



            DialogResult result = MessageBox.Show(
                "Are you sure you want to update the player: " + lstPlayers.SelectedItem.ToString() + "?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {

                pla.PlayerName = textPlaName.Text;
                pla.PlayerCountry = (Country)cbxPlaCountry.SelectedItem;
                pla.PlayerBirthDate = dateTimePicker1.Value;

                try
                {

                    int rowsAffected = pla.UpdatePlayer();
                    if (rowsAffected == 1)
                    {
                        MessageBox.Show("Player updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


                        lstPlayers.Items.Clear();
                        List<Player> list_pla = pla.ReadAllPlayers();
                        foreach (Player pAux in list_pla)
                        {
                            lstPlayers.Items.Add(pAux.PlayerName);
                        }



                        textPlaName.Text = "";
                        cbxPlaCountry.SelectedItem = null;
                        dateTimePicker1.Value = DateTime.Now;
                        updatePlayer.Enabled = false;
                        deletePlayer.Enabled = false;
                    }
                    else
                    {
                        MessageBox.Show("Failed to update the player. No rows affected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<Country> list_cou;

            if (cbxPlaCountry.Items.Count > 0)
            {
                return; 
            }
            Country c = new Country();

            try
            {
                 list_cou = c.ReadAllCountries();
                foreach (Country cAux in list_cou)
                {
                    cbxPlaCountry.Items.Add(cAux);
                }
            }
            catch(Exception ex) {
                MessageBox.Show("Error while loading countries:\n" + ex.Message,
                                ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close(); 

            }
           

            
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lstPlayerTournaments_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstPlayerTournaments.SelectedItem == null || lstPlayers.SelectedItem == null)
                return;

            Tournament selectedTournament = (Tournament)lstPlayerTournaments.SelectedItem;

            
            Player selectedPlayer = new Player();
            selectedPlayer.PlayerName = lstPlayers.SelectedItem.ToString();
            try
            {
                selectedPlayer.ReadPlayerByName(selectedPlayer.PlayerName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            try { 
                List<Edition> editions = selectedTournament.ReadEditionsPlayedByPlayer(selectedPlayer);

                lstPlayerEditions.Items.Clear();
                foreach (Edition ed in editions)
                {
                    lstPlayerEditions.Items.Add(ed.SeasonEdition.IdSeason.ToString());

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
           

            
            
        }


        private void lstPlayerEditions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstPlayers.SelectedItem == null ||
                lstPlayerTournaments.SelectedItem == null ||
                lstPlayerEditions.SelectedItem == null)
            {
                seasonResult.Text = "";
                seasonResult.Visible = false;
                return;
            }

            Player selectedPlayer = new Player();
            selectedPlayer.PlayerName = lstPlayers.SelectedItem.ToString();

            try
            {
                selectedPlayer.ReadPlayerByName(selectedPlayer.PlayerName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            

            Tournament selectedTournament = (Tournament)lstPlayerTournaments.SelectedItem;
            int selectedSeasonId = int.Parse(lstPlayerEditions.SelectedItem.ToString());

            Season selectedSeason = new Season(selectedSeasonId);
            Match mat = new Match();
            List<Match> seasonMatches;
            try {
                seasonMatches = mat.ReadMatchesByPlayer(selectedPlayer, selectedSeasonId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }


            Player opponent = new Player();

            foreach (Match match in seasonMatches)
            {
                if (match.tournamentMatch.IdTournament == selectedTournament.IdTournament)
                {
                    bool isWinner = match.winner.IdPlayer == selectedPlayer.IdPlayer;

                    try {
                         opponent = mat.GetOpponentInMatch(match.idMatch, selectedPlayer.IdPlayer);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }


                    if (opponent == null)
                    {
                        MessageBox.Show("Opponent not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        seasonResult.Visible = false;
                        return;
                    }

                    string round = GetRoundName(match.round);
                    if (isWinner && match.round == 'F')
                    {
                        seasonResult.Text = "Won against " + opponent.PlayerName + " in Final";
                    }
                    else if (!isWinner)
                    {
                        seasonResult.Text = "Lost against " + opponent.PlayerName + " in " + round;
                    }

                    seasonResult.Visible = true;
                    return;
                }
            }

            seasonResult.Text = "Did not participate";
            seasonResult.Visible = true;
        }


        private string GetRoundName(char round)
        {
            switch (round)
            {
                case 'F':
                    return "Final";
                    break;
                case 'S':
                    return "Semifinals";
                    break;
                default:
                    return "Quarterfinals";
                    break;
            }
        }

        private void btnShowResults_Click(object sender, EventArgs e)
        {
            {
                if (lstPlayers.SelectedItem == null || comboBox1.SelectedItem == null)
                {
                    MessageBox.Show("Please select a player and a season.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Player selectedPlayer = new Player();
                selectedPlayer.PlayerName = lstPlayers.SelectedItem.ToString();


                try
                {
                    selectedPlayer.ReadPlayerByName(selectedPlayer.PlayerName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                

                int selectedSeasonId = (int)comboBox1.SelectedItem;

                frmResultPlayers resultForm = new frmResultPlayers(selectedPlayer, selectedSeasonId);
                resultForm.ShowDialog();
                comboBox1.SelectedIndex = -1;

            }
        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}