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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void B_delete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void b_persegi_Click(object sender, EventArgs e)
        {
            Luas_persegi Persegi=new Luas_persegi();
            Persegi.ShowDialog();
            this.Hide();
        }

        private void b_persegi_panjang_Click(object sender, EventArgs e)
        {
            Persegi_Panjang_Form PersegiP = new Persegi_Panjang_Form();
            PersegiP.ShowDialog();
            this.Hide();
        }
    }
}
