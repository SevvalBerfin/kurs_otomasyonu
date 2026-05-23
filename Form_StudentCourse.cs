using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Data.Entity;



namespace kurs_otomasyonu
{
    public partial class Form_StudentCourse : Form
    {
        public Form_StudentCourse()
        {
            InitializeComponent();
        }
        StudentDbContext db = new StudentDbContext();
        private void btn_list_Click(object sender, EventArgs e)
        {
            try
            {
                var list = db.StudentCourses
                .Include(sc => sc.Student)
                .Include(sc => sc.Course.Department)
                .Select(sc => new
                {
                    sc . stucou_ıd,
                    ÖğrenciAdı = sc.Student.student_name,
                    ÖğrenciSoyadı = sc.Student.student_surname,
                    KursAdı = sc.Course.course_name,
                    KursHocası = sc.Course.course_teacher,
                    KursFiyatı = sc.Course.course_price,
                    AylıkKursSaati = sc.Course.course_hour,
                    Alan=sc.Course.Department.department_name



                })
                .ToList();
                dataGridView1.DataSource = list;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.Columns["stucou_ıd"].Visible = false;

            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata={ex.Message}");
            }
        }

        private void btn_geri_Click(object sender, EventArgs e)
        {
            Form_AnaSayfa ana = new Form_AnaSayfa();
            ana.Show();
            this.Close();
        }

        private void Form_StudentCourse_Load(object sender, EventArgs e)
        {
            try
            {
                cmb_ogr.DataSource = db.Students
                .OrderBy (s=> s.student_name )
                .Select(s => new
                {  s.student_ıd,
                  FullName= s.student_name+ " " + s.student_surname
                    

                 }) 
                .ToList();
                cmb_ogr.DisplayMember = "FullName";
                cmb_ogr.ValueMember = "Student_ıd";

                cmb_kurs.DataSource = db.Courses
                .Include(c => c.Department)
                .OrderBy(c => c.course_name)
                .Select(c => new
                {
                    c.course_ıd,
                    CourseInfo= c.course_name +  "  " + "  " +c.course_teacher + "  " + c.course_price + "₺"+ "  "+ c.course_hour + "saat"+ "  " + "(" + c.Department.department_name + ")"


                })
                .ToList();

                cmb_kurs.DisplayMember = "CourseInfo";
                cmb_kurs.ValueMember = "course_ıd";
                btn_list.PerformClick();
                                              
                      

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
                int selectedstudent_ıd = (int)cmb_ogr.SelectedValue;
                int selectedcourse_ıd = (int) cmb_kurs.SelectedValue;

                var newRecord = new StudentCourse
                {
                    student_ıd = selectedstudent_ıd,
                    course_ıd = selectedcourse_ıd
                };

                db.StudentCourses.Add(newRecord);
                db.SaveChanges();

                MessageBox.Show("Kayıt başarıyla tamamlandı.");

                btn_list.PerformClick();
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
                    if(dataGridView1 != null)
                    {
                        int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Stucou_ıd"].Value);

                        var recordToDelete = db.StudentCourses.Find(selectedId);

                        if (recordToDelete != null)
                        {
                            db.StudentCourses.Remove(recordToDelete);
                            db.SaveChanges();

                            MessageBox.Show("Kayıt Silindi.");

                            btn_list.PerformClick();
                        }

                        else
                        {
                            MessageBox.Show("Kayıt Bulunamadı.");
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
