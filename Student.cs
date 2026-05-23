using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace kurs_otomasyonu
{
    [Table("Table_Student")]
    internal class Student
    {
        [Key]
        public int student_ıd {  get; set; }

        [Required]
        [MaxLength(50)]
        public string student_name { get; set; }

        [Required]
        [MaxLength(50)]
        public string student_surname { get; set; }

        [Required]
        [MaxLength(50)]
        public string student_tc { get; set; }

        [Required]
        [MaxLength(50)]
        public string student_phone { get; set; }

        [Required]
        [MaxLength(50)]
        public string student_email { get; set; }

        public virtual ICollection<StudentCourse> StudentCourses { get; set; }
    }
}
