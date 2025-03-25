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
    public partial class frmSeasons : Form
    {

        Tournament tour;
        public frmSeasons()
        {
            InitializeComponent();
        }

    

        private void frmSeasons_Load(object sender, EventArgs e)
        {
            tour = new Tournament();

           List<Tournament> list_tou=tour.ReadAllTournaments();
            foreach (Tournament t in list_tou)
            {
                listAllTournaments.Items.Add(t.TournamentName);
            }

        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void frmSeason_Load(object sender, EventArgs e)
        {

        }
    }
}
