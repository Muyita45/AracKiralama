using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AracKiralama
{
    public partial class MusteriGirisForm : Form
    {
        public MusteriGirisForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text;
            string sifre = txtSifre.Text;

            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("Lütfen Kullanıcı Adı ve Şifre Giriniz","Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Musteri bulunan = Veritabani.MusteriListesi.FirstOrDefault(m => m.TC == kullaniciAdi && m.SifreDogruMu(sifre));
            if (bulunan != null)
            {
                Veritabani.AktifMusteriTC = bulunan.TC;
                MusteriAracAramaForm panel = new MusteriAracAramaForm();
                this.Hide();
                panel.ShowDialog();
                this.Close();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            MusteriKayıtForm panel = new MusteriKayıtForm();
            this.Hide();
            panel.ShowDialog();
            this.Show();
        }
    }
}
