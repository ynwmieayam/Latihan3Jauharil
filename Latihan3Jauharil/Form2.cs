using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Latihan3Jauharil
{
    public partial class Luas_persegi : Form
    {
        public Luas_persegi()
        {
            InitializeComponent();
        }

        private void label_hasil_Click(object sender, EventArgs e)
        {

        }

        private void b_hitung_Click(object sender, EventArgs e)
        {
            int sisi = int.Parse(tsisi.Text);
            int luaspersegi = sisi * sisi;

            label_hasil.Text = luaspersegi.ToString();
        }
    }
}
