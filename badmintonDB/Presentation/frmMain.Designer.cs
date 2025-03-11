using badmintonDB.Presentation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace practicaBD.Presentacion
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();

        }

        private void btnGestionarPaises_Click(object sender, EventArgs e)
        {
            frmCountries frm = new frmCountries();
            frm.Show();
        }

        private void gestionarJugadoras_Click(object sender, EventArgs e)
        {
            frmPlayers frm1 = new frmPlayers();
            frm1.Show();
        }


        private void FormHome_Load(object sender, EventArgs e)
        {

        }
    }
}