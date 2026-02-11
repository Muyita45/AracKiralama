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
    public partial class MusteriAracAramaForm : Form
    {
        private List<Arac> sonucListesi = new List<Arac>();
        private int index = 0;

        public MusteriAracAramaForm()
        {
            InitializeComponent();
        }

        private void MusteriAracAramaForm_Load(object sender, EventArgs e)
        {
            TumMusaitAraclariGetir();
        }
        private void TumMusaitAraclariGetir()
        {
            sonucListesi = Veritabani.AracListesi.Where(x => x.MusaitMi == true).ToList();

            if (sonucListesi.Count > 0 )
            {
                index = 0;
                AracGoster(index);
            }
            else
            {
                Temizle();
                MessageBox.Show("Şuan Kiralanabilir Araç Yok", "Bilgi");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string arananKelime = txtAranacak.Text.Trim();

            double minFiyat = 0;
            double maxFiyat = double.MaxValue;
            
            if (!string.IsNullOrEmpty(txtMinFiyat.Text))
            {
                double.TryParse(txtMinFiyat.Text, out minFiyat);
            }
            if (!string.IsNullOrEmpty(txtMaxFiyat.Text))
            {
                double.TryParse(txtMaxFiyat.Text, out maxFiyat);
            }
            sonucListesi = Veritabani.AracListesi.Where(arac => 
                arac.MusaitMi == true && 
                (arac.Marka.ToLower().Contains(arananKelime) || 
                arac.Model.ToLower().Contains(arananKelime) || 
                arac.Renk.ToLower().Contains(arananKelime)) && 
                (arac.GunlukUcret >= minFiyat && arac.GunlukUcret <= maxFiyat)).ToList();

            if (sonucListesi.Count > 0 )
            {
                index = 0;
                AracGoster(0);
            }
            else
            {
                Temizle();
                MessageBox.Show("Aradığınız Kritelere Sahip Araç Bulunamadı", "Bilgi");
            }
        }
        private void AracGoster(int i)
        {
            if (i < 0 || i >= sonucListesi.Count) { return; }
            textBox1.Text = sonucListesi[i].Plaka;
            textBox2.Text = sonucListesi[i].Marka;
            textBox3.Text = sonucListesi[i].Model;
            textBox4.Text = sonucListesi[i].Renk;
            textBox5.Text = sonucListesi[i].GunlukUcret.ToString("C2");
            pictureBox1.ImageLocation = sonucListesi[i].FotografYolu;
        }

        private void Temizle()
        {
            textBox1.Clear(); textBox2.Clear(); textBox3.Clear(); textBox4.Clear(); textBox5.Clear();
            pictureBox1.Image = null;
        }

        private void btnSonra_Click(object sender, EventArgs e)
        {
            if (index + 1 < sonucListesi.Count)
            {
                index++;
                AracGoster(index);
            }
            else
            {
                MessageBox.Show("Listenin sonuna geldiniz.", "Bilgi");
            }
        }

        private void btnOnce_Click(object sender, EventArgs e)
        {
            if (index - 1  >= 0 )
            {
                index--;
                AracGoster(index);
            }
            else
            {
                MessageBox.Show("Listenin başındasınız.", "Bilgi");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (sonucListesi == null || sonucListesi.Count == 0)
            {
                MessageBox.Show("Kiralanacaj araç seçilmedi","Hata",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Arac secilenarac = sonucListesi[index];
            KiralamaForm Frm = new KiralamaForm();
            Frm.GelenArac = secilenarac;
            this.Hide();
            Frm.ShowDialog();
            this.Show();
            TumMusaitAraclariGetir();
        }

        private void button1_Click(object sender, EventArgs e)
        { 
            Form1 form = new Form1();
            this.Hide();
            form.ShowDialog();
            this.Close();
        }
    }
}
