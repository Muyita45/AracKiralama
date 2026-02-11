using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AracKiralama
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnMusteriGiris_Click(object sender, EventArgs e)
        {
            MusteriGirisForm musteriForm = new MusteriGirisForm();
            this.Hide();
            musteriForm.ShowDialog();
            this.Close();
        }

        private void btnYetkiliGiris_Click(object sender, EventArgs e)
        {
            YetkiliGirisForm yetkiliForm = new YetkiliGirisForm();
            this.Hide();
            yetkiliForm.ShowDialog();
            this.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
