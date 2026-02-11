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
    public partial class AracSilForm : Form
    {
        public AracSilForm()
        {
            InitializeComponent();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int seciliIndex = dataGridView1.SelectedRows[0].Index;

                if (seciliIndex >= 0 && seciliIndex < Veritabani.AracListesi.Count)
                {
                    Veritabani.AracListesi.RemoveAt(seciliIndex);
                    MessageBox.Show("Araç başarıyla silindi!", "Bilgi");

                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = Veritabani.AracListesi;
                }
            }
            else
            {
                MessageBox.Show("Lütfen silinecek bir araç seçiniz!", "Uyarı");
            }
        }

        private void AracSilForm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Veritabani.AracListesi;
            dataGridView1.Columns["FotografYolu"].Visible = false;

            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
