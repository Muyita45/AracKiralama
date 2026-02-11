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
    public partial class YetkiliGirisForm : Form
    {
        public YetkiliGirisForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string kullaniciadi = txtKullaniciAdi.Text;
            string sifre = txtSifre.Text;

            if (kullaniciadi == "admin" && sifre == "1907")
            {
                MessageBox.Show("Giriş Başarılı Yönetici Paneline Yönlendiriliyorsunuz ", "Bilgi");
                YetkiliPanelForm panel = new YetkiliPanelForm();
                this.Hide();
                panel.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Kullanıcı Adı vey Şifre yanlış ", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void YetkiliGirisForm_Load(object sender, EventArgs e)
        {

        }
    }
}
