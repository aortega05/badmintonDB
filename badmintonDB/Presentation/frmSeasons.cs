using badmintonDB.Domain;
using System;
using System.Collections.Generic;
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
            upDownYear.Minimum = 0;
            upDownYear.Maximum = 9999;
            upDownYear.Value = DateTime.Now.Year;
            // cabios en el formulario
            tour = new Tournament();
            List<Tournament> list_tou = tour.ReadAllTournaments();

            foreach (Tournament t in list_tou)
            {
                listAllTournaments.Items.Add(t.TournamentName);
            }

            // 🔹 Cargar años de seasons ya existentes
            SeasonDAO dao = new SeasonDAO();
            List<int> seasons = dao.ReadAllSeasonYears();

            foreach (int year in seasons)
            {
                lstSeasons.Items.Add(year.ToString());
            }
        }


        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (lstSeasons.SelectedItem == null)
                return;

            int selectedYear = Convert.ToInt32(lstSeasons.SelectedItem.ToString());


            upDownYear.Value = selectedYear;


            lstSeasonTournaments.Items.Clear();


            SeasonDAO dao = new SeasonDAO();
            List<Edition> allEditions = dao.ReadAllEdition();


            foreach (Edition ed in allEditions)
            {
                if (ed.SeasonEdition.IdSeason == selectedYear)
                {
                    lstSeasonTournaments.Items.Add(ed.TournamentEdition.TournamentName);
                }
            }


            upDownNumTournaments.Value = lstSeasonTournaments.Items.Count;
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
                int numTournaments = rnd.Next(2, totalTournaments + 1);


                var allTournaments = listAllTournaments.Items.Cast<string>().ToList();
                var selectedTournaments = allTournaments.OrderBy(x => rnd.Next()).Take(numTournaments).ToList();


                season = new Season(year);

                for (int i = 0; i < selectedTournaments.Count; i++)
                {
                    Tournament t = new Tournament();
                    t.TournamentName = selectedTournaments[i];
                    t.ReadTournamentByName(t.TournamentName);

                    Edition ed = new Edition(season, t, i + 1);
                    season.AddEdition(ed);
                }


                dao = new SeasonDAO();
                foreach (Edition ed in season.Editions)
                {
                    dao.InsertEdition(ed);
                }

                lstSeasons.Items.Add(year.ToString());

                upDownYear.Value = 2000;
                upDownNumTournaments.Value = 0;
                lstSeasonTournaments.Items.Clear();
                listAllTournaments.ClearSelected();


                MessageBox.Show("Season generated succesfully.");
                return;
            }





            year = (int)upDownYear.Value;

            foreach (var item in lstSeasons.Items)
            {
                if (item.ToString() == year.ToString())
                {
                    MessageBox.Show("The season " + year + "exists yet.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (lstSeasonTournaments.Items.Count <= 3)
            {
                MessageBox.Show("Add at least 4 tournaments to the season.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            season = new Season(year);


            for (int i = 0; i < lstSeasonTournaments.Items.Count; i++)
            {
                string tournamentName = lstSeasonTournaments.Items[i].ToString();

                Tournament t = new Tournament();
                t.TournamentName = tournamentName;
                t.ReadTournamentByName(t.TournamentName);

                Edition ed = new Edition(season, t, i + 1);
                season.AddEdition(ed);
            }


            dao = new SeasonDAO();
            foreach (Edition ed in season.Editions)
            {
                dao.InsertEdition(ed);
            }


            if (!lstSeasons.Items.Contains(year.ToString()))
            {
                lstSeasons.Items.Add(year.ToString());
            }

            MessageBox.Show("Sesion generated succesfully.");

            upDownYear.Value = 2000;
            upDownNumTournaments.Value = 0;
            lstSeasonTournaments.Items.Clear();
            listAllTournaments.ClearSelected();


        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            upDownYear.Value = 2000;
            upDownNumTournaments.Value = 0;
            lstSeasonTournaments.Items.Clear();
            listAllTournaments.ClearSelected();
            checkBoxRandom.Checked = false;
            checkBoxChooseRandom.Checked = false;
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxChooseRandom.Checked)
            {
                lstSeasonTournaments.Items.Clear();

                int numToSelect = (int)upDownNumTournaments.Value;
                int totalAvailable = listAllTournaments.Items.Count;

                if (numToSelect < 4 || numToSelect > totalAvailable)
                {
                    MessageBox.Show("Select a number of tournaments between 4 and the number of tournaments available", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    checkBoxChooseRandom.Checked = false;
                    return;
                }


                List<string> allTournaments = new List<string>();
                foreach (var item in listAllTournaments.Items)
                {
                    allTournaments.Add(item.ToString());
                }


                Random rnd = new Random();
                var selected = allTournaments.OrderBy(x => rnd.Next()).Take(numToSelect);

                foreach (var t in selected)
                {
                    lstSeasonTournaments.Items.Add(t);
                }


                checkBoxChooseRandom.Checked = false;
            }
            listAllTournaments.ClearSelected();
        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void listBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (listAllTournaments.SelectedItem != null)
            {

                string selectedTournament = listAllTournaments.SelectedItem.ToString();

                if (!lstSeasonTournaments.Items.Contains(selectedTournament))
                {
                    lstSeasonTournaments.Items.Add(selectedTournament);
                }
                else
                {
                    MessageBox.Show("This tournament has been selected yet", "Duplicated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                listAllTournaments.ClearSelected();

            }
            else
            {
                MessageBox.Show("Please, select one tournament to add.", "Whithout selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            if (lstSeasons.SelectedItem == null)
            {
                MessageBox.Show("Select one season to remove.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int seasonId = Convert.ToInt32(lstSeasons.SelectedItem.ToString());

            DialogResult result = MessageBox.Show(
                $"Are you sure to remove this season: {seasonId}?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                SeasonDAO dao = new SeasonDAO();
                int rows = dao.DeleteEditionsBySeason(seasonId);

                lstSeasons.Items.Remove(lstSeasons.SelectedItem);
                
                MessageBox.Show("Season remove succesfully.");

                upDownYear.Value = 2000;
                upDownNumTournaments.Value = 0;
                lstSeasonTournaments.Items.Clear();
                listAllTournaments.ClearSelected();
                checkBoxRandom.Checked = false;
                checkBoxChooseRandom.Checked = false;
            }
        }
    }
}
