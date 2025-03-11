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
    public partial class frmPlayers : Form
    {

        Player pla;

        public frmPlayers()
        {
            InitializeComponent();
        }

        private void frmPlayers_Load(object sender, EventArgs e)
        {
            pla = new Player();
            List<Player> list_pla = pla.ReadAllPlayers();

            foreach (Player pAux in list_pla)
            {
                lstPlayers.Items.Add(pAux.PlayerName);
            }

        }

        private void lstPlayers_SelectedIndexChanged(object sender, EventArgs e)
        {
            deleteCountry.Enabled = true;
            if (lstPlayers.SelectedItem == null)
            {
                return;
            }

            updateCountry.Enabled = true;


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
            txtCouId.Text = pla.IdPlayer;
            txtCouName.Text = pla.PlayerName;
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
            pla = new Player(txtCouId.Text);
            pla.PlayerName = txtCouName.Text;
            pla.GenerateCountryCode(); //Aqui hay que modificarlo para que lo escribamos nosotros manualmente
            try
            {
                if (pla.InsertPlayer() == 1)
                {
                    lstPlayers.Items.Add(pla.PlayerName);
                    txtCouId.Text = "";
                    txtCouName.Text = "";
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
                "Are you sure you want to delete the player: " + selectedPlayerName + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {

                    int rowsAffected = pla.DeletePlayer();
                    if (rowsAffected == 1)
                    {
                        MessageBox.Show("Player deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


                        lstPlayers.Items.Clear();
                        List<Player> list_pla = pla.ReadAllPlayers();
                        foreach (Player pAux in list_pla)
                        {
                            lstPlayers.Items.Add(pAux.PlayerName);
                        }


                        txtCouId.Text = "";
                        txtCouName.Text = "";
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
        }

        private void ClearPlayer_Click(object sender, EventArgs e)
        {
            txtCouId.Text = "";
            txtCouName.Text = "";


            pla = null;


            if (lstPlayers.SelectedItem != null)
            {
                lstPlayers.ClearSelected();
            }

            UpdatePlayer.Enabled = false;
            DeletePlayer.Enabled = false;
        }

        private void UpdatePlayer_Click(object sender, EventArgs e)
        {
            if (lstPlayers.SelectedItem == null)
            {
                MessageBox.Show("Please select a country to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (string.IsNullOrEmpty(txtCouId.Text) || string.IsNullOrEmpty(txtCouName.Text))
            {
                MessageBox.Show("Please fill in both the ID and Name fields.", "Empty Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            pla = new Player(txtCouId.Text);
            pla.PlayerName = txtCouName.Text;


            DialogResult result = MessageBox.Show(
                "Are you sure you want to update the player: " + lstPlayers.SelectedItem.ToString() + "?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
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


                        txtCouId.Text = "";
                        txtCouName.Text = "";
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
            Country c = new Country();
            List<Country> list_cou = c.ReadAllCountries();

            foreach(Country cAux in list_cou)
            {
                comboBox1.Items.Add(cAux.countryName);
            }
        }
    }
}
