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
                    lstPlayers.Items.Add(pAux.PlayerName); // Adding all the players to the list o players
                }

                cou = new Country();
                List<Country> list_cou = cou.ReadAllCountries();

                foreach (Country cAux in list_cou)
                {
                    cbxPlaCountry.Items.Add(cAux); // Adding all the countries to the combobox
                }

                cbxPlaCountry.DisplayMember = "countryName";  // For showing the name of the country
                lstPlayerTournaments.DisplayMember = "TournamentName"; // For showing the name of the tournament
                lstPlayerEditions.DisplayMember = "IdSeason"; // Showing the Season Id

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
            deletePlayer.Enabled = true; // If no player is selected, you cannot delete nor update
            updatePlayer.Enabled = true;

            List<Tournament> tournamentsPlayed;
            List<int> seasonIds = new List<int>(); // Use of a list to avoid repeating a season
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
                    editions = t.ReadTournamentEditionsPlayedByPlayer(pla);

                    foreach (Edition ed in editions)
                    {
                        seasonId = ed.SeasonEdition.IdSeason;

                        // Prevent duplicate season IDs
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

        private void InsertPlayer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textPlaName.Text) || cbxPlaCountry.SelectedItem == null || dateTimePicker1.Value == DateTime.Now)
            {
                MessageBox.Show("Please fill in all fields before inserting a player.", "Empty Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            pla = new Player(); // Create a new Player object

            // Assign form input values to the new player's attributes
            pla.PlayerName = textPlaName.Text;
            pla.PlayerCountry = (Country)cbxPlaCountry.SelectedItem;
            pla.PlayerBirthDate = dateTimePicker1.Value;

            try
            {
                if (pla.InsertPlayer() == 1) 
                {
                    lstPlayers.Items.Add(pla.PlayerName); // Add to the visual list
                    textPlaName.Text = ""; // Reset name field
                    cbxPlaCountry.SelectedIndex = -1; // Deselect country
                    dateTimePicker1.Value = DateTime.Now; // Reset birthdate to default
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

                
                if (!pla.CanBeDeleted()) // If the player has any match played, we show a warning saying that she cannot be deleted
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
                            lstPlayers.Items.Add(pAux.PlayerName); // Upload the list of players with one player less, the eliminated one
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

        private void ClearPlayer_Click(object sender, EventArgs e) // All is deselected and empty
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
                    cbxPlaCountry.Items.Add(cAux); // Load all the countries of the database into the combobox for selecting them
                }
            }
            catch(Exception ex) {
                MessageBox.Show("Error while loading countries:\n" + ex.Message,
                                ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close(); 

            }           
        }

        private void lstPlayerTournaments_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstPlayerTournaments.SelectedItem == null || lstPlayers.SelectedItem == null)
                return; // Make sure both a player and tournament are selected before continuing

            Tournament selectedTournament = (Tournament)lstPlayerTournaments.SelectedItem; // Get the selected Tournament object

            Player selectedPlayer = new Player();
            selectedPlayer.PlayerName = lstPlayers.SelectedItem.ToString(); // Retrieve the name of the selected player

            try
            {
                selectedPlayer.ReadPlayerByName(selectedPlayer.PlayerName); // Load complete player data from database
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data from the player cannot be accesed "+ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            try
            {
                List<Edition> editions = selectedTournament.ReadTournamentEditionsPlayedByPlayer(selectedPlayer); // Get the editions where this player played in the selected tournament

                lstPlayerEditions.Items.Clear(); // Clear the list before filling it again

                foreach (Edition ed in editions)
                {
                    lstPlayerEditions.Items.Add(ed.SeasonEdition); // Add Season object 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data from the edition cannot be accesed "+ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
        }

        private void lstPlayerEditions_SelectedIndexChanged(object sender, EventArgs e)
        {
            seasonResult.Text = "";
            seasonResult.Visible = false;

            if (lstPlayers.SelectedItem == null ||
                lstPlayerTournaments.SelectedItem == null ||
                lstPlayerEditions.SelectedItem == null)
            {
                return;
            }

            Player selectedPlayer = new Player
            {
                PlayerName = lstPlayers.SelectedItem.ToString()
            };

            try
            {
                selectedPlayer.ReadPlayerByName(selectedPlayer.PlayerName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            // Selecting the season and the tournament
            Tournament selectedTournament = (Tournament)lstPlayerTournaments.SelectedItem;
            Season selectedSeason = (Season)lstPlayerEditions.SelectedItem;
            int selectedSeasonId = selectedSeason.IdSeason;

            // Read all the matches of that player in that specific season
            Match mat = new Match();
            List<Match> seasonMatches;
            try
            {
                seasonMatches = mat.ReadMatchesByPlayer(selectedPlayer, selectedSeasonId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            // Recorrer partidos buscando result definitive
            foreach (Match match in seasonMatches)
            {
                // We skip the matches that do not belong to that tournament
                if (match.tournamentMatch.IdTournament != selectedTournament.IdTournament)
                    continue;

                // Check if all the data is available
                if (match.winner == null || match.winner.IdPlayer == 0)
                {
                    seasonResult.Text = "Match data incomplete.";
                    seasonResult.Visible = true;
                    return;
                }

                bool isWinner = match.winner.IdPlayer == selectedPlayer.IdPlayer; // True if the player won the match
                string roundName = GetRoundName(match.round); // Method that gives the round in letters 

                // If the player is not the winner of the match, we end and show the lost sentence with the round
                if (!isWinner)
                {
                    Player opponent;
                    try
                    {
                        opponent = mat.GetOpponentInMatch(match.idMatch, selectedPlayer.IdPlayer);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }

                    seasonResult.Text = "Lost in " + roundName + " against " + opponent.PlayerName;
                    seasonResult.Visible = true;
                    return;
                }

                // If the player wins and the round is the final we display it
                if (match.round == 'F')
                {
                    Player opponent;
                    try
                    {
                        opponent = mat.GetOpponentInMatch(match.idMatch, selectedPlayer.IdPlayer);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }

                    seasonResult.Text = "Won the final against " + opponent.PlayerName;
                    seasonResult.Visible = true;
                    return;
                }

            }

            // Case in which no data is found
            seasonResult.Text = "Did not participate in this tournament during that season.";
            seasonResult.Visible = true;
        }

        private string GetRoundName(char round) // To show the round in a representative way
        {
            switch (char.ToUpper(round))
            {
                case 'F':
                    return "the final";
                case 'S':
                    return "semifinals";
                case 'Q':
                    return "quarterfinals";
                default:
                    return "an unknown round";
            }
        }

        private void btnShowResults_Click(object sender, EventArgs e)
        {
            {
                if (lstPlayers.SelectedItem == null || comboBox1.SelectedItem == null) // Case in which no item is selected in the combobox
                {
                    MessageBox.Show("Please select a player and a season.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Player selectedPlayer = new Player();
                selectedPlayer.PlayerName = lstPlayers.SelectedItem.ToString(); // To get the name of the plaeyr, not the object

                try
                {
                    selectedPlayer.ReadPlayerByName(selectedPlayer.PlayerName); // We get all the player data by its name
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                
                int selectedSeasonId = (int)comboBox1.SelectedItem; // We pick the season id for the new form opened 

                frmResultPlayers resultForm = new frmResultPlayers(selectedPlayer, selectedSeasonId);
                resultForm.ShowDialog();
                comboBox1.SelectedIndex = -1; // To have the combobox with any element selected

            }
        }
    }
}