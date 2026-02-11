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
    public partial class MusteriKayıtForm : Form
    {
        public MusteriKayıtForm()
        {
            InitializeComponent();
        }

        private void btnkayıt_Click(object sender, EventArgs e)
        {
            string ad = textBox1.Text;
            string soyad = textBox2.Text;
            string tc = textBox3.Text;
            string telno = textBox4.Text;
            string email = textBox5.Text;
            string sifre = textBox6.Text;
            string sifre2 = textBox7.Text;
            string ehliyet = cmbEhliyet.Text;

            if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad) ||
                string.IsNullOrWhiteSpace(tc) || string.IsNullOrWhiteSpace(sifre) ||
                string.IsNullOrWhiteSpace(telno) || string.IsNullOrWhiteSpace(ehliyet))
            {
                MessageBox.Show("Lütfen zorunlu alanları doldurunuz (Ad, Soyad, TC, Telefon Numarası, Şifre, Ehliyet Seçimi).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if ( sifre != sifre2)
            {
                MessageBox.Show("Şifre ve tekrar uyuşmuyor", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox6.Clear();
                textBox7.Clear();
                textBox6.Focus();
                return;
            }

            bool tcVar = Veritabani.MusteriListesi.Any(m => m.TC == tc);
            if (tcVar)
            {
                MessageBox.Show("Bu TC ile kayıtlı kullanıcı var", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Musteri yeni = new Musteri(ad, soyad, tc, telno, email, sifre, ehliyet);

            Veritabani.MusteriListesi.Add(yeni);
            MessageBox.Show("Başarıyla Kayıt Olundu", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void btngiris_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
