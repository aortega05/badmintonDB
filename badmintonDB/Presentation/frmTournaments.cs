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
        Country cou;

        public frmTournaments()
        {
            InitializeComponent();
        }

        private void frmTournaments_Load(object sender, EventArgs e)
        {
            tour = new Tournament();
            cou = new Country();
            List<Tournament> list_tour;
            List<Country> list_cou;
            try {
                list_tour = tour.ReadAllTournaments();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }


            foreach (Tournament tAux in list_tour)
            {
                lstTournaments.Items.Add(tAux.TournamentName);
            }

            try
            {
                list_cou = cou.ReadAllCountries();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            foreach (Country cAux in list_cou)
            {
                cbxTourCountry.Items.Add(cAux);
            }

            cbxTourCountry.DisplayMember = "countryName";

            deleteTournament.Enabled = false;
            updateTournament.Enabled = false;
            label3.Text = "";




        }

        private void lstTournaments_SelectedIndexChanged(object sender, EventArgs e)
        {

            deleteTournament.Enabled = true;
            updateTournament.Enabled = true;

            if (lstTournaments.SelectedItem == null)
            {
                return;
            }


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

            
            txtTourName.Text = tour.TournamentName;
            txtTourCity.Text = tour.TournamentCity;
            cbxTourCountry.Text = tour.TournamentCountry.countryName;


            lstEditions.Items.Clear();
            label3.Text = "";

            Season season = new Season(); 
            List<Edition> editions;

            try
            {
                editions = season.ReadEditionsByTournament(tour); 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            foreach (Edition ed in editions)
            {
               
                    lstEditions.Items.Add(ed.SeasonEdition.IdSeason.ToString()); 
                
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
            if (string.IsNullOrEmpty(txtTourName.Text) || string.IsNullOrEmpty(txtTourCity.Text) || cbxTourCountry.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all fields before inserting a tournament.", "Empty Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }



            tour = new Tournament();
            tour.TournamentName = txtTourName.Text;
            tour.TournamentCity = txtTourCity.Text;
            tour.TournamentCountry = (Country)cbxTourCountry.SelectedItem;


            try
            {
                if (tour.InsertTournament() == 1)
                {
                    lstTournaments.Items.Add(tour.TournamentName);

                    txtTourName.Text = "";
                    txtTourCity.Text = "";
                    cbxTourCountry.SelectedItem = null;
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
            {


                txtTourName.Text = "";
                txtTourCity.Text = "";
                cbxTourCountry.SelectedIndex = -1;


                tour = null;


                if (lstTournaments.SelectedItem != null)
                {
                    lstTournaments.ClearSelected();
                }

                updateTournament.Enabled = false;
                deleteTournament.Enabled = false;
                lstEditions.Items.Clear();
            }
        }

        private void UpdateTournament_Click(object sender, EventArgs e)
        {


            if (string.IsNullOrEmpty(txtTourName.Text) || string.IsNullOrEmpty(txtTourCity.Text) || cbxTourCountry.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all fields before updating a tournament.", "Empty Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            string selectedTourName = lstTournaments.SelectedItem.ToString();


            tour = new Tournament();
            tour.TournamentName = selectedTourName;

            try
            {
                tour.ReadTournamentByName(tour.TournamentName);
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

                tour.TournamentName = txtTourName.Text;
                tour.TournamentCity = txtTourCity.Text;
                tour.TournamentCountry = (Country)cbxTourCountry.SelectedItem;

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




                        txtTourName.Text = "";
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


        private void txtTourId_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTourName_TextChanged(object sender, EventArgs e)
        {


        }

        private void txtTournamentCity_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtTourCountry_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxTourCountry.Items.Count > 0)
            {
                return; 
            }

            Country c = new Country();
            List<Country> list_cou;

            try
            {
                list_cou = c.ReadAllCountries();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            foreach (Country cAux in list_cou)
            {
                cbxTourCountry.Items.Add(cAux);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Editions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstEditions.SelectedItem == null || lstTournaments.SelectedItem == null)
                return;

            
            Season selectedSeasonObj = new Season();
            selectedSeasonObj.IdSeason = Convert.ToInt32(lstEditions.SelectedItem.ToString());

            Tournament selectedTournament = new Tournament();
            selectedTournament.TournamentName = lstTournaments.SelectedItem.ToString();

            try
            {
                selectedTournament.ReadTournamentByName(selectedTournament.TournamentName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            
            Player winner;
            try
            {
                winner = selectedSeasonObj.GetFinalWinnerOptimized(selectedTournament);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            
            if (winner != null)
            {
                label3.Text = " " + winner.PlayerName;
            }
            else
            {
                label3.Text = "No final found.";
            }
        }



        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (lstTournaments.SelectedItem == null || lstEditions.SelectedItem == null)
            {
                MessageBox.Show("Select a tournament and an edition.");
                return;
            }

            int selectedSeasonId = Convert.ToInt32(lstEditions.SelectedItem.ToString());

            Tournament selectedTournament = new Tournament();
            selectedTournament.TournamentName = lstTournaments.SelectedItem.ToString();
            try
            {
                selectedTournament.ReadTournamentByName(selectedTournament.TournamentName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
           

            frmEditionMatches frm = new frmEditionMatches(selectedSeasonId, selectedTournament.IdTournament);
            frm.ShowDialog();
        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }
    }
}
