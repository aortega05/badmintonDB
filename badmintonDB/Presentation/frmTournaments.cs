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
    public partial class frmTournaments : Form
    {
        Tournament tour;


        public frmTournaments()
        {
            InitializeComponent();
        }

        private void frmTournaments_Load(object sender, EventArgs e)
        {
            tour = new Tournament();
            List<Tournament> list_tour = tour.ReadAllTournaments();

            foreach (Tournament tAux in list_tour)
            {
                lstTournaments.Items.Add(tAux.TournamentName);
            }
        }



        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void InsertTournament_Click(object sender, EventArgs e)
        {
            tour = new Tournament(txtTourId.Text);
            tour.TournamentName = txtTourName.Text;
            tour.IdTournament = GenerateTournamentCode(); //Introducir a mano el ID del torneo
            try
            {
                if (tour.InsertTournament() == 1)
                {
                    lstTournaments.Items.Add(tour.TournamentName);
                    txtTourId.Text = "";
                    txtTourName.Text = "";
                }
                else
                {
                    MessageBox.Show("An error happened while inserting a torunament, please check", "Eror on INSERT", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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

            if (lstTournaments.SelectedItem == null)
            {
                MessageBox.Show("Please select a tournament to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            string selectedTournamentName = lstTournaments.SelectedItem.ToString();


            tour = new Tournament();
            tour.TournamentName = selectedTournamentName;
            try
            {
                tour.ReadTournamentByName(tour.TournamentName);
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


                        lstTournaments.Items.Clear();
                        List<Tournament> list_tour = tour.ReadAllTournaments();
                        foreach (Tournament tAux in list_tour)
                        {
                            lstTournaments.Items.Add(tAux.TournamentName);
                        }


                        txtTourId.Text = "";
                        txtTourName.Text = "";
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
            {

                txtTourId.Text = "";
                txtTourName.Text = "";


                tour = null;


                if (lstTournaments.SelectedItem != null)
                {
                    lstTournaments.ClearSelected();
                }

                UpdateTournament.Enabled = false;
                DeleteTournament.Enabled = false;
            }
        }

        private void UpdateTournament_Click(object sender, EventArgs e)
        {
            if (lstTournaments.SelectedItem == null)
            {
                MessageBox.Show("Please select a country to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (string.IsNullOrEmpty(txtTourId.Text) || string.IsNullOrEmpty(txtTourName.Text))
            {
                MessageBox.Show("Please fill in both the ID and Name fields.", "Empty Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            tour = new Tournament(txtTourId.Text);
            tour.TournamentName = txtTourName.Text;


            DialogResult result = MessageBox.Show(
                "Are you sure you want to update the tournament: " + lstTournaments.SelectedItem.ToString() + "?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {

                    int rowsAffected = tour.UpdateTournament();
                    if (rowsAffected == 1)
                    {
                        MessageBox.Show("Tournament updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


                        lstTournaments.Items.Clear();
                        List<Tournament> list_tour = tour.ReadAllTournaments();
                        foreach (Tournament tAux in list_tour)
                        {
                            lstTournaments.Items.Add(tAux.TournamentName);
                        }


                        txtTourId.Text = "";
                        txtTourName.Text = "";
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

        private void lstTournaments_SelectedIndexChanged(object sender, EventArgs e)
        {
            DeleteTournament.Enabled = true;
            if (lstTournaments.SelectedItem == null)
            {
                return;
            }

            UpdateTournament.Enabled = true;


            tour = new Tournament();
            tour.TournamentName = lstTournaments.SelectedItem.ToString();
            try
            {
                tour.ReadTournamentByName(tour.TournamentName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            txtTourId.Text = tour.IdTournament.ToString();
            txtTourName.Text = tour.TournamentName;
            txtTournamentCity.Text = tour.TournamentCity;
            txtTourCountry.Text = tour.TournamentCountry.countryName;
        }

        private void txtTourId_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTourName_TextChanged(object sender, EventArgs e)
        {
            DeleteTournament.Enabled = false;
        }

        private void txtTournamentCity_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtTourCountry_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Country c = new Country();
            List<Country> list_cou = c.ReadAllCountries();

            foreach (Country cAux in list_cou)
            {
                comboBox1.Items.Add(cAux.countryName);
            }
        }
    }
}
