using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kurs_otomasyonu
{
    public partial class Form_AnaSayfa : Form
    {
        public Form_AnaSayfa()
        {
            InitializeComponent();
        }

        private void Form_AnaSayfa_Load(object sender, EventArgs e)
        {
            lbl_tarih.Text = DateTime.Now.ToLongDateString();

            lbl_saat.Text = DateTime.Now.ToString("HH:mm");
        }

        private void btn_ogr_Click(object sender, EventArgs e)
        {
        
                Form1   ogrenciislemleri = new Form1();
                 ogrenciislemleri.Show();  
                this.Hide();         
            
        }

        private void btn_ogrkur_Click(object sender, EventArgs e)
        {
            Form_StudentCourse ogrencivekurs = new Form_StudentCourse();
            ogrencivekurs.Show();
            this.Hide();
        }

        private void btn_kur_Click(object sender, EventArgs e)
        {
            Form_Kurs kursislemleri = new Form_Kurs();
            kursislemleri.Show();
            this.Hide();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbl_tarih.Text = DateTime.Now.ToLongDateString();

            lbl_saat.Text = DateTime.Now.ToString("HH:mm");
        }
    }
}
