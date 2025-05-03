using badmintonDB.Domain;

namespace badmintonDB.Presentation
{
    public partial class frmTournaments : Form
    {
        Tournament tour;
        Country cou;

        public frmTournaments()
        {
            InitializeComponent();
        }

        private void frmTournaments_Load(object sender, EventArgs e)
        {
            tour = new Tournament(); // Create a Tournament object to use later
            cou = new Country();     // Create a Country object to use for loading countries

            List<Tournament> list_tour; // List to hold all tournaments from the database
            List<Country> list_cou;     // List to hold all countries from the database

            try
            {
                list_tour = tour.ReadAllTournaments(); // Load all tournament data from DB
            }
            catch (Exception ex)
            {
                // If there's an error while reading tournaments, show the message and exit
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            foreach (Tournament tAux in list_tour)
            {
                lstTournaments.Items.Add(tAux.TournamentName); // Add only the tournament name to the ListBox
            }

            try
            {
                list_cou = cou.ReadAllCountries(); // Load all countries from DB
            }
            catch (Exception ex)
            {
                // If there's an error while reading countries, show the message and exit
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            foreach (Country cAux in list_cou)
            {
                cbxTourCountry.Items.Add(cAux); // Add the full Country object to the ComboBox
            }

            cbxTourCountry.DisplayMember = "countryName"; // Show the country name in the ComboBox

            deleteTournament.Enabled = false; // Disable Delete and Update buttons initially
            updateTournament.Enabled = false;
            label3.Text = ""; // Clear label that might display results
        }

        private void lstTournaments_SelectedIndexChanged(object sender, EventArgs e)
        {
            deleteTournament.Enabled = true; // Enable the Delete button when a tournament is selected
            updateTournament.Enabled = true; // Enable the Update button

            if (lstTournaments.SelectedItem == null)
            {
                return; // Exit if no tournament is selected
            }

            tour = new Tournament(); // Create a new Tournament instance
            tour.TournamentName = lstTournaments.SelectedItem.ToString(); // Get the name

            try
            {
                tour.ReadTournamentByName(tour.TournamentName); // Fill full Tournament object using the name
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            // Populate the text fields with the tournament's data
            txtTourName.Text = tour.TournamentName;
            txtTourCity.Text = tour.TournamentCity;
            cbxTourCountry.Text = tour.TournamentCountry.countryName;

            lstEditions.Items.Clear(); // Clear previous editions shown
            label3.Text = ""; // Clear possible previous winner label

            Edition edi = new Edition(); // Edition used to load data
            List<Edition> editions;

            try
            {
                editions = edi.ReadEditionsByTournament(tour); // Read all editions of the selected tournament
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            foreach (Edition ed in editions)
            {
                lstEditions.Items.Add(ed.SeasonEdition.IdSeason.ToString()); // Add the season year of each edition
            }
        }


        private void InsertTournament_Click(object sender, EventArgs e)
        {
            // Check if all fields are filled
            if (string.IsNullOrEmpty(txtTourName.Text) || string.IsNullOrEmpty(txtTourCity.Text) || cbxTourCountry.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all fields before inserting a tournament.", "Empty Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Create a new Tournament object with data from form inputs
            tour = new Tournament();
            tour.TournamentName = txtTourName.Text;
            tour.TournamentCity = txtTourCity.Text;
            tour.TournamentCountry = (Country)cbxTourCountry.SelectedItem;

            try
            {
                // Attempt to insert tournament into DB
                if (tour.InsertTournament() == 1)
                {
                    lstTournaments.Items.Add(tour.TournamentName); // Add the name

                    // Clear form fields
                    txtTourName.Text = "";
                    txtTourCity.Text = "";
                    cbxTourCountry.SelectedItem = null;
                }
                else
                {
                    MessageBox.Show("An error happened while inserting a tournament, please check", "Error on INSERT", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
        }

        private void DeleteTournament_Click(object sender, EventArgs e)
        {
            string selectedTournamentName = lstTournaments.SelectedItem.ToString();

            tour = new Tournament();
            tour.TournamentName = selectedTournamentName;
            try
            {
                tour.ReadTournamentByName(tour.TournamentName); // Re-constructs the object from DB using only the name
                if (tour.IdTournament == 0)
                {
                    MessageBox.Show("Tournament not found.");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Confirm deletion with user
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete the tournament: " + selectedTournamentName + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int rowsAffected = tour.DeleteTournament();
                    if (rowsAffected == 1)
                    {
                        MessageBox.Show("Tournament deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Refresh tournament list
                        lstTournaments.Items.Clear();
                        List<Tournament> list_tour = tour.ReadAllTournaments();
                        foreach (Tournament tAux in list_tour)
                        {
                            lstTournaments.Items.Add(tAux.TournamentName); // Adding the name
                        }

                        // Clear UI fields
                        txtTourName.Text = "";
                        txtTourCity.Text = "";
                        cbxTourCountry.SelectedItem = null;
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete the tournament. No rows affected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearTournament_Click(object sender, EventArgs e)
        {
            txtTourName.Text = ""; // Clear tournament name textbox
            txtTourCity.Text = ""; // Clear city textbox
            cbxTourCountry.SelectedIndex = -1; // Deselect country in combobox

            tour = null; // Remove current tournament reference

            if (lstTournaments.SelectedItem != null)
            {
                lstTournaments.ClearSelected(); // Deselect current tournament
            }

            updateTournament.Enabled = false; // Disable update button
            deleteTournament.Enabled = false; // Disable delete button
            lstEditions.Items.Clear(); // Clear editions list
        }

        private void UpdateTournament_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTourName.Text) || string.IsNullOrEmpty(txtTourCity.Text) || cbxTourCountry.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all fields before updating a tournament.", "Empty Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedTourName = lstTournaments.SelectedItem.ToString(); // Get selected tournament name from list

            tour = new Tournament(); // Create tournament instance
            tour.TournamentName = selectedTourName; // Set tournament name to retrieve full object

            try
            {
                tour.ReadTournamentByName(tour.TournamentName); // Load tournament data from DB
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to update the tournament: " + lstTournaments.SelectedItem.ToString() + "?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                tour.TournamentName = txtTourName.Text; // Update name
                tour.TournamentCity = txtTourCity.Text; // Update city
                tour.TournamentCountry = (Country)cbxTourCountry.SelectedItem; // Update country

                try
                {
                    int rowsAffected = tour.UpdateTournament(); // Save changes to DB
                    if (rowsAffected == 1)
                    {
                        MessageBox.Show("Tournament updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        lstTournaments.Items.Clear(); // Refresh tournament list
                        List<Tournament> list_tour = tour.ReadAllTournaments();
                        foreach (Tournament tAux in list_tour)
                        {
                            lstTournaments.Items.Add(tAux.TournamentName); // Add names back to the list
                        }

                        txtTourName.Text = ""; // Clear form
                        txtTourCity.Text = "";
                        cbxTourCountry.SelectedItem = null;
                        updateTournament.Enabled = false;
                        deleteTournament.Enabled = false;
                    }
                    else
                    {
                        MessageBox.Show("Failed to update the country. No rows affected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cboxTourCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxTourCountry.Items.Count > 0)
            {
                return; // Countries already loaded
            }

            Country c = new Country();
            List<Country> list_cou;

            try
            {
                list_cou = c.ReadAllCountries(); // Get countries from DB
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            foreach (Country cAux in list_cou)
            {
                cbxTourCountry.Items.Add(cAux); // Load countries into combobox
            }
        }

        private void Editions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstEditions.SelectedItem == null || lstTournaments.SelectedItem == null)
                return;

            Season selectedSeasonObj = new Season();
            selectedSeasonObj.IdSeason = Convert.ToInt32(lstEditions.SelectedItem.ToString()); // Create season from selected year

            Tournament selectedTournament = new Tournament();
            selectedTournament.TournamentName = lstTournaments.SelectedItem.ToString();

            try
            {
                selectedTournament.ReadTournamentByName(selectedTournament.TournamentName); // Get full tournament data
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            Player winner;
            try
            {
                winner = selectedSeasonObj.GetFinalWinnerOptimized(selectedTournament); // Get winner of final match
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (winner != null)
            {
                label3.Text = " " + winner.PlayerName; // Show winner name
            }
            else
            {
                label3.Text = "No final found."; // No final played
            }
        }

        private void btnEditionMatches_Click(object sender, EventArgs e)
        {
            if (lstTournaments.SelectedItem == null || lstEditions.SelectedItem == null)
            {
                MessageBox.Show("Select a tournament and an edition.");
                return;
            }

            int selectedSeasonId = Convert.ToInt32(lstEditions.SelectedItem.ToString()); // Get season year

            Tournament selectedTournament = new Tournament();
            selectedTournament.TournamentName = lstTournaments.SelectedItem.ToString(); // Set tournament name

            try
            {
                selectedTournament.ReadTournamentByName(selectedTournament.TournamentName); // Load tournament
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            frmEditionMatches frm = new frmEditionMatches(selectedSeasonId, selectedTournament.IdTournament); // Open match view
            frm.ShowDialog();
        }
    }
}
