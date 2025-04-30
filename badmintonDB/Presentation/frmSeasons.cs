using badmintonDB.Domain;
using badmintonDB.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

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
                List<Tournament> list_tou = tour.ReadAllTournaments();

                listAllTournaments.DisplayMember = "TournamentName";
                lstSeasonTournaments.DisplayMember = "TournamentName";

                foreach (Tournament t in list_tou)
                {
                    listAllTournaments.Items.Add(t);
                }

                upDownYear.Minimum = 2000;
                upDownYear.Maximum = 2050;
                upDownYear.Value = DateTime.Now.Year;
                upDownNumTournaments.Minimum = 4;
                upDownNumTournaments.Maximum = 7;
                upDownNumTournaments.Value = 4;

                SeasonDAO dao = new SeasonDAO();
                List<int> seasons = dao.ReadAllSeasonYears();

                foreach (int year in seasons)
                {
                    lstSeasons.Items.Add(year.ToString());
                }

                lstSeasonTournaments.DisplayMember = "TournamentName";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading seasons: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (lstSeasons.SelectedItem == null)
                    return;

                int selectedYear = Convert.ToInt32(lstSeasons.SelectedItem.ToString());

                upDownYear.Value = selectedYear;

                lstSeasonTournaments.Items.Clear();

                Season season = new Season();
                List<Edition> allEditions = season.ReadEditionsByTournament();

                lstSeasonTournaments.DisplayMember = "TournamentName";


                foreach (Edition ed in allEditions)
                {
                    if (ed.SeasonEdition.IdSeason == selectedYear)
                    {

                        lstSeasonTournaments.Items.Add(ed.TournamentEdition);
                    }
                }

                upDownNumTournaments.Value = lstSeasonTournaments.Items.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading season details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            // Lógica para cambio de año
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int year;
                Season season;
                SeasonDAO dao;

                if (checkBoxRandom.Checked)
                {
                    Random rnd = new Random();

                    year = rnd.Next(2000, 2050);
                    if (lstSeasons.Items.Contains(year.ToString()))
                    {
                        MessageBox.Show("The season " + year + " exists. Try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int totalTournaments = listAllTournaments.Items.Count;
                    int numTournaments = rnd.Next(4, totalTournaments + 1);

                    if (numTournaments < 4)
                    {
                        MessageBox.Show("A season must have at least 4 tournaments.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // For verifying the list of tournaments has objects of type tournament
                    List<Tournament> allTournaments = listAllTournaments.Items.Cast<Tournament>().ToList();
                    List<Tournament> selectedTournamentsx = new List<Tournament>();

                    while (selectedTournamentsx.Count < numTournaments)
                    {
                        int index = rnd.Next(allTournaments.Count);
                        Tournament selectedTournament = allTournaments[index];
                        if (!selectedTournamentsx.Contains(selectedTournament))
                        {
                            selectedTournamentsx.Add(selectedTournament);
                        }
                    }

                    List<Player> playersx = new List<Player>(); // We obtain the list of players

                    season = new Season(year);
                    season.GenerateSeason(year, selectedTournamentsx);

                    lstSeasons.Items.Add(year.ToString());

                    upDownYear.Value = DateTime.Now.Year;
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
                    if (item.ToString() == year.ToString())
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

                // To manage the changes in the num of tournaments
                if ((int)lstSeasonTournaments.Items.Count != (int)upDownNumTournaments.Value)
                {
                    MessageBox.Show("The number of tournaments do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Verifying the list of selected tournaments has tournament type objects
                List<Tournament> selectedTournaments = lstSeasonTournaments.Items.Cast<Tournament>().ToList();
                List<Player> players = new List<Player>(); // Obtaining the list of players

                season = new Season(year);
                season.GenerateSeason(year, selectedTournaments);

                if (!lstSeasons.Items.Contains(year.ToString()))
                {
                    lstSeasons.Items.Add(year.ToString());
                }

                MessageBox.Show("Season generated successfully.");

                upDownYear.Value = DateTime.Now.Year;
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




        private void button1_Click_1(object sender, EventArgs e)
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

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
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


        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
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

                int selectedSeasonYear = Convert.ToInt32(lstSeasons.SelectedItem.ToString());
                Tournament selectedTournament = (Tournament)lstSeasonTournaments.SelectedItem;

                SeasonDAO dao = new SeasonDAO();
                List<Match> allMatches = dao.ReadAllMatches();

                foreach (var match in allMatches)
                {
                    if (match.seasonMatch.IdSeason == selectedSeasonYear &&
                        match.tournamentMatch.IdTournament == selectedTournament.IdTournament)
                    {
                        List<string[]> plays = DBBroker.GetInstance().Read("SELECT * FROM Plays WHERE idMatch = " + match.idMatch + ";");

                        if (plays.Count < 2) continue;

                        Player p1 = new Player(Convert.ToInt32(plays[0][0]));
                        Player p2 = new Player(Convert.ToInt32(plays[1][0]));
                        p1.ReadPlayerById(p1.IdPlayer);
                        p2.ReadPlayerById(p2.IdPlayer);

                        string set1 = $"{plays[0][2]}-{plays[1][2]}";
                        string set2 = $"{plays[0][3]}-{plays[1][3]}";
                        string result = $"[{p1.PlayerName} vs {p2.PlayerName}]  Sets: {set1}, {set2}";

                        if (!string.IsNullOrEmpty(plays[0][4]) && !string.IsNullOrEmpty(plays[1][4]))
                        {
                            string set3 = $"{plays[0][4]}-{plays[1][4]}";
                            result += $", {set3}";
                        }

                        string winnerName = (match.winner.IdPlayer == p1.IdPlayer) ? p1.PlayerName : p2.PlayerName;
                        result += $"  | Winner: {winnerName}";

                        switch (match.round)
                        {
                            case 'Q': Q.Items.Add(result); break;
                            case 'S': S.Items.Add(result); break;
                            case 'F':
                                F.Items.Add(result);
                                label5.Text = winnerName;
                                break;
                        }
                    }
                }

                if (label5.Text != "")
                {
                    label5.Text = " " + label5.Text;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error displaying matches: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                int maxTournaments = (int)upDownNumTournaments.Value;
                if (listAllTournaments.SelectedItem != null)
                {
                    if (lstSeasonTournaments.Items.Count >= maxTournaments)
                    {
                        MessageBox.Show("You cannot add more than " + maxTournaments + " tournaments.", "Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    Tournament selectedTournament = (Tournament)listAllTournaments.SelectedItem;

                    if (!lstSeasonTournaments.Items.Contains(selectedTournament))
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



        private void button5_Click(object sender, EventArgs e)
        {
            lstSeasonTournaments.Items.Clear();
            listAllTournaments.ClearSelected();
        }

        private void checkBoxRandom_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void button8_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstSeasons.SelectedItem == null)
                {
                    MessageBox.Show("Select one season to remove.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int seasonId = Convert.ToInt32(lstSeasons.SelectedItem.ToString());

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to remove season: " + seasonId + "?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    SeasonDAO dao = new SeasonDAO();

                    //first deleting plays
                    dao.DeletePlaysBySeason(seasonId);

                    // then deleting matches
                    dao.DeleteMatchesBySeason(seasonId);

                    // then deleting editions
                    dao.DeleteEditionsBySeason(seasonId);

                    lstSeasons.Items.Remove(lstSeasons.SelectedItem);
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



        private void button7_Click(object sender, EventArgs e)
        {
            if (lstSeasons.SelectedItem == null)
            {
                MessageBox.Show("Please select a season.");
                return;
            }

            int selectedSeasonId = Convert.ToInt32(lstSeasons.SelectedItem.ToString());
            frmSeasonRanking rankingForm = new frmSeasonRanking(selectedSeasonId);
            rankingForm.ShowDialog();
        }

        private void upDownNumTournaments_ValueChanged(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        private void S_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}



