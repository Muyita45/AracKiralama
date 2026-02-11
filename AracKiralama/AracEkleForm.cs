using System;
using System.Windows.Forms;

namespace AracKiralama
{
    public partial class AracEkleForm : Form
    {
        public AracEkleForm()
        {
            InitializeComponent();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (cmbAracTuru.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen araç türünü (Otomobil/Motosiklet) seçiniz!", "Uyarı");
                return;
            }
            if (double.TryParse(txtUcret.Text, out double ucret))
            {
                string plaka = txtPlaka.Text;
                string marka = txtMarka.Text;
                string model = txtModel.Text;
                string renk = txtRenk.Text;
                bool musait = chkMusait.Checked;
                string foto = txtFotoPath.Text;

                Arac yeniArac = null;

                if (cmbAracTuru.Text == "Otomobil")
                {
                    yeniArac = new Otomobil(plaka, marka, model, renk, ucret, musait, foto);
                }

                else if (cmbAracTuru.Text == "Motosiklet")
                {
                    yeniArac = new Motosiklet(plaka, marka, model, renk, ucret, musait, foto);
                }

                Veritabani.AracListesi.Add(yeniArac);

                MessageBox.Show($"{cmbAracTuru.Text} başarıyla eklendi!", "Bilgi");

                txtMarka.Clear(); txtModel.Clear(); txtPlaka.Clear();
                txtRenk.Clear(); txtUcret.Clear(); txtFotoPath.Clear();
                cmbAracTuru.SelectedIndex = -1;
                pictureBox1.ImageLocation = null;
            }
            else
            {
                MessageBox.Show("Günlük Ücret için geçerli bir sayı giriniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void btnFoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtFotoPath.Text = ofd.FileName;
                pictureBox1.ImageLocation = ofd.FileName;
            }
        }
    }
}
