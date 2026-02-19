using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace test
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtRedatelj_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnSpremi_Click(object sender, EventArgs e)
        {
            
            if (txtNaziv.Text == "" || txtRedatelj.Text == "" || cmbZanr.Text == "")
            {
                MessageBox.Show("Sva polja moraju biti popunjena!");
                return;
            }

            string naziv = txtNaziv.Text;
            string redatelj = txtRedatelj.Text;
            string godina = dtpGodina.Value.Year.ToString(); 
            string zanr = cmbZanr.Text;
            string trajanje = numTrajanje.Value.ToString();
            string pogledano = chkPogledano.Checked.ToString();

            string zapis = naziv + "|" + redatelj + "|" + godina + "|" + zanr + "|" + trajanje + "|" + pogledano;

            Admin.SaveMovie(zapis);

            MessageBox.Show("Film spremljen");
            this.Close();
        }
    }
}
