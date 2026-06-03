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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        StudentDbContext db = new StudentDbContext();

        private void btn_list_Click(object sender, EventArgs e)
        {
            try
            {
                var students= db.Students
                    .Select(s => new
                    {
                        s.student_ıd,
                        s.student_name,
                        s.student_surname,
                        s.student_tc,
                        s.student_phone,
                        s.student_email
                    })
                    .ToList();

                dataGridView1.DataSource = students;

                dataGridView1.Columns["student_ıd"].HeaderText = "Öğrenci ID";
                dataGridView1.Columns["student_name"].HeaderText = "Öğrenci Adı";
                dataGridView1.Columns["student_surname"].HeaderText = "Öğrenci Soyadı";
                dataGridView1.Columns["student_tc"].HeaderText = "Öğrenci TC";
                dataGridView1.Columns["student_phone"].HeaderText = "Telefon Numarası";
                dataGridView1.Columns["student_email"].HeaderText = "Öğrenci E-mail";

                dataGridView1.Columns["student_ıd"].Visible = false;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            }
            catch (Exception ex)
            { 
                MessageBox.Show($"Hata={ex.Message}"); 
            }
        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            try
            {

                string tc = txt_tc.Text.Trim();

                
                if (tc.Length != 11)
                {
                    MessageBox.Show("TC 11 haneli olmalıdır. Lütfen kontrol ediniz.");
                    return;
                    
                }

                
                if (!tc.All(char.IsDigit))
                {
                    MessageBox.Show("TC Kimlik numarası sadece rakamlardan oluşmalıdır.");
                    return;
                }

                
                if (txt_phone.Text.Trim().Length != 11)
                {
                    MessageBox.Show("Telefon 11 haneli olmalıdır. Lütfen kontrol ediniz.");
                    return; 
                }

                    Student newStudent = new Student()
                    {
                        student_name = txt_isim.Text,
                        student_surname = txt_soyisim.Text,
                        student_tc = txt_tc.Text,
                        student_phone = txt_phone.Text,
                        student_email = txt_mail.Text
                    };
                    db.Students.Add(newStudent);
                    db.SaveChanges();

                    MessageBox.Show("Yeni öğrenci kaydı eklendi.");
                    btn_list.PerformClick();

                txt_isim.Text = string.Empty;
                txt_soyisim.Text = string.Empty;
                txt_tc.Text = string.Empty;
                txt_phone.Text = string.Empty;
                txt_mail.Text = string.Empty;


            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata={ex.Message}");
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
               txt_isim.Text= dataGridView1.Rows[e.RowIndex].Cells["student_name"].Value.ToString();
               txt_soyisim.Text = dataGridView1.Rows[e.RowIndex].Cells["student_surname"].Value.ToString();
               txt_tc.Text = dataGridView1.Rows[e.RowIndex].Cells["student_tc"].Value.ToString();
               txt_phone.Text = dataGridView1.Rows[e.RowIndex].Cells["student_phone"].Value.ToString();
               txt_mail.Text = dataGridView1.Rows[e.RowIndex].Cells["student_email"].Value.ToString();
            }
        }

        private void btn_güncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["student_ıd"].Value);
                    Student student = db.Students.Find(selectedId);
                    if (student != null) 
                    {
                        student.student_name = txt_isim.Text;
                        student.student_surname= txt_soyisim.Text;
                        student.student_tc= txt_tc.Text;
                        student.student_phone= txt_phone.Text;
                        student.student_email= txt_mail.Text;
                        db.SaveChanges();
                        MessageBox.Show("Bilgiler güncellendi.");
                        btn_list.PerformClick();


                        txt_isim.Text = string.Empty;
                        txt_soyisim.Text = string.Empty;
                        txt_tc.Text = string.Empty;
                        txt_phone.Text = string.Empty;
                        txt_mail.Text = string.Empty;

                    }
                }
                {

                }
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata={ex.Message}");
            }
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult sonuc = MessageBox.Show(
                     "Silmek istediğinize emin misiniz?",
                     "Silme Onayı",
                     MessageBoxButtons.YesNo,
                     MessageBoxIcon.Question);

                if (sonuc == DialogResult.Yes)
                {
                    if (dataGridView1.CurrentRow != null)

                    {
                        int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["student_ıd"].Value);
                        Student student = db.Students.Find(selectedId);
                        if (student != null)
                        {
                            db.Students.Remove(student);
                            db.SaveChanges();
                            MessageBox.Show("Öğrenci kaydı silindi.");
                            btn_list.PerformClick();
                        }
                    }

                }    

            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata={ex.Message}");
            }
        }

        private void btn_geri_Click(object sender, EventArgs e)
        {
             Form_AnaSayfa  ana = new Form_AnaSayfa();
               ana.Show();
               this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
