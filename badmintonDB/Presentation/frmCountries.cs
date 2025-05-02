using System.Windows.Forms;
using badmintonDB.Domain;

namespace badmintonDB.Presentation
{
    public partial class frmCountries : Form
    {
        Country cou;

        public frmCountries()
        {
            InitializeComponent();
        }

        private void frmCountries_Load(object sender, EventArgs e)
        {
            deleteCountry.Enabled = false;
            cou = new Country();
            List<Country> list_cou;

            try
            {
                list_cou = cou.ReadAllCountries(); // Load all countries from DB
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            foreach (Country cAux in list_cou)
            {
                lstCountries.Items.Add(cAux.countryName); // Populate list with country names
            }
        }

        private void lstCountries_SelectedIndexChanged(object sender, EventArgs e)
        {
            deleteCountry.Enabled = true;
            updateCountry.Enabled = true;

            if (lstCountries.SelectedItem == null)
            {
                return;
            }

            cou = new Country();
            cou.countryName = lstCountries.SelectedItem.ToString(); // Load selected country by name
            try
            {
                cou.ReadCountryByName(); // Fills in ID based on name
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            txtCouId.Text = cou.idCountry;
            txtCouName.Text = cou.countryName;
        }

        private void deleteCountry_Click(object sender, EventArgs e)
        {
            if (lstCountries.SelectedItem == null)
            {
                MessageBox.Show("Please select a country to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedCountryName = lstCountries.SelectedItem.ToString();

            cou = new Country();
            cou.countryName = selectedCountryName;
            try
            {
                cou.ReadCountryByName(); // Retrieve country ID from name before deletion
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete the country: " + selectedCountryName + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int rowsAffected = cou.DeleteCountry(); // Delete from DB
                    if (rowsAffected == 1)
                    {
                        MessageBox.Show("Country deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        lstCountries.Items.Clear(); // Refresh list
                        List<Country> list_cou = cou.ReadAllCountries();
                        foreach (Country cAux in list_cou)
                        {
                            lstCountries.Items.Add(cAux.countryName);
                        }

                        txtCouId.Text = "";
                        txtCouName.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete the country. No rows affected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void insertCountry_Click(object sender, EventArgs e)
        {
            cou = new Country(txtCouId.Text);
            cou.countryName = txtCouName.Text;

            try
            {
                cou.GenerateCountryCode(); // Generate unique code
                if (cou.InsertCountry() == 1)
                {
                    lstCountries.Items.Add(cou.countryName); // Add to list if successful
                    txtCouId.Text = "";
                    txtCouName.Text = "";
                }
                else
                {
                    MessageBox.Show("An error happened while inserting a country, please check", "Error on INSERT", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid Country Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void updateCountry_Click(object sender, EventArgs e)
        {
            if (lstCountries.SelectedItem == null)
            {
                MessageBox.Show("Please select a country to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtCouId.Text) || string.IsNullOrEmpty(txtCouName.Text))
            {
                MessageBox.Show("Please fill in both the ID and Name fields.", "Empty Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            cou = new Country(txtCouId.Text);
            cou.countryName = txtCouName.Text;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to update the country: " + lstCountries.SelectedItem.ToString() + "?",
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int rowsAffected = cou.UpdateCountry(); // Update in DB
                    if (rowsAffected == 1)
                    {
                        MessageBox.Show("Country updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        lstCountries.Items.Clear(); // Reload updated list
                        List<Country> list_cou = cou.ReadAllCountries();
                        foreach (Country cAux in list_cou)
                        {
                            lstCountries.Items.Add(cAux.countryName);
                        }

                        txtCouId.Text = "";
                        txtCouName.Text = "";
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

        private void clearCountry_Click(object sender, EventArgs e)
        {
            txtCouId.Text = "";
            txtCouName.Text = "";

            cou = null;

            if (lstCountries.SelectedItem != null)
            {
                lstCountries.ClearSelected(); // Deselect any selected item
            }

            updateCountry.Enabled = false;
            deleteCountry.Enabled = false;
        }

        private void txtCouName_Click(object sender, EventArgs e)
        {
            deleteCountry.Enabled = false;
        }

        private void txtCouName_TextChanged(object sender, EventArgs e)
        {
         
        }

        private void txtCouId_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
