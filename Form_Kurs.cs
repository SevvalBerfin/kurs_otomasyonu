using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;

namespace kurs_otomasyonu
{
    public partial class Form_Kurs : Form
    {
        public Form_Kurs()
        {
            InitializeComponent();
        }
        StudentDbContext db = new StudentDbContext();
        private void btn_geri_Click(object sender, EventArgs e)
        {
            Form_AnaSayfa ana = new Form_AnaSayfa();
            ana.Show();
            this.Close();

          
        
        }

        private void btn_list_Click(object sender, EventArgs e)
        {
            try
            {


                var cours = db.Courses
               .Include(c => c.Department)
               .Select(c => new
               {
                   c.course_ıd,
                   c.course_name,
                   c.course_teacher,
                   c.course_price,
                   c.course_hour,
                   DepartmentName = c.Department.department_name
               })
               .ToList();

                dataGridView1.DataSource = cours;

                dataGridView1.Columns["course_ıd"].HeaderText = "Kurs ID";
                dataGridView1.Columns["course_name"].HeaderText = "Ders Adı";
                dataGridView1.Columns["course_teacher"].HeaderText = "Ders Hocası";
                dataGridView1.Columns["course_price"].HeaderText = "Fiyat";
                dataGridView1.Columns["course_hour"].HeaderText = " Kurs Süresi (saat)";
                dataGridView1.Columns["DepartmentName"].HeaderText = "Bölüm";

                dataGridView1.Columns["course_ıd"].Visible = false;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            }

            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            try
            {
                Course newcourse = new Course()
                {

                    course_name = txt_name.Text,
                    course_teacher = txt_hoca.Text,
                    course_price = decimal.Parse(txt_price.Text),
                    course_hour = int.Parse(txt_saat.Text),
                    department_ıd = (int)cmb_bolum.SelectedValue

                };

                db.Courses.Add(newcourse);
                db.SaveChanges();

                MessageBox.Show("Kurs başarıyla kaydedildi!");
                btn_list.PerformClick();
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata={ex.Message}");
            }
        }

        private void Form_Kurs_Load(object sender, EventArgs e)
        {
        

            try
            {
                
                var departments = db.Departments
                    .Where(d => d.department_ıd != null) 
                    .Select(d => new
                    {
                        d.department_ıd,
                        d.department_name
                    })
                    .ToList();

                
                cmb_bolum.DisplayMember = "department_name";  
                cmb_bolum.ValueMember = "department_ıd";      
                cmb_bolum.DataSource = departments;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bölümler yüklenirken hata: " + ex.Message);
            }
        }

        private void btn_güncelle_Click(object sender, EventArgs e)
        {
            try
            {

                if (dataGridView1.CurrentRow != null)
                {
                    int selectedCourseId = (int)dataGridView1.CurrentRow.Cells["course_ıd"].Value;
                    var course = db.Courses.Find(selectedCourseId);

                    if (course != null)
                    {
                       
                        course.course_name = txt_name.Text;
                        course.course_teacher = txt_hoca.Text;
                        course.course_price = decimal.Parse(txt_price.Text);
                        course.course_hour = int.Parse(txt_saat.Text);
                        course.department_ıd = (int)cmb_bolum.SelectedValue;

                        db.SaveChanges();
                        MessageBox.Show("Kurs başarıyla güncellendi!");
                        btn_list.PerformClick();

                        txt_name.Clear();
                        txt_hoca.Clear();
                        txt_price.Clear();
                        txt_saat.Clear();
                        cmb_bolum.SelectedIndex = -1;
                    }
                    else
                    {
                        MessageBox.Show("Lütfen bir kurs seçin!");
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
        
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txt_name.Text = dataGridView1.Rows[e.RowIndex].Cells["course_name"].Value.ToString();
                txt_hoca.Text = dataGridView1.Rows[e.RowIndex].Cells["course_teacher"].Value.ToString();
                txt_price.Text = dataGridView1.Rows[e.RowIndex].Cells["course_price"].Value.ToString();
                txt_saat.Text = dataGridView1.Rows[e.RowIndex].Cells["course_hour"].Value.ToString();

                string departmentName = dataGridView1.Rows[e.RowIndex].Cells["DepartmentName"].Value.ToString();
                cmb_bolum.SelectedValue = db.Departments
                    .Where(d => d.department_name == departmentName)
                    .Select(d => d.department_ıd)
                    .FirstOrDefault();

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
                        
                        int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["course_ıd"].Value);

                        
                        var recordToDelete = db.Courses.Find(selectedId);

                        if (recordToDelete != null)
                        {
                            
                            db.Courses.Remove(recordToDelete);
                            db.SaveChanges();

                            MessageBox.Show("Kayıt başarıyla silindi.");

                            
                            btn_list.PerformClick();
                        }
                        else
                        {
                            MessageBox.Show("Kayıt bulunamadı.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata = {ex.Message}");
            }

        }
    }
}

