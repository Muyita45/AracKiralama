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
    public partial class MusteriListeForm : Form
    {
        public MusteriListeForm()
        {
            InitializeComponent();
        }

        private void MusteriListeForm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Veritabani.MusteriListesi;
        }
    }
}
