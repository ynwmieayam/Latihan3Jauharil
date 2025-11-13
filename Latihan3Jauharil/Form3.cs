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
    public partial class Persegi_Panjang_Form : Form
    {
        public Persegi_Panjang_Form()
        {
            InitializeComponent();
        }

        private void textBox_panjang_TextChanged(object sender, EventArgs e)
        {

        }

        private void button_hitung_Click(object sender, EventArgs e)
        {
            int panjang = int.Parse(textBox_panjang.Text);
            int lebar = int.Parse(textBox_lebar.Text);
            int luaspersegipanjang = panjang * lebar;
            label_hasil.Text =luaspersegipanjang.ToString();
        }
    }
}
