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
    public partial class KiralamaForm : Form
    {
        public Arac GelenArac { get; set; }

        public KiralamaForm()
        {
            InitializeComponent();
        }

        private void KiralamaForm_Load(object sender, EventArgs e)
        {
            txtTC.Text = Veritabani.AktifMusteriTC;
            txtPlaka.Text = GelenArac.Plaka;
            txtMarka.Text = GelenArac.Marka;
            txtModel.Text = GelenArac.Model;
            txtUcret.Text = GelenArac.GunlukUcret.ToString();
        }

        private void btnKirala_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGun.Text))
            {
                MessageBox.Show("Lütfen gün sayısını giriniz!", "Uyarı");
                return;
            }

            if (!int.TryParse(txtGun.Text, out int gun) || gun <= 0)
            {
                MessageBox.Show("Geçerli bir gün sayısı giriniz (En az 1).", "Hata");
                return;
            }
            Musteri aktifMusteri = Veritabani.MusteriListesi.FirstOrDefault(m => m.TC == Veritabani.AktifMusteriTC);

            if (aktifMusteri == null)
            {
                MessageBox.Show("Aktif müşteri bulunamadı! Lütfen tekrar giriş yapın.", "Hata");
                return;
            }
            if (!GelenArac.EhliyetUygunMu(aktifMusteri.EhliyetSinifi))
            {
                MessageBox.Show($"DİKKAT! Ehliyetiniz bu aracı kullanmak için yetersiz.\n\n" +
                                $"Sizin Ehliyetiniz: {aktifMusteri.EhliyetSinifi}\n" +
                                $"Bu araç türü ({GelenArac.AracTuru}) için gereken ehliyetler farklıdır.",
                                "Ehliyet Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbOdemeTuru.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir ödeme yöntemi seçiniz (Kredi Kartı / Nakit)!", "Uyarı");
                return;
            }

            double toplamUcret = GelenArac.FiyatHesapla(gun);

            IOdemeSistemi odemeAraci = null;

            if (cmbOdemeTuru.Text == "Kredi Kartı")
            {
                odemeAraci = new KrediKarti();
            }
            else if (cmbOdemeTuru.Text == "Nakit")
            {
                odemeAraci = new NakitOdeme();
            }

            odemeAraci.Ode(toplamUcret);

            Kiralanan yeniKiralama = new Kiralanan()
            {
                Plaka = GelenArac.Plaka,
                MusteriTc = aktifMusteri.TC,
                GunSayisi = gun,
                Ucret = toplamUcret
            };

            Veritabani.Kiralanalar.Add(yeniKiralama);
            GelenArac.Kirala();

            MessageBox.Show($"Kiralama Başarılı!\n" +
                            $"------------------------------\n" +
                            $"Araç: {GelenArac.AracTuru}\n" +
                            $"Gün: {gun}\n" +
                            $"Toplam Tutar: {toplamUcret:C2}\n" +
                            $"Ödeme Yöntemi: {cmbOdemeTuru.Text}",
                            "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}