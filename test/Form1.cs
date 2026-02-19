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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Open Form2 when the "Unos" button is clicked
            Form2 formaUnos = new Form2();
            formaUnos.ShowDialog();
        }

        private void btnPrikaz_Click(object sender, EventArgs e)
        {
            // Open Form3 to display movies
            Form3 prikaz = new Form3();
            prikaz.ShowDialog();
        }

        private void btnStatistika_Click(object sender, EventArgs e)
        {
            // Open Form4 to show statistics
            Form4 stats = new Form4();
            stats.ShowDialog();
        }
    }
}
