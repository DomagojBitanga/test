using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using test;

namespace test
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void txtPretraga_TextChanged(object sender, EventArgs e)
        {

        }

        private void Inm_Click(object sender, EventArgs e)
        {

        }

        private void btnPretrazi_Click(object sender, EventArgs e)
        {
            lstFilmovi.Items.Clear();
            string pojam = txtPretraga.Text;

            List<Film> rezultati;

            if (string.IsNullOrEmpty(pojam))
            {
                rezultati = Admin.LoadMovies(); // Ako je prazno, prikaži sve
            }
            else
            {
                rezultati = Admin.SearchByTitleOrDirector(pojam);
            }

            // Ispis u ListBox
            foreach (Film m in rezultati)
            {
                lstFilmovi.Items.Add(m);
            }

        }

        private void lstFilmovi_DoubleClick(object sender, EventArgs e)
        {
            if (lstFilmovi.SelectedItem != null)
            {
                Film m = (Film)lstFilmovi.SelectedItem;
                MessageBox.Show("Naziv: " + m.Naziv + "\nŽanr: " + m.Zanr + "\nTrajanje: " + m.Trajanje + " min");
            }
        }
    }
}


