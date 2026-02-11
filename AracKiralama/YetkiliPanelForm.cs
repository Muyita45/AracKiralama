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
    public partial class YetkiliPanelForm : Form
    {
        public YetkiliPanelForm()
        {
            InitializeComponent();
        }

        private void btnAracEkle_Click(object sender, EventArgs e)
        {
            AracEkleForm aracEkleForm = new AracEkleForm();
            aracEkleForm.ShowDialog();
        }

        private void btnAracSil_Click(object sender, EventArgs e)
        {
            AracSilForm silForm = new AracSilForm();
            silForm.ShowDialog();
        }

        private void btnAracListele_Click(object sender, EventArgs e)
        {
            AracListeForm listeForm = new AracListeForm();
            listeForm.ShowDialog();
        }

        private void btnMusteriListe_Click(object sender, EventArgs e)
        {
            MusteriListeForm musteriListeForm = new MusteriListeForm();
            musteriListeForm.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
