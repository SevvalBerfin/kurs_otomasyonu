using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;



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

        private void rd_1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {

              
                if (rd_1.Checked)
                {
                    
                    int maxKurs = db.StudentCourses
                        .GroupBy(sc => sc.Student.student_ıd)
                        .Select(g => g.Count())
                        .DefaultIfEmpty(0)
                        .Max();

                    var enFazlaAlanlar = db.StudentCourses
                        .GroupBy(sc => new
                        {
                            sc.Student.student_ıd,
                            sc.Student.student_name,
                            sc.Student.student_surname
                        })
                        .Select(g => new
                        {
                            FullName = g.Key.student_name + " " + g.Key.student_surname,
                            KursSayisi = g.Count()
                        })
                        .Where(x => x.KursSayisi == maxKurs)
                        .ToList();

                    
                    if (enFazlaAlanlar.Any())
                    {
                        string sonuc = string.Join("\n", enFazlaAlanlar.Select(x => $"{x.FullName}  {x.KursSayisi} farklı dersten kurs almış."));
                        lbl_1.Text = sonuc;
                    }
                    else
                    {
                        lbl_1.Text = "Kayıt bulunamadı.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}");
            }
        }






    
            

          private void rd_2_CheckedChanged(object sender, EventArgs e)
           {
            try
            {
                var maxHourStudent = db.StudentCourses
               .GroupBy(sc => new
               {
                   sc.Student.student_ıd,
                   sc.Student.student_name,
                   sc.Student.student_surname
               })
                .Select(g => new
                {
                    AdSoyad = g.Key.student_name + " " + g.Key.student_surname,
                    ToplamSaat = g.Sum(x => x.Course.course_hour)
                })
                .OrderByDescending(x => x.ToplamSaat)
               .FirstOrDefault();

                lbl_2.Text = $"{maxHourStudent.AdSoyad} toplam {maxHourStudent.ToplamSaat} saat kurs almış.";
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata={ex.Message}");
            }
        }

        private void rdb_3_CheckedChanged(object sender, EventArgs e)
        {
            
            try
            {
                
                var maxOgrenciSayisi = db.StudentCourses
                    .GroupBy(sc => sc.Course.course_name)
                    .Select(g => g.Count())
                    .DefaultIfEmpty(0)
                    .Max();

                if (maxOgrenciSayisi == 0)
                {
                    lbl_3.Text = "Henüz kurs seçimi yapılmamış.";
                    return;
                }

                
                var populerKurslar = db.StudentCourses
                    .GroupBy(sc => sc.Course.course_name)
                    .Select(g => new
                    {
                        KursAdi = g.Key,
                        OgrenciSayisi = g.Count()
                    })
                    .Where(x => x.OgrenciSayisi == maxOgrenciSayisi)
                    .ToList();

                
                if (populerKurslar.Count == 1)
                {
                    var tekKurs = populerKurslar.First();
                    lbl_3.Text = $"En fazla {tekKurs.KursAdi} kursu seçilmiş. {tekKurs.OgrenciSayisi} öğrenci seçmiş.";
                }
                else
                {
                    var kursIsimleri = string.Join(", ", populerKurslar.Select(k => k.KursAdi));
                    lbl_3.Text = $"En fazla seçilen kurslar: {kursIsimleri} ({maxOgrenciSayisi} kez seçilmişler)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata={ex.Message}");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
