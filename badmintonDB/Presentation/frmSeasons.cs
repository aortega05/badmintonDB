using badmintonDB.Domain;

namespace badmintonDB.Presentation
{
    public partial class frmSeasons : Form
    {
        Tournament tour;

        public frmSeasons()
        {
            InitializeComponent();
        }

        private void frmSeasons_Load(object sender, EventArgs e)
        {
            try
            {
                tour = new Tournament();
                Season season = new Season();

                List<Tournament> list_tou = tour.ReadAllTournaments(); // Reading all the tournaments from the database

                listAllTournaments.DisplayMember = "TournamentName"; // To show the name of the tournament
                lstSeasonTournaments.DisplayMember = "TournamentName"; // To show the name of the tournament

                foreach (Tournament t in list_tou)
                {
                    listAllTournaments.Items.Add(t); // All tournaments are added to the list of all tournaments
                }

                // Initialization of the form
                upDownYear.Minimum = 2000;
                upDownYear.Maximum = 2050;
                upDownYear.Value = DateTime.Now.Year;
                upDownNumTournaments.Minimum = 4;
                upDownNumTournaments.Maximum = 7;
                upDownNumTournaments.Value = 4;


                List<Season> seasons = season.ReadAllSeasonYears(); // We bring all the seasons in the database

                foreach (Season s in seasons)
                {
                    lstSeasons.Items.Add(s.IdSeason.ToString());
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading seasons: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lstSeasons_SelectedIndexChanged(object sender, EventArgs e) // List of seasons
        {
            try
            {
                if (lstSeasons.SelectedItem == null)
                    return;

                int selectedYear = Convert.ToInt32(lstSeasons.SelectedItem.ToString()); // Convert the selected year to int for further processing

                upDownYear.Value = selectedYear;

                lstSeasonTournaments.Items.Clear(); // Clear the current tournament list

                Edition edi = new Edition();
                List<Edition> allEditions = edi.ReadAllEditions(); // Load all editions from the database

                lstSeasonTournaments.DisplayMember = "TournamentName"; // Show the name in the tournament list

                foreach (Edition ed in allEditions) // Iterate through all editions
                {
                    if (ed.SeasonEdition.IdSeason == selectedYear) // Check if the edition belongs to the selected year
                    {
                        lstSeasonTournaments.Items.Add(ed.TournamentEdition); // Add the corresponding tournament to the list
                    }
                }

                upDownNumTournaments.Value = lstSeasonTournaments.Items.Count; // Update the tournament count based on how many were loaded
                panel1.Visible = false; // Hide the panel until further interaction
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading season details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGenerateSeason_Click(object sender, EventArgs e) // We will generate the season here
        {
            int year;
            Season season;
            try
            {
                if (checkBoxRandom.Checked)
                {
                    Random rnd = new Random();

                    year = rnd.Next(2000, 2050); // Random year between 2000 and 2049
                    if (lstSeasons.Items.Contains(year.ToString())) // Check if that season already exists
                    {
                        MessageBox.Show("The season " + year + " exists. Try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int totalTournaments = listAllTournaments.Items.Count;
                    int numTournaments = rnd.Next(4, totalTournaments + 1); // Random number of tournaments to select

                    if (numTournaments < 4)
                    {
                        MessageBox.Show("A season must have at least 4 tournaments.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    List<Tournament> allTournaments = listAllTournaments.Items.Cast<Tournament>().ToList(); // Convert list items to Tournament objects
                    List<Tournament> selectedTournamentsx = new List<Tournament>();

                    while (selectedTournamentsx.Count < numTournaments)
                    {
                        int index = rnd.Next(allTournaments.Count); // Pick random index
                        Tournament selectedTournament = allTournaments[index];
                        if (!selectedTournamentsx.Contains(selectedTournament)) // Avoid duplicates
                        {
                            selectedTournamentsx.Add(selectedTournament);
                        }
                    }

                    season = new Season(year);
                    season.GenerateSeason(year, selectedTournamentsx); // Generate matches and editions

                    lstSeasons.Items.Add(year.ToString()); // Update the list

                    upDownYear.Value = DateTime.Now.Year; // Reset form fields
                    upDownNumTournaments.Value = 4;
                    lstSeasonTournaments.Items.Clear();
                    listAllTournaments.ClearSelected();

                    MessageBox.Show("Season generated successfully.");
                    checkBoxRandom.Checked = false;
                    return;
                }

                year = (int)upDownYear.Value;

                foreach (var item in lstSeasons.Items)
                {
                    if (item.ToString() == year.ToString()) // Prevent duplicate years
                    {
                        MessageBox.Show("The season " + year + " already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                if (lstSeasonTournaments.Items.Count < 4)
                {
                    MessageBox.Show("Add at least 4 tournaments to the season.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if ((int)lstSeasonTournaments.Items.Count != (int)upDownNumTournaments.Value) // Match count validation
                {
                    MessageBox.Show("The number of tournaments do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                List<Tournament> selectedTournaments = new List<Tournament>();
                foreach (var item in lstSeasonTournaments.Items)
                {
                    selectedTournaments.Add((Tournament)item); // Manual cast to Tournament
                }

                season = new Season(year);
                season.GenerateSeason(year, selectedTournaments); // Build the season with selected tournaments

                if (!lstSeasons.Items.Contains(year.ToString()))
                {
                    lstSeasons.Items.Add(year.ToString()); // Add the new season if not already listed
                }

                MessageBox.Show("Season generated successfully.");

                upDownYear.Value = DateTime.Now.Year; // Reset fields again
                upDownNumTournaments.Value = 4;
                lstSeasonTournaments.Items.Clear();
                listAllTournaments.ClearSelected();
                checkBoxRandom.Checked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating season: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearInfo_Click(object sender, EventArgs e) // Clear button that deselects all
        {
            upDownYear.Value = DateTime.Now.Year;
            upDownNumTournaments.Value = 4;
            lstSeasonTournaments.Items.Clear();
            listAllTournaments.ClearSelected();
            checkBoxRandom.Checked = false;
            checkBoxChooseRandom.Checked = false;
            panel1.Visible = false;
            lstSeasons.SelectedItem = null;
        }

        private void checkBoxChooseRandom_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (checkBoxChooseRandom.Checked)
                {
                    lstSeasonTournaments.Items.Clear();

                    int numToSelect = (int)upDownNumTournaments.Value;
                    int totalAvailable = listAllTournaments.Items.Count;

                    if (numToSelect < 4 || numToSelect > totalAvailable)
                    {
                        MessageBox.Show("Select a number of tournaments between 4 and " + totalAvailable, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        checkBoxChooseRandom.Checked = false;
                        return;
                    }

                    List<Tournament> allTournaments = listAllTournaments.Items.Cast<Tournament>().ToList();
                    List<Tournament> selectedTournaments = new List<Tournament>();
                    Random rnd = new Random();

                    while (selectedTournaments.Count < numToSelect)
                    {
                        int index = rnd.Next(allTournaments.Count);
                        Tournament selectedTournament = allTournaments[index];
                        if (!selectedTournaments.Contains(selectedTournament))
                        {
                            selectedTournaments.Add(selectedTournament);
                        }
                    }

                    foreach (var t in selectedTournaments)
                    {
                        lstSeasonTournaments.Items.Add(t); // Type tournament
                    }

                    checkBoxChooseRandom.Checked = false;
                }

                listAllTournaments.ClearSelected();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting random tournaments: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lstSeasonTournaments_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (lstSeasons.SelectedItem == null || lstSeasonTournaments.SelectedItem == null)
                {
                    MessageBox.Show("Select a season and a tournament.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                panel1.Visible = true;
                Q.Items.Clear();
                S.Items.Clear();
                F.Items.Clear();
                label5.Text = "";

                int selectedSeasonYear = Convert.ToInt32(lstSeasons.SelectedItem.ToString()); // Parse season year from list
                Tournament selectedTournament = (Tournament)lstSeasonTournaments.SelectedItem; // Cast selected item to Tournament

                Match mat = new Match();
                List<Match> allMatches = mat.ReadAllMatches();

                foreach (var match in allMatches)
                {
                    // Filter by season and tournament
                    if (match.seasonMatch.IdSeason == selectedSeasonYear &&
                        match.tournamentMatch.IdTournament == selectedTournament.IdTournament)
                    {
                        List<string[]> plays = match.GetRawPlaysByMatchId(); // Retrieve raw data for both players

                        if (plays.Count < 2) continue; // Skip incomplete matches

                        Player p1 = new Player(Convert.ToInt32(plays[0][0])); // First player from match
                        Player p2 = new Player(Convert.ToInt32(plays[1][0])); // Second player from match
                        p1.ReadPlayerById(p1.IdPlayer); // Load full data for player 1
                        p2.ReadPlayerById(p2.IdPlayer); // Load full data for player 2

                        string set1 = plays[0][2] + "-" + plays[1][2]; // Set 1 score
                        string set2 = plays[0][3] + "-" + plays[1][3]; // Set 2 score
                        string result = "[" + p1.PlayerName + " vs " + p2.PlayerName + "]  Sets: " + set1 + ", " + set2;

                        // Add third set if it exists
                        if (!string.IsNullOrEmpty(plays[0][4]) && !string.IsNullOrEmpty(plays[1][4]))
                        {
                            string set3 = plays[0][4] + "-" + plays[1][4];
                            result += ", " + set3;
                        }

                        // Determine and append winner
                        string winnerName = (match.winner.IdPlayer == p1.IdPlayer) ? p1.PlayerName : p2.PlayerName;
                        result += "  | Winner: " + winnerName;

                        // Place match info in the correct ListBox based on the round
                        switch (match.round)
                        {
                            case 'Q': Q.Items.Add(result); break;       // Quarterfinals
                            case 'S': S.Items.Add(result); break;       // Semifinals
                            case 'F':                                  // Final
                                F.Items.Add(result);
                                label5.Text = winnerName;              // Show final winner
                                break;
                        }
                    }
                }

                if (label5.Text != "")
                {
                    label5.Text = " " + label5.Text; // Add spacing before name if winner found
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error displaying matches: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddTournament_Click(object sender, EventArgs e) // This button adds the tournament to the list of selected ones
        {
            try
            {
                int maxTournaments = (int)upDownNumTournaments.Value; // Assigns a max value that is elected by the user in the upDown
                if (listAllTournaments.SelectedItem != null)
                {
                    if (lstSeasonTournaments.Items.Count >= maxTournaments) // Control for not to exceed the max
                    {
                        MessageBox.Show("You cannot add more than " + maxTournaments + " tournaments.", "Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    Tournament selectedTournament = (Tournament)listAllTournaments.SelectedItem;

                    if (!lstSeasonTournaments.Items.Contains(selectedTournament)) // If that tournament is not in the list, add it
                    {
                        lstSeasonTournaments.Items.Add(selectedTournament);
                    }
                    else
                    {
                        MessageBox.Show("This tournament is already selected.", "Duplicated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    listAllTournaments.ClearSelected();
                }
                else
                {
                    MessageBox.Show("Please, select one tournament to add.", "Without selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding tournament: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearTournament_Click(object sender, EventArgs e) // Button for clearing the tournament of the list of selected ones
        {
            lstSeasonTournaments.Items.Clear(); // Clears the list
            listAllTournaments.ClearSelected(); // Deselect from the other list
        }

        private void btnRemoveSeason_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstSeasons.SelectedItem == null) // If no season is selected
                {
                    MessageBox.Show("Select one season to remove.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int seasonId = Convert.ToInt32(lstSeasons.SelectedItem.ToString()); // Parse selected season ID

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to remove season: " + seasonId + "?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    Season season = new Season(seasonId);
                    season.DeleteSeasonData(); // Delete all associated data: matches, plays, editions

                    // Reload all seasons from DB to refresh the list
                    lstSeasons.Items.Clear();

                    List<Season> seasons = season.ReadAllSeasonYears();
                    foreach (Season s in seasons)
                    {
                        lstSeasons.Items.Add(s.IdSeason.ToString());
                    }

                    // Cleanup of the form and message of success
                    MessageBox.Show("Season removed successfully.");
                    upDownYear.Value = DateTime.Now.Year;
                    upDownNumTournaments.Value = 4;
                    lstSeasonTournaments.Items.Clear();
                    listAllTournaments.ClearSelected();
                    checkBoxRandom.Checked = false;
                    checkBoxChooseRandom.Checked = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error removing season: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShowRanking_Click(object sender, EventArgs e) // Button for generating the Ranking of the Season
        {
            if (lstSeasons.SelectedItem == null)
            {
                MessageBox.Show("Please select a season.");
                return;
            }

            int selectedSeasonId = Convert.ToInt32(lstSeasons.SelectedItem.ToString()); // It takes the id of the season to pass it to the form
            frmSeasonRanking rankingForm = new frmSeasonRanking(selectedSeasonId);
            rankingForm.ShowDialog(); // Displayment of the form
        }
    }
}



